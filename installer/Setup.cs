using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.ComponentModel;
using System.Web.Script.Serialization;
using Microsoft.Win32;

namespace WinDesk
{
    internal static class Setup
    {
        const string Explorer=@"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced";
        const string Personal=@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
        static string Home {
            get {
                var path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WinDesk");
                Directory.CreateDirectory(path); return path;
            }
        }
        static string Backup(string suffix) {
            var dir=Path.Combine(Home,"Backups"); Directory.CreateDirectory(dir);
            return Path.Combine(dir,DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,8)+suffix);
        }

        [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
        static extern bool SystemParametersInfo(uint action,uint arg,string file,uint flags);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)]
        static extern IntPtr SendMessageTimeout(IntPtr receiver,uint message,IntPtr wp,string lp,uint flags,uint timeout,out IntPtr result);

        public static string RegLine(string name,object value) {
            if(value!=null && !(value is int)) throw new InvalidDataException("Параметр имеет нестандартный тип.");
            return "\""+name+"\"="+(value==null?"-":"dword:"+((int)value).ToString("x8"));
        }
        public static string Preferences(bool extensions,bool dark) {
            var todo=new List<KeyValuePair<string,string>>();
            var backup=new StringBuilder("Windows Registry Editor Version 5.00\r\n");
            Action<string,string> add=(key,name)=>{
                object old=Registry.GetValue("HKEY_CURRENT_USER\\"+key,name,null);
                if(old is int && (int)old==0) return;
                backup.Append("\r\n[HKEY_CURRENT_USER\\"+key+"]\r\n"+RegLine(name,old)+"\r\n");
                todo.Add(new KeyValuePair<string,string>(key,name));
            };
            if(extensions)add(Explorer,"HideFileExt");
            if(dark){add(Personal,"AppsUseLightTheme");add(Personal,"SystemUsesLightTheme");}
            if(todo.Count==0)return "Настройки Windows уже совпадают";
            string file=Backup("-Windows.reg");
            File.WriteAllText(file,backup.ToString(),Encoding.Unicode);
            foreach(var pair in todo) Registry.SetValue("HKEY_CURRENT_USER\\"+pair.Key,pair.Value,0,RegistryValueKind.DWord);
            IntPtr reply;
            SendMessageTimeout(new IntPtr(0xffff),0x1a,IntPtr.Zero,dark?"ImmersiveColorSet":"ShellState",2,300,out reply);
            return "Параметры Windows изменены. Копия — "+file;
        }
        public static string Wallpaper(string theme) {
            if(!new[]{"sunset","mist","night"}.Contains(theme))throw new ArgumentException("Неизвестный фон.");
            var dest=Path.Combine(Home,theme+".png");
            using(var src=Catalog.Open(theme+".png"))
            using(var file=new FileStream(dest,FileMode.Create,FileAccess.Write,FileShare.None))src.CopyTo(file);
            if(!SystemParametersInfo(0x0014,0,dest,3))throw new Win32Exception(Marshal.GetLastWin32Error());
            return "Обои установлены. Изменить их можно в разделе «Персонализация».";
        }

        static void NewText(string dir,string name,string text) {
            var file=Path.Combine(dir,name);
            if(File.Exists(file))return;
            using(var stream=new FileStream(file,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            using(var writer=new StreamWriter(stream,new UTF8Encoding(false)))writer.Write(text);
        }
        public static string Workspace(string documents) {
            if(String.IsNullOrEmpty(documents))throw new DirectoryNotFoundException("Папка документов недоступна.");
            string work=Path.Combine(documents,"WinDesk","Playground");
            Directory.CreateDirectory(work);
            NewText(work,"WinDesk.code-workspace",@"{
  ""folders"": [{ ""path"": ""."" }],
  ""settings"": {
    ""editor.tabSize"": 4,
    ""editor.insertSpaces"": true,
    ""editor.minimap.enabled"": false,
    ""files.trimTrailingWhitespace"": true,
    ""files.insertFinalNewline"": true,
    ""[javascript]"": { ""editor.tabSize"": 2 },
    ""[typescript]"": { ""editor.tabSize"": 2 },
    ""[json]"": { ""editor.tabSize"": 2 }
  },
  ""extensions"": { ""recommendations"": [""ms-python.python"", ""charliermarsh.ruff""] }
}
");
            NewText(work,"hello.py","print('Hello from WinDesk!')\n");
            NewText(work,"hello.js","console.log('Hello from WinDesk!')\n");
            NewText(work,".gitignore",".venv/\nnode_modules/\n__pycache__/\n.env\n.env.*\n");
            NewText(work,"README.md","# WinDesk Playground\n\nОткройте WinDesk.code-workspace в Visual Studio Code. Параметры редактора действуют только для этой папки.\n\nС Python можно выполнить python hello.py, с Node.js — node hello.js. Если команда ещё не видна, откройте новый терминал.\n\nУстановка локальной модели выполняется отдельно. Никогда не вставляйте секреты или ключи в исходные файлы.\n");
            return Path.Combine(work,"WinDesk.code-workspace");
        }

        static string FindCli() {
            foreach(var p in Process.GetProcessesByName("pecofence")) {
                using(p) {
                    try {
                        var cli=Path.Combine(Path.GetDirectoryName(p.MainModule.FileName),"pecofence-cli.exe");
                        if(File.Exists(cli))return cli;
                    } catch(Win32Exception){} catch(InvalidOperationException){}
                }
            }
            return null;
        }
        static string Fence(string cli,string args) {
            string output;
            uint code=Native.Run(cli,args+" --ascii",out output);
            if(code!=0)throw new IOException("PecoFence вернул "+code+". Проверьте первый запуск и повторите настройку.");
            return output;
        }
        // WinGet can put the portable package directory on PATH instead of creating aliases.
        // Look only in the two built-in locations, even before a fresh terminal can see PATH.
        internal static string InstalledFence(IEnumerable<string> roots) {
            foreach(var root in roots) {
                if(String.IsNullOrEmpty(root)||!Path.IsPathRooted(root)) continue;
                foreach(var subdir in new[]{@"Microsoft\WinGet\Links",
                    @"Microsoft\WinGet\Packages\DayuanJiang.PecoFence_Microsoft.Winget.Source_8wekyb3d8bbwe"}) {
                    var dir=Path.Combine(root,subdir);
                    var path=Path.Combine(dir,"pecofence.exe");
                    if(File.Exists(path)&&File.Exists(Path.Combine(dir,"pecofence-cli.exe")))return path;
                }
            }
            return null;
        }
        public static string Tiles() {
            var cli=FindCli();
            if(cli==null && Process.GetProcessesByName("pecofence").Length==0) {
                var path=InstalledFence(new[]{Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)});
                if(path!=null) {
                    using(Process.Start(new ProcessStartInfo(path){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(path)})){}
                    for(int i=0;i<35 && cli==null;i++){System.Threading.Thread.Sleep(400);cli=FindCli();}
                }
            }
            if(cli==null)throw new IOException("Откройте PecoFence, завершите первый запуск и повторите настройку групп.");
            return PlanGroups(args=>Fence(cli,args),()=>Backup("-Peco.json"));
        }
        public static string PlanGroups(Func<string,string> run,Func<string> newFile) {
            var js=new JavaScriptSerializer {MaxJsonLength=16*1024*1024};
            var list=js.Deserialize<List<Dictionary<string,object>>>(run("fence list --fields id,title"));
            if(list==null || list.Any(i=>i==null || !i.ContainsKey("id") || i["id"]==null ||
               !i.ContainsKey("title") || !(i["title"] is string)))throw new InvalidDataException("Неизвестный формат групп PecoFence.");
            var missing=new[]{"Работа","Проекты"}.Where(n=>!list.Any(i=>String.Equals((i["title"] as string).Trim(),n,StringComparison.OrdinalIgnoreCase))).ToList();
            if(!missing.Any())return "Группы PecoFence уже существуют";
            var file=newFile();
            run("config export \""+file+"\"");
            if(!File.Exists(file) || (js.Deserialize<Dictionary<string,object>>(File.ReadAllText(file))??new Dictionary<string,object>()).Count==0)
                throw new InvalidDataException("Не удалось проверить копию настроек PecoFence.");
            foreach(var name in missing)run("fence create --title \""+name+"\"");
            return "Группы добавлены. Копия — "+file;
        }
    }
}
