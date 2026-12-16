using System;
using System.IO;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

partial class Duplex {
    static readonly Version Current=new Version(typeof(Duplex).Assembly.GetName().Version.ToString(3));
    static string Policy{get{return Path.Combine(Settings,"compatible-v1.txt");}}
    Button aboutButton;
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
        return new Window{Owner=this,Title=title,Icon=Icon,Width=415,ResizeMode=ResizeMode.NoResize,
            SizeToContent=SizeToContent.Height,WindowStartupLocation=WindowStartupLocation.CenterOwner,
            Background=Background,FontFamily=FontFamily,Content=body};
    }
    static TextBlock Paragraph(string value){
        var t=Text(value,14,"374463");t.TextWrapping=TextWrapping.Wrap;t.TextTrimming=TextTrimming.None;
        t.Margin=new Thickness(0,9,0,13);return t;
    }
    static void Visit(string url){
        try{Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}
        catch{MessageBox.Show(url,"VeeDuplex");}
    }
    void About(){
        if(!IsEnabled||working)return;
        var body=new StackPanel{Margin=new Thickness(22)};

        var brand=new DockPanel();
        brand.Children.Add(new Image{Source=Icon,Width=40,Height=40,Margin=new Thickness(0,0,12,0)});
        brand.Children.Add(Text("VeeDuplex "+Current+" Beta",20,"151C36",true));
        body.Children.Add(brand);
        body.Children.Add(Paragraph(T("by")));
        var links=new WrapPanel();
        links.Children.Add(Btn("veelix.com.br",false,()=>Visit("https://veelix.com.br/")));
        var social=Btn("X  @thiagoazevedo",false,()=>Visit("https://x.com/thiagoazevedo"));
        social.Margin=new Thickness(8,0,0,0);links.Children.Add(social);body.Children.Add(links);
        var support=Btn(T("support"),false,()=>Visit("https://veeduplex.veelix.com.br/?lang="+Codes[locale]+"#support"));
        support.Margin=new Thickness(0,8,0,0);body.Children.Add(support);
        var status=Paragraph(T("manual"));body.Children.Add(status);
        var check=Btn(T("updates"),true,()=>{});
        var releases=Btn(T("downloads"),false,()=>Visit("https://github.com/thiagoazevedo86/veeduplex/releases"));
        releases.Margin=new Thickness(0,8,0,0);
        check.Click+=async(o,e)=>{
            check.IsEnabled=false;status.Text=T("checking");
            try{
                var latest=await System.Threading.Tasks.Task.Run(()=>Updates.Check());
                status.Text=latest>Current?String.Format(T("available"),latest):T("current");
            }catch{status.Text=T("offline");}
            finally{check.IsEnabled=true;}
        };
        body.Children.Add(check);body.Children.Add(releases);
        var reset=Btn(T("resetConsent"),false,()=>{
            consentedVersion=null;status.Text=Remember("")?T("cleared"):T("preferenceError");
        });
        reset.Margin=new Thickness(0,8,0,0);body.Children.Add(reset);
        if(example){Content=new Border{Width=484,Padding=new Thickness(42,0,42,0),Background=Background,Child=body};return;}
        Dialog(T("about")+" VeeDuplex",body).ShowDialog();
    }
    bool AskBuild(string version){
        var body=new StackPanel{Margin=new Thickness(22)};
        var dlg=Dialog("VeeDuplex",body);
        body.Children.Add(Text("ChatGPT · "+version,19,"151C36",true));
        body.Children.Add(Paragraph(String.Format(T("newBuild"),version)));
        var choice=Paragraph(T("remember"));choice.Width=320;
        var remember=new CheckBox{Content=choice,VerticalContentAlignment=VerticalAlignment.Center};
        body.Children.Add(remember);
        var actions=new DockPanel();
        Right(actions,Btn(T("open"),true,()=>dlg.DialogResult=true));
        var cancel=Btn(T("cancel"),false,()=>dlg.DialogResult=false);
        cancel.IsDefault=true;cancel.IsCancel=true;cancel.HorizontalAlignment=HorizontalAlignment.Left;
        actions.Children.Add(cancel);body.Children.Add(actions);
        if(dlg.ShowDialog()!=true)return false;
        if(remember.IsChecked==true&&!Remember(version))MessageBox.Show(this,T("preferenceError"),"VeeDuplex");
        return true;
    }
}
