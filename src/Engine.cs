using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;

internal sealed class Engine {
    internal readonly ProfileStore[] Profiles=new ProfileStore[ProfileStore.Last+1];
    internal readonly string Exe;
    readonly Package package;
    internal Engine(){
        package=Package.Discover();Exe=package.Exe;
        string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        for(int i=2;i<=ProfileStore.Last;i++)Profiles[i]=new ProfileStore(local,i);
    }
    DesktopState Capture(){
        return Observe(()=>new DesktopState(Exe,Profiles));
    }
    internal static DesktopState Observe(Func<DesktopState> read){
        // Retry only incomplete process metadata. No launch or activation is replayed.
        for(int attempt=0;;attempt++){
            try{var state=read();state.Native();return state;}
            catch(InvalidOperationException ex){
                if(ex.Message!="IncompleteSnapshot"||attempt>=2)throw;
                Thread.Sleep(350*(attempt+1));
            }
        }
    }
    internal string Mode(int slot,DesktopState state){
        var p=Profiles[slot];var a=state.Apps[slot];
        Package.Require(!p.Pending,"PendingLaunch");
        if(!p.Exists){
            Package.Require(a==null&&!state.Residue[slot]&&!File.Exists(p.Home));
            if(slot==2)Package.Require(!Directory.Exists(Path.GetDirectoryName(p.Base)));
            return "Create";
        }
        p.Validate(false);
        if(a==null){Package.Require(!state.Residue[slot]);return "Reopen";}
        p.Receipt(a.Id,a.Start);
        Package.Require(a.Server&&a.Responding);
        return a.Visible?"Visible":"Restore";
    }
    // Only isolate failures after verifying the shared package and original window.
    internal static string Statuses(Func<int,string> read){
        var modes=new string[ProfileStore.Last-1];
        for(int i=2;i<=ProfileStore.Last;i++){
            try{modes[i-2]=read(i);}
            catch(InvalidOperationException ex){modes[i-2]=ex.Message=="PendingLaunch"?"PendingLaunch":"Blocked";}
            catch(Exception){modes[i-2]="Blocked";}
        }
        return String.Join(",",modes);
    }
    internal static string Call(int slot,string action,Func<string,bool> confirm=null){
        try{
            var engine=new Engine();
            var before=engine.Capture();
            if(action=="Status")return Statuses(i=>engine.Mode(i,before));
            if(action=="Original"&&slot==1)return "Window-"+before.Apps[1].Key;
            Package.Require(ProfileStore.Extra(slot)&&(action=="Create"||action=="Open"));
            string mode=engine.Mode(slot,before);
            Package.Require((mode=="Create")==(action=="Create"));
            if(mode=="Visible")return "Window-"+before.Apps[slot].Key;
            if(mode=="Create")for(int i=2;i<slot;i++)engine.Profiles[i].Validate(false);
            if(!Package.Approved(engine.package.Build,confirm))return "Declined";
            return engine.Launch(slot,mode,before);
        }catch(InvalidOperationException e){
            switch(e.Message){case "IncompleteSnapshot":case "Unsupported":case "PendingLaunch":case "OpenOriginal":return e.Message;}
        }catch(Exception){}
        return "Blocked";
    }
    internal static int RetrySeconds(string status,int failures){
        if(status=="IncompleteSnapshot"||status=="OpenOriginal"){
            if(failures==0)return 3;
            if(failures==1)return 6;
            return failures==2?12:30;
        }
        // Generic failures can be permanent. Do not keep polling them.
        if((status=="Blocked"||status=="Timeout")&&failures<3)return 5*(failures+1);
        return 0;
    }
    internal static bool Reconcile(int slot){
        try{
            var engine=new Engine();
            var before=engine.Capture();
            Package.Require(ProfileStore.Extra(slot));
            var profile=engine.Profiles[slot];
            if(!profile.Pending||before.Apps[slot]==null)return false;
            for(int i=2;i<=ProfileStore.Last;i++)if(i!=slot)engine.Mode(i,before);
            Recovery.FinishLive(profile,slot,before,engine.package.FullName,()=>{
                Thread.Sleep(350);
                var current=engine.Capture();
                for(int i=2;i<=ProfileStore.Last;i++)if(i!=slot)engine.Mode(i,current);
                engine.package.Recheck();
                return current;
            });
            return true;
        }catch(Exception){return false;}
    }
    internal static bool TryRecover(int slot,Func<int,bool> confirm){
        try{
            var engine=new Engine();
            var before=engine.Capture();
            if(ProfileStore.Extra(slot)){
                var profile=engine.Profiles[slot];
                if(!profile.Pending)return false;
                var boot=Recovery.Boot();
                var approved=Recovery.Review(profile,slot,boot,before,engine.package.FullName);
                if(!confirm(slot))return false;
                Recovery.Archive(profile,approved,()=>{
                    engine.package.Recheck();
                    var now=engine.Capture();
                    now.Unchanged(before);
                    return Recovery.Review(profile,slot,boot,now,engine.package.FullName);
                });
                return true;
            }
        }catch(Exception){ /* Keep the profile blocked if any evidence is missing. */ }
        return false;
    }
    string Launch(int slot,string mode,DesktopState before){
        var profile=Profiles[slot];
        string request=Guid.NewGuid().ToString("N");
        string pending=profile.PathOf("reopen.pending");
        package.Recheck();
        if(mode=="Create")profile.Create();
        var now=DateTime.UtcNow;
        ProfileStore.WriteNew(pending,request+"|"+mode+"|"+before.Fingerprint()+"|"+package.FullName);
        package.Activate(slot,request);
        var watch=Stopwatch.StartNew();
        while(watch.Elapsed.TotalSeconds<45){
            Thread.Sleep(600);
            Package.Require(!File.Exists(profile.PathOf(request+".failed")));
            if(!File.Exists(profile.PathOf(request+".ready")))continue;
            int child=Int32.Parse(profile.Read(request+".ready"));
            if(mode=="Restore"){
                try{using(var temporary=Process.GetProcessById(child)){if(!temporary.HasExited)continue;}}
                catch(ArgumentException){}
            }
            DesktopState state;
            try{state=Capture();}
            catch(System.Management.ManagementException){continue;}
            catch(InvalidOperationException){continue;}
            catch(ArgumentException){continue;}
            catch(System.ComponentModel.Win32Exception){continue;}
            state.Unchanged(before);
            var a=state.Apps[slot];
            if(a==null||!a.Visible||!a.Server||!a.Responding)continue;
            if(mode!="Restore")Package.Require(a.Id==child&&a.Start>=now.AddSeconds(-1));
            if(!File.Exists(profile.PathOf(@"codex-home\state_5.sqlite"))||!File.Exists(profile.PathOf(@"user-data\Local State")))continue;
            profile.Validate(false);
            package.Recheck();
            File.Move(pending,profile.PathOf(request+(mode=="Restore"?".restored":".complete")));
            profile.Receipt(a.Id,a.Start);
            return "Ready";
        }
        return "PendingLaunch";
    }
    internal static bool ValidRequest(string request){
        return request!=null&&Regex.IsMatch(request,@"\A[a-f0-9]{32}\z");
    }
    internal static void VerifyTicket(string ticket,DateTime written,DateTime now,string request,string mode,string fingerprint,string packageName){
        RequireFresh(written,now);
        Package.Require(ticket==request+"|"+mode+"|"+fingerprint+"|"+packageName);
    }
    static void RequireFresh(DateTime written,DateTime now){
        Package.Require((now-written).TotalSeconds>=-1&&(now-written).TotalSeconds<=30);
    }
    internal static int Worker(string[] args){
        try{
            if(args.Length!=3||args[0]!="--worker"||(args[1]!="2"&&args[1]!="3"&&args[1]!="4")||!ValidRequest(args[2]))return 2;
            var engine=new Engine();
            engine.package.CheckIdentity();
            int slot=Int32.Parse(args[1]);string request=args[2];
            var profile=engine.Profiles[slot];
            var state=engine.Capture();
            string mode=state.Apps[slot]!=null?"Restore":File.Exists(profile.PathOf("started"))?"Reopen":"Create";
            if(mode=="Create")for(int i=2;i<slot;i++)engine.Profiles[i].Validate(false);
            profile.Validate(mode=="Create");
            var ticket=ProfileStore.CheckFile(profile.PathOf("reopen.pending"),512);
            VerifyTicket(profile.Read("reopen.pending"),ticket.LastWriteTimeUtc,DateTime.UtcNow,request,mode,state.Fingerprint(),engine.package.FullName);
            if(mode=="Restore"){
                var previous=state.Apps[slot];
                Package.Require(previous.Server&&previous.Responding&&!previous.Visible);
                profile.Receipt(previous.Id,previous.Start);
            }else Package.Require(!state.Residue[slot]);
            ProfileStore.WriteNew(profile.PathOf(request+".claim"),request);
            try{
                if(mode=="Create")ProfileStore.WriteNew(profile.PathOf("claimed"),"");
                var start=new ProcessStartInfo(engine.Exe,profile.Argument){WorkingDirectory=profile.Home,UseShellExecute=false};
                foreach(var key in start.EnvironmentVariables.Keys.Cast<string>().ToArray())
                    if(Regex.IsMatch(key,@"^(CODEX_|OPENAI_|CHATGPT_|ELECTRON_|NODE_OPTIONS$|GIT_CONFIG_)",RegexOptions.IgnoreCase))
                        start.EnvironmentVariables.Remove(key);
                start.EnvironmentVariables["CODEX_HOME"]=profile.PathOf("codex-home");
                engine.package.Recheck();
                RequireFresh(ticket.LastWriteTimeUtc,DateTime.UtcNow);
                using(var p=Process.Start(start)){
                    string receipt=mode=="Create"?"started":request+(mode=="Restore"?".activation":".started");
                    ProfileStore.WriteNew(profile.PathOf(receipt),p.Id.ToString());
                    ProfileStore.WriteNew(profile.PathOf(request+".ready"),p.Id.ToString());
                }
                return 0;
            }catch(Exception){ProfileStore.WriteNew(profile.PathOf(request+".failed"),"");return 3;}
        }catch(Exception){return 4;}
    }
}
