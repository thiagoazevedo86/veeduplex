using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Forms=System.Windows.Forms;
using System.Windows.Automation;
using System.Windows.Input;
using System.Security.Principal;

partial class Duplex : Window {
    static readonly string Root=AppDomain.CurrentDomain.BaseDirectory;
    static readonly string Settings=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"VeeDuplex.UI");
    static readonly string Labels=Path.Combine(Settings,"names.txt");
    static readonly string Instance=@"Local\VeeDuplex."+WindowsIdentity.GetCurrent().User.Value;
    static TextBlock Text(string s,double size,string color,bool strong=false){
        return new TextBlock{Text=s,FontSize=size,Foreground=Ink(color),FontWeight=strong?FontWeights.SemiBold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis};
    }
    static Button Btn(string s,bool primary,Action click) {
        var b=new Button{Content=s,FontSize=13,FontWeight=FontWeights.SemiBold,Height=34,Padding=new Thickness(14,0,14,0),
            Cursor=Cursors.Hand,Background=Ink(primary?"5146D8":"EFEEFF"),Foreground=Ink(primary?"onAccent":"493FC0")};
        var frame=new FrameworkElementFactory(typeof(Border));
        frame.SetValue(Border.CornerRadiusProperty,new CornerRadius(6));
        frame.SetValue(Border.BackgroundProperty,new TemplateBindingExtension(Control.BackgroundProperty));
        frame.SetValue(Border.PaddingProperty,new TemplateBindingExtension(Control.PaddingProperty));
        var label=new FrameworkElementFactory(typeof(ContentPresenter));
        label.SetValue(FrameworkElement.HorizontalAlignmentProperty,HorizontalAlignment.Center);
        label.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);
        frame.AppendChild(label);
        frame.Name="Chrome";
        frame.SetValue(Border.BorderThicknessProperty,new Thickness(1));
        frame.SetValue(Border.BorderBrushProperty,Brushes.Transparent);
        var template=new ControlTemplate(typeof(Button)){VisualTree=frame};
        var focus=new Trigger{Property=UIElement.IsKeyboardFocusedProperty,Value=true};
        focus.Setters.Add(new Setter(Border.BorderBrushProperty,primary?Brushes.White:Brushes.MediumSlateBlue,"Chrome"));
        template.Triggers.Add(focus);
        b.Template=template;
        b.MouseEnter+=(o,e)=>b.Opacity=.78; b.MouseLeave+=(o,e)=>b.Opacity=1;
        b.IsEnabledChanged+=(o,e)=>b.Opacity=b.IsEnabled?1:.5;
        b.Click+=(o,e)=>click();
        return b;
    }
    static void Right(DockPanel panel,FrameworkElement e){DockPanel.SetDock(e,Dock.Right);panel.Children.Add(e);}
    static Border Card(UIElement child){
        return new Border{Background=Ink("surface"),BorderBrush=Ink("E3E5F0"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(10),Padding=new Thickness(16,12,16,12),Margin=new Thickness(0,0,0,9),Child=child};
    }
    readonly StackPanel rows=new StackPanel();
    readonly TextBlock feedback=Text("",13,"465271");
    readonly Button refresh;
    readonly string[] names={T("main"),T("two"),T("three"),T("four")};
    readonly TextBlock heading=Text(T("profiles"),25,"151C36",true);
    readonly TextBlock subtitle=Text("",14,"56617A");
    int queued;
    DateTime lastCheck=DateTime.MinValue;
    string[] states={"Checking","Checking","Checking","Checking"};
    bool working,quitting,editing;
    Forms.NotifyIcon tray;
    static bool SafeSettings(){
        try{ProfileStore.DirectoryCheck(Path.GetDirectoryName(Settings));}catch(Exception){return false;}
        foreach(var p in new[]{Settings,Labels,LanguagePath})
            if ((File.Exists(p)||Directory.Exists(p)) && (File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0) return false;
        return true;
    }
    static bool Valid(string s){
        return System.Text.RegularExpressions.Regex.IsMatch(s,@"^[\p{L}\p{M}\p{Nd} ._()-]{1,24}\z") && s.Trim().Length>0;
    }
    readonly bool example;
    public Duplex(bool demo=false){
        example=demo;
        retry.Tick+=RetryStatus;
        Closed+=(s,e)=>retry.Stop();
        IsVisibleChanged+=(s,e)=>{if(!IsVisible)retry.Stop();};
        StateChanged+=(s,e)=>{
            if(WindowState==WindowState.Minimized)retry.Stop();
            else if(failures>0&&!working&&!editing&&!aboutOpen&&IsVisible)Run(0,"Status",true);
        };
        Title="VeeDuplex "+Current+" Beta"; Width=502;SizeToContent=SizeToContent.Height;ResizeMode=ResizeMode.CanMinimize;
        WindowStartupLocation=WindowStartupLocation.CenterScreen;
        FontFamily=new FontFamily("Segoe UI Variable Text, Segoe UI");Background=Ink("F6F7FB");
        var icons=new IconBitmapDecoder(typeof(Duplex).Assembly.GetManifestResourceStream("VeeDuplex.ico"),BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad); Icon=icons.Frames[icons.Frames.Count-1];
        try{if(!demo)LoadLabels();}catch(IOException){}catch(UnauthorizedAccessException){}
        var body=new StackPanel{Margin=new Thickness(22,18,22,16)};
        var head=new DockPanel{Margin=new Thickness(0,0,0,22)};
        InstallAppearance(head);
        InstallLanguage(head);
        head.Children.Add(new Image{Source=Icon,Width=38,Height=38,Margin=new Thickness(0,0,11,0)});
        var wordmark=new StackPanel{Orientation=Orientation.Horizontal};
        wordmark.Children.Add(Text("VeeDuplex",19,"1A2140",true));
        wordmark.Children.Add(new Border{Background=Ink("EFEEFF"),CornerRadius=new CornerRadius(5),
            Padding=new Thickness(7,2,7,2),Margin=new Thickness(8,0,0,0),VerticalAlignment=VerticalAlignment.Center,
            Child=Text("Beta",12,"493FC0",true)});
        head.Children.Add(wordmark);body.Children.Add(head);
        var section=new DockPanel();
        refresh=Btn(T("refresh"),false,()=>Run(0,"Status"));
        Right(section,refresh);section.Children.Add(heading);body.Children.Add(section);
        subtitle.Margin=new Thickness(0,5,0,14);body.Children.Add(subtitle);body.Children.Add(rows);
        subtitle.TextWrapping=TextWrapping.Wrap;subtitle.TextTrimming=TextTrimming.None;
        feedback.TextWrapping=TextWrapping.Wrap;feedback.TextTrimming=TextTrimming.None;
        feedback.Margin=new Thickness(2,4,2,12);feedback.MinHeight=24;body.Children.Add(feedback);
        var footer=new DockPanel{Margin=new Thickness(0,3,0,0)};
        hide=Btn(T("hide"),false,Hide);Right(footer,hide);
        aboutButton=Btn(T("about"),false,About);aboutButton.Margin=new Thickness(4,0,6,0);Right(footer,aboutButton);
        tip=Text(T("trayHint"),12,"56617A");tip.TextWrapping=TextWrapping.Wrap;tip.ToolTip=T("trayHelp");footer.Children.Add(tip);
        body.Children.Add(new Border{Child=footer,BorderBrush=Ink("E3E5F0"),BorderThickness=new Thickness(0,1,0,0),Padding=new Thickness(0,9,0,0)});
        Content=new ScrollViewer{Background=Background,Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,MaxHeight=Math.Max(310,SystemParameters.WorkArea.Height-75)};
        Closing+=(o,e)=>{if(!quitting){e.Cancel=true;Hide();}};
        KeyDown+=(o,e)=>{if(e.Key==Key.Escape){if(editing)cancelEdit();else Hide();}};
        Render();
    }
    void Note(string s,bool error=false){
        if(s==T("tip"))s=String.Format(s,Array.FindAll(states,x=>x=="Visible").Length,Array.FindAll(states,x=>x=="Restore").Length);
        feedback.Text=s;feedback.Foreground=Ink(error?"A83A26":"465271"); }
    void Render(){
        heading.Text=T("profiles");
        subtitle.Text=T("editHint");
        rows.Children.Clear();
        for(int j=0;j<names.Length;j++){
            int i=j;string state=states[i];
            if(state=="Create"){
                var add=Btn(T("add"),true,()=>{
                    if(ConfirmCreate(i+1)) Run(i+1,"Create");
                });
                add.Height=44;add.IsEnabled=!working;rows.Children.Add(add);break;
            }
            var row=new DockPanel();
            var badge=Text((i+1).ToString("00"),16,"FFFFFF",true);badge.HorizontalAlignment=HorizontalAlignment.Center;
            row.Children.Add(new Border{Width=44,Height=44,CornerRadius=new CornerRadius(12),Background=Ink(palette[colors[i]]),Child=badge,Margin=new Thickness(0,0,14,0)});
            if(state=="PendingLaunch"){
                var recover=Btn(T("recoverAction"),false,()=>Run(i+1,"Recover"));
                recover.Width=108;recover.IsEnabled=!working;
                AutomationProperties.SetName(recover,recover.Content+" "+names[i]);Right(row,recover);
            }
            if(state=="Restore"||state=="Reopen"||state=="Visible"){
                var open=Btn(state=="Restore"?T("restore"):state=="Visible"?T("show"):T("open"),state!="Visible",()=>Run(i+1,i==0?"Original":"Open"));
                open.Width=100;open.IsEnabled=!working;
                AutomationProperties.SetName(open,open.Content+" "+names[i]);Right(row,open);
            }
            var stack=new StackPanel{VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,6,0)};
            var line=new DockPanel{LastChildFill=false};
            var name=Text(names[i],16,"1A2140",true);name.MaxWidth=169;name.ToolTip=names[i];line.Children.Add(name);
            var edit=Btn("\uE70F",false,()=>Edit(i));edit.FontFamily=new FontFamily("Segoe MDL2 Assets");edit.FontSize=13;edit.Height=28;edit.Width=30;
            edit.Background=Brushes.Transparent;edit.Padding=new Thickness(0);edit.Margin=new Thickness(4,0,0,0);edit.ToolTip=T("editTip");edit.IsEnabled=!working;
            AutomationProperties.SetName(edit,T("customize")+names[i]);line.Children.Add(edit);stack.Children.Add(line);
            string desc=state=="PendingLaunch"?T("pendingRow"):state=="Checking"?T("checking"):state=="Blocked"?T("unverified"):state=="Restore"?T("background"):state=="Reopen"?T("saved"):i==0?T("original"):T("visible");
            var info=new DockPanel();
            string tint=state=="Visible"?"08734F":state=="Restore"?"pending":(state=="Blocked"||state=="PendingLaunch")?"A83A26":"596781";
            info.Children.Add(new Border{Width=7,Height=7,CornerRadius=new CornerRadius(4),Background=Ink(tint),Margin=new Thickness(0,1,7,0)});
            info.Children.Add(Text(desc,13,tint));stack.Children.Add(info);row.Children.Add(stack);rows.Children.Add(Card(row));
        }
    }
    System.Threading.Tasks.Task<string> observation;
    string Observe(int milliseconds){
        // One read in flight at most. Never reuse a stale result after timeout.
        if(observation!=null&&!observation.IsCompleted)return "Timeout";
        observation=System.Threading.Tasks.Task.Run(()=>Call(0,"Status"));
        return observation.Wait(milliseconds)?observation.Result:"Timeout";
    }
    string consentedVersion;
    bool ConfirmBuild(string version){
        return (bool)Dispatcher.Invoke(new Func<bool>(()=>{
            if(consentedVersion==version||Package.Covered(version,Floor()))return true;
            Show();WindowState=WindowState.Normal;Activate();
            if(!AskBuild(version))return false;
            consentedVersion=version;
            return true;
        }));
    }
    string Call(int slot,string action){return Engine.Call(slot,action,ConfirmBuild);}
    readonly DispatcherTimer retry=new DispatcherTimer(DispatcherPriority.Background);
    int failures;
    void RetryStatus(object sender,EventArgs args){
        if(quitting||!IsVisible||WindowState==WindowState.Minimized){retry.Stop();return;}
        if(working||editing||aboutOpen||queued!=0)return;
        Run(0,"Status",true);
    }
    bool ScheduleRetry(string status){
        int delay=Engine.RetrySeconds(status,failures);
        if(delay==0||quitting||!IsVisible||WindowState==WindowState.Minimized)return false;
        failures=Math.Min(3,failures+1);
        retry.Interval=TimeSpan.FromSeconds(delay);
        retry.Start();
        Note(String.Format(T(status=="OpenOriginal"?"waitingOriginal":"retryStatus"),delay));
        return true;
    }
    void Run(int slot,string action,bool automatic=false){
        if(working||editing||aboutOpen)return;
        retry.Stop();
        if(!automatic)failures=0;
        working=true;lastCheck=DateTime.UtcNow;refresh.IsEnabled=false;Render();
        Note(slot==0?T("checkingAll"):T("locating")+names[slot-1]+"…");
        System.Threading.Tasks.Task.Run(()=>{
            string result="Blocked", status="Blocked";
            try{
                if(action=="Recover"){
                    result="Unsafe";
                    if(Engine.Reconcile(slot))result="Confirmed";
                    else if(Engine.TryRecover(slot,n=>(bool)Dispatcher.Invoke(new Func<bool>(()=>{
                        result="Declined";
                        bool yes=MessageBox.Show(this,names[n-1]+"\n\n"+T("recover"),"VeeDuplex",
                            MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes;
                        if(yes)result="Unsafe";
                        return yes;
                    }))))result="Recovered";
                }else if(slot!=0)result=Call(slot,action);
                if(result.StartsWith("Window-")){
                    bool focused=SwitchTo(result);
                    Dispatcher.BeginInvoke(new Action(()=>{
                        working=false;refresh.IsEnabled=true;states[slot-1]="Visible";Render();
                        Note(focused?T("selected"):T("focus"));
                        Next();
                    }));
                    return;
                }
                // Retry observation only. An Open or Create command is never replayed.
                var timer=Stopwatch.StartNew();
                for(int attempt=0;attempt<(automatic?1:4);attempt++){
                    if(attempt>0)Thread.Sleep(800*attempt);
                    int remaining=12000-(int)timer.ElapsedMilliseconds;
                    status=remaining>0?Observe(remaining):"Timeout";
                    if(status!="Blocked"&&status!="IncompleteSnapshot")break;
                }
            }catch(Exception){}
            Dispatcher.BeginInvoke(new Action(()=>{
                working=false;refresh.IsEnabled=true;
                string[] values=status.Split(',');
                if(values.Length==names.Length-1){
                    failures=0;states=new[]{"Visible",values[0],values[1],values[2]};
                    int pending=Array.IndexOf(states,"PendingLaunch");
                    int blocked=Array.IndexOf(states,"Blocked");
                    if(action=="Recover")queued=0;
                    if(result=="Unsafe")Note(String.Format(T("unsafeRecovery"),names[slot-1]),true);
                    else if(result=="Confirmed"){queued=0;Note(T("ready"));}
                    else if(result=="Recovered"){queued=0;Note(T("recovered"));}
                    else if(result=="Declined"){queued=0;Note(T("noLaunch"));}
                    else if(pending>=0)Note(String.Format(T("pendingHint"),names[pending]),true);
                    else if(blocked>=0)Note(String.Format(T("blockedHint"),names[blocked]),true);
                    else if(slot!=0&&result!="Ready"&&result!="Visible") Note(T("unconfirmed"),true);
                    else if(result=="Ready")Note(T("ready"));
                    else if(values[0]=="Create")Note(T("first"));
                    else if(values[1]=="Create")Note(T("third"));
                    else if(values[2]=="Create")Note(T("fourth"));
                    else Note(T("tip"));
                }else{
                    queued=0;states=new[]{"Blocked","Blocked","Blocked","Blocked"};
                    if(ScheduleRetry(status))states=new[]{"Checking","Checking","Checking","Checking"};
                    else Note(status=="Timeout"?T("timeout"):status=="OpenOriginal"?T("needOriginal"):status=="Unsupported"?T("unsupported"):status=="PendingLaunch"?T("pending"):T("blocked"),true);
                }
                Render();Next();
            }));
        });
    }
    void Next(){
        int n=queued;queued=0;
        if(n>0)Pick(n);
    }
    void Pick(int n){
        if(aboutOpen)return;
        if(editing){Show();Activate();Note(T("finishEdit"));return;}
        if(working){queued=n;return;}
        Show();WindowState=WindowState.Normal;
        if(working){queued=n;return;}
        Run(n,n==1?"Original":"Open");
    }
    void Reveal(){Show();WindowState=WindowState.Normal;Activate();Run(0,"Status");}
    static Forms.ContextMenuStrip NewTray(){
        var menu=new Forms.ContextMenuStrip();
        menu.Renderer=new Forms.ToolStripProfessionalRenderer(new TrayColors()){RoundedEdges=false};
        menu.Font=new System.Drawing.Font("Segoe UI",10);
        menu.ImageScalingSize=new System.Drawing.Size(22,22);
        return menu;
    }
    void FillTray(Forms.ContextMenuStrip menu){
        while(menu.Items.Count>0){var item=menu.Items[0];var img=item.Image;menu.Items.RemoveAt(0);item.Dispose();if(img!=null)img.Dispose();}
        menu.Items.Add(T("manage"),null,(s,a)=>Reveal());
        menu.Items.Add(new Forms.ToolStripSeparator());
        for(int i=0;i<names.Length;i++){
            int n=i+1;
            if(states[i]=="Create")break;
            if(states[i]=="PendingLaunch"||states[i]=="Checking"||states[i]=="Blocked")continue;
            var entry=menu.Items.Add(names[i],Badge(i,colors[i],32),(s,a)=>Pick(n));
            entry.ToolTipText=states[i]=="Restore"?T("restore"):states[i]=="Visible"?T("show"):T("open");
        }
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add(T("about"),null,(s,a)=>{Show();Activate();About();});
        menu.Items.Add(T("exit"),null,(s,a)=>{
            if(working||editing||aboutOpen){Show();Activate();Note(T("finish"));return;}
            quitting=true;tray.Visible=false;tray.Dispose();Close();
        });
        menu.ForeColor=TrayColor("151C36");menu.BackColor=TrayColor("surface");
        foreach(Forms.ToolStripItem entry in menu.Items)if(!(entry is Forms.ToolStripSeparator)){
            entry.ForeColor=menu.ForeColor;entry.Padding=new Forms.Padding(5,5,14,5);
        }
    }
    void PreviewTray(string destination){
        using(var menu=NewTray()){
            FillTray(menu);
            menu.PerformLayout();
            if(menu.Items.Count!=9||menu.ForeColor!=TrayColor("151C36"))throw new InvalidOperationException();
            using(var bitmap=new System.Drawing.Bitmap(menu.Width,menu.Height)){
                menu.DrawToBitmap(bitmap,new System.Drawing.Rectangle(System.Drawing.Point.Empty,menu.Size));
                using(var stream=new FileStream(destination,FileMode.CreateNew))
                    bitmap.Save(stream,System.Drawing.Imaging.ImageFormat.Png);
            }
        }
    }
    void InstallTray(){
        tray=new Forms.NotifyIcon{Icon=new System.Drawing.Icon(typeof(Duplex).Assembly.GetManifestResourceStream("VeeDuplex.ico"),Forms.SystemInformation.SmallIconSize),Text=T("trayTitle")};
        var menu=NewTray();
        menu.Opening+=(o,e)=>{FillTray(menu);e.Cancel=false;};
        Activated+=(s,e)=>{
            if(IsLoaded&&!editing&&!working&&(DateTime.UtcNow-lastCheck).TotalSeconds>12)
                Dispatcher.BeginInvoke(new Action(()=>{if(IsActive&&!editing&&!working)Run(0,"Status");}),DispatcherPriority.Background);
        };
        tray.ContextMenuStrip=menu;tray.MouseClick+=(s,e)=>{if(e.Button==Forms.MouseButtons.Left)Reveal();};tray.Visible=true;
    }
    [STAThread] static void Main(string[] args){
        if(args.Length>0&&args[0]=="--worker"){Environment.ExitCode=Engine.Worker(args);return;}
        var app=new Application();
        InitLanguage(args);
        InitAppearance(args.Length>0&&args[0].StartsWith("--preview"));
        if((args.Length==2||args.Length==3)&&(args[0]=="--preview"||args[0]=="--preview-about"||args[0]=="--preview-update"||args[0]=="--preview-edit"||args[0]=="--preview-tray"||args[0]=="--preview-create"||args[0]=="--preview-compat"||args[0]=="--preview-download")){
            var preview=new Duplex(true);
            var expected=theme;
            preview.ChooseAppearance(dark?"light":"dark");
            if(((SolidColorBrush)preview.Background).Color!=Tone("F6F7FB"))throw new InvalidOperationException();
            preview.ChooseAppearance(expected);
            if(((SolidColorBrush)preview.Background).Color!=Tone("F6F7FB"))throw new InvalidOperationException();
            preview.names[0]=T("personal");preview.names[1]="Business";preview.names[2]=T("study");preview.states=new[]{"Visible","Restore","Reopen","Reopen"};preview.Render();
            if(args[0]=="--preview-tray"){preview.PreviewTray(args[1]);return;}
            if(args[0]=="--preview-create")preview.ConfirmCreate(4);
            else if(args[0]=="--preview-compat")preview.AskBuild("26.12.0.0");
            else if(args[0]=="--preview-download")preview.About(true,true);
            else if(args[0]=="--preview-update")preview.About(true);else if(args[0]=="--preview-about")preview.About();else if(args[0]=="--preview-edit")preview.Edit(1);else preview.Note(T("tip"));
            var view=(FrameworkElement)preview.Content;view.Measure(new Size(484,700));view.Arrange(new Rect(new Size(484,view.DesiredSize.Height)));view.UpdateLayout();
            var bitmap=new RenderTargetBitmap(484,(int)Math.Ceiling(view.ActualHeight),96,96,PixelFormats.Pbgra32);bitmap.Render(view);
            var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bitmap));
            using(var file=new FileStream(args[1],FileMode.CreateNew)) enc.Save(file);return;
        }
        try{Package.StandardUser();}catch(InvalidOperationException){
            MessageBox.Show(T("standardUser"),"VeeDuplex");Environment.ExitCode=5;return;
        }
        int requested=0;
        if(args.Length>0&&(args.Length!=2||args[0]!="--profile"||!int.TryParse(args[1],out requested)||requested<1||requested>ProfileStore.Last)) return;
        bool first;
        using(var singleton=new Mutex(true,Instance,out first)){
            string marker=Instance+".Version."+Current;
            if(!first){
                Mutex existing;
                if(!Mutex.TryOpenExisting(marker,out existing)){MessageBox.Show(T("legacy"),"VeeDuplex");return;}
                existing.Dispose();
                try{using(var signal=EventWaitHandle.OpenExisting(SignalName(requested))){signal.Set();}}catch(WaitHandleCannotBeOpenedException){}
                return;
            }
            using(var versionLock=new Mutex(false,marker)){
            var panel=new Duplex();
            try{
                panel.RepairLinks(count=>{
                    requested=0;
                    return MessageBox.Show(String.Format(T("repair"),count),"VeeDuplex",MessageBoxButton.YesNo,
                        MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes;
                });
            }catch{requested=0;MessageBox.Show(T("repairError"),"VeeDuplex");}
            panel.InstallTray();
            var signals=new EventWaitHandle[ProfileStore.Last+1];var waits=new RegisteredWaitHandle[ProfileStore.Last+1];
            for(int i=0;i<signals.Length;i++){
                int n=i;
                signals[i]=new EventWaitHandle(false,EventResetMode.AutoReset,SignalName(i));
                waits[i]=ThreadPool.RegisterWaitForSingleObject(signals[i],(o,b)=>panel.Dispatcher.BeginInvoke(new Action(()=>{
                    if(n==0)panel.Reveal();else panel.Pick(n);
                })),null,Timeout.Infinite,false);
            }
            panel.Loaded+=(s,e)=>{panel.queued=requested;panel.Run(0,"Status");};
            app.Run(panel);
            for(int i=0;i<signals.Length;i++){waits[i].Unregister(null);signals[i].Dispose();}
            }
        }
    }
}
