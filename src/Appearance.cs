using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using Forms=System.Windows.Forms;
using G=System.Drawing;

partial class Duplex {
    static readonly Dictionary<string,SolidColorBrush> paints=new Dictionary<string,SolidColorBrush>();
    static string theme="system";
    static bool dark;
    Button appearance;
    static string ThemeFile {get{return Path.Combine(Settings,"appearance.txt");}}
    static string ResolveColor(string key){
        switch(key){
            case "F6F7FB": return dark?"191A20":"F3F5FA";
            case "surface": return dark?"25262F":"FFFFFF";
            case "E3E5F0": return dark?"40414D":"DBE0EB";
            case "1A2140":case "151C36":case "233052":return dark?"F5F5FC":"191C30";
            case "465271":case "374463":case "596781":case "56617A":return dark?"C0C4D6":"505B73";
            case "5146D8":return dark?"B7AFFF":"5145CC";
            case "onAccent":return dark?"211952":"FFFFFF";
            case "EFEEFF":return dark?"363547":"EAE9FA";
            case "493FC0":return dark?"DCD8FF":"4336AC";
            case "08734F":return dark?"67DFB7":"067351";
            case "A83A26":return dark?"FFAB99":"A22E21";
            case "pending":return dark?"FFCA83":"915400";
            default:return key;
        }
    }
    static Color Tone(string key){return (Color)ColorConverter.ConvertFromString("#"+ResolveColor(key));}
    static Brush Ink(string key){
        SolidColorBrush result;
        if(!paints.TryGetValue(key,out result))paints[key]=result=new SolidColorBrush(Tone(key));
        return result;
    }
    static bool WindowsDark(){
        try{return Convert.ToInt32(Microsoft.Win32.Registry.GetValue(
            @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","AppsUseLightTheme",1)??1)==0;}
        catch{return false;}
    }
    static void InitAppearance(bool preview){
        if(preview){
            theme=Environment.GetEnvironmentVariable("VEEDUPLEX_PREVIEW_THEME")=="dark"?"dark":"light";
        }else try{
            if(File.Exists(ThemeFile)){
                ProfileStore.DirectoryCheck(Settings);
                ProfileStore.CheckFile(ThemeFile,32);
                var saved=File.ReadAllText(ThemeFile).Trim();
                if(saved=="dark"||saved=="light")theme=saved;
            }
        }catch(IOException){}catch(UnauthorizedAccessException){}catch(InvalidOperationException){}
        dark=theme=="dark"||(theme=="system"&&WindowsDark());
    }
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr handle,int attribute,ref int value,int size);
    static void Caption(Window w){
        int flag=dark?1:0;
        var h=new WindowInteropHelper(w).Handle;
        if(h!=IntPtr.Zero)DwmSetWindowAttribute(h,20,ref flag,sizeof(int));
    }
    void ApplyAppearance(){
        dark=theme=="dark"||(theme=="system"&&WindowsDark());
        foreach(var pair in paints)pair.Value.Color=Tone(pair.Key);
        Caption(this);
        AppearanceLabel();
    }
    void ChooseAppearance(string value){
        if(!example)try{
            if(!SafeSettings())throw new IOException();
            SafeDir(Settings);
            var tmp=Path.Combine(Settings,Guid.NewGuid().ToString("N")+".tmp");
            ProfileStore.WriteNew(tmp,value);
            try{
                if(File.Exists(ThemeFile)){
                    ProfileStore.CheckFile(ThemeFile,32);
                    File.Replace(tmp,ThemeFile,null);
                }else File.Move(tmp,ThemeFile);
            }finally{if(File.Exists(tmp))File.Delete(tmp);}
        }catch(Exception){Note(T("themeError"),true);return;}
        theme=value;
        ApplyAppearance();
    }
    void AppearanceLabel(){
        appearance.Content=dark?"\uE708":"\uE706";
        appearance.ToolTip=T("theme")+" · "+T(theme);
        AutomationProperties.SetName(appearance,(string)appearance.ToolTip);
    }
    static ContextMenu Flyout(Button anchor){
        var menu=new ContextMenu{PlacementTarget=anchor,Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom,
            Background=Ink("surface"),Foreground=Ink("151C36"),BorderBrush=Ink("E3E5F0"),Padding=new Thickness(4)};
        var item=new Style(typeof(MenuItem));
        item.Setters.Add(new Setter(Control.ForegroundProperty,Ink("151C36")));
        item.Setters.Add(new Setter(FrameworkElement.MinHeightProperty,32.0));
        var highlight=new Trigger{Property=MenuItem.IsHighlightedProperty,Value=true};
        highlight.Setters.Add(new Setter(Control.ForegroundProperty,Brushes.MidnightBlue));
        item.Triggers.Add(highlight);
        menu.ItemContainerStyle=item;
        return menu;
    }
    static Button Symbol(string glyph,string label,Action click){
        var b=Btn(glyph,false,click);
        b.FontFamily=new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets");
        b.FontSize=16;b.Width=34;b.Padding=new Thickness(0);b.ToolTip=label;
        AutomationProperties.SetName(b,label);
        return b;
    }
    void InstallAppearance(DockPanel head){
        appearance=Symbol("",T("theme"),()=>{
            var menu=Flyout(appearance);
            foreach(string key in new[]{"system","light","dark"}){
                var item=new MenuItem{Header=T(key),IsChecked=theme==key};
                item.Click+=(o,e)=>ChooseAppearance(key);
                menu.Items.Add(item);
            }
            menu.IsOpen=true;
        });
        AppearanceLabel();
        Right(head,appearance);
        SourceInitialized+=(o,e)=>Caption(this);
        Activated+=(o,e)=>{if(!example&&theme=="system"&&dark!=WindowsDark())ApplyAppearance();};
    }
    static G.Color TrayColor(string key){return G.ColorTranslator.FromHtml("#"+ResolveColor(key));}
    sealed class TrayColors : Forms.ProfessionalColorTable {
        public override G.Color ToolStripDropDownBackground{get{return TrayColor("surface");}}
        public override G.Color MenuBorder{get{return TrayColor("E3E5F0");}}
        public override G.Color MenuItemSelected{get{return TrayColor("EFEEFF");}}
        public override G.Color MenuItemBorder{get{return TrayColor("EFEEFF");}}
        public override G.Color ImageMarginGradientBegin{get{return ToolStripDropDownBackground;}}
        public override G.Color ImageMarginGradientMiddle{get{return ToolStripDropDownBackground;}}
        public override G.Color ImageMarginGradientEnd{get{return ToolStripDropDownBackground;}}
        public override G.Color SeparatorDark{get{return MenuBorder;}}
        public override G.Color SeparatorLight{get{return ToolStripDropDownBackground;}}
    }
}
