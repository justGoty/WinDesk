using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

[assembly: AssemblyTitle("WinDesk")]
[assembly: AssemblyDescription("WinDesk — выбор и установка утилит Windows")]
[assembly: AssemblyVersion("0.3.1.0")]
[assembly: AssemblyFileVersion("0.3.1.0")]
[assembly: AssemblyProduct("WinDesk")]

namespace WinDesk
{
    internal sealed class ProgramItem : INotifyPropertyChanged
    {
        public string id { get; set; }
        public string group { get; set; }
        public string name { get; set; }
        public string author { get; set; }
        public string url { get; set; }
        public string why { get; set; }
        public string note { get; set; }
        public string keywords { get; set; }
        public bool choice { get; set; }
        public bool Automatic { get { return !String.IsNullOrEmpty(id); } }
        public string Info { get { return Automatic ? id : "Установка вручную"; } }
        public string ActionLabel { get {return Automatic?"Сайт":"Вручную";} }
        public string Monogram { get {
            var n = new string(name.Where(c=>Char.IsUpper(c)||Char.IsDigit(c)).Take(2).ToArray());
            if(n.Length<2)n=name.Substring(0,Math.Min(2,name.Length));
            return n;
        } }
        public string Tint { get {
            switch(group) {
                case "desk":return "#3064CC";
                case "ai":return "#7152C6";
                case "files":return "#AB601B";
                case "dev":return "#224661";
                case "work":return "#087A6C";
                case "media":return "#9F4677";
                case "net":return "#08779E";
                default:return "#526784";
            }
        } }
        public string Details { get { return author + "\n" + note; } }
        private bool picked;
        public bool Picked {
            get { return picked; }
            set { if (picked==value) return; picked=value; Notify("Picked"); }
        }
        private string status;
        public string Status {
            get { return status ?? ""; }
            set { status=value; Notify("Status"); }
        }
        public bool Match(string query) {
            var text=String.Join(" ",new[]{name,why,note,keywords,id,author}).ToLowerInvariant().Replace('ё','е');
            return query.ToLowerInvariant().Replace('ё','е').Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries).All(text.Contains);
        }
        public event PropertyChangedEventHandler PropertyChanged;
        void Notify(string prop) {
            var h=PropertyChanged;
            if(h!=null)h(this,new PropertyChangedEventArgs(prop));
        }
    }

    internal sealed class Catalog
    {
        public Dictionary<string,string> groups { get; set; }
        public List<ProgramItem> items { get; set; }
        public static Stream Open(string name) {
            var stream=typeof(Catalog).Assembly.GetManifestResourceStream(name);
            if(stream==null)throw new IOException(name);
            return stream;
        }
        public static Catalog Load() {
            using(var r=new StreamReader(Open("catalog.json"),Encoding.UTF8)) {
                var db=new JavaScriptSerializer().Deserialize<Catalog>(r.ReadToEnd());
                var ids=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach(var a in db.items) {
                    if(!db.groups.ContainsKey(a.group) || !new Uri(a.url).Scheme.Equals("https"))
                        throw new InvalidDataException(a.name);
                    if(!a.Automatic) continue;
                    Engine.Args(a.id);
                    if(!ids.Add(a.id))throw new InvalidDataException(a.id);
                }
                return db;
            }
        }
    }

    internal enum Outcome { Installed, Present, Failed, Restart }
    internal sealed class Entry
    {
        public readonly Outcome State;
        public readonly string Text;
        public Entry(Outcome state, string text) { State=state; Text=text; }
    }

    internal static class Native
    {
        public static string Winget {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Microsoft\WindowsApps\winget.exe"); }
        }
        public static uint Run(string file, string arguments, out string output) {
            var info=new ProcessStartInfo {
                FileName=file, Arguments=arguments, UseShellExecute=false, CreateNoWindow=true,
                RedirectStandardOutput=true, RedirectStandardError=true, StandardOutputEncoding=Encoding.UTF8,
                StandardErrorEncoding=Encoding.UTF8, WorkingDirectory=Environment.SystemDirectory
            };
            using(var p=new Process {StartInfo=info}) {
                p.Start();
                var stdout=p.StandardOutput.ReadToEndAsync();
                var stderr=p.StandardError.ReadToEndAsync();
                // Do not race a live vendor installer by launching the next package on a timer.
                p.WaitForExit();
                output=stdout.GetAwaiter().GetResult().Trim();
                var warnings=stderr.GetAwaiter().GetResult().Trim();
                if (output.Length==0)output=warnings;
                return unchecked((uint)p.ExitCode);
            }
        }
        public static uint WingetRun(string args) {
            string unused;
            return Run(Winget,args,out unused);
        }
    }

    internal sealed class Engine
    {
        readonly Func<string,uint> run;
        public Engine(Func<string,uint> runner) { run=runner; }
        // This is the only package command builder. IDs come from compiled resources.
        internal static string Args(string id) {
            if(String.IsNullOrEmpty(id)||!Regex.IsMatch(id,@"\A[A-Za-z0-9][A-Za-z0-9_-]*(?:\.[A-Za-z0-9][A-Za-z0-9_-]*)+\z"))
                throw new ArgumentException("Недопустимый ID пакета.");
            return "install --id "+id+" --exact --source winget --no-upgrade --silent --disable-interactivity "+
                   "--accept-package-agreements --accept-source-agreements";
        }
        Entry Interpret(uint code,string id) {
            if (code==0) return new Entry(Outcome.Installed,"Установлено");
            if (code==0x8A150061u) return new Entry(Outcome.Present,"Уже установлено");
            if (code==0x8A15002Bu || code==0x8A15010Du || code==0x8A15010Eu) {
                if(run("list --id "+id+" --exact --source winget --disable-interactivity")==0)
                    return new Entry(Outcome.Present,"Уже установлено");
            }
            string hex=" · 0x"+code.ToString("X8");
            if(code==0x8A150109u || code==0x8A15010Au || code==0x8A15010Bu || code==3010u || code==1641u)
                return new Entry(Outcome.Restart,"Требуется перезагрузка"+hex);
            string label;
            switch(code) {
                case 0x8A150011u: label="Не совпала контрольная сумма"; break;
                case 0x8A15010Cu: case 1602u: case 1223u: label="Установка отменена"; break;
                case 0x8A150014u: case 0x8A150010u: label="Нет подходящего пакета"; break;
                case 0x8A150008u: case 0x8A150045u: label="Проверьте сеть и источник"; break;
                case 0x8A15006Du: case 0x8A150102u: label="Другая установка занята"; break;
                case 0x8A150019u: case 0x8A150056u: label="Недостаточно прав"; break;
                case 0x8A15002Bu: case 0x8A15010Du: case 0x8A15010Eu: label="Проверьте установленную версию"; break;
                default: label="Ошибка WinGet"; break;
            }
            return new Entry(Outcome.Failed,label+hex);
        }

        public List<Entry> Install(IEnumerable<ProgramItem> requested, bool consent, Func<bool> stopping,
                                   Action<ProgramItem,string> status) {
            var jobs=requested.ToList();
            if(jobs.Any()&&!consent) throw new ArgumentException("Подтвердите условия программ.");
            foreach(var item in jobs) Args(item.id);
            var results=new List<Entry>();
            foreach(var item in jobs.GroupBy(x=>x.id,StringComparer.OrdinalIgnoreCase).Select(g=>g.First())) {
                if(stopping())break;
                status(item,"Установка…");
                Entry result;
                try { result=Interpret(run(Args(item.id)),item.id); }
                catch(Win32Exception ex) {
                    result=new Entry(Outcome.Failed,"WinGet недоступен · "+ex.NativeErrorCode);
                    status(item,result.Text);results.Add(result);break;
                }
                results.Add(result);
                status(item,result.Text);
                if(result.State==Outcome.Restart)break;
            }
            return results;
        }
    }
}
