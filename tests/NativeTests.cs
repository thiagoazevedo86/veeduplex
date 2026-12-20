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
    static void RejectUpdate(Action act,string label){
        try{act();}
        catch(InvalidDataException){Check(true,label);return;}
        throw new Exception("Accepted "+label);
    }
    static void TestOffers(){
        const string hash="ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad";
        const string name="VeeDuplex-Setup.exe";
        string url="https://github.com/thiagoazevedo86/veeduplex/releases/download/v0.2.5-preview/"+name;
        string asset="{\"name\":\""+name+"\",\"state\":\"uploaded\",\"browser_download_url\":\""+url+
            "\",\"size\":3,\"digest\":\"sha256:"+hash+"\"}";
        string json="[{\"tag_name\":\"v0.2.5-preview\",\"draft\":false,\"assets\":["+asset+"]}]";
        Func<string,bool,Updates.Offer> read=(value,portable)=>Updates.Read(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(value)),portable);
        var offer=read(json,false);
        Check(offer.Url==url&&offer.Size==3&&offer.Hash==hash,"exact installer");
        Check(read(json,true).Url==null,"portable never takes setup");
        string zip=json.Replace(name,"VeeDuplex-Portable.zip");
        Check(read(zip,true).Portable&&read(zip,true).Url!=null&&read(zip,false).Url==null,"ZIP for portable only");
        foreach(var bad in new[]{json.Replace("github.com","github.com.evil.test"),json.Replace("https:","http:"),
            json.Replace(url,url+"?file=x"),json.Replace("uploaded","new"),json.Replace(hash,"abc"),
            json.Replace(":3,",":16777217,"),json.Replace(asset,asset+","+asset),json.Replace(url,url.Replace("0.2.5","0.2.4"))})
            RejectUpdate(()=>read(bad,false),"unsafe asset");
        Check(Updates.AllowedRedirect(new Uri("https://release-assets.githubusercontent.com/file")),"release CDN");
        foreach(var bad in new[]{"http://release-assets.githubusercontent.com/file","https://release-assets.githubusercontent.com.evil.test/file",
            "https://user@release-assets.githubusercontent.com/file","https://release-assets.githubusercontent.com:8080/file"})
            Check(!Updates.AllowedRedirect(new Uri(bad)),"blocked redirect");
        var bytes=new byte[]{97,98,99};
        var stages=new System.Collections.Generic.List<int>();
        var token=System.Threading.CancellationToken.None;
        Updates.CopyVerified(new MemoryStream(bytes),new MemoryStream(),offer,token,stages.Add);
        Check(String.Join(",",stages)=="100,-1","transfer completes before verification");
        var large=new byte[131072];
        var bigOffer=new Updates.Offer{Size=large.Length};
        using(var sha=System.Security.Cryptography.SHA256.Create())
            bigOffer.Hash=BitConverter.ToString(sha.ComputeHash(large)).Replace("-","").ToLowerInvariant();
        stages.Clear();
        Updates.CopyVerified(new MemoryStream(large),new MemoryStream(),bigOffer,token,stages.Add);
        Check(String.Join(",",stages)=="50,100,-1","progress follows bytes across chunks");
        RejectUpdate(()=>Updates.CopyVerified(new MemoryStream(new byte[4]),new MemoryStream(),offer,token,null),"oversized transfer");
        RejectUpdate(()=>Updates.CopyVerified(new MemoryStream(new byte[2]),new MemoryStream(),offer,token,null),"truncated transfer");
        RejectUpdate(()=>Updates.CopyVerified(new MemoryStream(new byte[3]),new MemoryStream(),offer,token,null),"corrupt transfer");
        using(var stop=new System.Threading.CancellationTokenSource()){
            try{
                Updates.CopyVerified(new MemoryStream(bytes),new MemoryStream(),offer,stop.Token,p=>stop.Cancel());
                throw new Exception("Cancellation ignored");
            }catch(OperationCanceledException){Check(true,"cancel before verification");}
        }
        Updates.Verify(new MemoryStream(bytes),offer);
        RejectUpdate(()=>Updates.Verify(new MemoryStream(new byte[]{97,98,100}),offer),"modified file");
        RejectUpdate(()=>Updates.Verify(new MemoryStream(new byte[]{97}),offer),"short file");
        RejectUpdate(()=>Updates.Stage(offer,offer.Version),"current release");
        RejectUpdate(()=>Updates.Stage(offer,new Version(0,2,6)),"downgrade");
        RejectUpdate(()=>Updates.Stage(read(zip,true),new Version(0,2,4)),"ZIP execution");
    }
    static void Late(int slot,bool legacy=false){
        string root=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Late "+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        var p=new ProfileStore(root,slot);p.Create();
        ProfileStore.WriteNew(p.PathOf("claimed"),"");
        ProfileStore.WriteNew(p.PathOf("started"),"45");
        ProfileStore.WriteNew(p.PathOf(@"user-data\Local State"),"sample");
        ProfileStore.WriteNew(p.PathOf(@"codex-home\state_5.sqlite"),"sample");
        string pkg="OpenAI.Codex_26.1212.2500.0_x64__2p2nqsd0c76g0";
        var id=Guid.NewGuid().ToString("N");
        var start=DateTime.UtcNow.AddMinutes(-3);
        Func<DesktopState> snapshot=()=>{
            var s=new DesktopState();
            s.Apps[1]=new DesktopState.App(100,start.AddHours(-1));
            s.Apps[slot]=new DesktopState.App(200,start);
            return s;
        };
        var prior=snapshot();prior.Apps[slot]=null;
        string fingerprint=prior.Fingerprint();
        if(legacy)fingerprint=fingerprint.Substring(0,fingerprint.Length-2);
        string ticket=id+"|Reopen|"+fingerprint+"|"+pkg;
        Action<string,string> put=(file,value)=>{
            File.WriteAllText(p.PathOf(file),value);
            File.SetLastWriteTimeUtc(p.PathOf(file),start);
        };
        put("reopen.pending",ticket);put(id+".claim",id);put(id+".started","200");put(id+".ready","200");
        Action finish=()=>Recovery.FinishLive(p,slot,snapshot(),pkg,snapshot);
        if(legacy){
            var extra=snapshot();extra.Residue[4]=true;
            Reject(()=>Recovery.FinishLive(p,slot,extra,pkg,snapshot),"legacy receipt excludes fourth residue");
        }
        foreach(var bad in new[]{ticket.Replace("Reopen","Create"),ticket.Replace("Reopen","Restore"),ticket+"x",ticket.Replace("2500","2499")}){
            put("reopen.pending",bad);Reject(finish,"wrong ticket "+slot);
        }
        put("reopen.pending",ticket);
        put(id+".ready","201");Reject(finish,"wrong PID");put(id+".ready","200");
        put(id+".failed","x");Reject(finish,"failed launch");File.Delete(p.PathOf(id+".failed"));
        File.SetLastWriteTimeUtc(p.PathOf("reopen.pending"),start.AddMinutes(-1));Reject(finish,"stale process");
        put("reopen.pending",ticket);
        foreach(var change in new Action<DesktopState>[]{
            s=>s.Apps[slot].Visible=false,s=>s.Apps[slot].Responding=false,s=>s.Apps[slot].Server=false,
            s=>s.Apps[slot].Backend="other",s=>s.Apps[1].Key="other",s=>s.Apps[slot]=null,
            s=>s.Apps[slot==2?3:2]=new DesktopState.App(300,start)}){
            Reject(()=>Recovery.FinishLive(p,slot,snapshot(),pkg,()=>{var s=snapshot();change(s);return s;}),"unstable process "+slot);
        }
        put(id+".complete","other");Reject(finish,"conflicting record");File.Delete(p.PathOf(id+".complete"));
        var duplicate=Guid.NewGuid().ToString("N")+".started";
        put(duplicate,"200");Reject(finish,"ambiguous receipt");File.Delete(p.PathOf(duplicate));
        Check(p.Pending&&!File.Exists(p.PathOf(id+".complete")),"rollback preserved pending");
        finish();p.Receipt(200,start);
        Check(!p.Pending&&p.Read(id+".complete")==ticket&&p.Read(@"codex-home\state_5.sqlite")=="sample","delayed confirmation "+slot);
        Reject(finish,"no duplicate confirmation");
    }
    static void Compatibility(){
        Check(Package.Covered("27.0.0.1","26.1212.2500.0")&&!Package.Covered("26.1212.2499.0","26.1212.2500.0")&&!Package.Covered("27.0.0.1","invalid"),"opt-in update floor");
        TestOffers();
        var json=System.Text.Encoding.UTF8.GetBytes(@"[{""tag_name"":""v0.2.10-beta"",""draft"":false},{""tag_name"":""v0.2.9-preview"",""draft"":false},{""tag_name"":""v1.0.0"",""draft"":true},{""tag_name"":""x"",""draft"":false}]");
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
        Check(Engine.Statuses(i=>{if(i==4)throw new InvalidOperationException("PendingLaunch");return i==2?"Restore":"Visible";})=="Restore,Visible,PendingLaunch","fourth pending");
        Check(Engine.Statuses(i=>{if(i==2)throw new IOException();if(i==3)throw new InvalidOperationException("PendingLaunch");return "Reopen";})=="Blocked,PendingLaunch,Reopen","independent statuses");
        int reads=0;
        var observed=new DesktopState();
        observed.Apps[1]=new DesktopState.App(123,DateTime.UtcNow);
        Check(Engine.Observe(()=>{if(++reads<3)throw new InvalidOperationException("IncompleteSnapshot");return observed;})==observed&&reads==3,"third read recovers");
        reads=0;
        Reject(()=>Engine.Observe(()=>{reads++;throw new InvalidOperationException("Blocked");}),"identity stays blocked");
        Check(reads==1,"no retry on identity mismatch");
        Check(Engine.RetrySeconds("Timeout",0)==5&&Engine.RetrySeconds("Timeout",3)==0,"timeout ceiling");
        Check(Engine.RetrySeconds("IncompleteSnapshot",0)==3,"retry transient snapshot");
        Check(Engine.RetrySeconds("IncompleteSnapshot",1)==6,"retry backoff");
        Check(Engine.RetrySeconds("IncompleteSnapshot",2)==12,"retry extended backoff");
        Check(Engine.RetrySeconds("IncompleteSnapshot",50)==30,"retry ceiling");
        Check(Engine.RetrySeconds("OpenOriginal",0)==3,"retry original");
        Check(Engine.RetrySeconds("Blocked",2)==15&&Engine.RetrySeconds("Blocked",3)==0,"bounded generic retry");
        foreach(string status in new[]{"PendingLaunch","Unsupported","Visible,Visible,Visible","Create","Open","Restore"})
            Check(Engine.RetrySeconds(status,0)==0,"do not retry "+status);
        Compatibility();Late(2);Late(3);Late(4);Late(2,true);
        string root=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"QA perfis "+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        Reject(()=>new ProfileStore(root,1),"original reserved");
        Reject(()=>new ProfileStore(root,5),"limit");
        Reject(()=>new ProfileStore(root+"%TMP%",2),"expansion");
        var p=new ProfileStore(root,2);
        var q=new ProfileStore(root,3);
        p.Create();q.Create();var fourth=new ProfileStore(root,4);fourth.Create();fourth.Validate(true);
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
        string pkgNow="OpenAI.Codex_26.1212.2500.0_x64__2p2nqsd0c76g0", fp="1-2-3-4_-_-_-";
        string key=Guid.NewGuid().ToString("N"), marker=key+"|Reopen|"+fp+"|"+pkgNow;
        ProfileStore.WriteNew(p.PathOf("reopen.pending"),marker);
        DateTime later=DateTime.UtcNow.AddMinutes(3);
        Func<string> review=()=>Recovery.Unclaimed(p,2,fp,pkgNow,later);
        Reject(()=>Recovery.Unclaimed(p,2,fp,pkgNow,DateTime.UtcNow),"recent worker");
        Reject(()=>Recovery.Unclaimed(p,2,fp+"x",pkgNow,later),"changed window");
        Reject(()=>Recovery.Unclaimed(p,3,fp,pkgNow,later),"different profile");
        Check(review()==marker,"expired unclaimed attempt");
        var active=new DesktopState();
        active.Apps[1]=new DesktopState.App(1,DateTime.UtcNow);
        active.Apps[2]=new DesktopState.App(2,DateTime.UtcNow);
        Reject(()=>Recovery.Review(p,2,DateTime.UtcNow,active,pkgNow),"do not archive active profile");
        active.Apps[2]=null;active.Residue[2]=true;
        Reject(()=>Recovery.Review(p,2,DateTime.UtcNow,active,pkgNow),"do not archive profile with residue");
        ProfileStore.WriteNew(p.PathOf(key+".claim"),key);
        Reject(()=>Recovery.Archive(p,marker,review),"claim after confirmation");
        File.Delete(p.PathOf(key+".claim"));
        Recovery.Archive(p,marker,review);
        Check(!p.Pending&&p.Read(key+".interrupted")==marker,"unclaimed archived intact");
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
        var slots=new ProfileStore[]{null,null,p,q,fourth};
        string exe=@"C:\Sample App\ChatGPT.exe",cmd="\""+exe+"\"";
        Check(DesktopState.Identify(exe,cmd,slots)==1,"original");
        Check(DesktopState.Identify(exe,cmd+" "+p.Argument,slots)==2,"second");
        Check(DesktopState.Identify(exe,cmd+" "+q.Argument,slots)==3,"third");
        Check(DesktopState.Identify(exe,cmd+" "+fourth.Argument,slots)==4,"fourth");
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
            Check(System.Text.RegularExpressions.Regex.IsMatch(state,"^(Visible|Restore|Reopen|Create)(,(Visible|Restore|Reopen|Create)){2}$"),"live status");
            Check(Engine.Call(1,"Original").StartsWith("Window-"),"live original");
        }
        Console.WriteLine("Passed "+passed);
    }
    static int Main(string[] args){
        try{Run(args.Length==1&&args[0]=="--live");return 0;}
        catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}

internal sealed partial class DesktopState {
    internal DesktopState(){}
    internal sealed partial class App {
        internal App(int id,DateTime time){
            Id=id;Start=time;Key=id+"-"+time.Ticks;Backend=(id+1)+"-"+time.Ticks;
            Visible=Server=Responding=true;
        }
    }
}
