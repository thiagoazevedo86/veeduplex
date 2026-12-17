using System;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Security.Principal;

internal class UpgradeProbe {
    const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    const BindingFlags Static = BindingFlags.Static | BindingFlags.NonPublic;
    static void Require(bool value) {
        if (!value) throw new InvalidOperationException("Unexpected profile or settings state");
    }
    [STAThread] static int Main(string[] args) {
        try {
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            Require(WindowsIdentity.GetCurrent().Name.Split('\\').Last().StartsWith("VeeQA"));
            Require(args.Length == 1 && (args[0]=="seed" || args[0]=="check" || args[0]=="repair"));
            bool seed = args[0]=="seed";
            string folder = Path.Combine(local, "VeeDuplex Desktop");
            Require(Path.GetFullPath(folder+"\\")==AppDomain.CurrentDomain.BaseDirectory);
            var assembly = Assembly.LoadFrom(Path.Combine(folder,"VeeDuplex.exe"));
            var store = assembly.GetType("ProfileStore", true);
            for(int n=2;n<=4;n++) {
                var profile=Activator.CreateInstance(store,Instance,null,new object[]{local,n},null);
                string root=(string)store.GetField("Home",Instance).GetValue(profile);
                string marker=Path.Combine(root,@"codex-home\state_5.sqlite");
                if(seed) {
                    store.GetMethod("Create",Instance).Invoke(profile,null);
                    File.WriteAllText(Path.Combine(root,"claimed"),"");
                    File.WriteAllText(Path.Combine(root,"started"),(700+n).ToString());
                    File.WriteAllText(Path.Combine(root,@"user-data\Local State"),"{\"sample\":"+n+"}");
                    File.WriteAllText(marker,"synthetic profile "+n);
                }
                store.GetMethod("Validate",Instance).Invoke(profile,new object[]{false});
                Require(File.ReadAllText(marker)=="synthetic profile "+n);
            }
            string ui=Path.Combine(local,"VeeDuplex.UI");
            if(seed) {
                Directory.CreateDirectory(ui);
                File.WriteAllText(Path.Combine(ui,"language.txt"),"es");
            }
            var type=assembly.GetType("Duplex",true);
            type.GetMethod("InitLanguage",Static).Invoke(null,new object[]{new string[0]});
            Require((int)type.GetField("locale",Static).GetValue(null)==2);
            var panel=Activator.CreateInstance(type,new object[]{false});
            string[] names={"Casa","Equipe QA","Estudos","Quarto"};
            int[] colors={2,4,1,3};
            if(seed) {
                for(int i=0;i<4;i++) {
                    type.GetMethod("SaveLabels",Instance).Invoke(panel,new object[]{i,names[i],colors[i]});
                    type.GetMethod("Shortcut",Instance).Invoke(panel,new object[]{i,names[i]});
                }
            }
            Require(names.SequenceEqual(((string[])type.GetField("names",Instance).GetValue(panel)).Take(4)));
            Require(colors.SequenceEqual(((int[])type.GetField("colors",Instance).GetValue(panel)).Take(4)));
            var old=Path.Combine(local,"Legacy","VeeDuplex.exe");
            if(seed){
                Directory.CreateDirectory(Path.GetDirectoryName(old));
                File.Copy(Path.Combine(folder,"VeeDuplex.exe"),old);
            }
            if(args[0]=="repair"){
                dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
                var path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs),"VeeDuplex.lnk");
                dynamic link=shell.CreateShortcut(path);
                link.TargetPath=old;link.Arguments="--custom";link.Save();
                var method=type.GetMethod("RepairLinks",Instance);
                Func<int,bool> unexpected=n=>{throw new Exception("Unexpected repair");};
                method.Invoke(panel,new object[]{unexpected});
                link.Arguments="";link.Save();
                var bytes=File.ReadAllBytes(path);
                int asked=0;
                Func<int,bool> prompt=n=>{Require(n==1);return ++asked==2;};
                method.Invoke(panel,new object[]{prompt});
                Require(asked==1&&File.ReadAllBytes(path).SequenceEqual(bytes));
                method.Invoke(panel,new object[]{prompt});
                Require(asked==2&&(string)shell.CreateShortcut(path).TargetPath==Path.Combine(folder,"VeeDuplex.exe"));
                Require(File.ReadAllBytes(Directory.GetFiles(Path.Combine(local,"VeeDuplex.Backups")).Single()).SequenceEqual(bytes));
                method.Invoke(panel,new object[]{unexpected});
            }
            return 0;
        } catch(Exception ex) {
            File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"ProbeError.txt"),ex.GetBaseException().ToString());
            return 1;
        }
    }
}
