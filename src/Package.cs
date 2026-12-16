using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Text;
using System.Xml.Linq;
using System.Linq;
using Microsoft.Windows.Appx.PackageCommands;

internal sealed class Package {
    internal const string Family="OpenAI.Codex_2p2nqsd0c76g0";
    internal const string Baseline="26.1209.5187.0";
    internal readonly string FullName,Build,Exe;
    Package(string name,string exe){FullName=name;Build=name.Split('_')[1];Exe=exe;}
    internal static string SelectMain(IEnumerable<string> names){
        var candidates=names.Select(n=>(n??"").Split('_')).Where(p=>p.Length==5&&p[3]=="").ToArray();
        Require(candidates.Length==1,"Unsupported");
        var parts=candidates[0];
        Version v;
        Require(parts[0]=="OpenAI.Codex"&&parts[2]=="x64"&&parts[4]=="2p2nqsd0c76g0","Unsupported");
        Require(Version.TryParse(parts[1],out v)&&v.Revision>=0&&v.ToString()==parts[1]&&
            new[]{v.Major,v.Minor,v.Build,v.Revision}.Max()<=65535&&v>=new Version(Baseline),"Unsupported");
        return String.Join("_",parts);
    }
    internal static bool Covered(string version,string minimum){
        Version floor,build;
        return Version.TryParse(minimum,out floor)&&floor.Revision>=0&&floor.ToString()==minimum&&floor>new Version(Baseline)&&
            Version.TryParse(version,out build)&&build>=floor;
    }
    internal static bool Approved(string version,Func<string,bool> confirm){
        return version==Baseline||(confirm!=null&&confirm(version));
    }
    [DllImport("kernelbase.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
    static extern int GetPackagePathByFullName(string fullName,ref int count,StringBuilder path);
    [DllImport("kernelbase.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
    static extern int GetStagedPackageOrigin(string fullName,out int origin);
    [DllImport("kernelbase.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
    static extern int GetPackagesByPackageFamily(string family,ref int count,[Out] IntPtr[] packages,ref int length,IntPtr buffer);
    [DllImport("kernelbase.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
    static extern int GetCurrentPackageFullName(ref int length,StringBuilder name);
    [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)]
    struct FileInfoNative {
        public uint Size;
        public IntPtr Path, Handle, Subject;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct TrustData {
        public uint Size;
        public IntPtr Policy,Client;
        public uint UI, Revocation, Choice;
        public IntPtr File;
        public uint StateAction;
        public IntPtr State,URL;
        public uint Flags,Context;
        public IntPtr SignatureSettings;
    }
    [DllImport("wintrust.dll",ExactSpelling=true)]
    static extern int WinVerifyTrust(IntPtr owner,ref Guid action,ref TrustData data);
    internal static void Require(bool condition,string status="Blocked"){
        if(!condition)throw new InvalidOperationException(status);
    }
    internal static void StandardUser(){
        Require(Environment.Is64BitProcess&&!new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator));
    }
    internal static void VerifyPublisher(string exe){
        var file=new FileInfoNative{Size=(uint)Marshal.SizeOf(typeof(FileInfoNative)),Path=Marshal.StringToCoTaskMemUni(exe)};
        var data=new TrustData{Size=(uint)Marshal.SizeOf(typeof(TrustData)),UI=2,Choice=1,Flags=0x1000,File=Marshal.AllocHGlobal((int)file.Size)};
        try{
            Marshal.StructureToPtr(file,data.File,false);
            var action=new Guid("00AAC56B-CD44-11D0-8CC2-00C04FC295EE");
            Require(WinVerifyTrust(new IntPtr(-1),ref action,ref data)==0,"Unsupported");
            using(var cert=new X509Certificate2(X509Certificate.CreateFromSignedFile(exe))){
                Require(cert.GetNameInfo(X509NameType.SimpleName,false)=="OpenAI OpCo, LLC","Unsupported");
            }
        }finally{Marshal.FreeHGlobal(data.File);Marshal.FreeCoTaskMem(file.Path);}
    }
    static string Registered(){
        int count=0,chars=0;
        Require(GetPackagesByPackageFamily(Family,ref count,null,ref chars,IntPtr.Zero)==122 &&
            count>0&&count<128&&chars>0&&chars<65536,"Unsupported");
        var names=new IntPtr[count];
        var buf=Marshal.AllocHGlobal(chars*2);
        try{
            Require(GetPackagesByPackageFamily(Family,ref count,names,ref chars,buf)==0,"Unsupported");
            return SelectMain(names.Take(count).Select(n=>Marshal.PtrToStringUni(n)));
        }finally{Marshal.FreeHGlobal(buf);}
    }
    internal static void Manifest(Stream stream,string version){
        var options=new System.Xml.XmlReaderSettings{DtdProcessing=System.Xml.DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=4194304};
        XDocument manifest;
        try{using(var reader=System.Xml.XmlReader.Create(stream,options))manifest=XDocument.Load(reader);}
        catch(System.Xml.XmlException){throw new InvalidOperationException("Unsupported");}
        XNamespace ns="http://schemas.microsoft.com/appx/manifest/foundation/windows10";
        var root=manifest.Root;
        Require(root.Name==ns+"Package"&&root.Elements(ns+"Identity").Count()==1&&root.Elements(ns+"Applications").Count()==1,"Unsupported");
        var id=root.Element(ns+"Identity");
        Require((string)id.Attribute("Name")=="OpenAI.Codex"&&(string)id.Attribute("Version")==version&&
            (string)id.Attribute("ProcessorArchitecture")=="x64","Unsupported");
        var apps=root.Element(ns+"Applications").Elements(ns+"Application").Where(e=>(string)e.Attribute("Id")=="App").ToArray();
        Require(apps.Length==1&&(string)apps[0].Attribute("EntryPoint")=="Windows.FullTrustApplication"&&
            String.Equals(((string)apps[0].Attribute("Executable")??"").Replace('/','\\'),@"app\ChatGPT.exe",StringComparison.OrdinalIgnoreCase),"Unsupported");
    }
    internal static Package Discover(){
        StandardUser();
        string name=Registered();
        int origin,n=32768;
        var dir=new StringBuilder(n);
        Require(GetStagedPackageOrigin(name,out origin)==0&&origin==3&&GetPackagePathByFullName(name,ref n,dir)==0,"Unsupported");
        var app=Path.Combine(dir.ToString(),"app");
        ProfileStore.DirectoryCheck(Path.Combine(app,"resources"));
        string exe=ProfileStore.CheckFile(Path.Combine(app,"ChatGPT.exe")).FullName;
        ProfileStore.CheckFile(Path.Combine(app,"resources","codex.exe"));
        using(var stream=ProfileStore.CheckFile(Path.Combine(dir.ToString(),"AppxManifest.xml"),4194304).OpenRead())
            Manifest(stream,name.Split('_')[1]);
        VerifyPublisher(exe);
        return new Package(name,exe);
    }
    internal void CheckIdentity(){
        int n=512;var name=new StringBuilder(n);
        Require(GetCurrentPackageFullName(ref n,name)==0&&name.ToString()==FullName);
    }
    internal void Recheck(){Require(Registered()==FullName,"Unsupported");}
    // Direct, strongly typed call to the Windows Appx component. No script, command string or PowerShell host.
    internal void Activate(int slot,string request){
        Require(ProfileStore.Extra(slot)&&System.Text.RegularExpressions.Regex.IsMatch(request,@"\A[a-f0-9]{32}\z"));
        Recheck();
        var command=new InvokeCommandInDesktopPackage{
            AppId="App",PackageFamilyName=Family,PreventBreakaway=true,
            Command=System.Reflection.Assembly.GetExecutingAssembly().Location,
            Args="--worker "+slot+" "+request
        };
        foreach(object ignored in command.Invoke()){}
    }
}
