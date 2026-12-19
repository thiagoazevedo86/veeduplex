using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Principal;
using System.Windows.Forms;

internal static class Setup {
    static string Text(string pt,string en,string es){
        switch(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName){
            case "pt":return pt;
            case "es":return es;
            default:return en;
        }
    }
    static bool Safe(string path){
        for(var d=new DirectoryInfo(path);d!=null;d=d.Parent)
            if(d.Exists&&(d.Attributes&FileAttributes.ReparsePoint)!=0)return false;
        return true;
    }
    [STAThread] static int Main(string[] args){
        Application.EnableVisualStyles();
        bool silent=args.Length==1&&args[0]=="--quiet";
        if(!silent&&args.Length!=0)return 87;
        string title="VeeDuplex 0.2.6 • Beta";
        try{
            if(!Environment.Is64BitProcess||new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator)){
                if(!silent)MessageBox.Show(Text("Abra sem executar como administrador.","Run as a standard user.","Ejecuta sin permisos de administrador."),title);
                return 5;
            }
            string dest=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"VeeDuplex Desktop");
            string start=Environment.GetFolderPath(Environment.SpecialFolder.Programs);
            string shortcut=Path.Combine(start,"VeeDuplex Desktop.lnk");
            string file=Path.Combine(dest,"VeeDuplex.exe");
            string license=Path.Combine(dest,"LICENSE.txt");
            string scratch=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"VeeDuplex-"+Guid.NewGuid().ToString("N"));
            if(!Safe(dest)||!Safe(start)||!Safe(scratch))throw new IOException();
            using(var key=Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Veelix\VeeDuplex")){
                if(key==null&&(Directory.Exists(dest)||File.Exists(shortcut)))throw new IOException();
            }
            foreach(string item in new[]{file,license,shortcut})
                if(Directory.Exists(item)||(File.Exists(item)&&(File.GetAttributes(item)&FileAttributes.ReparsePoint)!=0))throw new IOException();
            if(silent)return Install(scratch);
            using(var screen=new InstallScreen(title,dest,File.Exists(file),()=>Install(scratch))){
                Application.Run(screen);
                return screen.Result;
            }
        }catch(Exception){
            if(!silent)MessageBox.Show(Text("Confira as permissões, a pasta de destino e os atalhos existentes. Não eleve os privilégios.",
                "Check permissions, the target folder and existing shortcuts. Do not elevate privileges.",
                "Comprueba los permisos, la carpeta y los accesos directos. No eleves los privilegios."),title,MessageBoxButtons.OK,MessageBoxIcon.Error);
            return 1603;
        }
    }
    static int Install(string scratch){
        if(Directory.Exists(scratch))throw new IOException();
        Directory.CreateDirectory(scratch);
        if(!Safe(scratch))throw new IOException();
        string msi=Path.Combine(scratch,"VeeDuplex.msi");
        int code;
        try{
            using(var payload=Assembly.GetExecutingAssembly().GetManifestResourceStream("VeeDuplex.msi"))
            using(var output=new FileStream(msi,FileMode.CreateNew,FileAccess.Write,FileShare.None))payload.CopyTo(output);
            var psi=new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"msiexec.exe"),
                "/i \""+msi+"\" /qn /norestart MSIRESTARTMANAGERCONTROL=Disable"){
                UseShellExecute=false,WorkingDirectory=scratch};
            using(var proc=Process.Start(psi)){proc.WaitForExit();code=proc.ExitCode;}
        }finally{
            try{File.Delete(msi);Directory.Delete(scratch,false);}catch(IOException){}
        }
        return code;
    }

    // Preserve native button activation, keyboard navigation and accessibility.
    sealed class SetupButton : Button {
        bool hover,pressed;
        public SetupButton(){DoubleBuffered=true;}
        protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
        protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
        protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);pressed=true;Invalidate();}
        protected override void OnMouseUp(MouseEventArgs e){pressed=false;Invalidate();base.OnMouseUp(e);}
        protected override void OnPaint(PaintEventArgs e){
            if(SystemInformation.HighContrast){base.OnPaint(e);return;}
            var g=e.Graphics;
            g.Clear(Parent.BackColor);
            g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int d=Height/3,w=Width-1,h=Height-1;
            using(var shape=new System.Drawing.Drawing2D.GraphicsPath()){
                shape.AddArc(0,0,d,d,180,90);
                shape.AddArc(w-d,0,d,d,270,90);
                shape.AddArc(w-d,h-d,d,d,0,90);
                shape.AddArc(0,h-d,d,d,90,90);
                shape.CloseFigure();
                using(var fill=new SolidBrush(BackColor))g.FillPath(fill,shape);
                if(hover)using(var tint=new SolidBrush(Color.FromArgb(pressed?42:20,ForeColor)))g.FillPath(tint,shape);
            }
            TextRenderer.DrawText(g,Text,Font,ClientRectangle,ForeColor,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
            if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(ClientRectangle,-5,-5),ForeColor,BackColor);
        }
    }

    internal sealed class InstallScreen : Form {
        internal int Result=1602;
        readonly Label heading=new Label(), detail=new Label();
        readonly Button action=new SetupButton(), cancel=new SetupButton();
        readonly ProgressBar progress=new ProgressBar();
        readonly Func<int> install;
        bool busy,finished;
        static string L(string pt,string en,string es){return Setup.Text(pt,en,es);}
        static bool UsesDark(){
            try{return Convert.ToInt32(Microsoft.Win32.Registry.GetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","AppsUseLightTheme",1)??1)==0;}
            catch{return false;}
        }
        [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr handle,int attribute,ref int value,int size);
        internal InstallScreen(string title,string dest,bool upgrade,Func<int> run,bool? previewDark=null){
            bool dark=previewDark??UsesDark();
            HandleCreated+=(o,e)=>{int flag=dark?1:0;DwmSetWindowAttribute(Handle,20,ref flag,sizeof(int));};
            install=run;
            Text=title;
            Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            StartPosition=FormStartPosition.CenterScreen;
            FormBorderStyle=FormBorderStyle.FixedDialog;
            MaximizeBox=false;
            AutoScaleMode=AutoScaleMode.Dpi;
            AutoScaleDimensions=new SizeF(96,96);
            Font=new Font("Segoe UI",10);
            BackColor=dark?Color.FromArgb(25,26,32):Color.FromArgb(244,245,251);
            ForeColor=dark?Color.FromArgb(245,245,252):Color.FromArgb(21,28,54);
            ClientSize=new Size(500,320);
            var logo=new PictureBox{Image=Icon.ToBitmap(),SizeMode=PictureBoxSizeMode.Zoom};
            logo.SetBounds(28,20,36,36);
            var brand=new Label{Text=title,Font=new Font(Font,FontStyle.Bold),TextAlign=ContentAlignment.MiddleLeft};
            brand.SetBounds(76,17,396,42);
            heading.Font=new Font("Segoe UI",16,FontStyle.Bold);
            heading.SetBounds(24,71,452,38);
            heading.Text=upgrade?L("Atualizar o VeeDuplex","Update VeeDuplex","Actualizar VeeDuplex"):
                L("Instalar o VeeDuplex","Install VeeDuplex","Instalar VeeDuplex");
            detail.SetBounds(26,112,448,60);
            detail.Text=L("Somente para seu usuário do Windows. O atalho fica no menu Iniciar. O ChatGPT e seus perfis serão preservados.",
                "Only for your Windows account. A shortcut will appear in Start. ChatGPT and your profiles will stay unchanged.",
                "Solo para tu usuario de Windows. El acceso directo estará en Inicio. Se conservarán ChatGPT y tus perfiles.");
            var surface=dark?Color.FromArgb(37,38,47):Color.White;
            var box=new GroupBox{BackColor=surface,TabStop=false};
            box.SetBounds(28,176,444,65);
            box.Paint+=(sender,args)=>args.Graphics.Clear(surface);
            var path=new TextBox{Text=dest,ReadOnly=true,BorderStyle=BorderStyle.None,BackColor=surface,
                ForeColor=dark?Color.FromArgb(192,196,214):Color.FromArgb(74,85,112),AccessibleName=L("Destino","Destination","Destino")};
            path.TabStop=true;
            var location=new Label{Text=path.AccessibleName,Font=new Font(Font,FontStyle.Bold)};
            location.ForeColor=this.ForeColor;
            location.BackColor=surface;
            location.SetBounds(13,7,416,25);
            path.SetBounds(16,33,412,25);
            box.Controls.AddRange(new Control[]{location,path});
            progress.SetBounds(28,184,444,8);
            progress.Style=ProgressBarStyle.Marquee;
            progress.Visible=false;
            progress.AccessibleName=L("Instalação","Installation","Instalación");
            var footer=new Panel();
            footer.SetBounds(0,248,500,72);
            footer.BackColor=BackColor;
            action.Text=upgrade?L("Atualizar","Update","Actualizar"):L("Instalar","Install","Instalar");
            action.SetBounds(316,14,156,38);
            action.FlatStyle=FlatStyle.Flat;
            action.FlatAppearance.BorderSize=0;
            action.BackColor=dark?Color.FromArgb(183,175,255):Color.FromArgb(81,69,204);
            action.ForeColor=dark?Color.FromArgb(33,25,82):Color.White;
            action.Font=new Font(Font,FontStyle.Bold);
            cancel.BackColor=dark?Color.FromArgb(54,53,71):Color.FromArgb(231,230,249);
            cancel.ForeColor=dark?Color.FromArgb(225,222,255):Color.FromArgb(63,55,170);
            cancel.SetBounds(172,14,132,38);
            cancel.Text=L("Cancelar","Cancel","Cancelar");
            cancel.FlatStyle=FlatStyle.Flat;
            cancel.FlatAppearance.BorderSize=0;
            cancel.FlatAppearance.MouseOverBackColor=dark?Color.FromArgb(54,53,71):Color.FromArgb(234,233,250);
            cancel.Click+=(o,e)=>Close();
            CancelButton=cancel;
            footer.Controls.AddRange(new Control[]{action,cancel});
            Controls.AddRange(new Control[]{logo,brand,heading,detail,box,progress,footer});
            ActiveControl=cancel;
            FormClosing+=(o,e)=>{if(busy&&e.CloseReason==CloseReason.UserClosing)e.Cancel=true;};
            action.Click+=async(o,e)=>{
                if(busy)return;
                if(finished){Close();return;}
                busy=true;
                box.Visible=footer.Visible=cancel.Visible=action.Visible=false;
                progress.Visible=true;
                ClientSize=new Size(ClientSize.Width,progress.Bottom+logo.Height);
                heading.Text=upgrade?L("Atualizando…","Updating…","Actualizando…"):L("Instalando…","Installing…","Instalando…");
                detail.Text=L("O Windows está aplicando o pacote. Você pode continuar usando o ChatGPT.",
                    "Windows is applying the package. You can keep using ChatGPT.",
                    "Windows está aplicando el paquete. Puedes seguir usando ChatGPT.");
                try{Result=await Task.Run(install);}catch{Result=1603;}
                if(IsDisposed)return;
                busy=false;
                finished=true;
                progress.Visible=false;
                footer.Top=progress.Top-8;
                ClientSize=new Size(ClientSize.Width,footer.Bottom);
                heading.ForeColor=Result==0?(dark?Color.FromArgb(103,223,183):Color.FromArgb(6,115,81)):
                    Result==3010?(dark?Color.FromArgb(255,202,131):Color.FromArgb(145,84,0)):
                    (dark?Color.FromArgb(255,171,153):Color.FromArgb(162,46,33));
                heading.Text=Result==0?L("Tudo pronto","All set","Todo listo"):
                    Result==3010?L("Reinicialização necessária","Restart required","Reinicio necesario"):
                    L("Instalação incompleta","Installation incomplete","Instalación incompleta");
                detail.Text=Result==0?L("Abra o VeeDuplex Desktop no menu Iniciar.","Open VeeDuplex Desktop from Start.","Abre VeeDuplex Desktop desde Inicio."):
                    Result==3010?L("Reinicie o Windows quando puder.","Restart Windows when convenient.","Reinicia Windows cuando puedas."):
                    L("Feche apenas o VeeDuplex e tente novamente. Código ","Close only VeeDuplex and try again. Code ","Cierra solo VeeDuplex e inténtalo de nuevo. Código ")+Result;
                action.Text=Result==0?L("Concluir","Finish","Finalizar"):L("Fechar","Close","Cerrar");
                footer.Visible=action.Visible=true;
                action.Focus();
            };
        }
    }
}
