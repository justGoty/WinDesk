"""Refresh the static catalog and embedded offline data. Python 3.9+, stdlib only."""
from pathlib import Path
import json
import re
import sys
from urllib.parse import urlparse

ROOT = Path(__file__).resolve().parents[1]
def read(name):
    return (ROOT / name).read_text(encoding="utf-8-sig")

def write(name, text):
    if "--check" in sys.argv:
        if not (ROOT/name).exists() or read(name) != text:
            raise SystemExit(f"Out of date: {name}")
    else:
        with (ROOT/name).open("w", encoding="utf-8", newline="\n") as out:
            out.write(text)

def data(obj):
    return json.dumps(obj, ensure_ascii=False, separators=(",",":")).replace("<",r"\u003c")

db = json.loads(read("catalog.json"))
profiles = json.loads(read("profiles.json"))
items, groups = db["items"], db["groups"]
if len({x["name"].casefold() for x in items}) != len(items):
    raise ValueError("Duplicate program")
packages=set()
urls=set()
for item in items:
    wid=item.get("id")
    if wid is not None:
        if not re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9_-]*(?:\.[A-Za-z0-9][A-Za-z0-9_-]*)+",wid) or wid.casefold() in packages:
            raise ValueError(f"Bad or duplicate WinGet ID: {wid}")
        packages.add(wid.casefold())
    if item["url"] in urls:
        raise ValueError("Duplicate import URL: "+item["url"])
    urls.add(item["url"])
    if item["group"] not in groups or not isinstance(item["choice"], bool):
        raise ValueError(item["name"])
    for key in ("name", "author", "why", "note"):
        if not item[key] or re.search(r"[<>|\r\n]",item[key]):
            raise ValueError((item["name"],key))
    for url in (item["url"],item.get("source",item["url"])):
        p=urlparse(url)
        if p.scheme != "https" or not p.hostname or p.username or p.password or re.search(r"[\s<>\"'()]",url):
            raise ValueError(url)
for i in items:
    if i.get("source") in urls and i.get("source") != i["url"]:
        raise ValueError("Ambiguous import URL: "+i["source"])
for app in profiles["apps"].values():
    if app["url"] not in {x["url"] for x in items}:
        raise ValueError(app["name"] + " missing from catalog")
choices=[x for x in items if x["choice"]]
doc=[f'# {len(items)} утилит для Windows', '',
     '[Скачать WinDesk.exe](https://github.com/justGoty/WinDesk/releases/latest/download/WinDesk.exe) · [На главную](README.md) · [Каталог с поиском](https://github.com/justGoty/WinDesk/releases/latest/download/WinDesk.html) · [Авторы и источники](CREDITS.md)', '',
     f'В WinDesk.exe можно выбрать и установить через WinGet {len(packages)} из {len(items)} программ. Для остальных есть ссылки на ручную установку. Список из WinDesk.html открывается кнопкой «Из списка».', '',
     'Нажмите название для перехода на сайт разработчика, в магазин или репозиторий проекта. В колонке «Перед установкой» собраны ограничения и ссылки на документацию. Выбирайте программы под конкретную задачу.', '',
     'Отбор основан на практической пользе, доступности официальной загрузки, документации и ограничениях. Приоритет у приложений с рабочей бесплатной версией. Это редакционная подборка без лабораторных замеров скорости. На рабочем компьютере проверьте лицензию и требования к версии Windows.', '',
     f'Сверка источников — {db["asOf"]}.', '',
     '## По задачам','',
     ' · '.join(f'[{title}](#{key})' for key,title in groups.items()),'',
     f'## С чего начать · {len(choices)} вариантов','']
doc += [f'- **[{i["name"]}]({i["url"]})** — {i["why"][0].lower()+i["why"][1:]}' for i in choices]
doc += ['', '## Когда хватит самой Windows', '',
        '- Поставить два окна рядом — [Win + стрелка](https://support.microsoft.com/en-us/windows/snap-your-windows-885a9b1e-a983-a3b1-16cd-c531795e6241).',
        '- Вернуться к скопированному тексту — [Win + V](https://support.microsoft.com/en-us/windows/clipboard-in-windows-c436501e-985d-1c8d-97ea-fe46ddf338c6), при первом открытии включите журнал, если он нужен.',
        '- Снять область экрана — [Win + Shift + S](https://support.microsoft.com/en-us/windows/use-snipping-tool-to-capture-screenshots-00246869-1843-655f-f220-97299b865f6b).',
        '- Перенести окно на соседний монитор — [Win + Shift + стрелка влево или вправо](https://support.microsoft.com/en-us/windows/keyboard-shortcuts-in-windows-dcc61a57-8ff0-cffe-9796-cb9706c75eec).',
        '- Посмотреть кандидатов на обновление — [`winget upgrade`](https://learn.microsoft.com/en-us/windows/package-manager/winget/upgrade) без дополнительных параметров.', '']
for key, title in groups.items():
    subset=[i for i in items if i["group"]==key]
    if not subset:
        raise ValueError(key)
    doc += [f'<a id="{key}"></a>', '',f'## {title}', '',
            '| Программа и авторы | Задача | Перед установкой | ID в WinGet |','|---|---|---|---|']
    for i in subset:
        link = f' [Подробнее]({i["source"]})' if i.get("source") else ''
        install='`'+i['id']+'`' if i.get('id') else 'Вручную'
        doc.append(f'| **[{i["name"]}]({i["url"]})**<br>{i["author"]} | {i["why"]} | {i["note"]}{link} | {install} |')
    doc += ['', '[К разделам](#по-задачам)', '']
write("CATALOG.md", "\n".join(doc))
page=read("index.html")
for variable, obj in (("catalog", profiles),("library",db)):
    page, n = re.subn(r"^const "+variable+r"=.*?;$",lambda _: "const "+variable+"="+data(obj)+";", page, flags=re.M)
    if n!=1:
        raise ValueError("Expected one embedded "+variable)
write("index.html", page)
print(f"OK: {len(items)} utilities, {len(groups)} groups, {len(choices)} picks, {len(packages)} WinGet IDs")
