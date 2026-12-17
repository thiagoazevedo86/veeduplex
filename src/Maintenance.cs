using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;

partial class Duplex {
    static bool LocalFile(string path){
        if(String.IsNullOrEmpty(path)||!System.Text.RegularExpressions.Regex.IsMatch(path,@"\A[A-Za-z]:\\")||
            path.Contains("%")||path.IndexOf(':',2)>=0||Path.GetFullPath(path)!=path||
            new DriveInfo(path.Substring(0,3)).DriveType!=DriveType.Fixed)return false;
        ProfileStore.DirectoryCheck(Path.GetDirectoryName(path));
        ProfileStore.CheckFile(path);
        return true;
    }
    static bool OldLink(string path,string args){
        try{
            if(!LocalFile(path)||new FileInfo(path).Length>65536)return false;
            dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
            dynamic link=shell.CreateShortcut(path);
            string target=link.TargetPath;
            if((string)link.Arguments!=args||Path.GetFileName(target)!="VeeDuplex.exe"||!LocalFile(target))return false;
            var info=FileVersionInfo.GetVersionInfo(target);
            Version v;
            return info.ProductName=="VeeDuplex"&&info.CompanyName=="Veelix"&&Version.TryParse(info.FileVersion,out v)&&
                v>=new Version(0,2,0,0)&&v<typeof(Duplex).Assembly.GetName().Version;
        }catch{return false;}
    }
    static bool Installed(){
        string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string exe=typeof(Duplex).Assembly.Location;
        return String.Equals(exe,Path.Combine(local,@"VeeDuplex Desktop\VeeDuplex.exe"),StringComparison.OrdinalIgnoreCase)&&LocalFile(exe);
    }
    internal void RepairLinks(Func<int,bool> confirm){
        if(!Installed())return;
        string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string exe=typeof(Duplex).Assembly.Location;
        var stale=new Dictionary<string,byte[]>();
        var files=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
        foreach(var dir in new[]{Environment.SpecialFolder.Programs,Environment.SpecialFolder.DesktopDirectory}){
            string folder=Environment.GetFolderPath(dir);
            if(folder!="")files[Path.Combine(folder,"VeeDuplex.lnk")]=-1;
        }
        for(int i=0;i<names.Length;i++)files[LinkPath(i,names[i])]=i;
        foreach(var file in files){
            if(OldLink(file.Key,file.Value<0?"":Arg(file.Value)))stale.Add(file.Key,File.ReadAllBytes(file.Key));
        }
        if(stale.Count==0||!confirm(stale.Count))return;
        string backups=Path.Combine(local,"VeeDuplex.Backups");
        SafeDir(backups);
        foreach(var item in stale){
            int i=files[item.Key];
            string arg=i<0?"":Arg(i),id=Guid.NewGuid().ToString("N");
            string backup=Path.Combine(backups,Path.GetFileName(item.Key)+"."+id+".bak");
            string temp=Path.Combine(Path.GetDirectoryName(item.Key),id+".lnk");
            dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
            dynamic link=shell.CreateShortcut(temp);
            link.TargetPath=exe;link.WorkingDirectory=Root;link.Arguments=arg;
            if(i>=0){
                string icon=Path.Combine(Settings,"profile-"+(i+1)+"-"+colors[i]+".ico");
                if(File.Exists(icon)&&LocalFile(icon))link.IconLocation=icon+",0";
                link.Description="VeeDuplex • "+names[i];
            }
            link.Save();
            try{
                dynamic verify=shell.CreateShortcut(temp);
                Package.Require((string)verify.TargetPath==exe&&(string)verify.Arguments==arg&&OldLink(item.Key,arg)&&
                    item.Value.SequenceEqual(File.ReadAllBytes(item.Key)));
                File.Replace(temp,item.Key,backup);
            }finally{if(File.Exists(temp))File.Delete(temp);}
        }
    }
}
