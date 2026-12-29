using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Markup;
using System.Threading;
using System.Threading.Tasks;

namespace WinDesk
{
    internal sealed class Desktop
    {
        public Window Window {get; private set;}
        public bool Running {get; private set;}
        public int TestCalls {get; private set;}
        readonly Catalog db;
        readonly bool simulation;
        volatile bool cancelled;
        bool updating, completed;
        readonly string[] backgrounds={null,"sunset","mist","night"};
        readonly List<KeyValuePair<string,string>> groups;
        T Get<T>(string name) where T:class {return (T)Window.FindName(name);}
        Button Btn(string name) {return Get<Button>(name);}
        CheckBox Box(string name) {return Get<CheckBox>(name);}
        TextBlock Label(string name) {return Get<TextBlock>(name);}
        ListBox Programs {get {return Get<ListBox>("Programs");}}
        ComboBox Category {get {return Get<ComboBox>("Category");}}
        ComboBox Wall {get {return Get<ComboBox>("Wall");}}
        bool On(string name){return Box(name).IsChecked==true;}
        bool WingetAvailable {get {return simulation||System.IO.File.Exists(Native.Winget);}}
        void Log(string message) {
            var log=Get<TextBox>("Log");
            log.AppendText(DateTime.Now.ToString("HH:mm:ss")+"   "+message+Environment.NewLine);
            log.ScrollToEnd();
        }

        public Desktop(Catalog catalog,bool simulate) {
            db=catalog;simulation=simulate;
            using(var xaml=Catalog.Open("Main.xaml"))Window=(Window)XamlReader.Load(xaml);
            var usable=SystemParameters.WorkArea;
            Window.Width=Math.Min(Window.Width,usable.Width);
            Window.Height=Math.Min(Window.Height,usable.Height);
            groups=db.groups.ToList();
            Category.Items.Add("Все категории");
            foreach(var pair in groups)Category.Items.Add(pair.Value);
            Category.SelectedIndex=0;
            Category.SelectionChanged+=(s,e)=>{if(!updating)Box("OnlySelected").IsChecked=false;Filter();};
            Get<TextBox>("Find").TextChanged+=(s,e)=>{if(!updating)Box("OnlySelected").IsChecked=false;Filter();};
            Box("OnlySelected").Click+=(s,e)=>Filter();
            foreach(var a in db.items)a.PropertyChanged+=(s,e)=>{
                if(e.PropertyName=="Picked"&&!updating&&!Running) {
                    if(a.id=="DayuanJiang.PecoFence"&&!a.Picked)Box("Tiles").IsChecked=false;
                    Changed();
                    if(On("OnlySelected"))Window.Dispatcher.BeginInvoke(new Action(Filter));
                }
            };
            foreach(string name in new[]{"Extensions","Dark","Workspace","Tiles"})
                Box(name).Click+=(s,e)=>Changed();
            Box("Tiles").Click+=(s,e)=>{
                if(On("Tiles"))Add("DayuanJiang.PecoFence");
            };
            Btn("Import").Click+=(s,e)=>{
                var dialog=new Microsoft.Win32.OpenFileDialog{
                    Title="Открыть список WinDesk",Filter="Список WinDesk (*.txt)|*.txt",CheckFileExists=true
                };
                try {if(dialog.ShowDialog(Window)==true) Import(dialog.FileName);}
                catch(Exception ex){Show("Не удалось открыть список. См. журнал.");Log(ex.Message);}
            };
            Box("Agree").Checked+=(s,e)=>Refresh();
            Box("Agree").Unchecked+=(s,e)=>Refresh();
            Wall.SelectionChanged+=(s,e)=>{PreviewImage();Changed();};
            Btn("BasePreset").Click+=(s,e)=>Add("7zip.7zip","voidtools.Everything","Microsoft.PowerToys","LocalSend.LocalSend");
            Btn("WorkPreset").Click+=(s,e)=>Add("TheDocumentFoundation.LibreOffice","SumatraPDF.SumatraPDF","Cyanfish.NAPS2","PDFsam.PDFsam");
            Btn("DevPreset").Click+=(s,e)=>Add("Git.Git","Microsoft.VisualStudioCode","Microsoft.WindowsTerminal","GitHub.cli","OpenJS.NodeJS.LTS","astral-sh.uv");
            Btn("AiPreset").Click+=(s,e)=>Add("Ollama.Ollama","astral-sh.uv","OpenAI.Codex","OpenAI.ChatGPT");
            Btn("PlayPreset").Click+=(s,e)=>Add("Playnite.Playnite","CXWorld.CapFrameX","OBSProject.OBSStudio");
            Btn("Clear").Click+=(s,e)=>{
                updating=true;
                foreach(var a in db.items){a.Picked=false;a.Status="";}
                foreach(var key in new[]{"Extensions","Dark","Workspace","Tiles","OnlySelected","Agree"}) Box(key).IsChecked=false;
                Category.SelectedIndex=0;Wall.SelectedIndex=0;Get<TextBox>("Find").Text="";
                updating=false;Changed();Filter();
            };
            Btn("Help").Click+=(s,e)=>Open("https://github.com/justGoty/WinDesk/blob/main/SETUP.md");
            Btn("History").Click+=(s,e)=>Get<Border>("LogView").Visibility=Visibility.Visible;
            Btn("Back").Click+=(s,e)=>Get<Border>("LogView").Visibility=Visibility.Collapsed;
            Programs.AddHandler(Button.ClickEvent,new RoutedEventHandler((s,e)=>{
                var button=e.OriginalSource as Button;
                if(button!=null && button.Tag is string)Open((string)button.Tag);
            }));
            Btn("Install").Click+=async (s,e)=>{
                if(Running){Stop();return;}
                try{await Start();}
                catch(Exception ex){Show("Ошибка. Откройте журнал.");Log(ex.Message);}
                finally{
                    Running=false;Lock(false);completed=true;
                    Box("Agree").IsChecked=false;
                    Refresh();
                }
            };
            Window.Closing+=(s,e)=>{if(Running){e.Cancel=true;Stop();}};
            Label("SourceStatus").Text=WingetAvailable?"Источник · WinGet":"WinGet недоступен";
            Log("WinDesk 0.3.1. Список приложений встроен в программу. Установка только после вашего выбора.");
            if(!WingetAvailable)Log("Проверьте «Установщик приложений» Microsoft и псевдоним winget.exe.");
            Filter();Refresh();
        }

