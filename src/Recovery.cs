using System;
using System.IO;
using System.Management;
using System.Text.RegularExpressions;

internal static class Recovery {
    // Reconcile an already running window only. Never activate a package here.
    static string InspectLive(ProfileStore profile,int slot,DesktopState state,string package){
        Package.Require(ProfileStore.Extra(slot)&&Path.GetFileName(profile.Home)==ProfileStore.Folder(slot));
        state.Native();
        var app=state.Apps[slot];
        Package.Require(app!=null&&app.Visible&&app.Responding&&app.Server&&!String.IsNullOrEmpty(app.Backend));
        profile.Validate(false);
        var stamp=ProfileStore.CheckFile(profile.PathOf("reopen.pending"),512).LastWriteTimeUtc;
        var ticket=profile.Read("reopen.pending");
        string id=ticket.Split('|')[0];
        Package.Require(Engine.ValidRequest(id)&&Package.SelectMain(new[]{package})==package);
        var windows=state.Fingerprint().Split('_');
        windows[slot-1]="-";
        string expected;
        // 0.2.3 had three slots. Its receipt cannot attest to a fourth process.
        if(slot<4&&state.Apps[4]==null&&!state.Residue[4]&&ticket.Split('|').Length==4&&ticket.Split('|')[2].Split('_').Length==3)
            expected=String.Join("_",windows,0,3);
        else expected=String.Join("_",windows);
        Package.Require(ticket==id+"|Reopen|"+expected+"|"+package);
        // A late acknowledgement is allowed, a late process start is not.
        double delay=(app.Start-stamp).TotalSeconds;
        Package.Require(delay>=-1&&delay<=30&&app.Start<=DateTime.UtcNow.AddSeconds(1));
        foreach(string ext in new[]{".failed",".complete",".restored",".activation",".interrupted"})
            Package.Require(!File.Exists(profile.PathOf(id+ext))&&!Directory.Exists(profile.PathOf(id+ext)));
        foreach(string ext in new[]{".claim",".started",".ready"}){
            var f=ProfileStore.CheckFile(profile.PathOf(id+ext),32);
            Package.Require(profile.Read(id+ext)==(ext==".claim"?id:app.Id.ToString()));
            Package.Require((f.LastWriteTimeUtc-stamp).TotalSeconds>=-1&&
                Math.Abs((f.LastWriteTimeUtc-app.Start).TotalSeconds)<(ext==".claim"?31:5));
        }
        return ticket;
    }
    internal static void FinishLive(ProfileStore profile,int slot,DesktopState first,string package,Func<DesktopState> refresh){
        string ticket=InspectLive(profile,slot,first,package);
        var second=refresh();
        second.Unchanged(first);
        Package.Require(second.Fingerprint()==first.Fingerprint()&&InspectLive(profile,slot,second,package)==ticket);
        var app=second.Apps[slot];
        var pending=profile.PathOf("reopen.pending");
        var done=profile.PathOf(ticket.Split('|')[0]+".complete");
        File.Move(pending,done);
        try{
            ProfileStore.CheckFile(done,512);
            Package.Require(File.ReadAllText(done)==ticket);
            profile.Receipt(app.Id,app.Start);
        }catch{
            if(!File.Exists(pending))File.Move(done,pending);
            throw;
        }
    }
    internal static DateTime Boot(){
        using(var query=new ManagementObjectSearcher("SELECT LastBootUpTime FROM Win32_OperatingSystem"))
        using(var rows=query.Get()){
            foreach(ManagementObject row in rows)using(row){
                var boot=ManagementDateTimeConverter.ToDateTime((string)row["LastBootUpTime"]).ToUniversalTime();
                Package.Require(boot.Year>=2020 && boot<=DateTime.UtcNow);
                return boot;
            }
        }
        throw new InvalidOperationException("Blocked");
    }
    static void BeforeBoot(FileInfo f,DateTime boot){
        Package.Require(f.LastWriteTimeUtc<boot.AddMinutes(-1)&&f.CreationTimeUtc<boot.AddMinutes(-1));
    }
    internal static string Review(ProfileStore profile,int slot,DateTime boot,DesktopState state,string package){
        state.Native();
        Package.Require(ProfileStore.Extra(slot));
        if(state.Apps[slot]==null&&!state.Residue[slot]){
            profile.Validate(false);
            string ticket=profile.Read("reopen.pending");
            string id=ticket.Split('|')[0];
            if(Engine.ValidRequest(id)&&Directory.GetFileSystemEntries(profile.Home,id+".*").Length==0){
                return Unclaimed(profile,slot,state.Fingerprint(),package,DateTime.UtcNow);
            }
        }
        return Inspect(profile,slot,boot,state.Apps[slot]!=null,state.Residue[slot]);
    }
    internal static string Unclaimed(ProfileStore profile,int slot,string fingerprint,string package,DateTime now){
        Package.Require(ProfileStore.Extra(slot)&&Path.GetFileName(profile.Home)==ProfileStore.Folder(slot));
        profile.Validate(false);
        var pending=ProfileStore.CheckFile(profile.PathOf("reopen.pending"),512);
        // The worker must check freshness again after claiming, before Process.Start.
        Package.Require(pending.LastWriteTimeUtc<now.AddMinutes(-2)&&pending.CreationTimeUtc<now.AddMinutes(-2));
        string text=profile.Read("reopen.pending"),id=text.Split('|')[0];
        Package.Require(Engine.ValidRequest(id)&&Package.SelectMain(new[]{package})==package);
        var windows=fingerprint.Split('_');
        Package.Require(windows.Length==ProfileStore.Last&&windows[slot-1]=="-"&&windows[0]!="-");
        Package.Require(text==id+"|Reopen|"+fingerprint+"|"+package);
        Package.Require(Directory.GetFileSystemEntries(profile.Home,id+".*").Length==0);
        return text;
    }
    internal static string Inspect(ProfileStore profile,int slot,DateTime boot,bool active,bool residue){
        Package.Require(!active&&!residue&&ProfileStore.Extra(slot));
        Package.Require(Path.GetFileName(profile.Home)==ProfileStore.Folder(slot));
        profile.Validate(false);
        var pending=ProfileStore.CheckFile(profile.PathOf("reopen.pending"),512);
        BeforeBoot(pending,boot);
        var text=profile.Read("reopen.pending");
        var parts=text.Split('|');
        Package.Require((parts.Length==3||parts.Length==4)&&Engine.ValidRequest(parts[0])&&parts[1]=="Reopen");
        if(parts.Length==4)Package.Require(Package.SelectMain(new[]{parts[3]})==parts[3]);
        var windows=parts[2].Split('_');
        Package.Require((windows.Length==3||windows.Length==ProfileStore.Last)&&slot<=windows.Length&&windows[slot-1]=="-"&&windows[0]!="-");
        foreach(string item in windows)Package.Require(item=="-"||Regex.IsMatch(item,@"\A[1-9][0-9]{0,9}-[0-9]{1,19}-[1-9][0-9]{0,9}-[0-9]{1,19}\z"));
        string id=parts[0];
        foreach(string ext in new[]{".failed",".complete",".restored",".activation",".interrupted"})
            Package.Require(!File.Exists(profile.PathOf(id+ext))&&!Directory.Exists(profile.PathOf(id+ext)));
        foreach(string ext in new[]{".claim",".started",".ready"}){
            var record=ProfileStore.CheckFile(profile.PathOf(id+ext),32);
            BeforeBoot(record,boot);
            Package.Require(Math.Abs((record.LastWriteTimeUtc-pending.LastWriteTimeUtc).TotalSeconds)<=60);
        }
        string pid=profile.Read(id+".started");
        int value;
        Package.Require(profile.Read(id+".claim")==id&&profile.Read(id+".ready")==pid&&
            Int32.TryParse(pid,out value)&&value>0&&value.ToString()==pid);
        return text;
    }
    internal static void Archive(ProfileStore profile,string approved,Func<string> recheck){
        Package.Require(approved==recheck()&&Engine.ValidRequest(approved.Split('|')[0]));
        var from=profile.PathOf("reopen.pending");
        var to=profile.PathOf(approved.Split('|')[0]+".interrupted");
        File.Move(from,to);
        try{
            ProfileStore.CheckFile(to,512);
            Package.Require(File.ReadAllText(to)==approved);
        }catch{
            if(!File.Exists(from))File.Move(to,from);
            throw;
        }
    }
}