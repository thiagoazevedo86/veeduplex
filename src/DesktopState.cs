using System;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;

internal sealed partial class DesktopState {
    internal sealed partial class App {
        internal int Id;
        internal string Key;
        internal bool Visible,Responding,Server;
        internal string Backend;
        internal DateTime Start;
        internal App(int pid,string path){
            using(var p=Process.GetProcessById(pid)){
                Package.Require(p.SessionId==Session&&String.Equals(path,p.MainModule.FileName,StringComparison.OrdinalIgnoreCase));
                Id=pid;Start=p.StartTime.ToUniversalTime();Key=pid+"-"+Start.Ticks;
                Visible=p.MainWindowHandle!=IntPtr.Zero;Responding=p.Responding;
            }
        }
    }
    class Row{
        public int Id,Parent;
        public string Path,Args;
    }
    static readonly int Session=Process.GetCurrentProcess().SessionId;
    internal readonly App[] Apps=new App[ProfileStore.Last+1];
    internal readonly bool[] Residue=new bool[ProfileStore.Last+1];
    internal static int Identify(string exe,string args,ProfileStore[] slots){
        Package.Require(!String.IsNullOrEmpty(args));
        if(Regex.IsMatch(args,@"\s--type="))return 0;
        for(int i=2;i<=ProfileStore.Last;i++)if(args=="\""+exe+"\" "+slots[i].Argument)return i;
        Package.Require(args.IndexOf("--user-data-dir",StringComparison.OrdinalIgnoreCase)<0 &&
            args.IndexOf(slots[2].Base,StringComparison.OrdinalIgnoreCase)<0);
        return 1;
    }
    internal DesktopState(string exe,ProfileStore[] slots){
        var rows=new List<Row>();
        using(var query=new ManagementObjectSearcher("SELECT Name,ProcessId,ParentProcessId,ExecutablePath,CommandLine FROM Win32_Process WHERE SessionId="+Session+" AND (Name='ChatGPT.exe' OR Name='codex.exe')"))
        using(var list=query.Get()){
            foreach(ManagementObject obj in list)using(obj){
                var row=new Row{Id=Convert.ToInt32(obj["ProcessId"]),Parent=Convert.ToInt32(obj["ParentProcessId"]),
                    Path=(string)obj["ExecutablePath"],Args=(string)obj["CommandLine"]};
                bool desktop=String.Equals((string)obj["Name"],"ChatGPT.exe",StringComparison.OrdinalIgnoreCase);
                if(desktop){
                    // Incomplete WMI data is not proof that a process has exited.
                    Package.Require(!String.IsNullOrEmpty(row.Path)&&!String.IsNullOrEmpty(row.Args),"IncompleteSnapshot");
                    Package.Require(String.Equals(row.Path,exe,StringComparison.OrdinalIgnoreCase));
                }
                if(row.Args==null)continue;
                rows.Add(row);
                for(int n=2;n<=ProfileStore.Last;n++)if(row.Args.IndexOf(slots[n].Home,StringComparison.OrdinalIgnoreCase)>=0)Residue[n]=true;
                if(!desktop)continue;
                int index=Identify(exe,row.Args,slots);
                if(index==0)continue;
                Package.Require(Apps[index]==null);
                Apps[index]=new App(row.Id,exe);
            }
        }
        string server=Path.Combine(Path.GetDirectoryName(exe),"resources","codex.exe");
        foreach(var app in Apps.Where(a=>a!=null)){
            var helpers=rows.Where(r=>r.Parent==app.Id&&String.Equals(r.Path,exe,StringComparison.OrdinalIgnoreCase)).Select(r=>r.Id);
            var servers=rows.Where(r=>String.Equals(r.Path,server,StringComparison.OrdinalIgnoreCase)&&helpers.Contains(r.Parent)&&Regex.IsMatch(r.Args,@"\bapp-server\b")).ToArray();
            if(servers.Length==1){
                var backend=new App(servers[0].Id,server);
                app.Server=backend.Start>=app.Start;
                app.Backend=backend.Key;
            }
        }
    }
    internal void Native(){
        Package.Require(Apps[1]!=null&&Apps[1].Visible&&Apps[1].Responding&&Apps[1].Server,"OpenOriginal");
    }
    internal string Fingerprint(){
        return String.Join("_",Apps.Skip(1).Select(a=>a==null?"-":a.Key+"-"+a.Backend));
    }
    internal void Unchanged(DesktopState before){
        Native();
        for(int i=1;i<=ProfileStore.Last;i++){
            var old=before.Apps[i];if(old==null)continue;
            var now=Apps[i];
            Package.Require(now!=null&&now.Key==old.Key&&now.Backend==old.Backend&&(!old.Visible||now.Visible));
        }
    }
}
