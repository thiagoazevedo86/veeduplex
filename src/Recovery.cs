using System;
using System.IO;
using System.Management;
using System.Text.RegularExpressions;

internal static class Recovery {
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
    internal static string Inspect(ProfileStore profile,int slot,DateTime boot,bool active,bool residue){
        Package.Require(!active&&!residue&&(slot==2||slot==3));
        Package.Require(Path.GetFileName(profile.Home)==(slot==2?"lab-01":"lab-02"));
        profile.Validate(false);
        var pending=ProfileStore.CheckFile(profile.PathOf("reopen.pending"),512);
        BeforeBoot(pending,boot);
        var text=profile.Read("reopen.pending");
        var parts=text.Split('|');
        Package.Require((parts.Length==3||parts.Length==4)&&Engine.ValidRequest(parts[0])&&parts[1]=="Reopen");
        if(parts.Length==4)Package.Require(Package.SelectMain(new[]{parts[3]})==parts[3]);
        var windows=parts[2].Split('_');
        Package.Require(windows.Length==3&&windows[slot-1]=="-"&&windows[0]!="-");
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