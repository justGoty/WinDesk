#requires -Version 5.1
[CmdletBinding(SupportsShouldProcess=$true)]
param(
    [ValidateSet('Work','Dev','Play')][string]$Profile='Work',
    [ValidateSet('Plan','Apps','Tiles','Extensions','RestoreExtensions')][string]$Action='Plan',
    [ValidateSet('Downloads','Pictures','Off')][string]$Recent='Downloads',
    [string[]]$Only=@(),
    [switch]$Apply
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version 2.0
if ($env:OS -ne 'Windows_NT') { throw 'WinDesk рассчитан на Windows.' }
if ($Action -eq 'Plan' -and $Apply) { throw 'Выберите конкретное действие для -Apply.' }
if ($Action -notin @('Plan','Apps') -and $Only) { throw '-Only выбирает приложения только в Plan и Apps.' }
. (Join-Path $PSScriptRoot 'Desk.Core.ps1')
$catalog = Read-DeskCatalog
$state = Join-Path $env:LOCALAPPDATA 'WinDesk'
$build = [Environment]::OSVersion.Version.Build
$arch = if ($env:PROCESSOR_ARCHITEW6432) { $env:PROCESSOR_ARCHITEW6432 } else { $env:PROCESSOR_ARCHITECTURE }
$preview = !$Apply -or $WhatIfPreference
if ($preview) { "ПРОСМОТР  /  $Profile  /  сборка $build  /  $arch" }
else { "ПРИМЕНЕНИЕ  /  $Profile  /  $Action" }
if ($arch -ne 'AMD64' -or $build -lt 19041) {
    if (!$preview) { throw 'Автоматическое применение v0.1 рассчитано на Windows 10 2004+ и Windows 11 x64.' }
    'Для этой сборки или архитектуры доступен только просмотр.'
}
if ($Action -in @('Plan','Apps')) {
    $plan = @(Get-DeskPlan $catalog $Profile @(Get-DeskInventory) $Only)
    $labels = @{ Present='Уже есть'; Install='Установить'; Manual='Вручную' }
    foreach ($row in $plan) { '{0,-10} {1,-18} {2,-11} {3}' -f $row.Key,$row.Name,$labels[$row.Status],$row.Id }
    if ($plan.Status -contains 'Manual') { 'RustyFiles — https://rustyfiles.com/' }
    $wingetReady = [bool](Get-Command winget.exe -CommandType Application -ErrorAction SilentlyContinue)
    if (!$wingetReady) { 'Сначала установите или обновите «Установщик приложений» Microsoft с WinGet.' }
    if (!$preview -and $Action -eq 'Apps' -and $plan.Status -contains 'Install') {
        if (!$wingetReady) { throw 'WinGet недоступен.' }
        if ($PSCmdlet.ShouldProcess(($plan | Where-Object Status -eq 'Install' | Select-Object -ExpandProperty Name) -join ', ', 'Установить через WinGet')) {
            Install-DeskApps $plan
        }
    }
}
if ($Action -eq 'Tiles' -or ($Action -eq 'Plan' -and (!$Only -or $Only -contains 'Tiles'))) {
    $folder = switch ($Recent) {
        'Downloads' { Get-DeskDownloads }
        'Pictures' { [Environment]::GetFolderPath('MyPictures') }
        'Off' { '' }
    }
    $tiles = @(Get-DeskTiles $catalog $Profile $folder $Recent)
    'Группы PecoFence — ' + ($tiles.Title -join '  /  ')
    'Существующие названия пропускаются. Файлы не перемещаются.'
    if ($Recent -ne 'Off' -and !(Test-Path -LiteralPath $folder -PathType Container)) {
        if (!$preview) { throw 'Папка подборки не найдена. Выберите другой вариант -Recent.' }
        'Папка подборки не найдена. Выберите другой вариант -Recent.'
    }
    'Если RustyFiles рисует рабочий стол, сначала выберите в нём рабочий стол Windows.'
    if (!$preview -and $Action -eq 'Tiles') {
        $cli = Find-DeskFence
        if ($PSCmdlet.ShouldProcess('PecoFence','Сохранить настройки и создать отсутствующие группы')) {
            Set-DeskTiles $tiles $cli $state
        }
    }
}
if ($Action -in @('Plan','Extensions','RestoreExtensions')) {
    $reg = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced'
    $property = Get-ItemProperty -LiteralPath $reg -Name HideFileExt -ErrorAction SilentlyContinue
    $saved = Join-Path $state 'extensions-v1.txt'
    if ($null -eq $property) {
        'HideFileExt не задан. Настройте отображение расширений вручную.'
    } else {
        $current = $property.HideFileExt
        "Расширения в Проводнике Windows — $(if ($current -eq 1) {'скрыты'} else {'видны'})"
        if ($Action -eq 'RestoreExtensions') {
            if (!(Test-Path -LiteralPath $saved -PathType Leaf)) { 'Нет сохранённого значения.'; return }
            if ((Get-Content -LiteralPath $saved -Raw).Trim() -ne '1') { throw 'Неверный формат копии.' }
            'Вернуть исходное значение HideFileExt = 1.'
            if (!$preview -and $PSCmdlet.ShouldProcess('HKCU\Explorer\Advanced','Вернуть HideFileExt')) {
                Set-ItemProperty -LiteralPath $reg -Name HideFileExt -Value 1
                Remove-Item -LiteralPath $saved
            }
        } elseif ($Action -eq 'Extensions' -and $current -eq 1) {
            'Показать расширения файлов в системном Проводнике.'
            if (!$preview -and $PSCmdlet.ShouldProcess('HKCU\Explorer\Advanced','Сохранить и изменить HideFileExt')) {
                [void][IO.Directory]::CreateDirectory($state)
                if (!(Test-Path -LiteralPath $saved)) {
                    '1' | Out-File -LiteralPath $saved -NoClobber -Encoding ascii
                }
                if ((Get-Content -LiteralPath $saved -Raw).Trim() -ne '1') { throw 'Неверный формат копии.' }
                Set-ItemProperty -LiteralPath $reg -Name HideFileExt -Value 0
            }
        }
    }
}
if ($preview) { 'Настройки и программы не изменены.' }
