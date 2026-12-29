using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using WinDesk;

internal static class Checks
{
    static int total;
    static void Check(bool success, string description) {
        if (!success) throw new Exception("FAIL: "+description);
        total++;
    }
    static void Reject(Action fn) {
        try { fn(); } catch(ArgumentException) { total++; return; }
        throw new Exception("Expected rejected input");
    }
    [STAThread] public static int Main(string[] args) {
        try { Run(args[0]); Console.WriteLine("Passed {0} installer checks",total); return 0; }
        catch(Exception ex) { Console.Error.WriteLine(ex.ToString()); return 1; }
    }
    static T Child<T>(DependencyObject obj) where T:DependencyObject {
        if(obj==null || obj is T)return obj as T;
        for(int i=0;i<VisualTreeHelper.GetChildrenCount(obj);i++){
            var hit=Child<T>(VisualTreeHelper.GetChild(obj,i));
            if(hit!=null)return hit;
        }
        return null;
    }
    static void Run(string path) {
        var db = Catalog.Load();
        Check(db.items.Count >= 78,"AI and developer apps included");
        Check(db.items.Count(a=>a.Automatic)==75,"reviewed package count");
        Check(db.items.Where(a=>!a.Automatic).All(a=>new[]{"uBlock Origin","RustyFiles","FreeFileSync"}.Contains(a.name)),"manual list");
        Check(db.items.Select(x=>x.name).Distinct().Count()==db.items.Count,"unique");
        var git=db.items.Single(a=>a.id=="Git.Git");
        var ai=db.items.Single(a=>a.id=="Ollama.Ollama");
        var pdf=db.items.Single(a=>a.id=="Cyanfish.NAPS2");
        Check(ai.group=="ai","AI group");
        Check(!db.items.Any(i=>i.Picked),"start empty");
        Reject(()=>Engine.Args("Git.Git --force"));
        Reject(()=>Engine.Args(" -i"));
        Reject(()=>Engine.Args(""));
        string cmd=Engine.Args("Git.Git");
        Check(cmd.Contains("--id Git.Git --exact --source winget") && cmd.Contains("--no-upgrade") &&
            cmd.Contains("--silent") && cmd.Contains("--disable-interactivity") &&
            !cmd.Contains("--force") && !cmd.Contains("--allow-reboot"),"exact, silent, no upgrades/reboot");
        var called=new List<string>();
        var fake=new Engine((a)=>{called.Add(a);return 0;});
        Reject(()=>fake.Install(new[]{db.items.First(i=>!i.Automatic)},true,()=>false,(a,s)=>{}));
        Reject(()=>fake.Install(new[]{git},false,()=>false,(a,s)=>{}));
        Check(!called.Any(),"no request without consent or for manual choices");
        var results=fake.Install(new[]{git,git,ai},true,()=>false,(a,s)=>{});
        Check(results.Count==2 && called.Count==2 && called[0]==cmd && called[1].Contains(ai.id),"deduplication and selection");
        called.Clear();
        var codes=new Queue<uint>(new uint[]{0x8A150061u,0x8A150011u,0});
        var mixed=new Engine(a=>{called.Add(a);return codes.Dequeue();});
        results=mixed.Install(new[]{git,ai,pdf},true,()=>false,(a,s)=>{});
        Check(results[0].State==Outcome.Present && results[1].State==Outcome.Failed && results[2].State==Outcome.Installed,"skip and continue");
        Check(results[1].Text.Contains("8A150011"),"retain error");
        called.Clear();
        results=new Engine(a=>{called.Add(a);return a.StartsWith("list ")?0u:0x8A15002Bu;}).Install(new[]{git},true,()=>false,(a,s)=>{});
        Check(called.Count==2 && called[1].StartsWith("list ") && results[0].State==Outcome.Present,"ambiguous status verified");
        results=new Engine(a=>0x8A15002Bu).Install(new[]{git},true,()=>false,(a,s)=>{});
        Check(results[0].State==Outcome.Failed,"list failure never counted installed");
        called.Clear();
        results=fake.Install(new[]{git,ai},true,()=>called.Count>0,(a,s)=>{});
        Check(results.Count==1 && called.Count==1,"stop after current");
        results=new Engine(a=>0x8A150109u).Install(new[]{git,ai},true,()=>false,(a,s)=>{});
        Check(results.Count==1 && results[0].State==Outcome.Restart,"pause on reboot request");
        var tmp = Path.Combine(path,"test-"+Guid.NewGuid().ToString("N"));
        var portable=Path.Combine(tmp,@"Microsoft\WinGet\Packages\DayuanJiang.PecoFence_Microsoft.Winget.Source_8wekyb3d8bbwe");
        var alias=Path.Combine(tmp,@"Microsoft\WinGet\Links");
        var exe=Path.Combine(portable,"pecofence.exe");
        Directory.CreateDirectory(portable);
        Directory.CreateDirectory(alias);
        Check(Setup.InstalledFence(new[]{tmp})==null,"no absent executable");
        File.WriteAllBytes(exe,new byte[0]);
        Check(Setup.InstalledFence(new[]{tmp})==null,"missing adjacent CLI");
        File.WriteAllBytes(Path.Combine(portable,"pecofence-cli.exe"),new byte[0]);
        Check(Setup.InstalledFence(new[]{tmp})==exe,"WinGet package folder without Links");
        var link=Path.Combine(alias,"pecofence.exe");
        File.WriteAllBytes(link,new byte[0]);
        File.WriteAllBytes(Path.Combine(alias,"pecofence-cli.exe"),new byte[0]);
        Check(Setup.InstalledFence(new[]{tmp})==link,"WinGet alias priority");
        var project=Setup.Workspace(tmp);
        Check(File.Exists(project) && File.ReadAllText(project).Contains("editor.tabSize"),"create workspace");
        File.WriteAllText(project,"keep");
        Setup.Workspace(tmp);
        Check(File.ReadAllText(project)=="keep","existing workspace untouched");
        Check(Setup.RegLine("A",null)=="\"A\"=-" && Setup.RegLine("A",1)=="\"A\"=dword:00000001","restore values");
        try{Setup.RegLine("A","bad");throw new Exception("Unexpected registry type accepted");}
        catch(InvalidDataException){total++;}
        called.Clear();
        var copy=Path.Combine(tmp,"backup.json");
        Setup.PlanGroups(line=>{
            called.Add(line);
            if(line.StartsWith("config export"))File.WriteAllText(copy,"{\"version\":1}");
            return "[{\"id\":1,\"title\":\" работа \"}]";
        },()=>copy);
        Check(called.Count==3 && called[1].StartsWith("config export") && called.Last()=="fence create --title \"Проекты\"","backup before creating missing group");
        called.Clear();
        Setup.PlanGroups(line=>{called.Add(line);return "[{\"id\":1,\"title\":\"Работа\"},{\"id\":2,\"title\":\"Проекты\"}]";},()=>copy);
        Check(called.Count==1,"do not duplicate groups or touch configuration");
        called.Clear();
        try {Setup.PlanGroups(line=>{called.Add(line);return "[]";},()=>copy+".missing");throw new Exception("No backup");}
        catch(InvalidDataException) {Check(called.Count==2 && !called.Any(x=>x.StartsWith("fence create")),"failure before creation");}
        if(File.Exists(Native.Winget)) {
            string ver;
            Check(Native.Run(Native.Winget,"--version",out ver)==0 && ver.Contains("."),"native winget version");
        }
        var txt=Path.Combine(tmp,"list.txt");
        File.WriteAllLines(txt,new[]{git.url,"run "+pdf.url,ai.url+"?new",git.url,"winget install abc.xyz",db.items.First(i=>!i.Automatic).url},Encoding.UTF8);
        var app=new Application { ShutdownMode=ShutdownMode.OnExplicitShutdown };
        System.Threading.SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(Dispatcher.CurrentDispatcher));
        var desk=new Desktop(db,true);
        var win=desk.Window;
        win.ShowActivated=false;win.ShowInTaskbar=false;win.Opacity=0;
        win.Show();
        desk.Import(txt);
        Check(git.Picked && db.items.Count(i=>i.Picked)==1 && !desk.Running && desk.TestCalls==0,"import exact known links only, no execution");
        win.UpdateLayout();
        var tick=Child<CheckBox>(((ListBox)win.FindName("Programs")).ItemContainerGenerator.ContainerFromIndex(0));
        Check(tick!=null && tick.IsChecked==true,"import reflects in UI");
        tick.IsChecked=false;
        Check(!git.Picked,"row checkbox changes queue");
        ((Button)win.FindName("Clear")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        var tiles=(CheckBox)win.FindName("Tiles");
        tiles.IsChecked=true;tiles.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));
        var peco=db.items.Single(i=>i.id=="DayuanJiang.PecoFence");
        Check(peco.Picked,"groups select required package");
        peco.Picked=false;
        Check(tiles.IsChecked==false,"manual deselection respected");
        foreach(var preset in new[]{new {name="BasePreset",n=4},new {name="WorkPreset",n=4},new {name="PlayPreset",n=3}}){
            ((Button)win.FindName(preset.name)).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Check(db.items.Count(i=>i.Picked)==preset.n,preset.name);
            ((Button)win.FindName("Clear")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }
        var aiPreset=(Button)win.FindName("AiPreset");
        aiPreset.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Check(ai.Picked && db.items.Any(i=>i.Picked&&i.id=="astral-sh.uv")&&!git.Picked,"AI preset");
        Check(new HashSet<string>(db.items.Where(i=>i.Picked).Select(i=>i.id)).SetEquals(
            new[]{"OpenAI.ChatGPT","OpenAI.Codex","Ollama.Ollama","astral-sh.uv"}),"AI packages");
        Check(!((Button)win.FindName("Install")).IsEnabled,"user acceptance required");
        ((CheckBox)win.FindName("Agree")).IsChecked=true;
        Check(((Button)win.FindName("Install")).IsEnabled,"ready after acceptance");
        ((Button)win.FindName("DevPreset")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Check(!((Button)win.FindName("Install")).IsEnabled && db.items.Count(i=>i.Picked)==9,"combined sets reset consent and deduplicate");
        ((TextBox)win.FindName("Find")).Text="naps2";
        Check(((ListBox)win.FindName("Programs")).Items.Count==1 && ai.Picked,"selection persists");
        ((Button)win.FindName("Clear")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Check(!db.items.Any(i=>i.Picked),"reset");
        ((Button)win.FindName("DevPreset")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Check(git.Picked && db.items.Any(i=>i.Picked&&i.id=="Microsoft.VisualStudioCode"),"dev preset");
        ((TextBox)win.FindName("Find")).Text="";
        foreach (var size in new[]{new Size(1120,760),new Size(880,600)}) {
            win.Width=size.Width; win.Height=size.Height;
            win.UpdateLayout(); win.Dispatcher.Invoke(new Action(delegate{}),DispatcherPriority.ApplicationIdle);
            var view=(FrameworkElement)win.Content;
            Check(view.ActualWidth>780 && ((Button)win.FindName("Install")).ActualHeight>=36,"window size");
            var frame=new RenderTargetBitmap((int)view.ActualWidth,(int)view.ActualHeight,96,96,PixelFormats.Pbgra32);
            frame.Render(view);
            var png = new PngBitmapEncoder(); png.Frames.Add(BitmapFrame.Create(frame));
            using(var output=File.Create(Path.Combine(path,"window-"+size.Width+".png"))) png.Save(output);
        }
        ((CheckBox)win.FindName("Agree")).IsChecked=true;
        ((Button)win.FindName("Install")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        var end=DateTime.UtcNow.AddSeconds(5);
        while(desk.Running && DateTime.UtcNow<end) {
            win.Dispatcher.Invoke(new Action(delegate{}),DispatcherPriority.ApplicationIdle);
            System.Threading.Thread.Sleep(10);
        }
        Check(!desk.Running && desk.TestCalls==db.items.Count(i=>i.Picked),"dry UI reaches queue, no real installs");
        Check(((TextBox)win.FindName("Log")).Text.Contains("ошибок 0"),"UI returns from worker without errors");
        Check(((ProgressBar)win.FindName("Progress")).Value==desk.TestCalls,"progress covers all jobs");
        ((Button)win.FindName("Clear")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        var wall=(ComboBox)win.FindName("Wall");
        for(int i=1;i<=3;i++){
            wall.SelectedIndex=i;
            Check(((Border)win.FindName("Landscape")).Background!=null && ((Button)win.FindName("Install")).IsEnabled,"embedded wallpaper preview");
        }
        wall.SelectedIndex=0;
        Check(!((Button)win.FindName("Install")).IsEnabled,"empty plan cannot run");
        win.Close(); app.Shutdown();
    }
}
