using System;
using System.IO;

internal static class NativeTests {
    static int passed;
    static void Check(bool ok,string label){
        if(!ok)throw new Exception(label);
        Console.WriteLine("PASS "+label);
        passed++;
    }
    static void Reject(Action act,string label){
        try{act();}
        catch(InvalidOperationException){Check(true,label);return;}
        throw new Exception("Accepted "+label);
    }
    static void Compatibility(){
        Check(Package.Covered("27.0.0.1","26.1212.2500.0")&&!Package.Covered("26.1212.2499.0","26.1212.2500.0")&&!Package.Covered("27.0.0.1","invalid"),"opt-in update floor");
        var json=System.Text.Encoding.UTF8.GetBytes(@"[{""tag_name"":""v0.2.10-preview"",""draft"":false},{""tag_name"":""v0.2.9"",""draft"":false},{""tag_name"":""v1.0.0"",""draft"":true},{""tag_name"":""x"",""draft"":false}]");
        Check(Updates.Latest(new MemoryStream(json))==new Version(0,2,10),"published preview ordering");
        foreach(var data in new[]{new byte[1048577],System.Text.Encoding.UTF8.GetBytes("[]")}){
            try{Updates.Latest(new MemoryStream(data));throw new Exception("invalid response accepted");}
            catch(InvalidDataException){Check(true,"invalid release list");}
        }
        string name="OpenAI.Codex_26.1209.5187.0_x64__2p2nqsd0c76g0";
        string next=name.Replace(Package.Baseline,"27.1.2.3");
        Check(Package.SelectMain(new[]{name})==name,"baseline identity");
        Check(Package.SelectMain(new[]{next,next.Replace("_x64__","_neutral_en_")})==next,"future build and resource");
        Reject(()=>Package.SelectMain(new[]{name,next}),"multiple registrations");
        Reject(()=>Package.SelectMain(new string[0]),"no registration");
        foreach(string version in new[]{"26.1209.5186.9","27.1","27.01.0.0","27.65536.0.0","27.1.0.-1","27.0.0.0\n"})
            Reject(()=>Package.SelectMain(new[]{name.Replace(Package.Baseline,version)}),"invalid or old version");
        foreach(string invalid in new[]{name.Replace("x64","arm64"),name+"x",name.Replace("Codex","Fake")})
            Reject(()=>Package.SelectMain(new[]{invalid}),"wrong identity");
        Check(Package.Approved(Package.Baseline,null),"validated version");
        Check(!Package.Approved("27.1.2.3",null)&&!Package.Approved("27.1.2.3",v=>false)&&Package.Approved("27.1.2.3",v=>v=="27.1.2.3"),"explicit consent");
        string xml=@"<Package xmlns='http://schemas.microsoft.com/appx/manifest/foundation/windows10'><Identity Name='OpenAI.Codex' Version='27.1.2.3' ProcessorArchitecture='x64'/><Applications><Application Id='App' EntryPoint='Windows.FullTrustApplication' Executable='app\ChatGPT.exe'/></Applications></Package>";
        Action<string> parse=s=>{using(var input=new MemoryStream(System.Text.Encoding.UTF8.GetBytes(s)))Package.Manifest(input,"27.1.2.3");};
        parse(xml);Check(true,"manifest");
        foreach(string bad in new[]{xml.Replace("App'","Other'"),xml.Replace("Windows.FullTrustApplication","Other"),
            xml.Replace("27.1.2.3","27.2.2.3"),xml.Replace("x64","x86"),xml.Replace("Codex","Other"),
            xml.Replace("ChatGPT.exe",@"..\ChatGPT.exe"),xml.Replace("windows10","other"),
            xml.Replace("</Applications>","<Application Id='App'/></Applications>"),"<!DOCTYPE Package>"+xml,"<Package>"})
            Reject(()=>parse(bad),"invalid manifest");
        Reject(()=>Package.VerifyPublisher(typeof(NativeTests).Assembly.Location),"unsigned executable");
        var now=DateTime.UtcNow;
        string ticket="n|Restore|state|"+name;
        Engine.VerifyTicket(ticket,now,now,"n","Restore","state",name);
        Reject(()=>Engine.VerifyTicket(ticket,now,now,"n","Restore","state",next),"package changed");
        Reject(()=>Engine.VerifyTicket(ticket,now,now,"n","Restore","other",name),"desktop changed");
        Reject(()=>Engine.VerifyTicket(ticket,now,now.AddSeconds(31),"n","Restore","state",name),"expired");
        Reject(()=>Engine.VerifyTicket(ticket,now,now.AddSeconds(-5),"n","Restore","state",name),"future ticket");
    }
    static void Run(bool live){
        Compatibility();
        string root=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"QA perfis "+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        Reject(()=>new ProfileStore(root,1),"original reserved");
        Reject(()=>new ProfileStore(root,4),"limit");
        Reject(()=>new ProfileStore(root+"%TMP%",2),"expansion");
        var p=new ProfileStore(root,2);
        var q=new ProfileStore(root,3);
        p.Create();q.Create();
        p.Validate(true);q.Validate(true);
        Check(p.Home!=q.Home&&new FileInfo(p.PathOf("attempt")).Length==0,"private new profiles");
        Reject(p.Create,"duplicate creation");
        Reject(()=>p.Validate(false),"incomplete profile");
        ProfileStore.WriteNew(p.PathOf("claimed"),"");
        ProfileStore.WriteNew(p.PathOf("started"),"123");
        var stamp=File.GetLastWriteTimeUtc(p.PathOf("started"));
        ProfileStore.WriteNew(p.PathOf(@"user-data\Local State"),"sample");
        ProfileStore.WriteNew(p.PathOf(@"codex-home\state_5.sqlite"),"sample");
        p.Validate(false); p.Receipt(123,stamp);
        Check(!p.Pending,"valid saved profile");
        Reject(()=>p.Validate(true),"reuse");
        Reject(()=>p.Receipt(12,stamp),"wrong process");
        Reject(()=>p.Receipt(123,stamp.AddSeconds(15)),"stale receipt");
        foreach(string s in new[]{"# removed","cli_auth_credentials_store = \"keyring\"",ProfileStore.StoreLine+"\n"+ProfileStore.StoreLine}){
            File.WriteAllText(p.Config,s);
            Reject(()=>p.Validate(false),"invalid configuration");
        }
        File.WriteAllText(p.Config,ProfileStore.StoreLine);
        string id=Guid.NewGuid().ToString("N"),ticketText=id+"|Reopen|1-2-3-4_-_-";
        ProfileStore.WriteNew(p.PathOf("reopen.pending"),ticketText);
        DateTime boot=DateTime.UtcNow.AddHours(2);
        Reject(()=>Recovery.Inspect(p,2,boot,false,false),"missing receipts");
        ProfileStore.WriteNew(p.PathOf(id+".claim"),id);
        ProfileStore.WriteNew(p.PathOf(id+".started"),"123");
        ProfileStore.WriteNew(p.PathOf(id+".ready"),"123");
        Reject(()=>Recovery.Inspect(p,2,DateTime.UtcNow,false,false),"same boot");
        Reject(()=>Recovery.Inspect(p,2,boot,true,false),"active app");
        Reject(()=>Recovery.Inspect(p,2,boot,false,true),"process residue");
        Reject(()=>Recovery.Inspect(p,3,boot,false,false),"wrong slot");
        Reject(()=>Recovery.Archive(p,ticketText,()=>ticketText+"x"),"approval race");
        Check(Recovery.Inspect(p,2,boot,false,false)==ticketText,"legacy interrupted launch");
        Recovery.Archive(p,ticketText,()=>Recovery.Inspect(p,2,boot,false,false));
        Check(!p.Pending&&File.ReadAllText(p.PathOf(id+".interrupted"))==ticketText,"archive without relaunch");
        ProfileStore.WriteNew(p.PathOf("reopen.pending"),"ticket");
        Check(p.Pending,"pending");
        try{ProfileStore.WriteNew(p.PathOf("reopen.pending"),"replaced");}
        catch(IOException){}
        Check(p.Read("reopen.pending")=="ticket","exclusive write");
        ProfileStore.WriteNew(p.PathOf("failed"),"");
        Reject(()=>p.Validate(false),"failure marker");
        var slots=new ProfileStore[]{null,null,p,q};
        string exe=@"C:\Sample App\ChatGPT.exe",cmd="\""+exe+"\"";
        Check(DesktopState.Identify(exe,cmd,slots)==1,"original");
        Check(DesktopState.Identify(exe,cmd+" "+p.Argument,slots)==2,"second");
        Check(DesktopState.Identify(exe,cmd+" "+q.Argument,slots)==3,"third");
        Check(DesktopState.Identify(exe,cmd+" --type=renderer",slots)==0,"renderer");
        Reject(()=>DesktopState.Identify(exe,cmd+" "+q.Argument+" --extra",slots),"ambiguous flags");
        string token=Guid.NewGuid().ToString("N");
        Check(Engine.ValidRequest(token)&&!Engine.ValidRequest(token+"\n")&&!Engine.ValidRequest(null),"ticket format");
        Check(Engine.Worker(new[]{"--worker","1",token})==2,"worker original");
        Check(Engine.Worker(new[]{"--worker","2","../x"})==2,"worker traversal");
        Check(Engine.Worker(new[]{"--worker","2",token})==4,"worker outside official package");
        if(live){
            var state=Engine.Call(0,"Status");
            Console.WriteLine(state);
            Check(System.Text.RegularExpressions.Regex.IsMatch(state,"^(Visible|Restore|Reopen|Create),(Visible|Restore|Reopen|Create)$"),"live status");
            Check(Engine.Call(1,"Original").StartsWith("Window-"),"live original");
        }
        Console.WriteLine("Passed "+passed);
    }
    static int Main(string[] args){
        try{Run(args.Length==1&&args[0]=="--live");return 0;}
        catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
