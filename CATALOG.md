# 60 утилит для Windows

[На главную](README.md) · [Скачать каталог с поиском](https://github.com/justGoty/WinDesk/releases/latest/download/WinDesk.html) · [Авторы и источники](CREDITS.md)

Нажмите название для перехода на сайт разработчика, в магазин или репозиторий проекта. В колонке «Перед установкой» собраны ограничения и ссылки на документацию. Выбирайте программы под конкретную задачу.

Отбор основан на практической пользе, доступности официальной загрузки, документации и ограничениях. Приоритет у приложений с рабочей бесплатной версией. Это редакционная подборка без лабораторных замеров скорости. На рабочем компьютере проверьте лицензию и требования к версии Windows.

Сверка источников — 2026-12-29.

## По задачам

[Рабочий стол](#desk) · [Файлы и поиск](#files) · [Документы и учёба](#work) · [Мониторы и ноутбуки](#hardware) · [Фото, звук и видео](#media) · [Диагностика ПК](#care) · [Передача и копии](#storage) · [Браузер и пароли](#net) · [Ввод и автоматизация](#input) · [Игры](#play) · [Разработка](#dev)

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

| Программа и авторы | Задача | Перед установкой |
|---|---|---|
| **[PowerToys](https://learn.microsoft.com/ru-ru/windows/powertoys/install)**<br>Microsoft и сообщество | Разделить экран в пропорции 60/40 и запускать нужный комплект окон. | Для двух равных окон хватит Win + стрелка. В PowerToys включайте только нужные модули. [Подробнее](https://learn.microsoft.com/en-us/windows/powertoys/fancyzones) |
| **[PecoFence](https://pecofence.jiang.jp/ru/)**<br>Dayuan Jiang и участники | Собрать ярлыки в группы и показывать недавние файлы в умной папке. | Бесплатно. Настройкам нужен WebView2, а в Windows 11 требуется 22H2 или новее. [Подробнее](https://github.com/DayuanJiang/PecoFence) |
| **[RustyFiles](https://rustyfiles.com/)**<br>Özer Güzel и участники | Работать в двух панелях, смотреть файлы по пробелу и добавить док. | Начните с обычного запуска. Если используете PecoFence, оставьте рабочий стол Windows. [Подробнее](https://rustyfiles.com/features) |
| **[Auto Dark Mode](https://github.com/AutoDarkMode/Windows-Auto-Night-Mode/releases/latest)**<br>Команда AutoDarkMode | Переключать светлую и тёмную тему по расписанию с паузой на время игры. | Для Windows 10 нужна версия 22H2. Если тема всегда одна, программа не нужна. [Подробнее](https://github.com/AutoDarkMode/Windows-Auto-Night-Mode) |
| **[Rainmeter](https://www.rainmeter.net/)**<br>Команда Rainmeter | Добавить часы, статистику и свои виджеты на рабочий стол. | Потребуется подобрать оформление. Для игр можно настроить выгрузку виджетов. [Подробнее](https://docs.rainmeter.net/manual/user-interface/manage/) |
| **[Lively Wallpaper](https://github.com/lively-community/lively)**<br>rocksdanister и участники Lively | Использовать ролики и анимацию как фон рабочего стола. | Проверьте автоматическую паузу в игре. На батарее статичный фон экономнее. |
| **[Seelen UI](https://github.com/eythaann/Seelen-UI)**<br>eythaann и команда Seelen | Поменять док, панель и размещение окон одной оболочкой. | Требуются Edge и WebView2. Лучше выбрать один док. |
| **[GlazeWM](https://github.com/glzr-io/glazewm)**<br>glzr.io и участники | Размещать окна автоматически и перемещаться по ним с клавиатуры. | Потребуется привыкнуть к сочетаниям. Alt + Пробел может быть занят лаунчером. [Подробнее](https://github.com/glzr-io/glazewm/blob/main/resources/assets/sample-config.yaml) |

[К разделам](#по-задачам)

<a id="files"></a>

## Файлы и поиск

| Программа и авторы | Задача | Перед установкой |
|---|---|---|
| **[Everything](https://www.voidtools.com/downloads/)**<br>David Carpenter · voidtools | Найти файл по части имени на большом диске. | Основной сценарий — имена и пути. Для поиска внутри документов проверьте индексацию содержимого. [Подробнее](https://www.voidtools.com/faq/) |
| **[7-Zip](https://www.7-zip.org/download.html)**<br>Igor Pavlov | Создать архив 7z, разделить его на тома или распаковать разные форматы. | Для обычного ZIP часто достаточно встроенной распаковки Windows. [Подробнее](https://www.7-zip.org/) |
| **[QuickLook](https://github.com/QL-Win/QuickLook/releases/latest)**<br>Команда QL-Win | Посмотреть выбранный в Проводнике файл нажатием пробела. | При включённом DirectLook в RustyFiles второй предпросмотр обычно лишний. [Подробнее](https://github.com/QL-Win/QuickLook) |
| **[Flow Launcher](https://www.flowlauncher.com/)**<br>Команда Flow Launcher | Открывать приложения, папки и команды с клавиатуры. Подключается к Everything. | Выберите один лаунчер для Alt + Пробел. Уточните источник поиска в плагине Explorer. [Подробнее](https://github.com/Flow-Launcher/docs/blob/main/plugin-explorer.md) |
| **[Czkawka](https://github.com/qarmin/czkawka/releases/latest)**<br>qarmin и участники | Найти повторные файлы или похожие фото в нескольких папках. | Похожие снимки могут оказаться разными кадрами. Сравните результаты перед удалением. [Подробнее](https://github.com/qarmin/czkawka) |

[К разделам](#по-задачам)

<a id="work"></a>

## Документы и учёба

| Программа и авторы | Задача | Перед установкой |
|---|---|---|
| **[LibreOffice](https://www.libreoffice.org/download/)**<br>The Document Foundation и сообщество | Работать с таблицами, текстом и презентациями без подписки на офисный пакет. | Сложные документы Microsoft Office могут потребовать правок. Перед отправкой сверьте оформление. [Подробнее](https://help.libreoffice.org/latest/en-US/text/shared/guide/ms_import_export_limitations.html) |
| **[SumatraPDF](https://www.sumatrapdfreader.org/download-free-pdf-viewer)**<br>Krzysztof J. Kowalczyk и соавторы | Читать PDF, EPUB и DjVu. Есть портативная версия. | Для редких PDF подойдёт браузер. Для разделения страниц удобнее PDFsam Basic. [Подробнее](https://github.com/sumatrapdfreader/sumatrapdf) |
| **[NAPS2](https://www.naps2.com/download)**<br>Ben Olden-Cooligan и участники | Сканировать сразу в PDF или добавить поиск по тексту к готовым сканам. | Бесплатно, в том числе для бизнеса. Сначала скачайте языки распознавания. [Подробнее](https://www.naps2.com/doc/ocr) |
| **[PDFsam Basic](https://pdfsam.org/download-pdfsam-basic/)**<br>Sober Lemur и сообщество | Объединять, поворачивать, разделять PDF и извлекать страницы локально. | Выберите бесплатную Basic. Для распознавания отсканированного текста лучше NAPS2. [Подробнее](https://pdfsam.org/about/) |
| **[Zotero](https://www.zotero.org/download/)**<br>Digital Scholar и сообщество | Собирать источники и вставлять ссылки и библиографию в научные тексты. | Для хранения больших вложений онлайн проверьте лимит синхронизации. [Подробнее](https://www.zotero.org/) |
| **[Obsidian](https://obsidian.md/download)**<br>Команда Obsidian | Вести базу заметок в локальных Markdown-файлах и связывать записи. | Само приложение бесплатно. Фирменная синхронизация между устройствами оплачивается отдельно. [Подробнее](https://obsidian.md/license) |
| **[Joplin](https://joplinapp.org/help/install/)**<br>Laurent Cozic и участники Joplin | Хранить заметки, списки и вложения в блокнотах. Есть портативная версия Windows. | Для синхронизации потребуется выбрать хранилище. Joplin Cloud — отдельная услуга. [Подробнее](https://joplinapp.org/) |

[К разделам](#по-задачам)

<a id="hardware"></a>

## Мониторы и ноутбуки

| Программа и авторы | Задача | Перед установкой |
|---|---|---|
| **[Twinkle Tray](https://github.com/xanderfrangos/twinkle-tray/releases/latest)**<br>Xander Frangos | Менять яркость внешних мониторов в трее без кнопок на корпусе. | Нужна поддержка DDC/CI монитором и цепочкой подключения. На ноутбуке сначала проверьте штатные клавиши. [Подробнее](https://github.com/xanderfrangos/twinkle-tray) |
| **[Little Big Mouse](https://github.com/mgth/LittleBigMouse/releases/latest)**<br>Mathieu Grenet · mgth | Исправить скачки курсора между экранами с разной плотностью пикселей. | Для актуального выпуска нужен .NET 10 Runtime x64. При одинаковых экранах сначала выровняйте их в Windows. [Подробнее](https://github.com/mgth/LittleBigMouse) |
| **[G-Helper](https://github.com/seerge/g-helper/releases/latest)**<br>Serge · seerge | Менять профиль питания и порог заряда на поддерживаемых ноутбуках ASUS. | Только для совместимых моделей. Перед настройкой проверьте пересечения с фирменными программами. [Подробнее](https://github.com/seerge/g-helper/wiki/FAQ) |
| **[Stretchly](https://github.com/hovancik/stretchly/releases/latest)**<br>Jan Hovancik и участники | Планировать короткие и длинные перерывы за компьютером. | При режиме «Не беспокоить» напоминания могут приостанавливаться. [Подробнее](https://github.com/hovancik/stretchly) |

[К разделам](#по-задачам)

<a id="media"></a>

## Фото, звук и видео

| Программа и авторы | Задача | Перед установкой |
|---|---|---|
| **[ShareX](https://getsharex.com/)**<br>Команда ShareX | Делать серию снимков с пометками, скрытием деталей и шаблоном имени. | Для простого снимка хватит Win + Shift + S. Для личных документов отключите действия загрузки. [Подробнее](https://github.com/ShareX/ShareX) |
| **[ImageGlass Classic](https://imageglass.org/download)**<br>Dương Diệu Pháp | Просматривать RAW, HEIC, AVIF и другие форматы в одном окне. | Classic бесплатна и для бизнеса. Дополнительные функции для презентаций есть в Pro. [Подробнее](https://imageglass.org/license?type=classic) |
| **[Paint.NET](https://www.getpaint.net/download.html)**<br>Rick Brewster · dotPDN | Обрезать изображение, работать со слоями и разметить скриншот. | На сайте есть бесплатная версия. Проверьте требования к процессору, в частности AVX2 для x64. |
| **[Krita](https://krita.org/en/download/)**<br>Krita Foundation и участники KDE | Рисовать с графическим планшетом, кистями и слоями. | Для быстрой обрезки снимка проще штатные «Фотографии». |
| **[VLC](https://www.videolan.org/vlc/download-windows.html)**<br>VideoLAN и участники | Открывать локальные видео, диски и потоки. Настраивать задержку субтитров. | Для тяжёлого видео без аппаратного декодирования потребуется запас мощности процессора. [Подробнее](https://docs.videolan.me/vlc-user/en/lore/vlc/about.html) |
| **[HandBrake](https://handbrake.fr/downloads.php)**<br>The HandBrake Team | Уменьшить размер записи для телефона или публикации, выбрать формат и разрешение. | Видеоряд перекодируется. До проверки качества сохраните исходник. [Подробнее](https://handbrake.fr/) |
| **[OBS Studio](https://obsproject.com/download)**<br>Lain и команда OBS | Записать экран, веб-камеру и микрофон с отдельными сценами. | Нагрузка зависит от кодировщика и разрешения. Сделайте пробную запись со звуком. [Подробнее](https://obsproject.com/kb/system-requirements) |
| **[Audacity](https://www.audacityteam.org/download/windows/)**<br>Команда Audacity и участники | Обрезать запись речи, свести дорожки и убрать отдельные шумы. | Для короткой голосовой заметки достаточно штатной записи звука. |
| **[EarTrumpet](https://github.com/File-New-Project/EarTrumpet)**<br>File-New-Project и участники | Управлять громкостью отдельных приложений из трея. | Сначала попробуйте встроенный микшер Windows, если меняете громкость лишь изредка. |

[К разделам](#по-задачам)

<a id="care"></a>

## Диагностика ПК

| Программа и авторы | Задача | Перед установкой |
|---|---|---|
| **[WizTree](https://diskanalyzer.com/download)**<br>Antibody Software | Сразу увидеть, какие крупные папки и файлы заняли системный диск. | Бесплатно для личного использования. Удалять системные файлы по размеру опасно. [Подробнее](https://diskanalyzer.com/) |
| **[CrystalDiskInfo](https://crystalmark.info/en/download/)**<br>hiyohiyo · Crystal Dew World | Проверить показания SMART диска. В каталоге выберите CrystalDiskInfo Standard Edition. | Некоторые USB-переходники и RAID-контроллеры не передают данные. Хороший статус не гарантирует сохранность файлов. [Подробнее](https://crystalmark.info/en/software/crystaldiskinfo/) |
| **[HWiNFO](https://www.hwinfo.com/download/)**<br>Martin Malík · REALiX | Проверить температуры, нагрузку и частоты компонентов под нагрузкой. | Бесплатная редакция предназначена для некоммерческого использования. |
| **[Autoruns](https://learn.microsoft.com/en-us/sysinternals/downloads/autoruns)**<br>Microsoft Sysinternals | Проверить дополнительные источники автозагрузки и повторные записи. | Начните с вкладки автозагрузки в диспетчере задач. В Autoruns проверьте назначение записи до изменений. |
| **[UniGetUI](https://devolutions.net/download-center/unigetui/)**<br>Martí Climent, Devolutions и участники | Смотреть доступные обновления программ из разных каталогов в одном окне. | Результат зависит от источников пакетов. Если уже пользуетесь WinGet, попробуйте команду winget upgrade. [Подробнее](https://github.com/Devolutions/UniGetUI) |

[К разделам](#по-задачам)

<a id="storage"></a>

## Передача и копии

| Программа и авторы | Задача | Перед установкой |
|---|---|---|
| **[LocalSend](https://localsend.org/download?os=windows)**<br>Tien Nam Do и сообщество | Отправить файлы на телефон или другой ПК без загрузки в облачную папку. | Оба устройства должны видеть друг друга в локальной сети. Гостевой Wi-Fi может изолировать клиентов. [Подробнее](https://localsend.org/) |
| **[KopiaUI](https://kopia.io/docs/installation/)**<br>Команда Kopia | Сохранять версии документов и фото по расписанию на другой носитель. | Пароль хранилища нужен для восстановления. Проверьте возврат файла из копии. [Подробнее](https://kopia.io/docs/faqs/) |
| **[Veeam Agent Free](https://www.veeam.com/products/free/microsoft-windows)**<br>Veeam Software | Сделать образ компьютера перед переустановкой или переносом на новый диск. | В бесплатной редакции одно задание. Подготовьте носитель восстановления и отдельный диск для копии. [Подробнее](https://helpcenter.veeam.com/docs/agentforwindows/userguide/scheduled_backup_job.html) |
| **[FreeFileSync](https://freefilesync.org/download.php)**<br>Zenju и участники | Сравнить две папки и просмотреть направления изменений перед синхронизацией. | Бесплатная стандартная редакция для личного использования. Проверьте направление копирования и удаления. [Подробнее](https://freefilesync.org/faq.php) |
| **[Syncthing](https://syncthing.net/downloads/)**<br>Команда Syncthing | Синхронизировать выбранные папки между устройствами без общего облачного диска. | Удаления тоже синхронизируются. Для восстановления храните отдельную резервную копию. [Подробнее](https://docs.syncthing.net/users/faq.html) |

[К разделам](#по-задачам)

<a id="net"></a>

## Браузер и пароли

| Программа и авторы | Задача | Перед установкой |
|---|---|---|
| **[Firefox](https://www.mozilla.org/ru/firefox/new/)**<br>Mozilla и участники | Получить второй браузер с отдельным профилем и расширениями. | Если нужен только отдельный рабочий профиль, сначала проверьте эту функцию в своём браузере. |
| **[uBlock Origin](https://addons.mozilla.org/ru/firefox/addon/ublock-origin/)**<br>Raymond Hill и участники | Использовать фильтрацию рекламы и трекеров в Firefox. | Ссылка ведёт на расширение для Firefox. Фильтры иногда мешают работе сайта. |
| **[KeePassXC](https://keepassxc.org/download/)**<br>Команда KeePassXC | Хранить пароли в локальной базе. Есть портативная версия для Windows. | Самостоятельно организуйте копирование базы и доступ к ней на другом устройстве. [Подробнее](https://github.com/keepassxreboot/keepassxc) |
| **[Bitwarden](https://bitwarden.com/download/)**<br>Bitwarden и сообщество | Пользоваться менеджером паролей на телефоне, ПК и в браузере. | Есть бесплатный личный тариф. Перед командным использованием проверьте условия и состав подписки. [Подробнее](https://bitwarden.com/pricing/) |

[К разделам](#по-задачам)

<a id="input"></a>

## Ввод и автоматизация

| Программа и авторы | Задача | Перед установкой |
|---|---|---|
| **[Espanso](https://espanso.org/docs/install/win/)**<br>Federico Terzi и команда Espanso | Подставлять шаблоны писем, адреса и часто повторяемый текст по сокращению. | Для своих подстановок нужно освоить YAML. Не храните пароли в шаблонах. [Подробнее](https://espanso.org/docs/get-started/) |
| **[AltSnap](https://github.com/RamonUnch/AltSnap/releases/latest)**<br>RamonUnch, на основе AltDrag Стефана Сундина | Передвигать окно и менять размер за любую точку с зажатым Alt. | Для редакторов со своими жестами Alt + мышь задайте исключения. [Подробнее](https://github.com/RamonUnch/AltSnap) |
| **[AutoHotkey v2](https://www.autohotkey.com/)**<br>Команда AutoHotkey | Создавать сочетания клавиш и небольшие сценарии для определённой программы. | У v1 и v2 разный синтаксис. Проверяйте текст скрипта перед запуском. [Подробнее](https://github.com/AutoHotkey/AutoHotkey) |
| **[Kanata](https://github.com/jtroo/kanata/releases/latest)**<br>jtroo и участники | Назначить клавише разное действие при нажатии и удержании. | Для сложных раскладок нужен файл конфигурации и работающий процесс. Простые переназначения есть в PowerToys. [Подробнее](https://github.com/jtroo/kanata) |

[К разделам](#по-задачам)

<a id="play"></a>

## Игры

| Программа и авторы | Задача | Перед установкой |
|---|---|---|
| **[Playnite](https://playnite.link/)**<br>Josef Němec и участники | Объединить библиотеки нескольких игровых магазинов в одном интерфейсе. | Некоторые игры по-прежнему запускают исходный клиент. Для одного магазина пользы меньше. [Подробнее](https://github.com/JosefNemec/Playnite) |
| **[CapFrameX](https://www.capframex.com/download)**<br>CXWorld и команда CapFrameX | Записать время кадров и сравнить плавность до и после изменения настроек. | Для честного сравнения повторите одну сцену при одинаковой нагрузке. Утилита сама не повышает FPS. [Подробнее](https://github.com/CXWorld/CapFrameX) |

[К разделам](#по-задачам)

<a id="dev"></a>

## Разработка

| Программа и авторы | Задача | Перед установкой |
|---|---|---|
| **[Git for Windows](https://git-scm.com/install/windows)**<br>Команда Git for Windows и сообщество Git | Вести историю изменений, сравнивать версии и работать с репозиториями. | Для скачивания готовых файлов с GitHub устанавливать Git необязательно. [Подробнее](https://gitforwindows.org/) |
| **[Visual Studio Code](https://code.visualstudio.com/download)**<br>Microsoft и сообщество Code – OSS | Редактировать проект с навигацией, Git и встроенным терминалом. | Ставьте расширения только под используемые языки и задачи. [Подробнее](https://github.com/microsoft/vscode) |
| **[PowerShell 7](https://github.com/PowerShell/PowerShell/releases/latest)**<br>Microsoft и сообщество PowerShell | Автоматизировать повторяющиеся задачи современными командами PowerShell. | Ставится рядом с Windows PowerShell. У старых модулей может быть другой набор поддерживаемых версий. [Подробнее](https://github.com/PowerShell/PowerShell) |
| **[Windows Terminal](https://apps.microsoft.com/detail/9n0dx20hk701)**<br>Microsoft и сообщество Windows Terminal | Держать несколько командных оболочек во вкладках и разделённых панелях. | На Windows 11 обычно уже есть. Сначала поищите «Терминал» в меню «Пуск». [Подробнее](https://github.com/microsoft/terminal) |
| **[fd](https://github.com/sharkdp/fd)**<br>David Peter и участники | Искать файлы по шаблону в каталоге проекта из терминала. | По умолчанию игнорирует скрытые файлы и некоторые исключения Git. |
| **[bat](https://github.com/sharkdp/bat)**<br>David Peter и участники | Читать код и конфигурацию с подсветкой синтаксиса в консоли. | Для правок понадобится редактор. |
| **[zoxide](https://github.com/ajeetdsouza/zoxide)**<br>Ajeet D’Souza и участники | Переходить к частым папкам по части пути. | Нужно один раз подключить инструмент в профиле оболочки. |

[К разделам](#по-задачам)
