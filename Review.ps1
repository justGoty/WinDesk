#requires -Version 5.1
# No network requests, no contents or file names in the report.
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version 2.0
. (Join-Path $PSScriptRoot 'Desk.Core.ps1')
$os = Get-ItemProperty -LiteralPath 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion'
$now = Get-Date
"Windows — сборка $($os.CurrentBuild).$($os.UBR). Дата обзора — $($now.ToString('yyyy-MM-dd'))."
'Локальные диски'
foreach ($drive in [IO.DriveInfo]::GetDrives()) {
    if ($drive.DriveType -ne 'Fixed' -or !$drive.IsReady) { continue }
    '{0} Свободно {1:N1} из {2:N1} ГиБ ({3:P0})' -f $drive.Name,($drive.AvailableFreeSpace / 1GB),($drive.TotalSize / 1GB),($drive.AvailableFreeSpace / $drive.TotalSize)
}
'Верхний уровень папок. Размер учитывает только файлы на этом уровне.'
$areas = [ordered]@{
    'Рабочий стол' = @([Environment]::GetFolderPath('DesktopDirectory'),[Environment]::GetFolderPath('CommonDesktopDirectory'))
    'Загрузки' = @(Get-DeskDownloads)
    'Изображения' = @([Environment]::GetFolderPath('MyPictures'))
}
foreach ($place in $areas.Keys) {
    $dirs = @($areas[$place] | Where-Object { $_ -and (Test-Path -LiteralPath $_ -PathType Container -ErrorAction SilentlyContinue) } | Select-Object -Unique)
    if (!$dirs.Count) { "$place — папка недоступна"; continue }
    try {
        $items = @(Get-ChildItem -LiteralPath $dirs -ErrorAction Stop)
        $s = Measure-DeskItems $items $now
        "$place — папок $($s.Folders), файлов $($s.Files), из них ярлыков $($s.Shortcuts). За 7 дней $($s.Recent), старше 30 дней $($s.Older). Всего $($s.MiB) МиБ."
    } catch { "$place — чтение недоступно" }
}
try {
    $repeat = @(Get-CimInstance -ClassName Win32_StartupCommand -ErrorAction Stop |
        Group-Object -Property Name | Where-Object { $_.Count -gt 1 })
    "Повторяющихся названий в автозагрузке — $($repeat.Count). Сравните их вручную в диспетчере задач."
} catch { 'Информация об автозагрузке недоступна.' }
