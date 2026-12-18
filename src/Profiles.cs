using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Automation;
using System.Runtime.InteropServices;
using Forms=System.Windows.Forms;
using G=System.Drawing;

partial class Duplex {
    static readonly string[] palette={"2454B9","6144CF","00786B","B74415","AD3067","394966"};
    static string[] ColorNames(){return new[]{T("blue"),T("purple"),T("green"),T("orange"),T("pink"),T("graphite")};}
    readonly int[] colors={0,1,2,4};
    static readonly string Profiles=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs),"VeeDuplex - Perfis");
    static string Arg(int i){return "--profile "+(i+1);}
    static string SignalName(int n){return Instance+".Show"+n;}
    static void SafeDir(string path){
        ProfileStore.DirectoryCheck(Path.GetDirectoryName(path));
        Directory.CreateDirectory(path);
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException();
    }
    // Keep the original three names and three colors at their legacy offsets.
    static int NameIndex(int i){return i<3?i:6+2*(i-3);}
    static int ColorIndex(int i){return i<3?3+i:NameIndex(i)+1;}
    void LoadLabels(){
        if(!SafeSettings()||!File.Exists(Labels)||new FileInfo(Labels).Length>1024)return;
        ReadLabels(File.ReadAllLines(Labels),names,colors,customNames);
    }
    static void ReadLabels(string[] lines,string[] names,int[] colors,bool[] customNames){
        for(int i=0;i<names.Length;i++){
            if(lines.Length>NameIndex(i)&&Valid(lines[NameIndex(i)])) { names[i]=lines[NameIndex(i)]; customNames[i]=true; }
            int n;
            if(lines.Length>ColorIndex(i)&&int.TryParse(lines[ColorIndex(i)],out n)&&n>=0&&n<palette.Length)colors[i]=n;
        }
    }
    static string[] LabelLines(string[] names,int[] colors,int index,string name,int color){
        string[] lines=new string[names.Length*2];
        for(int i=0;i<names.Length;i++){
            lines[NameIndex(i)]=i==index?name:names[i];
            lines[ColorIndex(i)]=(i==index?color:colors[i]).ToString();
        }
        return lines;
    }
    void SaveLabels(int index,string name,int color){
        if(!SafeSettings())throw new IOException();
        SafeDir(Settings);
        var lines=LabelLines(names,colors,index,name,color);
        string tmp=Path.Combine(Settings,Guid.NewGuid().ToString("N")+".tmp");
        using(var f=new StreamWriter(new FileStream(tmp,FileMode.CreateNew),Encoding.UTF8))
            foreach(string line in lines)f.WriteLine(line);
        if(File.Exists(Labels))File.Replace(tmp,Labels,null);else File.Move(tmp,Labels);
        names[index]=name;colors[index]=color;for(int j=0;j<names.Length;j++)customNames[j]=true;
    }
    static G.Bitmap Badge(int i,int color,int size){
        var bmp=new G.Bitmap(size,size);
        using(var g=G.Graphics.FromImage(bmp))
        using(var brush=new G.SolidBrush(G.ColorTranslator.FromHtml("#"+palette[color])))
        using(var font=new G.Font("Segoe UI",size*.65f,G.FontStyle.Bold,G.GraphicsUnit.Pixel))
        using(var sf=new G.StringFormat{Alignment=G.StringAlignment.Center,LineAlignment=G.StringAlignment.Center}){
            g.SmoothingMode=G.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint=G.Text.TextRenderingHint.AntiAliasGridFit;
            g.FillEllipse(brush,0,0,size-1,size-1);
            g.DrawString((i+1).ToString(),font,G.Brushes.White,new G.RectangleF(0,-size*.03f,size,size),sf);
        }
        return bmp;
    }
    string IconFile(int i){
        string path=Path.Combine(Settings,"profile-"+(i+1)+"-"+colors[i]+".ico");
        if(File.Exists(path)){
            if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException();
            return path;
        }
        using(var b=Badge(i,colors[i],128))
        using(var bytes=new MemoryStream())
        using(var f=new BinaryWriter(new FileStream(path,FileMode.CreateNew))){
            b.Save(bytes,G.Imaging.ImageFormat.Png);
            f.Write((short)0);f.Write((short)1);f.Write((short)1);
            f.Write((byte)128);f.Write((byte)128);f.Write((short)0);
            f.Write((short)1);f.Write((short)32);f.Write((int)bytes.Length);f.Write(22);f.Write(bytes.ToArray());
        }
        return path;
    }
    string LinkPath(int i,string name){
        return Path.Combine(Profiles,"VeeDuplex "+(i+1)+" - "+name+".lnk");
    }
    void Shortcut(int i,string lastName){
        SafeDir(Settings);SafeDir(Profiles);
        string target=System.Reflection.Assembly.GetExecutingAssembly().Location;
        string file=LinkPath(i,names[i]),old=LinkPath(i,lastName);
        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        if(File.Exists(old)&&!String.Equals(old,file,StringComparison.OrdinalIgnoreCase)){
            if(File.Exists(file)||(File.GetAttributes(old)&FileAttributes.ReparsePoint)!=0)throw new IOException();
            dynamic prev=shell.CreateShortcut(old);
            if(!String.Equals((string)prev.TargetPath,target,StringComparison.OrdinalIgnoreCase)||(string)prev.Arguments!=Arg(i))throw new IOException();
            File.Move(old,file);
        }
        if(File.Exists(file)&&(File.GetAttributes(file)&FileAttributes.ReparsePoint)!=0)throw new IOException();
        dynamic link=shell.CreateShortcut(file);
        if(File.Exists(file)&&(!String.Equals((string)link.TargetPath,target,StringComparison.OrdinalIgnoreCase)||(string)link.Arguments!=Arg(i)))throw new IOException();
        link.TargetPath=target;link.WorkingDirectory=Root;link.Arguments=Arg(i);
        link.IconLocation=IconFile(i)+",0";link.Description="VeeDuplex • "+names[i];link.Save();
    }
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr hwnd);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr hwnd);
    [DllImport("user32.dll")] static extern bool ShowWindowAsync(IntPtr hwnd,int how);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint pid);
    static bool SwitchTo(string result){
        var parts=result.Split('-');int id;long ticks;
        if(parts.Length!=3||parts[0]!="Window"||!Int32.TryParse(parts[1],out id)||!Int64.TryParse(parts[2],out ticks))return false;
        try{
            using(var p=Process.GetProcessById(id)){
                uint owner;
                var h=p.MainWindowHandle;
                if(p.StartTime.ToUniversalTime().Ticks!=ticks||p.ProcessName!="ChatGPT"||h==IntPtr.Zero||
                    GetWindowThreadProcessId(h,out owner)==0||owner!=id||p.HasExited)return false;
                if(IsIconic(h)) ShowWindowAsync(h,9);
                return SetForegroundWindow(h);
            }
        }catch(Exception){return false;}
    }
    Action cancelEdit;
    void Edit(int i){
        if(working||editing)return;
        editing=true;language.IsEnabled=false;refresh.IsEnabled=false;
        var box=new TextBox{Text=names[i],MaxLength=24,FontSize=16,Padding=new Thickness(10,8,10,8),Margin=new Thickness(0,7,0,18)};
        box.Background=Ink("F6F7FB");box.Foreground=Ink("151C36");box.CaretBrush=Ink("5146D8");
        box.BorderBrush=Ink("5146D8");box.BorderThickness=new Thickness(0,0,0,2);
        AutomationProperties.SetName(box,T("name"));
        var page=new StackPanel{Margin=new Thickness(5,7,5,7)};
        var sample=Text(names[i],18,"1A2140",true);
        var tile=new Border{Width=40,Height=40,Background=Ink(palette[colors[i]]),CornerRadius=new CornerRadius(10),
            Child=Text((i+1).ToString("00"),15,"FFFFFF",true),Margin=new Thickness(0,0,12,0)};
        ((TextBlock)tile.Child).HorizontalAlignment=HorizontalAlignment.Center;
        var previewRow=new DockPanel{Margin=new Thickness(0,0,0,20)};
        previewRow.Children.Add(tile);previewRow.Children.Add(sample);page.Children.Add(previewRow);
        box.TextChanged+=(o,e)=>sample.Text=box.Text.Trim().Length==0?names[i]:box.Text.Trim();
        page.Children.Add(Text(T("name"),14,"1A2140",true));page.Children.Add(box);
        page.Children.Add(Text(T("color"),14,"1A2140",true));
        var swatches=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(0,10,0,18)};
        var colorNames=ColorNames();int picked=colors[i];
        var chips=new Button[palette.Length];
        for(int j=0;j<chips.Length;j++){
            int k=j;
            var b=Btn(k==picked?"✓":"",true,()=>{
                picked=k;tile.Background=Ink(palette[k]);
                for(int x=0;x<chips.Length;x++){
                    chips[x].Content=x==k?"✓":"";
                    AutomationProperties.SetItemStatus(chips[x],x==k?T("chosen"):"");
                }
            });
            chips[k]=b;b.Width=38;b.Height=38;b.FontSize=18;b.Background=Ink(palette[k]);b.Foreground=Brushes.White;b.Padding=new Thickness(0);
            b.ToolTip=colorNames[k];AutomationProperties.SetName(b,colorNames[k]);AutomationProperties.SetItemStatus(b,k==picked?T("chosen"):"");
            b.Margin=new Thickness(0,0,10,0);swatches.Children.Add(b);
        }
        page.Children.Add(swatches);
        bool exists=!example&&File.Exists(LinkPath(i,names[i]));
        var shortcut=new CheckBox{Content=T("shortcut"),IsChecked=false,FontSize=14,Foreground=Ink("233052")};
        if(!exists)page.Children.Add(shortcut);
        else page.Children.Add(Text(T("updateShortcut"),13,"465271"));
        var actions=new DockPanel{Margin=new Thickness(0,22,0,0)};
        cancelEdit=()=>{editing=false;language.IsEnabled=true;cancelEdit=null;refresh.IsEnabled=true;Render();Note(T("discarded"));};
        var save=Btn(T("save"),true,()=>{
            string name=box.Text.Trim(),previous=names[i];
            if(!Valid(name)){Note(T("invalid"),true);return;}
            for(int n=0;n<names.Length;n++)if(n!=i&&String.Equals(name,names[n],StringComparison.OrdinalIgnoreCase)){Note(T("duplicate"),true);return;}
            try{SaveLabels(i,name,picked);}catch(Exception){Note(T("saveError"),true);return;}
            bool link=exists||shortcut.IsChecked==true;
            editing=false;language.IsEnabled=true;cancelEdit=null;refresh.IsEnabled=true;Render();
            try{
                if(link)Shortcut(i,previous);
                Note(link?T("search")+(i+1)+" - "+name+T("searchEnd"):T("customized"));
            }catch(Exception){Note(T("shortcutError"),true);}
        });
        save.IsDefault=true;Right(actions,save);
        var cancel=Btn(T("cancel"),false,()=>cancelEdit());cancel.HorizontalAlignment=HorizontalAlignment.Left;actions.Children.Add(cancel);
        page.Children.Add(actions);
        heading.Text=T("edit")+(i+1);subtitle.Text=T("local");
        rows.Children.Clear();rows.Children.Add(Card(page));Note(T("unchanged"));
        box.Focus();box.SelectAll();
    }
}
