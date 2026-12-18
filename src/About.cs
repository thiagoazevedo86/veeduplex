using System;
using System.IO;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

partial class Duplex {
    static readonly Version Current=new Version(typeof(Duplex).Assembly.GetName().Version.ToString(3));
    static string Policy{get{return Path.Combine(Settings,"compatible-v1.txt");}}
    Button aboutButton;
    bool aboutOpen;
    static string Floor(){
        try{ProfileStore.DirectoryCheck(Settings);ProfileStore.CheckFile(Policy,32);return File.ReadAllText(Policy);}catch{return "";}
    }
    static bool Remember(string value){
        try{
            SafeDir(Settings);
            if(File.Exists(Policy)){ProfileStore.CheckFile(Policy,32);File.Delete(Policy);}
            if(value!="")ProfileStore.WriteNew(Policy,value);
            return Floor()==value;
        }catch{return false;}
    }
    Window Dialog(string title,StackPanel body){
        var dialog=new Window{Owner=example?null:this,Title=title,Icon=Icon,Width=415,ResizeMode=ResizeMode.NoResize,
            SizeToContent=SizeToContent.Height,WindowStartupLocation=WindowStartupLocation.CenterOwner,
            Background=Background,FontFamily=FontFamily,Content=body};
        dialog.SourceInitialized+=(s,e)=>Caption(dialog);
        return dialog;
    }
    static TextBlock Paragraph(string value){
        var t=Text(value,14,"374463");t.TextWrapping=TextWrapping.Wrap;t.TextTrimming=TextTrimming.None;
        t.Margin=new Thickness(0,9,0,13);return t;
    }
    static void Visit(string url){
        try{Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}
        catch{MessageBox.Show(url,"VeeDuplex");}
    }
    static void ShowOffer(TextBlock status,Button check,Updates.Offer offer){
        status.Text=T(offer.Portable?"zipHint":"installHint");
        check.Content=String.Format(T(offer.Portable?"zipUpdate":"installUpdate"),offer.Version);
    }
    void About(){About(false);}
    void About(bool previewUpdate,bool previewDownload=false){
        if(!IsEnabled||working||editing||aboutOpen)return;
        var body=new StackPanel{Margin=new Thickness(22),MinHeight=268};

        var intro=new StackPanel();
        var secondary=new StackPanel{Margin=new Thickness(0,12,0,0)};
        var brand=new DockPanel();
        brand.Children.Add(new Image{Source=Icon,Width=40,Height=40,Margin=new Thickness(0,0,12,0)});
        brand.Children.Add(Text("VeeDuplex "+Current+" Beta",20,"151C36",true));
        body.Children.Add(brand);
        var credit=Paragraph(T("by"));credit.Margin=new Thickness(0,0,0,10);intro.Children.Add(credit);
        var links=new WrapPanel();
        links.Children.Add(Btn("veelix.com.br",false,()=>Visit("https://veelix.com.br/")));
        var social=Btn("X  @thiagoazevedo",false,()=>Visit("https://x.com/thiagoazevedo"));
        social.Margin=new Thickness(8,0,0,0);links.Children.Add(social);intro.Children.Add(links);
        var support=Btn("♡  "+T("support"),false,()=>Visit("https://github.com/sponsors/thiagoazevedo86"));
        support.Margin=new Thickness(0,8,0,0);intro.Children.Add(support);secondary.Children.Add(Card(intro));
        var update=new StackPanel();
        var section=Text(T("updateTitle"),17,"151C36",true);
        update.Children.Add(section);
        var status=Paragraph(T("manual"));
        status.Margin=new Thickness(0,5,0,2);
        update.Children.Add(status);
        var bar=new ProgressBar{Height=8,BorderThickness=new Thickness(0),Maximum=100,Visibility=Visibility.Collapsed,
            Margin=new Thickness(0,12,0,4),Foreground=Ink("5146D8"),Background=Ink("E3E5F0")};
        update.Children.Add(bar);
        var next=Paragraph(T("nextStep"));
        next.Visibility=Visibility.Collapsed;
        next.Margin=new Thickness(0,14,0,0);
        next.FontSize=13;
        update.Children.Add(next);
        var updateCard=Card(update);
        updateCard.MinHeight=74;
        updateCard.Margin=new Thickness(0,20,0,9);
        body.Children.Add(updateCard);
        System.Threading.CancellationTokenSource cancel=null;
        var stop=Btn(T("cancel"),false,()=>{
            if(cancel==null)return;
            cancel.Cancel();
            status.Text=T("canceling");
        });
        stop.Visibility=Visibility.Collapsed;
        body.Children.Add(stop);
        Window dlg=null;
        var check=Btn(T("updates"),true,()=>{});
        Updates.Offer offer=null;
        bool installing=false;

        check.Click+=async(o,e)=>{
            check.IsEnabled=false;
            status.Foreground=Ink("374463");
            secondary.IsEnabled=false;
            bar.Visibility=Visibility.Visible;
            bar.IsIndeterminate=true;
            string staged=null;
            try{
                if(offer==null){
                    status.Text=T("checking");
                    System.Windows.Automation.AutomationProperties.SetName(bar,status.Text);
                    var latest=await System.Threading.Tasks.Task.Run(()=>Updates.Check(!Installed()));
                    if(latest.Version<=Current){status.Text=T("current");return;}
                    status.Text=String.Format(T("available"),latest.Version);
                    if(latest.Url==null)return;
                    offer=latest;
                    ShowOffer(status,check,latest);
                    return;
                }
                if(offer.Portable){Visit(offer.Url);return;}
                // Only the user can initiate setup. A check never starts a download.
                if(working||quitting||!Installed()){status.Text=T("finish");return;}
                installing=true;
                cancel=new System.Threading.CancellationTokenSource();
                next.Visibility=Visibility.Visible;
                secondary.Visibility=Visibility.Collapsed;
                section.Text="VeeDuplex "+offer.Version;
                stop.Visibility=Visibility.Visible;
                check.Visibility=Visibility.Collapsed;
                Action<int> report=percent=>Dispatcher.Invoke(new Action(()=>{
                    if(cancel.IsCancellationRequested)return;
                    bar.IsIndeterminate=percent<0;
                    if(percent>=0)bar.Value=percent;
                    status.Text=percent<0?T("verifying"):String.Format(T("downloading"),percent);
                    System.Windows.Automation.AutomationProperties.SetName(bar,status.Text);
                }));
                report(0);
                staged=await System.Threading.Tasks.Task.Run(()=>Updates.Stage(offer,Current,cancel.Token,report));
                cancel.Token.ThrowIfCancellationRequested();
                stop.Visibility=Visibility.Collapsed;
                next.Visibility=Visibility.Collapsed;
                status.Text=T("handoff");
                System.Windows.Automation.AutomationProperties.SetName(bar,status.Text);
                await System.Windows.Threading.Dispatcher.Yield(System.Windows.Threading.DispatcherPriority.Background);
                Updates.StartSetup(staged,offer,new System.Windows.Interop.WindowInteropHelper(dlg).Handle);
                staged=null;
                installing=false;
                quitting=true;
                dlg.Close();
                tray.Visible=false;tray.Dispose();Close();
            }catch(OperationCanceledException){
                if(staged!=null)Updates.Discard(staged);
                status.Text=T("canceled");
            }catch{
                if(staged!=null)Updates.Discard(staged);
                status.Foreground=Ink("A83A26");
                status.Text=T(offer==null?"offline":"installFailed");
                offer=null;
                check.Content=T("updates");
            }finally{
                installing=false;
                if(cancel!=null){cancel.Dispose();cancel=null;}
                next.Visibility=Visibility.Collapsed;
                secondary.Visibility=Visibility.Visible;
                section.Text=T("updateTitle");
                stop.Visibility=bar.Visibility=Visibility.Collapsed;
                check.IsEnabled=true;
                secondary.IsEnabled=true;
                check.Visibility=Visibility.Visible;
            }
        };
        body.Children.Add(check);
        var releases=Btn(T("downloads"),false,()=>Visit("https://github.com/thiagoazevedo86/veeduplex/releases"));
        secondary.Children.Insert(0,releases);
        releases.Background=System.Windows.Media.Brushes.Transparent;
        releases.Margin=new Thickness(0,0,0,8);
        var reset=Btn(T("resetConsent"),false,()=>{
            offer=null;check.Content=T("updates");consentedVersion=null;
            bool saved=Remember("");
            status.Foreground=Ink(saved?"374463":"A83A26");
            status.Text=T(saved?"cleared":"preferenceError");
        });
        reset.Background=System.Windows.Media.Brushes.Transparent;
        secondary.Children.Add(reset);body.Children.Add(secondary);
        if(example&&previewUpdate)ShowOffer(status,check,new Updates.Offer{Version=new Version(Current.Major,Current.Minor,Current.Build+1)});
        if(example&&previewDownload){
            next.Visibility=Visibility.Visible;
            secondary.Visibility=Visibility.Collapsed;
            section.Text="VeeDuplex "+new Version(Current.Major,Current.Minor,Current.Build+1);
            bar.Visibility=stop.Visibility=Visibility.Visible;
            bar.Value=62;check.Visibility=Visibility.Collapsed;
            status.Text=String.Format(T("downloading"),62);
        }
        if(example){Content=new Border{Width=484,Padding=new Thickness(42,0,42,0),Background=Background,Child=body};return;}
        dlg=Dialog(T("about")+" VeeDuplex",body);
        dlg.Closing+=(o,e)=>{if(installing)e.Cancel=true;};
        aboutOpen=true;
        try{dlg.ShowDialog();}finally{aboutOpen=false;}
    }
    bool AskBuild(string version){
        var body=new StackPanel{Margin=new Thickness(22)};
        var dlg=Dialog("VeeDuplex",body);
        body.Children.Add(Text("ChatGPT · "+version,19,"151C36",true));
        body.Children.Add(Paragraph(String.Format(T("newBuild"),version)));
        var choice=Paragraph(T("remember"));choice.Width=320;
        var remember=new CheckBox{Foreground=Ink("151C36"),Content=choice,VerticalContentAlignment=VerticalAlignment.Center};
        body.Children.Add(remember);
        var actions=new DockPanel();
        Right(actions,Btn(T("open"),true,()=>dlg.DialogResult=true));
        var cancel=Btn(T("cancel"),false,()=>dlg.DialogResult=false);
        cancel.IsDefault=true;cancel.IsCancel=true;cancel.HorizontalAlignment=HorizontalAlignment.Left;
        actions.Children.Add(cancel);body.Children.Add(actions);
        if(example){dlg.Content=null;Content=new Border{Padding=new Thickness(42,0,42,0),Background=Background,Child=body};return false;}
        if(dlg.ShowDialog()!=true)return false;
        if(remember.IsChecked==true&&!Remember(version))MessageBox.Show(this,T("preferenceError"),"VeeDuplex");
        return true;
    }
}
