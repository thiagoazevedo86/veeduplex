// Compiled only into the disposable CI fixture. No test switch or feed in the release.
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

partial class Duplex {
    static string qaUrl;
    internal static void TraceQa(string message){
        File.AppendAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"VeeReport.txt"),
            "QA button "+message+Environment.NewLine);
    }
    internal static string RouteQa(string url){
        if(url=="https://api.github.com/repos/thiagoazevedo86/veeduplex/releases?per_page=30")return qaUrl+"feed";
        if(url=="https://github.com/thiagoazevedo86/veeduplex/releases/download/v0.2.7-preview/VeeDuplex-Setup.exe")return qaUrl+"file";
        throw new InvalidDataException();
    }
    static void TestButton(Duplex panel){
        if(!System.Text.RegularExpressions.Regex.IsMatch(Environment.UserName,@"^VeeQA[a-f0-9]{10}$")||!Installed())
            throw new InvalidOperationException();
        var folder=Path.Combine(Environment.GetEnvironmentVariable("PUBLIC"),Environment.UserName);
        var feed=File.ReadAllBytes(Path.Combine(folder,"feed.json"));
        var setup=File.ReadAllBytes(Path.Combine(folder,"NextSetup.exe"));
        var listener=new TcpListener(IPAddress.Loopback,0);
        listener.Start();
        qaUrl="http://127.0.0.1:"+((IPEndPoint)listener.LocalEndpoint).Port+"/";
        Task.Run(()=>{
            foreach(string route in new[]{"feed","file"}){
                using(var client=listener.AcceptTcpClient())
                using(var stream=client.GetStream()){
                    var reader=new StreamReader(stream);
                    if(!reader.ReadLine().StartsWith("GET /"+route+" "))throw new InvalidDataException();
                    while(!String.IsNullOrEmpty(reader.ReadLine())){}
                    var bytes=route=="feed"?feed:setup;
                    var header=Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Length: "+bytes.Length+"\r\nConnection: close\r\n\r\n");
                    stream.Write(header,0,header.Length);
                    stream.Write(bytes,0,bytes.Length);
                }
            }
            listener.Stop();
        });
        int phase=0;
        var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(300)};
        timer.Tick+=(sender,args)=>{
            if(phase==0){
                phase++;
                panel.Dispatcher.BeginInvoke(new Action(()=>panel.aboutButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent))));
                return;
            }
            var win=panel.OwnedWindows.Cast<Window>().SingleOrDefault();
            if(win==null)return;
            var body=(StackPanel)win.Content;
            var button=body.Children.OfType<Button>().SingleOrDefault(b=>b.IsEnabled&&
                (string)b.Content==(phase==1?T("updates"):String.Format(T("installUpdate"),"0.2.7")));
            if(button==null)return;
            TraceQa(phase==1?"check":"install 0.2.7");
            if(++phase==3)timer.Stop();
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        };
        panel.Closed+=(sender,args)=>TraceQa("panel closed");
        timer.Start();
    }
}