        void Open(string url) {
            Uri uri;
            if(simulation||!Uri.TryCreate(url,UriKind.Absolute,out uri)||uri.Scheme!="https")return;
            try { Process.Start(new ProcessStartInfo(uri.AbsoluteUri){UseShellExecute=true}); }
            catch(Exception e){Show("Не удалось открыть ссылку. См. журнал.");Log(url+"  "+e.Message);}
        }
        internal void Import(string path) {
            if(Running)return;
            var links=new HashSet<string>(StringComparer.Ordinal);
            using(var file=System.IO.File.OpenRead(path)) {
                if(file.Length>512*1024)throw new System.IO.InvalidDataException("Список должен быть не больше 512 КБ.");
                using(var reader=new System.IO.StreamReader(file,System.Text.Encoding.UTF8)) {
                    string line;
                    while((line=reader.ReadLine())!=null)links.Add(line.Trim());
                }
            }
            var matches=db.items.Where(i=>links.Contains(i.url)).ToList();
            var ids=matches.Where(i=>i.Automatic).Select(i=>i.id).ToArray();
            int add=matches.Count(i=>i.Automatic&&!i.Picked);
            if(ids.Length>0)Add(ids);
            var text="Совпадений в каталоге "+matches.Count+", добавлено "+add+".";
            var manual=matches.Where(i=>!i.Automatic).Select(i=>i.name).ToArray();
            if(manual.Length>0)text+=" Вручную — "+String.Join(", ",manual)+".";
            Show(text);Log(text);
        }
        void Add(params string[] ids) {
            updating=true;
            foreach(var a in db.items)if(ids.Contains(a.id))a.Picked=true;
            Category.SelectedIndex=0;Get<TextBox>("Find").Text="";
            Box("OnlySelected").IsChecked=true;
            updating=false;Changed();Filter();
        }
        void PreviewImage() {
            var target=Get<Border>("Landscape");
            if(Wall.SelectedIndex<=0){target.Visibility=Visibility.Collapsed;return;}
            using(var stream=Catalog.Open(backgrounds[Wall.SelectedIndex]+".png")) {
                var image=new BitmapImage();
                image.BeginInit();image.StreamSource=stream;image.DecodePixelWidth=520;
                image.CacheOption=BitmapCacheOption.OnLoad;image.EndInit();
                target.Background=new ImageBrush(image){Stretch=Stretch.UniformToFill};
                target.Visibility=Visibility.Visible;
            }
        }
        void Filter() {
            if(updating)return;
            var query=Get<TextBox>("Find").Text.Trim();
            Label("Watermark").Visibility=query==""?Visibility.Visible:Visibility.Collapsed;
            var category=Category.SelectedIndex<=0?null:groups[Category.SelectedIndex-1].Key;
            var items=db.items.Where(i=>(category==null||i.group==category)&&(!On("OnlySelected")||i.Picked)&&i.Match(query)).ToList();
            var exact=items.FirstOrDefault(i=>i.name.Equals(query,StringComparison.OrdinalIgnoreCase));
            if(exact!=null)items=new List<ProgramItem>{exact};
            Programs.ItemsSource=items;
            if(items.Count!=0)Programs.ScrollIntoView(items.First());
            Label("Found").Text=items.Count+" из "+db.items.Count;
            Label("Empty").Text=On("OnlySelected")?"Снимите «Только выбранные», чтобы увидеть каталог.":"Нет подходящих программ";
            Label("Empty").Visibility=items.Count>0?Visibility.Collapsed:Visibility.Visible;
        }
        void Changed() {
            if(updating||Running)return;
            completed=false;
            Box("Agree").IsChecked=false;
            Get<ProgressBar>("Progress").Visibility=Visibility.Collapsed;
            Refresh();
        }
        void Show(string msg){Label("Message").Text=msg;Label("Message").ToolTip=msg;}
        void Refresh() {
            if(updating||Running)return;
            var pick=db.items.Where(i=>i.Picked).ToList();
            var settings=On("Dark")||On("Extensions")||On("Workspace")||On("Tiles")||Wall.SelectedIndex>0;
            bool need=pick.Any();
            string names=String.Join(", ",pick.Select(i=>i.name));
            Label("YourSet").Text="Выбрано  "+pick.Count;
            Label("Summary").Text=need?names:"Отметьте программы слева или добавьте готовый набор.";
            Label("Summary").ToolTip=need?String.Join("\n",pick.Select(i=>i.name)):null;
            Label("TileNote").Visibility=On("Tiles")?Visibility.Visible:Visibility.Collapsed;
            Box("Agree").Visibility=need?Visibility.Visible:Visibility.Collapsed;
            Btn("Install").Content=need?"Установить и настроить":"Применить настройки";
            Btn("Install").IsEnabled=need?(WingetAvailable&&On("Agree")):settings;
            if(!completed) {
                if(need&&!WingetAvailable)Show("Установите «Установщик приложений» Microsoft с WinGet. См. инструкцию.");
                else if(pick.Any(i=>i.group=="ai"))Show("ИИ · модели выбираются отдельно. Вход в сервисы и объём загрузки зависят от программы.");
                else if(need)Show("Установленные версии пропускаются. Windows может запросить права администратора.");
                else Show(settings?"Изменятся только отмеченные параметры.":"Установка начнётся только после вашего подтверждения.");
            }
        }
        void Lock(bool busy) {
            foreach(var name in new[]{"Presets","Import","Clear","Tweaks","Programs","Agree"})Get<UIElement>(name).IsEnabled=!busy;
        }
        void Stop(){
            cancelled=true;Btn("Install").IsEnabled=false;
            Show("Остановка после текущей операции. Дождитесь завершения установщика.");
        }
        async Task Start() {
            if(Running)return;
            var queue=db.items.Where(i=>i.Picked).ToList();
            bool permit=On("Agree"), ext=On("Extensions"), dark=On("Dark");
            if(queue.Count>0 && (!permit||!WingetAvailable))throw new InvalidOperationException("Проверьте WinGet и подтверждение условий.");
            var settings=new List<KeyValuePair<string,Func<string>>>();
            if(ext||dark)settings.Add(new KeyValuePair<string,Func<string>>("Параметры Windows",()=>Setup.Preferences(ext,dark)));
            var wall=backgrounds[Wall.SelectedIndex];
            if(wall!=null)settings.Add(new KeyValuePair<string,Func<string>>("Обои",()=>Setup.Wallpaper(wall)));
            if(On("Workspace"))settings.Add(new KeyValuePair<string,Func<string>>("Папка проекта",()=>Setup.Workspace(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments))));
            if(On("Tiles"))settings.Add(new KeyValuePair<string,Func<string>>("PecoFence",Setup.Tiles));
            Running=true;cancelled=false;Lock(true);
            Btn("Install").Content="Остановить после текущей";
            var bar=Get<ProgressBar>("Progress");
            bar.Value=0;bar.Maximum=queue.Count+settings.Count;bar.Visibility=Visibility.Visible;
            foreach(var a in queue)a.Status="В очереди";
            Log("Начало. Программ — "+queue.Count+", действий настройки — "+settings.Count+".");
            Func<string,uint> runner=Native.WingetRun;
            if(simulation)runner=delegate(string args){TestCalls++;return 0;};
            var engine=new Engine(runner);
            var results=await Task.Run(()=>engine.Install(queue,permit,()=>cancelled,(item,text)=>{
                Window.Dispatcher.Invoke(new Action(()=>{
                    item.Status=text;
                    if(text=="Установка…") {
                        Show(item.name+" · "+((int)bar.Value+1)+" из "+(int)bar.Maximum+". Ожидание WinGet…");
                        if(Programs.Items.Contains(item))Programs.ScrollIntoView(item);
                    } else bar.Value++;
                    Log(item.name+" — "+text);
                }));
            }));
            foreach(var a in queue.Where(i=>i.Status=="В очереди"))a.Status="Не запущено";
            bool restart=results.Any(r=>r.State==Outcome.Restart);
            int errors=results.Count(r=>r.State==Outcome.Failed), done=0;
            if(!restart && results.Count==queue.Count) {
                foreach(var option in settings) {
                    if(cancelled)break;
                    Show("Настройка · "+option.Key);
                    try {
                        var message=simulation?"Проверка":await Task.Run(option.Value);
                        Log(option.Key+" — "+message);done++;
                    } catch(Exception e) { errors++;Log(option.Key+" — "+e.Message); }
                    bar.Value++;
                }
            }
            string prefix=restart?"Нужна перезагрузка. ":cancelled?"Остановлено. ":"";
            string summary=prefix+"Установлено "+results.Count(i=>i.State==Outcome.Installed)+
                ", уже есть "+results.Count(i=>i.State==Outcome.Present)+", настроек "+done+
                ", ошибок "+errors+". См. журнал.";
            Show(summary);Log(summary);
        }
        [STAThread] public static void Main() {
            try {
                using(var guard=new Mutex(false,@"Local\WinDesk.Desktop.Setup")) {
                    if(!guard.WaitOne(0)){ MessageBox.Show("Окно WinDesk уже открыто.","WinDesk"); return; }
                    try {
                        var application=new Application();
                        var desk=new Desktop(Catalog.Load(),false);
                        application.Run(desk.Window);
                    } finally {guard.ReleaseMutex();}
                }
            } catch(Exception e) {MessageBox.Show(e.GetBaseException().Message,"WinDesk",MessageBoxButton.OK,MessageBoxImage.Error);}
        }
    }
}
