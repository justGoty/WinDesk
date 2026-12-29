# 78 утилит для Windows

[Скачать WinDesk.exe](https://github.com/justGoty/WinDesk/releases/latest/download/WinDesk.exe) · [На главную](README.md) · [Каталог с поиском](https://github.com/justGoty/WinDesk/releases/latest/download/WinDesk.html) · [Авторы и источники](CREDITS.md)

В WinDesk.exe можно выбрать и установить через WinGet 75 из 78 программ. Для остальных есть ссылки на ручную установку. Список из WinDesk.html открывается кнопкой «Из списка».

Нажмите название для перехода на сайт разработчика, в магазин или репозиторий проекта. В колонке «Перед установкой» собраны ограничения и ссылки на документацию. Выбирайте программы под конкретную задачу.

Отбор основан на практической пользе, доступности официальной загрузки, документации и ограничениях. Приоритет у приложений с рабочей бесплатной версией. Это редакционная подборка без лабораторных замеров скорости. На рабочем компьютере проверьте лицензию и требования к версии Windows.

Сверка источников — 2026-12-29.

## По задачам

[Рабочий стол](#desk) · [ИИ и модели](#ai) · [Разработка](#dev) · [Файлы и поиск](#files) · [Документы и учёба](#work) · [Мониторы и ноутбуки](#hardware) · [Фото, звук и видео](#media) · [Диагностика ПК](#care) · [Передача и копии](#storage) · [Браузер и пароли](#net) · [Ввод и автоматизация](#input) · [Игры](#play)

## С чего начать · 10 вариантов

- **[PowerToys](https://learn.microsoft.com/ru-ru/windows/powertoys/install)** — разделить экран в пропорции 60/40 и запускать нужный комплект окон.
- **[PecoFence](https://pecofence.jiang.jp/ru/)** — собрать ярлыки в группы и показывать недавние файлы в умной папке.
- **[Everything](https://www.voidtools.com/downloads/)** — найти файл по части имени на большом диске.
- **[7-Zip](https://www.7-zip.org/download.html)** — создать архив 7z, разделить его на тома или распаковать разные форматы.
- **[LibreOffice](https://www.libreoffice.org/download/)** — работать с таблицами, текстом и презентациями без подписки на офисный пакет.
- **[NAPS2](https://www.naps2.com/download)** — сканировать сразу в PDF или добавить поиск по тексту к готовым сканам.
- **[Twinkle Tray](https://github.com/xanderfrangos/twinkle-tray/releases/latest)** — менять яркость внешних мониторов в трее без кнопок на корпусе.
- **[ShareX](https://getsharex.com/)** — делать серию снимков с пометками, скрытием деталей и шаблоном имени.
- **[WizTree](https://diskanalyzer.com/download)** — сразу увидеть, какие крупные папки и файлы заняли системный диск.
- **[LocalSend](https://localsend.org/download?os=windows)** — отправить файлы на телефон или другой ПК без загрузки в облачную папку.

## Когда хватит самой Windows

- Поставить два окна рядом — [Win + стрелка](https://support.microsoft.com/en-us/windows/snap-your-windows-885a9b1e-a983-a3b1-16cd-c531795e6241).
- Вернуться к скопированному тексту — [Win + V](https://support.microsoft.com/en-us/windows/clipboard-in-windows-c436501e-985d-1c8d-97ea-fe46ddf338c6), при первом открытии включите журнал, если он нужен.
- Снять область экрана — [Win + Shift + S](https://support.microsoft.com/en-us/windows/use-snipping-tool-to-capture-screenshots-00246869-1843-655f-f220-97299b865f6b).
- Перенести окно на соседний монитор — [Win + Shift + стрелка влево или вправо](https://support.microsoft.com/en-us/windows/keyboard-shortcuts-in-windows-dcc61a57-8ff0-cffe-9796-cb9706c75eec).
- Посмотреть кандидатов на обновление — [`winget upgrade`](https://learn.microsoft.com/en-us/windows/package-manager/winget/upgrade) без дополнительных параметров.

<a id="desk"></a>

## Рабочий стол

| Программа и авторы | Задача | Перед установкой | ID в WinGet |
|---|---|---|---|
| **[PowerToys](https://learn.microsoft.com/ru-ru/windows/powertoys/install)**<br>Microsoft и сообщество | Разделить экран в пропорции 60/40 и запускать нужный комплект окон. | Для двух равных окон хватит Win + стрелка. В PowerToys включайте только нужные модули. [Подробнее](https://learn.microsoft.com/en-us/windows/powertoys/fancyzones) | `Microsoft.PowerToys` |
| **[PecoFence](https://pecofence.jiang.jp/ru/)**<br>Dayuan Jiang и участники | Собрать ярлыки в группы и показывать недавние файлы в умной папке. | Бесплатно. Настройкам нужен WebView2, а в Windows 11 требуется 22H2 или новее. [Подробнее](https://github.com/DayuanJiang/PecoFence) | `DayuanJiang.PecoFence` |
| **[RustyFiles](https://rustyfiles.com/)**<br>Özer Güzel и участники | Работать в двух панелях, смотреть файлы по пробелу и добавить док. | Начните с обычного запуска. Если используете PecoFence, оставьте рабочий стол Windows. [Подробнее](https://rustyfiles.com/features) | Вручную |
| **[Auto Dark Mode](https://github.com/AutoDarkMode/Windows-Auto-Night-Mode/releases/latest)**<br>Команда AutoDarkMode | Переключать светлую и тёмную тему по расписанию с паузой на время игры. | Для Windows 10 нужна версия 22H2. Если тема всегда одна, программа не нужна. [Подробнее](https://github.com/AutoDarkMode/Windows-Auto-Night-Mode) | `ArminOsaj.AutoDarkMode` |
| **[Rainmeter](https://www.rainmeter.net/)**<br>Команда Rainmeter | Добавить часы, статистику и свои виджеты на рабочий стол. | Потребуется подобрать оформление. Для игр можно настроить выгрузку виджетов. [Подробнее](https://docs.rainmeter.net/manual/user-interface/manage/) | `Rainmeter.Rainmeter` |
| **[Lively Wallpaper](https://github.com/lively-community/lively)**<br>rocksdanister и участники Lively | Использовать ролики и анимацию как фон рабочего стола. | Проверьте автоматическую паузу в игре. На батарее статичный фон экономнее. | `rocksdanister.LivelyWallpaper` |
| **[Seelen UI](https://github.com/eythaann/Seelen-UI)**<br>eythaann и команда Seelen | Поменять док, панель и размещение окон одной оболочкой. | Требуются Edge и WebView2. Лучше выбрать один док. | `Seelen.SeelenUI` |
| **[GlazeWM](https://github.com/glzr-io/glazewm)**<br>glzr.io и участники | Размещать окна автоматически и перемещаться по ним с клавиатуры. | Потребуется привыкнуть к сочетаниям. Alt + Пробел может быть занят лаунчером. [Подробнее](https://github.com/glzr-io/glazewm/blob/main/resources/assets/sample-config.yaml) | `glzr-io.glazewm` |

[К разделам](#по-задачам)

<a id="ai"></a>

## ИИ и модели

| Программа и авторы | Задача | Перед установкой | ID в WinGet |
|---|---|---|---|
| **[ChatGPT](https://chatgpt.com/download/)**<br>OpenAI | Обсуждать документы и код, работать с файлами и голосом в приложении Windows. | Для облачных функций нужен интернет. Войдите в свою учётную запись после установки. | `OpenAI.ChatGPT` |
| **[Codex CLI](https://developers.openai.com/codex/cli/)**<br>OpenAI и участники Codex | Дать агенту задачу в папке проекта, просмотреть изменения и запустить тесты из терминала. | При первом запуске войдите в аккаунт и проверьте разрешения для проекта. Установка не включает оплату доступа. | `OpenAI.Codex` |
| **[Ollama](https://ollama.com/download/windows)**<br>Команда Ollama | Запускать модели на компьютере и обращаться к локальному API из Python или редактора. | Нужна Windows 10 22H2 или новее. Для моделей нужно отдельное место. Облачные модели работают удалённо. [Подробнее](https://docs.ollama.com/windows) | `Ollama.Ollama` |
| **[LM Studio](https://lmstudio.ai/download)**<br>Element Labs | Скачать подходящую модель, общаться в окне чата и запускать локальный API без терминала. | На x64 требуется AVX2. Разработчик рекомендует от 16 ГБ оперативной памяти. Вес модели зависит от варианта. [Подробнее](https://lmstudio.ai/docs/app/system-requirements) | `ElementLabs.LMStudio` |
| **[Jan](https://www.jan.ai/download)**<br>Команда Jan · Menlo Research | Запустить локальную модель в чате с открытым исходным кодом. | Проверьте системные требования, включая AVX2 для x64. Выберите локальную модель, если нужен режим без сети. [Подробнее](https://docs.jan.ai/desktop/install/windows) | `Jan.Jan` |
| **[Cursor](https://cursor.com/download)**<br>Anysphere | Редактировать проект с подсказками и агентом на основе ИИ. | Для облачных инструментов нужны учётная запись и доступ к сети. Изучите условия передачи кода и лимиты своего плана. [Подробнее](https://cursor.com/pricing) | `Anysphere.Cursor` |
| **[Miniforge](https://github.com/conda-forge/miniforge)**<br>Сообщество conda-forge | Создавать изолированные окружения для анализа данных и научных библиотек. | Полезен для проектов на conda. Не смешивайте несколько менеджеров окружений в одном проекте без необходимости. | `CondaForge.Miniforge3` |

[К разделам](#по-задачам)

<a id="dev"></a>

## Разработка

| Программа и авторы | Задача | Перед установкой | ID в WinGet |
|---|---|---|---|
| **[Git for Windows](https://git-scm.com/install/windows)**<br>Команда Git for Windows и сообщество Git | Вести историю изменений, сравнивать версии и работать с репозиториями. | Для скачивания готовых файлов с GitHub устанавливать Git необязательно. [Подробнее](https://gitforwindows.org/) | `Git.Git` |
| **[Visual Studio Code](https://code.visualstudio.com/download)**<br>Microsoft и сообщество Code – OSS | Редактировать проект с навигацией, Git и встроенным терминалом. | Ставьте расширения только под используемые языки и задачи. [Подробнее](https://github.com/microsoft/vscode) | `Microsoft.VisualStudioCode` |
| **[PowerShell 7](https://github.com/PowerShell/PowerShell/releases/latest)**<br>Microsoft и сообщество PowerShell | Автоматизировать повторяющиеся задачи современными командами PowerShell. | Ставится рядом с Windows PowerShell. У старых модулей может быть другой набор поддерживаемых версий. [Подробнее](https://github.com/PowerShell/PowerShell) | `Microsoft.PowerShell` |
| **[Windows Terminal](https://apps.microsoft.com/detail/9n0dx20hk701)**<br>Microsoft и сообщество Windows Terminal | Держать несколько командных оболочек во вкладках и разделённых панелях. | На Windows 11 обычно уже есть. Сначала поищите «Терминал» в меню «Пуск». [Подробнее](https://github.com/microsoft/terminal) | `Microsoft.WindowsTerminal` |
| **[fd](https://github.com/sharkdp/fd)**<br>David Peter и участники | Искать файлы по шаблону в каталоге проекта из терминала. | По умолчанию игнорирует скрытые файлы и некоторые исключения Git. | `sharkdp.fd` |
| **[bat](https://github.com/sharkdp/bat)**<br>David Peter и участники | Читать код и конфигурацию с подсветкой синтаксиса в консоли. | Для правок понадобится редактор. | `sharkdp.bat` |
| **[zoxide](https://github.com/ajeetdsouza/zoxide)**<br>Ajeet D’Souza и участники | Переходить к частым папкам по части пути. | Нужно один раз подключить инструмент в профиле оболочки. | `ajeetdsouza.zoxide` |
| **[uv](https://docs.astral.sh/uv/getting-started/installation/)**<br>Astral и участники uv | Создавать окружения, устанавливать Python и фиксировать версии зависимостей проекта. | Если начинаете с uv, отдельный Python можно установить по запросу самого менеджера. [Подробнее](https://docs.astral.sh/uv/reference/policies/platforms/) | `astral-sh.uv` |
| **[Python 3.14](https://www.python.org/downloads/windows/)**<br>Python Software Foundation и сообщество CPython | Запускать скрипты, разрабатывать приложения и обрабатывать данные на Python. | Уточните версию в проекте. Для некоторых ML-библиотек может понадобиться более ранняя ветка Python. | `Python.Python.3.14` |
| **[Ruff](https://docs.astral.sh/ruff/installation/)**<br>Astral и участники Ruff | Проверять и форматировать код Python из терминала или редактора. | Применяйте правила проекта. Перед изменением файлов можно запустить ruff check. | `astral-sh.ruff` |
| **[Node.js LTS](https://nodejs.org/en/download)**<br>Команда Node.js и OpenJS Foundation | Запускать JavaScript и инструменты сборки, управлять зависимостями через npm. | Проверьте версию Node.js в проекте. На ОС с истёкшей поддержкой нет гарантии совместимости. [Подробнее](https://github.com/nodejs/node/blob/main/BUILDING.md) | `OpenJS.NodeJS.LTS` |
| **[GitHub CLI](https://cli.github.com/)**<br>GitHub и участники cli | Работать с GitHub из терминала, создавать запросы на слияние и проверять сборки. | Для доступа к своим репозиториям нужно пройти вход через gh auth login. [Подробнее](https://docs.github.com/en/github-cli/github-cli/quickstart) | `GitHub.cli` |
| **[GitHub Desktop](https://desktop.github.com/download/)**<br>GitHub и участники Desktop | Клонировать репозитории и просматривать изменения перед коммитом в графическом интерфейсе. | Для приватных репозиториев GitHub потребуется вход в свою учётную запись. [Подробнее](https://github.com/desktop/desktop) | `GitHub.GitHubDesktop` |
| **[Docker Desktop](https://docs.docker.com/desktop/setup/install/windows-install/)**<br>Docker | Поднимать контейнеры с базой данных и приложением для локальной разработки. | Требуются поддерживаемая Windows и виртуализация. Возможны настройка WSL и перезагрузка. Проверьте лицензию для бизнеса. [Подробнее](https://docs.docker.com/subscription-billing/desktop-license/) | `Docker.DockerDesktop` |
| **[Rustup](https://rustup.rs/)**<br>Проект Rust | Устанавливать и переключать наборы инструментов Rust, включая Cargo. | Для сборки под Windows могут потребоваться дополнительные компоненты Visual Studio Build Tools. [Подробнее](https://www.rust-lang.org/tools/install) | `Rustlang.Rustup` |
| **[ripgrep](https://github.com/BurntSushi/ripgrep)**<br>Andrew Gallant и участники | Искать текст и регулярные выражения сразу во всех файлах проекта. | Команда rg обычно учитывает исключения Git и пропускает скрытые файлы. | `BurntSushi.ripgrep.MSVC` |
| **[DB Browser for SQLite](https://sqlitebrowser.org/dl/)**<br>Команда DB4S | Изучать локальные базы SQLite, выполнять запросы и выгружать таблицы в CSV. | Перед правкой проверьте копию базы. Открытый файл может использоваться другой программой. [Подробнее](https://github.com/sqlitebrowser/sqlitebrowser) | `DBBrowserForSQLite.DBBrowserForSQLite` |
| **[Zed](https://zed.dev/download)**<br>Zed Industries и участники | Писать код в редакторе с поддержкой совместной работы и ИИ. | Для Windows проверьте поддержку графики и версию ОС по документации. Сервисы ИИ могут требовать отдельного доступа. [Подробнее](https://zed.dev/docs/windows) | `ZedIndustries.Zed` |

[К разделам](#по-задачам)

<a id="files"></a>

## Файлы и поиск

| Программа и авторы | Задача | Перед установкой | ID в WinGet |
|---|---|---|---|
| **[Everything](https://www.voidtools.com/downloads/)**<br>David Carpenter · voidtools | Найти файл по части имени на большом диске. | Основной сценарий — имена и пути. Для поиска внутри документов проверьте индексацию содержимого. [Подробнее](https://www.voidtools.com/faq/) | `voidtools.Everything` |
| **[7-Zip](https://www.7-zip.org/download.html)**<br>Igor Pavlov | Создать архив 7z, разделить его на тома или распаковать разные форматы. | Для обычного ZIP часто достаточно встроенной распаковки Windows. [Подробнее](https://www.7-zip.org/) | `7zip.7zip` |
| **[QuickLook](https://github.com/QL-Win/QuickLook/releases/latest)**<br>Команда QL-Win | Посмотреть выбранный в Проводнике файл нажатием пробела. | При включённом DirectLook в RustyFiles второй предпросмотр обычно лишний. [Подробнее](https://github.com/QL-Win/QuickLook) | `QL-Win.QuickLook` |
| **[Flow Launcher](https://www.flowlauncher.com/)**<br>Команда Flow Launcher | Открывать приложения, папки и команды с клавиатуры. Подключается к Everything. | Выберите один лаунчер для Alt + Пробел. Уточните источник поиска в плагине Explorer. [Подробнее](https://github.com/Flow-Launcher/docs/blob/main/plugin-explorer.md) | `Flow-Launcher.Flow-Launcher` |
| **[Czkawka](https://github.com/qarmin/czkawka/releases/latest)**<br>qarmin и участники | Найти повторные файлы или похожие фото в нескольких папках. | Похожие снимки могут оказаться разными кадрами. Сравните результаты перед удалением. [Подробнее](https://github.com/qarmin/czkawka) | `qarmin.czkawka.gui` |

[К разделам](#по-задачам)

<a id="work"></a>

## Документы и учёба

| Программа и авторы | Задача | Перед установкой | ID в WinGet |
|---|---|---|---|
| **[LibreOffice](https://www.libreoffice.org/download/)**<br>The Document Foundation и сообщество | Работать с таблицами, текстом и презентациями без подписки на офисный пакет. | Сложные документы Microsoft Office могут потребовать правок. Перед отправкой сверьте оформление. [Подробнее](https://help.libreoffice.org/latest/en-US/text/shared/guide/ms_import_export_limitations.html) | `TheDocumentFoundation.LibreOffice` |
| **[SumatraPDF](https://www.sumatrapdfreader.org/download-free-pdf-viewer)**<br>Krzysztof J. Kowalczyk и соавторы | Читать PDF, EPUB и DjVu. Есть портативная версия. | Для редких PDF подойдёт браузер. Для разделения страниц удобнее PDFsam Basic. [Подробнее](https://github.com/sumatrapdfreader/sumatrapdf) | `SumatraPDF.SumatraPDF` |
| **[NAPS2](https://www.naps2.com/download)**<br>Ben Olden-Cooligan и участники | Сканировать сразу в PDF или добавить поиск по тексту к готовым сканам. | Бесплатно, в том числе для бизнеса. Сначала скачайте языки распознавания. [Подробнее](https://www.naps2.com/doc/ocr) | `Cyanfish.NAPS2` |
| **[PDFsam Basic](https://pdfsam.org/download-pdfsam-basic/)**<br>Sober Lemur и сообщество | Объединять, поворачивать, разделять PDF и извлекать страницы локально. | Выберите бесплатную Basic. Для распознавания отсканированного текста лучше NAPS2. [Подробнее](https://pdfsam.org/about/) | `PDFsam.PDFsam` |
| **[Zotero](https://www.zotero.org/download/)**<br>Digital Scholar и сообщество | Собирать источники и вставлять ссылки и библиографию в научные тексты. | Для хранения больших вложений онлайн проверьте лимит синхронизации. [Подробнее](https://www.zotero.org/) | `DigitalScholar.Zotero` |
| **[Obsidian](https://obsidian.md/download)**<br>Команда Obsidian | Вести базу заметок в локальных Markdown-файлах и связывать записи. | Само приложение бесплатно. Фирменная синхронизация между устройствами оплачивается отдельно. [Подробнее](https://obsidian.md/license) | `Obsidian.Obsidian` |
| **[Joplin](https://joplinapp.org/help/install/)**<br>Laurent Cozic и участники Joplin | Хранить заметки, списки и вложения в блокнотах. Есть портативная версия Windows. | Для синхронизации потребуется выбрать хранилище. Joplin Cloud — отдельная услуга. [Подробнее](https://joplinapp.org/) | `Joplin.Joplin` |

[К разделам](#по-задачам)

<a id="hardware"></a>

## Мониторы и ноутбуки

| Программа и авторы | Задача | Перед установкой | ID в WinGet |
|---|---|---|---|
| **[Twinkle Tray](https://github.com/xanderfrangos/twinkle-tray/releases/latest)**<br>Xander Frangos | Менять яркость внешних мониторов в трее без кнопок на корпусе. | Нужна поддержка DDC/CI монитором и цепочкой подключения. На ноутбуке сначала проверьте штатные клавиши. [Подробнее](https://github.com/xanderfrangos/twinkle-tray) | `xanderfrangos.twinkletray` |
| **[Little Big Mouse](https://github.com/mgth/LittleBigMouse/releases/latest)**<br>Mathieu Grenet · mgth | Исправить скачки курсора между экранами с разной плотностью пикселей. | Для актуального выпуска нужен .NET 10 Runtime x64. При одинаковых экранах сначала выровняйте их в Windows. [Подробнее](https://github.com/mgth/LittleBigMouse) | `mgth.LittleBigMouse` |
| **[G-Helper](https://github.com/seerge/g-helper/releases/latest)**<br>Serge · seerge | Менять профиль питания и порог заряда на поддерживаемых ноутбуках ASUS. | Только для совместимых моделей. Перед настройкой проверьте пересечения с фирменными программами. [Подробнее](https://github.com/seerge/g-helper/wiki/FAQ) | `seerge.g-helper` |
| **[Stretchly](https://github.com/hovancik/stretchly/releases/latest)**<br>Jan Hovancik и участники | Планировать короткие и длинные перерывы за компьютером. | При режиме «Не беспокоить» напоминания могут приостанавливаться. [Подробнее](https://github.com/hovancik/stretchly) | `Stretchly.Stretchly` |

[К разделам](#по-задачам)

<a id="media"></a>

## Фото, звук и видео

| Программа и авторы | Задача | Перед установкой | ID в WinGet |
|---|---|---|---|
| **[ShareX](https://getsharex.com/)**<br>Команда ShareX | Делать серию снимков с пометками, скрытием деталей и шаблоном имени. | Для простого снимка хватит Win + Shift + S. Для личных документов отключите действия загрузки. [Подробнее](https://github.com/ShareX/ShareX) | `ShareX.ShareX` |
| **[ImageGlass Classic](https://imageglass.org/download)**<br>Dương Diệu Pháp | Просматривать RAW, HEIC, AVIF и другие форматы в одном окне. | Classic бесплатна и для бизнеса. Дополнительные функции для презентаций есть в Pro. [Подробнее](https://imageglass.org/license?type=classic) | `DuongDieuPhap.ImageGlass` |
| **[Paint.NET](https://www.getpaint.net/download.html)**<br>Rick Brewster · dotPDN | Обрезать изображение, работать со слоями и разметить скриншот. | На сайте есть бесплатная версия. Проверьте требования к процессору, в частности AVX2 для x64. | `dotPDN.PaintDotNet` |
| **[Krita](https://krita.org/en/download/)**<br>Krita Foundation и участники KDE | Рисовать с графическим планшетом, кистями и слоями. | Для быстрой обрезки снимка проще штатные «Фотографии». | `KDE.Krita` |
| **[VLC](https://www.videolan.org/vlc/download-windows.html)**<br>VideoLAN и участники | Открывать локальные видео, диски и потоки. Настраивать задержку субтитров. | Для тяжёлого видео без аппаратного декодирования потребуется запас мощности процессора. [Подробнее](https://docs.videolan.me/vlc-user/en/lore/vlc/about.html) | `VideoLAN.VLC` |
| **[HandBrake](https://handbrake.fr/downloads.php)**<br>The HandBrake Team | Уменьшить размер записи для телефона или публикации, выбрать формат и разрешение. | Видеоряд перекодируется. До проверки качества сохраните исходник. [Подробнее](https://handbrake.fr/) | `HandBrake.HandBrake` |
| **[OBS Studio](https://obsproject.com/download)**<br>Lain и команда OBS | Записать экран, веб-камеру и микрофон с отдельными сценами. | Нагрузка зависит от кодировщика и разрешения. Сделайте пробную запись со звуком. [Подробнее](https://obsproject.com/kb/system-requirements) | `OBSProject.OBSStudio` |
| **[Audacity](https://www.audacityteam.org/download/windows/)**<br>Команда Audacity и участники | Обрезать запись речи, свести дорожки и убрать отдельные шумы. | Для короткой голосовой заметки достаточно штатной записи звука. | `Audacity.Audacity` |
| **[EarTrumpet](https://github.com/File-New-Project/EarTrumpet)**<br>File-New-Project и участники | Управлять громкостью отдельных приложений из трея. | Сначала попробуйте встроенный микшер Windows, если меняете громкость лишь изредка. | `File-New-Project.EarTrumpet` |

[К разделам](#по-задачам)

<a id="care"></a>

## Диагностика ПК

| Программа и авторы | Задача | Перед установкой | ID в WinGet |
|---|---|---|---|
| **[WizTree](https://diskanalyzer.com/download)**<br>Antibody Software | Сразу увидеть, какие крупные папки и файлы заняли системный диск. | Бесплатно для личного использования. Удалять системные файлы по размеру опасно. [Подробнее](https://diskanalyzer.com/) | `AntibodySoftware.WizTree` |
| **[CrystalDiskInfo](https://crystalmark.info/en/download/)**<br>hiyohiyo · Crystal Dew World | Проверить показания SMART диска. В каталоге выберите CrystalDiskInfo Standard Edition. | Некоторые USB-переходники и RAID-контроллеры не передают данные. Хороший статус не гарантирует сохранность файлов. [Подробнее](https://crystalmark.info/en/software/crystaldiskinfo/) | `CrystalDewWorld.CrystalDiskInfo` |
| **[HWiNFO](https://www.hwinfo.com/download/)**<br>Martin Malík · REALiX | Проверить температуры, нагрузку и частоты компонентов под нагрузкой. | Бесплатная редакция предназначена для некоммерческого использования. | `REALiX.HWiNFO` |
| **[Autoruns](https://learn.microsoft.com/en-us/sysinternals/downloads/autoruns)**<br>Microsoft Sysinternals | Проверить дополнительные источники автозагрузки и повторные записи. | Начните с вкладки автозагрузки в диспетчере задач. В Autoruns проверьте назначение записи до изменений. | `Microsoft.Sysinternals.Autoruns` |
| **[UniGetUI](https://devolutions.net/download-center/unigetui/)**<br>Martí Climent, Devolutions и участники | Смотреть доступные обновления программ из разных каталогов в одном окне. | Результат зависит от источников пакетов. Если уже пользуетесь WinGet, попробуйте команду winget upgrade. [Подробнее](https://github.com/Devolutions/UniGetUI) | `Devolutions.UniGetUI` |

[К разделам](#по-задачам)

<a id="storage"></a>

## Передача и копии

| Программа и авторы | Задача | Перед установкой | ID в WinGet |
|---|---|---|---|
| **[LocalSend](https://localsend.org/download?os=windows)**<br>Tien Nam Do и сообщество | Отправить файлы на телефон или другой ПК без загрузки в облачную папку. | Оба устройства должны видеть друг друга в локальной сети. Гостевой Wi-Fi может изолировать клиентов. [Подробнее](https://localsend.org/) | `LocalSend.LocalSend` |
| **[KopiaUI](https://kopia.io/docs/installation/)**<br>Команда Kopia | Сохранять версии документов и фото по расписанию на другой носитель. | Пароль хранилища нужен для восстановления. Проверьте возврат файла из копии. [Подробнее](https://kopia.io/docs/faqs/) | `Kopia.KopiaUI` |
| **[Veeam Agent Free](https://www.veeam.com/products/free/microsoft-windows)**<br>Veeam Software | Сделать образ компьютера перед переустановкой или переносом на новый диск. | В бесплатной редакции одно задание. Подготовьте носитель восстановления и отдельный диск для копии. [Подробнее](https://helpcenter.veeam.com/docs/agentforwindows/userguide/scheduled_backup_job.html) | `Veeam.VeeamAgent` |
| **[FreeFileSync](https://freefilesync.org/download.php)**<br>Zenju и участники | Сравнить две папки и просмотреть направления изменений перед синхронизацией. | Бесплатная стандартная редакция для личного использования. Проверьте направление копирования и удаления. [Подробнее](https://freefilesync.org/faq.php) | Вручную |
| **[Syncthing](https://syncthing.net/downloads/)**<br>Команда Syncthing | Синхронизировать выбранные папки между устройствами без общего облачного диска. | Удаления тоже синхронизируются. Для восстановления храните отдельную резервную копию. [Подробнее](https://docs.syncthing.net/users/faq.html) | `Syncthing.Syncthing` |

[К разделам](#по-задачам)

<a id="net"></a>

## Браузер и пароли

| Программа и авторы | Задача | Перед установкой | ID в WinGet |
|---|---|---|---|
| **[Firefox](https://www.mozilla.org/ru/firefox/new/)**<br>Mozilla и участники | Получить второй браузер с отдельным профилем и расширениями. | Если нужен только отдельный рабочий профиль, сначала проверьте эту функцию в своём браузере. | `Mozilla.Firefox` |
| **[uBlock Origin](https://addons.mozilla.org/ru/firefox/addon/ublock-origin/)**<br>Raymond Hill и участники | Использовать фильтрацию рекламы и трекеров в Firefox. | Ссылка ведёт на расширение для Firefox. Фильтры иногда мешают работе сайта. | Вручную |
| **[KeePassXC](https://keepassxc.org/download/)**<br>Команда KeePassXC | Хранить пароли в локальной базе. Есть портативная версия для Windows. | Самостоятельно организуйте копирование базы и доступ к ней на другом устройстве. [Подробнее](https://github.com/keepassxreboot/keepassxc) | `KeePassXCTeam.KeePassXC` |
| **[Bitwarden](https://bitwarden.com/download/)**<br>Bitwarden и сообщество | Пользоваться менеджером паролей на телефоне, ПК и в браузере. | Есть бесплатный личный тариф. Перед командным использованием проверьте условия и состав подписки. [Подробнее](https://bitwarden.com/pricing/) | `Bitwarden.Bitwarden` |

[К разделам](#по-задачам)

<a id="input"></a>

## Ввод и автоматизация

| Программа и авторы | Задача | Перед установкой | ID в WinGet |
|---|---|---|---|
| **[Espanso](https://espanso.org/docs/install/win/)**<br>Federico Terzi и команда Espanso | Подставлять шаблоны писем, адреса и часто повторяемый текст по сокращению. | Для своих подстановок нужно освоить YAML. Не храните пароли в шаблонах. [Подробнее](https://espanso.org/docs/get-started/) | `Espanso.Espanso` |
| **[AltSnap](https://github.com/RamonUnch/AltSnap/releases/latest)**<br>RamonUnch, на основе AltDrag Стефана Сундина | Передвигать окно и менять размер за любую точку с зажатым Alt. | Для редакторов со своими жестами Alt + мышь задайте исключения. [Подробнее](https://github.com/RamonUnch/AltSnap) | `AltSnap.AltSnap` |
| **[AutoHotkey v2](https://www.autohotkey.com/)**<br>Команда AutoHotkey | Создавать сочетания клавиш и небольшие сценарии для определённой программы. | У v1 и v2 разный синтаксис. Проверяйте текст скрипта перед запуском. [Подробнее](https://github.com/AutoHotkey/AutoHotkey) | `AutoHotkey.AutoHotkey` |
| **[Kanata](https://github.com/jtroo/kanata/releases/latest)**<br>jtroo и участники | Назначить клавише разное действие при нажатии и удержании. | Для сложных раскладок нужен файл конфигурации и работающий процесс. Простые переназначения есть в PowerToys. [Подробнее](https://github.com/jtroo/kanata) | `jtroo.kanata_gui` |

[К разделам](#по-задачам)

<a id="play"></a>

## Игры

| Программа и авторы | Задача | Перед установкой | ID в WinGet |
|---|---|---|---|
| **[Playnite](https://playnite.link/)**<br>Josef Němec и участники | Объединить библиотеки нескольких игровых магазинов в одном интерфейсе. | Некоторые игры по-прежнему запускают исходный клиент. Для одного магазина пользы меньше. [Подробнее](https://github.com/JosefNemec/Playnite) | `Playnite.Playnite` |
| **[CapFrameX](https://www.capframex.com/download)**<br>CXWorld и команда CapFrameX | Записать время кадров и сравнить плавность до и после изменения настроек. | Для честного сравнения повторите одну сцену при одинаковой нагрузке. Утилита сама не повышает FPS. [Подробнее](https://github.com/CXWorld/CapFrameX) | `CXWorld.CapFrameX` |

[К разделам](#по-задачам)
