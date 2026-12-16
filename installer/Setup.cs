using System;
using System.Diagnostics;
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
        string title="VeeDuplex 0.2.2 • Preview";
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
            if(!silent&&MessageBox.Show(Text(
                "Instalar o VeeDuplex apenas para seu usuário?\n\nO instalador cria o atalho VeeDuplex Desktop no menu Iniciar. Não altera o ChatGPT ou seus perfis.\n\nPasta de destino\n",
                "Install VeeDuplex for your Windows account only?\n\nSetup adds a VeeDuplex Desktop shortcut to Start. Your ChatGPT installation and profiles remain unchanged.\n\nDestination\n",
                "¿Instalar VeeDuplex solo para tu usuario?\n\nSe añadirá VeeDuplex Desktop al menú Inicio. Se conservarán ChatGPT y tus perfiles.\n\nDestino\n")+dest,
                title,MessageBoxButtons.OKCancel,MessageBoxIcon.Information)!=DialogResult.OK)return 1602;
            if(Directory.Exists(scratch))throw new IOException();
            Directory.CreateDirectory(scratch);
            if(!Safe(scratch))throw new IOException();
            string msi=Path.Combine(scratch,"VeeDuplex.msi");
            int code;
            try{
                using(var payload=Assembly.GetExecutingAssembly().GetManifestResourceStream("VeeDuplex.msi"))
                using(var output=new FileStream(msi,FileMode.CreateNew,FileAccess.Write,FileShare.None))payload.CopyTo(output);
                var psi=new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"msiexec.exe"),
                    "/i \""+msi+"\" "+(silent?"/qn":"/passive")+" /norestart MSIRESTARTMANAGERCONTROL=Disable"){
                    UseShellExecute=false,WorkingDirectory=scratch};
                using(var proc=Process.Start(psi)){proc.WaitForExit();code=proc.ExitCode;}
            }finally{
                try{File.Delete(msi);Directory.Delete(scratch,false);}catch(IOException){}
            }
            if(!silent){
                if(code==0)MessageBox.Show(Text("Instalação concluída. Abra VeeDuplex Desktop no menu Iniciar.",
                    "Installed. Open VeeDuplex Desktop from Start.","Instalación completada. Abre VeeDuplex Desktop desde Inicio."),title);
                else MessageBox.Show(Text("Instalação incompleta. Código ","Installation incomplete. Code ","Instalación incompleta. Código ")+code,title,MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            return code;
        }catch(Exception){
            if(!silent)MessageBox.Show(Text("Confira as permissões, a pasta de destino e os atalhos existentes. Não eleve os privilégios.",
                "Check permissions, the target folder and existing shortcuts. Do not elevate privileges.",
                "Comprueba los permisos, la carpeta y los accesos directos. No eleves los privilegios."),title,MessageBoxButtons.OK,MessageBoxIcon.Error);
            return 1603;
        }
    }
}
