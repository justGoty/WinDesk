# WinDesk

Собери удобный рабочий стол Windows 10 или 11. Выбери обои, разложи ярлыки по группам и оставь в доке только нужные программы.

**[Скачать конфигуратор](https://github.com/justGoty/WinDesk/releases/latest/download/WinDesk.html)** · [Весь набор ZIP](https://github.com/justGoty/WinDesk/releases/latest/download/WinDesk.zip) · [Инструкция](SETUP.md) · [Авторы и источники](CREDITS.md)

[![Пример рабочего стола с доком, группами ярлыков и подборкой загрузок](assets/preview.png)](https://github.com/justGoty/WinDesk/releases/latest/download/WinDesk.html)

## Как получить такой рабочий стол

1. **Обои.** Выбери [Закат](https://raw.githubusercontent.com/justGoty/WinDesk/main/assets/sunset.png), [Туман](https://raw.githubusercontent.com/justGoty/WinDesk/main/assets/mist.png) или [Ночь](https://raw.githubusercontent.com/justGoty/WinDesk/main/assets/night.png). Сохрани PNG и назначь фоном через правую кнопку мыши.
2. **Файлы и док.** Установи [RustyFiles](https://rustyfiles.com/). В настройках Dock and desktop включи док и **Use Windows’ own desktop**, чтобы плитки оставались видны поверх рабочего стола Windows.
3. **Плитки.** Установи [PecoFence](https://pecofence.jiang.jp/ru/), создай группы «Работа» и «Проекты» и перетащи туда ярлыки. Для свежих файлов добавь умную папку с загрузками за семь дней.

На картинке пример раскладки. Расположение ярлыков и вид дока настраиваются вручную. Для этих трёх шагов терминал не нужен.

## Каталог программ

Нажми название для перехода к официальной загрузке. Можно установить только то, что пригодится.

| Программа | Для чего | Автор или команда |
|---|---|---|
| [RustyFiles](https://rustyfiles.com/) | Файловый менеджер с вкладками, доком и предпросмотром | [Özer Güzel](https://github.com/gelenmedya/rustyfiles) |
| [PecoFence](https://pecofence.jiang.jp/ru/) | Прозрачные группы ярлыков, вкладки и папки на рабочем столе | [Dayuan Jiang](https://github.com/DayuanJiang/PecoFence) |
| [Everything](https://www.voidtools.com/downloads/) | Поиск файлов и папок по имени | [David Carpenter, voidtools](https://www.voidtools.com/about/) |
| [7-Zip](https://www.7-zip.org/download.html) | Распаковка и создание архивов | [Igor Pavlov](https://www.7-zip.org/) |
| [PowerToys](https://learn.microsoft.com/ru-ru/windows/powertoys/install) | Зоны окон, запуск набора приложений и массовое переименование | [Microsoft и сообщество](https://github.com/microsoft/PowerToys) |
| [LocalSend](https://localsend.org/download?os=windows) | Передача файлов между телефоном и ПК в одной сети | [Tien Nam Do и сообщество](https://github.com/localsend/localsend) |
| [Git for Windows](https://git-scm.com/install/windows) | Контроль версий | [Git for Windows](https://github.com/git-for-windows/git) |
| [Visual Studio Code](https://code.visualstudio.com/download) | Редактор кода | [Microsoft и участники Code – OSS](https://github.com/microsoft/vscode) |
| [PowerShell 7](https://github.com/PowerShell/PowerShell/releases/latest) | Автоматизация и скрипты | [Microsoft и сообщество](https://github.com/PowerShell/PowerShell) |
| [Windows Terminal](https://apps.microsoft.com/detail/9n0dx20hk701) | Терминал с вкладками и профилями | [Microsoft и сообщество](https://github.com/microsoft/terminal) |

**[Ещё утилиты и альтернативы](CREDITS.md#more)** — виджеты, живые обои, снимки экрана, текстовые шаблоны и автоматическая раскладка окон.

## Три готовые подборки

| Профиль | Что входит |
|---|---|
| Игры | RustyFiles, PecoFence, Everything и 7-Zip |
| Работа | Всё из «Игр» плюс PowerToys и LocalSend |
| Код | Всё из «Работы» плюс Git, VS Code, PowerShell 7 и Windows Terminal |

Открой скачанный **WinDesk.html** в браузере. Меняй профиль и цвета, снимай лишние галочки. Кнопка «Скачать список» сохранит выбранные ссылки и имена авторов в обычном текстовом файле. Архив содержит конфигуратор, обои, документацию и дополнительные скрипты. Установщики программ загружаются у разработчиков.

## Если хочется автоматизации

Распакуй [WinDesk.zip](https://github.com/justGoty/WinDesk/releases/latest/download/WinDesk.zip) и открой `Start.cmd` для просмотра плана. Скрипты умеют пропускать обнаруженные программы, ставить выбранные через WinGet и создавать группы в запущенном PecoFence. RustyFiles устанавливается вручную. Изменения требуют отдельного действия с `-Apply`. См. [команды и откат](SETUP.md).

Для автоматического применения нужна Windows x64, Windows PowerShell 5.1 или PowerShell 7 и современный WinGet. Для Windows 11 с PecoFence ориентируйся на 22H2 и новее. Перед установкой проверь требования на странице конкретного приложения. Сам конфигуратор работает в современном браузере.

---

WinDesk — независимая подборка. Права на программы и торговые марки принадлежат их владельцам. [Кому принадлежит каждый проект и что использовано в WinDesk](CREDITS.md).
