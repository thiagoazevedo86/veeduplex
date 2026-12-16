using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Principal;
using System.Security.AccessControl;
using System.Diagnostics;

internal sealed class ProfileStore {
    internal const int Last=4;
    internal static bool Extra(int slot){return slot>=2&&slot<=Last;}
    internal static string Folder(int slot){
        Package.Require(Extra(slot));
        return "lab-"+(slot-1).ToString("00",System.Globalization.CultureInfo.InvariantCulture);
    }
    internal readonly string Base, Home;
    internal const string StoreLine="cli_auth_credentials_store = \"file\"";
    readonly SecurityIdentifier user=WindowsIdentity.GetCurrent().User;
    internal ProfileStore(string local,int slot){
        Package.Require(Extra(slot)&&Regex.IsMatch(local,@"^[a-zA-Z]:\\")&&local.IndexOfAny(new[]{'%','"'})<0);
        Base=Path.Combine(local,"VeeDuplex","profiles");
        Home=Path.Combine(Base,Folder(slot));
    }
    internal string PathOf(string part){return Path.Combine(Home,part);}
    internal string UserData{get{return PathOf("user-data");}}
    internal string Config{get{return PathOf(@"codex-home\config.toml");}}
    internal string Argument{get{return "--user-data-dir=\""+UserData+"\"";}}
    internal bool Exists{get{return Directory.Exists(Home);}}
    internal bool Pending{get{return File.Exists(PathOf("reopen.pending"));}}
    internal static void DirectoryCheck(string path){
        for(var dir=new DirectoryInfo(path);dir!=null;dir=dir.Parent)
            Package.Require(dir.Exists&&(dir.Attributes&FileAttributes.ReparsePoint)==0);
    }
    internal static FileInfo CheckFile(string path,long max=long.MaxValue,bool empty=false){
        FileInfo file=new FileInfo(path);
        Package.Require(file.Exists&&(file.Attributes&FileAttributes.ReparsePoint)==0&&file.Length<=max&&(empty||file.Length>0));
        return file;
    }
    internal static void WriteNew(string path,string content){
        using(var stream=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
            byte[] bytes=Encoding.ASCII.GetBytes(content);stream.Write(bytes,0,bytes.Length);
        }
    }
    static string[] Parents(string root){
        return new[]{Path.GetDirectoryName(Path.GetDirectoryName(root)),Path.GetDirectoryName(root),root,Path.Combine(root,"codex-home"),Path.Combine(root,"user-data")};
    }
    DirectorySecurity PrivateAcl(){
        var acl=new DirectorySecurity();acl.SetAccessRuleProtection(true,false);
        acl.SetOwner(user);
        foreach(string sid in new[]{user.Value,"S-1-5-18","S-1-5-32-544"})
            acl.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(sid),FileSystemRights.FullControl,
                InheritanceFlags.ObjectInherit|InheritanceFlags.ContainerInherit,PropagationFlags.None,AccessControlType.Allow));
        return acl;
    }
    void CheckDir(string path){
        DirectoryCheck(path);
        var acl=Directory.GetAccessControl(path);
        Package.Require(acl.AreAccessRulesProtected&&user.Equals(acl.GetOwner(typeof(SecurityIdentifier)))&&
            acl.GetSecurityDescriptorSddlForm(AccessControlSections.Access)==PrivateAcl().GetSecurityDescriptorSddlForm(AccessControlSections.Access));
    }
    internal void Create(){
        var dirs=Parents(Home);
        DirectoryCheck(Path.GetDirectoryName(dirs[0]));
        for(int i=0;i<dirs.Length;i++){
            if(Directory.Exists(dirs[i]))Package.Require(i<2&&Path.GetFileName(Home)!=Folder(2));
            else Directory.CreateDirectory(dirs[i],PrivateAcl());
            CheckDir(dirs[i]);
        }
        WriteNew(Config,StoreLine+"\r\n");
        WriteNew(PathOf("attempt"),"");
        Validate(true);
    }
    internal void Validate(bool fresh){
        foreach(string dir in Parents(Home))CheckDir(dir);
        CheckFile(Config,1048576);
        CheckFile(PathOf("attempt"),0,true);
        Package.Require(!File.Exists(PathOf("failed")));
        if(fresh){
            Package.Require(File.ReadAllText(Config).Trim()==StoreLine&&Directory.GetFileSystemEntries(UserData).Length==0&&
                Directory.GetFileSystemEntries(PathOf("codex-home")).Length==1&&!File.Exists(PathOf("started"))&&!File.Exists(PathOf("claimed")));
            return;
        }
        CheckFile(PathOf("claimed"),0,true);
        CheckFile(PathOf("started"),10);
        CheckFile(PathOf(@"user-data\Local State"));
        CheckFile(PathOf(@"codex-home\state_5.sqlite"));
        int matches=0;
        foreach(string s in File.ReadLines(Config)){
            if(s.TrimStart().StartsWith("["))break;
            if(s.Contains("cli_auth_credentials_store")){
                Package.Require(Regex.IsMatch(s,"^\\s*cli_auth_credentials_store\\s*=\\s*\"file\"\\s*$"));
                matches++;
            }
        }
        Package.Require(matches==1);
    }
    internal void Receipt(int id,DateTime started){
        var matches=Directory.EnumerateFiles(Home,"*started").Where(f=>Regex.IsMatch(Path.GetFileName(f),@"^([0-9a-f]{32}\.)?started$")&&
            Math.Abs((CheckFile(f,10).LastWriteTimeUtc-started).TotalSeconds)<5&&File.ReadAllText(f)==id.ToString()).ToArray();
        Package.Require(matches.Length==1);
        if(Path.GetFileName(matches[0])!="started")CheckFile(Path.ChangeExtension(matches[0],"complete"),512);
    }
    internal string Read(string name){
        var file=CheckFile(PathOf(name),512);
        return File.ReadAllText(file.FullName);
    }
}
