using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

class InstallerUiTests {
    static void CheckLayout(Control parent){
        foreach(Control child in parent.Controls){
            if(!child.Visible)continue;
            if(!parent.ClientRectangle.Contains(child.Bounds))
                throw new InvalidOperationException("Clipped "+child.GetType().Name+" "+child.Bounds+" in "+parent.ClientRectangle);
            if(child is Label && TextRenderer.MeasureText(child.Text,child.Font,new Size(child.Width,Int32.MaxValue),TextFormatFlags.WordBreak).Height>child.Height)
                throw new InvalidOperationException("Wrapped text clipped: "+child.Text);
            if(child is Button && TextRenderer.MeasureText(child.Text,child.Font).Width>child.Width)
                throw new InvalidOperationException("Button text clipped: "+child.Text);
            CheckLayout(child);
        }
    }
    static void Snapshot(Form screen,string name){
        CheckLayout(screen);
        if(Environment.GetEnvironmentVariable("VEEDUPLEX_UI_PREVIEW")!="1")return;
        using(var bitmap=new Bitmap(screen.Width,screen.Height)){
            screen.DrawToBitmap(bitmap,new Rectangle(Point.Empty,screen.Size));
            bitmap.Save("build/installer-"+name+".png",System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    [STAThread] static int Main(){
        Application.EnableVisualStyles();
        foreach(bool dark in new[]{false,true})
        foreach(string locale in new[]{"pt-BR","en-US","es-ES"}){
            Thread.CurrentThread.CurrentUICulture=CultureInfo.GetCultureInfo(locale);
            foreach(int outcome in new[]{1602,0,3010,1603,-1}){
                int calls=0;
                using(var gate=new ManualResetEvent(false))
                using(var form=new Setup.InstallScreen("VeeDuplex 0.2.7 • Beta",@"C:\Users\Test\VeeDuplex Desktop",outcome!=1602,()=>{
                    Interlocked.Increment(ref calls);
                    if(!gate.WaitOne(5000)||outcome<0)throw new InvalidOperationException();
                    return outcome;
                },dark)){
                    if((form.BackColor.GetBrightness()<0.5f)!=dark)return 7;
                    string variant=locale+(dark?"-dark":"-light");
                    form.Opacity=0;
                    form.ShowInTaskbar=false;
                    form.Show();
                    foreach(var label in form.Controls.OfType<Label>()){
                        if(Math.Abs(label.ForeColor.GetBrightness()-form.BackColor.GetBrightness())<0.35f)return 8;
                    }
                    var path=form.Controls.OfType<GroupBox>().Single().Controls.OfType<TextBox>().Single();
                    if(path.SelectionLength!=0||!path.ReadOnly||!path.TabStop||String.IsNullOrEmpty(path.AccessibleName))return 9;
                    var buttons=form.Controls.OfType<Panel>().Single().Controls.OfType<Button>().ToArray();
                    var progress=form.Controls.OfType<ProgressBar>().Single();
                    if(progress.Visible||buttons.Length!=2||calls!=0)return 1;
                    if(outcome==1602)Snapshot(form,variant+"-install");
                    if(outcome==0)Snapshot(form,variant+"-update");
                    if(outcome==1602){
                        buttons[1].PerformClick();
                        if(!form.IsDisposed||calls!=0||form.Result!=1602)return 2;
                        continue;
                    }
                    buttons[0].PerformClick();
                    if(!progress.Visible||buttons.Any(b=>b.Visible))return 3;
                    if(outcome==0)Snapshot(form,variant+"-progress");
                    form.Close();
                    if(form.IsDisposed)return 4;
                    gate.Set();
                    var timer=System.Diagnostics.Stopwatch.StartNew();
                    while(progress.Visible&&timer.ElapsedMilliseconds<5000){Application.DoEvents();Thread.Sleep(5);}
                    if(progress.Visible||!buttons[0].Visible||buttons[1].Visible||form.Result!=(outcome<0?1603:outcome))return 5;
                    if(outcome>=0)Snapshot(form,variant+"-"+outcome);
                    buttons[0].PerformClick();
                    if(!form.IsDisposed||calls!=1)return 6;
                }
            }
            Console.WriteLine("PASS setup UI "+locale+" dark="+dark+" cancel, success, restart, error, exception");
        }
        return 0;
    }
}
