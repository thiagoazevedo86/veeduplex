using System;
using System.Windows;
using System.Windows.Threading;
class TestUI {
    [STAThread] static int Main(){return Duplex.VerifyRefresh();}
}
partial class Duplex {
    int reads;
    string TestStatus(int slot,string action){
        if(slot!=0||action!="Status")Environment.FailFast("unexpected action");
        reads++;
        return reads==7?"Restore,Visible,PendingLaunch":reads<=5?"IncompleteSnapshot":"Visible,Visible,Visible";
    }
    internal static int VerifyRefresh(){
        var app=new Application();
        InitLanguage(new[]{"--preview","preview","pt"});InitAppearance(true);
        var p=new Duplex(true){Opacity=0,ShowInTaskbar=false,ShowActivated=false};
        var watch=System.Diagnostics.Stopwatch.StartNew();
        var t=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(100)};
        int seen=0;
        t.Tick+=(s,e)=>{
            if(p.retry.IsEnabled&&p.failures>seen){
                seen=p.failures;
                Console.WriteLine("Waiting "+p.retry.Interval.TotalSeconds+" seconds");
            }
            if(!p.working&&p.reads==6&&p.failures==0&&!p.retry.IsEnabled&&seen==2&&Array.TrueForAll(p.states,x=>x=="Visible")){
                Console.WriteLine("PASS 5 failures, 1 recovery, 4 visible, timer stopped");
                p.Run(0,"Status");return;
            }
            if(!p.working&&p.reads==7&&String.Join(",",p.states)=="Visible,Restore,Visible,PendingLaunch"){
                Console.WriteLine("PASS pending fourth profile isolated");
                var held=new System.Threading.Tasks.TaskCompletionSource<string>();
                p.observation=held.Task;
                if(p.Observe(10)!="Timeout"||p.reads!=7)throw new InvalidOperationException("duplicate read");
                held.SetResult("Blocked");
                if(p.Observe(2000)!="Visible,Visible,Visible"||p.reads!=8)throw new InvalidOperationException("stale result");
                Console.WriteLine("PASS timed-out observation does not overlap or overwrite a fresh status");
                p.ScheduleRetry("IncompleteSnapshot");p.Hide();
                Console.WriteLine("Hidden timer="+p.retry.IsEnabled);
                p.quitting=true;app.Shutdown(p.retry.IsEnabled?2:0);
            }else if(watch.Elapsed.TotalSeconds>28){Console.WriteLine("FAIL "+p.reads);p.quitting=true;app.Shutdown(1);}
        };
        p.Loaded+=(s,e)=>{p.Run(0,"Status");t.Start();};
        return app.Run(p);
    }
}
