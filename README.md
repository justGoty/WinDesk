# WinDesk

**[Скачать WinDesk.exe для Windows](https://github.com/justGoty/WinDesk/releases/latest/download/WinDesk.exe)** · [Все программы](CATALOG.md) · [Инструкция и откат](SETUP.md) · [Авторы](CREDITS.md) · [Версии и SHA-256](https://github.com/justGoty/WinDesk/releases/latest)

Выбери программы и настройки в одном окне. **WinDesk установит через WinGet 75 из 78 программ на выбор.** Для RustyFiles, FreeFileSync и uBlock Origin есть кнопки перехода к автору. Сторонние установщики в сборку не входят.

1. Запусти **WinDesk.exe** под своей учётной записью. Терминал не нужен.
2. Отметь программы или добавь один из пяти наборов. Галочки можно снять. Справа выбери, что настроить.
3. Проверь список, ознакомься с условиями выбранных программ и подтверди их. Нажми **«Установить и настроить»**. Ход установки виден в окне и в журнале.

Рассчитано на Windows 11 и Windows 10 22H2 x64 с [WinGet](https://learn.microsoft.com/en-us/windows/package-manager/winget/). Для загрузки нужен интернет. **EXE без цифровой подписи.** Windows может показать предупреждение или запрос прав администратора. Для проверки файла смотри [инструкцию](SETUP.md).

[![Окно WinDesk с программами для разработки и дополнительными настройками](assets/installer.png)](https://github.com/justGoty/WinDesk/releases/latest/download/WinDesk.exe)

## Быстрый выбор в WinDesk.exe

| Кнопка | Какие программы добавятся |
|---|---|
| Базовые | 7-Zip, Everything, PowerToys, LocalSend |
| Офис | LibreOffice, SumatraPDF, NAPS2, PDFsam Basic |
| Код | Git, VS Code, Windows Terminal, GitHub CLI, Node.js LTS, uv |
| ИИ | ChatGPT, Codex CLI, Ollama, uv |
| Игры | Playnite, CapFrameX, OBS Studio |

Наборы складываются без повторов. Чтобы после выбора набора увидеть остальные программы, сними «Только выбранные» или начни поиск. «Сбросить» очищает выбор. WinDesk пропускает приложения, которые WinGet распознал как установленные.

**Для программирования** можно добавить Python, Ruff, Rustup, Docker Desktop, Zed или GitHub Desktop. Галочка «Папка проекта для VS Code» создаст отдельный проект с примерами на Python и JavaScript, настройками отступов и рекомендациями расширений. [Подробнее о разработке](CATALOG.md#dev).

**Для локального ИИ** выбери Ollama для терминала или LM Studio либо Jan для работы в окне. Модель подбирается отдельно с учётом памяти компьютера. Для облачных сервисов нужно войти в свой аккаунт. WinDesk не запрашивает ключи и не оформляет подписки. [ИИ и модели](CATALOG.md#ai).

**Для рабочего стола** можно включить тёмную тему и показ расширений, установить обои, создать две группы в PecoFence. По умолчанию ничего не выбрано. Для некоторых приложений потребуется пройти первый запуск.

## Найти программу под задачу

| Задача | С чего начать |
|---|---|
| [Рабочий стол и окна](CATALOG.md#desk) | PecoFence для групп ярлыков, PowerToys для раскладки окон |
| [Файлы и поиск](CATALOG.md#files) | Everything для поиска по именам, QuickLook для просмотра по пробелу |
| [Мониторы и ноутбуки](CATALOG.md#hardware) | Twinkle Tray для яркости, Little Big Mouse для разных экранов |
| [Офис, сканы и PDF](CATALOG.md#work) | NAPS2 для сканирования с распознаванием, PDFsam Basic для сборки документов |
| [Фото, видео и звук](CATALOG.md#media) | ShareX для снимков с пометками, OBS для записи, HandBrake для сжатия |
| [Место на диске и диагностика](CATALOG.md#care) | WizTree для поиска больших файлов, CrystalDiskInfo для статуса накопителей |
| [Передача и резервные копии](CATALOG.md#storage) | LocalSend для телефона и ПК, KopiaUI для версий файлов |
| [Браузер и пароли](CATALOG.md#net) | KeePassXC для локальной базы, Bitwarden для нескольких устройств |
| [Горячие клавиши и автоматизация](CATALOG.md#input) | Espanso для шаблонов текста, AltSnap для управления окнами |
| [Игры](CATALOG.md#play) | Playnite для общей библиотеки, CapFrameX для анализа плавности |
| [Разработка](CATALOG.md#dev) | Git, VS Code, Python, инструменты GitHub и терминала |
| [ИИ и модели](CATALOG.md#ai) | ChatGPT и Codex CLI, локальные модели в Ollama, LM Studio или Jan |

**Хочешь собрать свой список?** Скачай [WinDesk.html](https://github.com/justGoty/WinDesk/releases/latest/download/WinDesk.html), открой его в браузере и перейди в «Каталог». Введи «сканы», «яркость» или «резервная копия». Нажми «В список» рядом с нужными программами, затем «Скачать список». Получишь текстовый файл со ссылками, авторами и ограничениями. Перенеси файл на нужный ПК и открой кнопкой «Из списка» в WinDesk.exe. Программа добавит знакомые ей ссылки в выбор. Проверь галочки перед установкой.

<details>
<summary>Как выглядит поиск в каталоге</summary>

![Поиск по названию и задаче, фильтры, авторы, ограничения и официальные ссылки](assets/catalog.png)

</details>

## Как оформить рабочий стол

[![Пример рабочего стола с доком, группами ярлыков и подборкой загрузок](assets/preview.png)](https://github.com/justGoty/WinDesk/releases/latest/download/WinDesk.html)

1. **Обои.** Выбери [Закат](https://raw.githubusercontent.com/justGoty/WinDesk/main/assets/sunset.png), [Туман](https://raw.githubusercontent.com/justGoty/WinDesk/main/assets/mist.png) или [Ночь](https://raw.githubusercontent.com/justGoty/WinDesk/main/assets/night.png). Сохрани PNG и назначь фоном через правую кнопку мыши.
2. **Файлы и док.** Установи [RustyFiles](https://rustyfiles.com/). В настройках Dock and desktop включи док и **Use Windows’ own desktop**, чтобы плитки оставались видны поверх рабочего стола Windows.
3. **Плитки.** В WinDesk.exe выбери «Запустить и настроить PecoFence». После создания групп «Работа» и «Проекты» перетащи туда ярлыки. Для свежих файлов добавь умную папку с загрузками за семь дней.

На картинке пример раскладки. Расположение ярлыков и вид дока настраиваются вручную. Для этих трёх шагов терминал не нужен.

## Ещё способы использования

- [Скачать WinDesk.html](https://github.com/justGoty/WinDesk/releases/latest/download/WinDesk.html) для просмотра каталога в браузере, сохранения списка TXT и выбора обоев. Вкладка «Рабочий стол» показывает три примера раскладки. Сам HTML ничего не устанавливает.
- [Скачать весь набор ZIP](https://github.com/justGoty/WinDesk/releases/latest/download/WinDesk.zip) с EXE, каталогом, обоями, исходниками и дополнительными скриптами PowerShell. `Start.cmd` показывает план классического профиля, команды применения приведены в [инструкции](SETUP.md).
- [Собрать из исходников и запустить проверки](SETUP.md#build). В релизе проверены выбор, обработка ответов WinGet и сборка очереди. Реальная установка всех пакетов на чистой Windows не проверялась.

---

WinDesk — независимая подборка. Права на приложения и торговые марки принадлежат их владельцам. [Разработчики и источники](CREDITS.md).
