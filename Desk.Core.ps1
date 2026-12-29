#requires -Version 5.1
function Read-DeskCatalog {
    Get-Content -LiteralPath (Join-Path $PSScriptRoot 'profiles.json') -Raw -Encoding UTF8 | ConvertFrom-Json
}
function Get-DeskInventory {
    $paths = @('HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\*',
               'HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\*',
               'HKLM:\Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\*')
    Get-ItemProperty -Path $paths -Name DisplayName -ErrorAction SilentlyContinue |
        Select-Object -ExpandProperty DisplayName -ErrorAction SilentlyContinue
    $apps = @{
        'pecofence.exe'='PecoFence'; 'rustyfiles.exe'='rustyfiles'
        'pwsh.exe'='PowerShell 7'; 'wt.exe'='Windows Terminal'
        'Everything.exe'='Everything'; 'PowerToys.exe'='PowerToys'
        'git.exe'='Git'; 'localsend_app.exe'='LocalSend'
    }
    foreach ($exe in $apps.Keys) {
        if ((Get-Command $exe -CommandType Application -ErrorAction SilentlyContinue) -or
            (Get-Process -Name ([IO.Path]::GetFileNameWithoutExtension($exe)) -ErrorAction SilentlyContinue)) {
            $apps[$exe]
        }
    }
    foreach ($file in @('rustyfiles\current\rustyfiles.exe','Programs\rustyfiles\rustyfiles.exe')) {
        if (Test-Path -LiteralPath (Join-Path $env:LOCALAPPDATA $file) -PathType Leaf) { 'rustyfiles' }
    }
}
function Get-DeskPlan($Catalog,[string]$Profile,[string[]]$Inventory,[string[]]$Only=@()) {
    $ids = @{
        Files=''; Tiles='DayuanJiang.PecoFence'; Search='voidtools.Everything'
        Zip='7zip.7zip'; Zones='Microsoft.PowerToys'; Share='LocalSend.LocalSend'
        Git='Git.Git'; Code='Microsoft.VisualStudioCode'; Shell='Microsoft.PowerShell'
        Terminal='Microsoft.WindowsTerminal'
    }
    $keys = @($Catalog.profiles.$Profile.apps | Select-Object -Unique)
    foreach ($pick in $Only) {
        if ($pick -notin $keys) { throw "Нет в профиле $Profile — $pick" }
    }
    foreach ($key in $keys) {
        if ($Only -and ($key -notin $Only)) { continue }
        $app = $Catalog.apps.$key
        if (!$ids.ContainsKey($key) -or [string]$app.id -cne $ids[$key]) { throw "Неизвестный ID для $key" }
        $status = if ($Inventory -match $app.match) { 'Present' } elseif ($app.id) { 'Install' } else { 'Manual' }
        [pscustomobject]@{ Key=$key; Name=$app.name; Id=$ids[$key]; Status=$status }
    }
}
function Invoke-DeskWinGet([string]$Id) {
    $winget = (Get-Command winget.exe -CommandType Application -ErrorAction Stop | Select-Object -First 1).Source
    & $winget install --id $Id --exact --source winget --no-upgrade
    if ($LASTEXITCODE -ne 0) { throw "WinGet вернул $LASTEXITCODE для $Id. Проверьте вывод и заново откройте план." }
}
function Install-DeskApps($Plan) {
    foreach ($item in $Plan) {
        if ($item.Status -eq 'Install') { Invoke-DeskWinGet $item.Id }
    }
}
function Get-DeskDownloads {
    $key = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Explorer\User Shell Folders'
    $id = '{374DE290-123F-4565-9164-39C4925E467B}'
    $path = Get-ItemProperty -LiteralPath $key -Name $id -ErrorAction SilentlyContinue
    if ($path -and $path.$id) { return [Environment]::ExpandEnvironmentVariables($path.$id) }
    Join-Path $env:USERPROFILE 'Downloads'
}
function Get-DeskTiles($Catalog,$Profile,[string]$Folder,[string]$Recent='Downloads') {
    foreach ($title in @($Catalog.profiles.$Profile.groups | Select-Object -Unique)) {
        if ($title -notmatch '^[\p{L}\d ][\p{L}\d _-]{0,40}$') { throw 'Проверьте название группы.' }
        [pscustomobject]@{Title=$title; Arguments=@('fence','create','--title',$title)}
    }
    if ($Recent -eq 'Off') { return }
    $label = if ($Recent -eq 'Pictures') { 'Фото за 7 дней' } else { 'Загрузки за 7 дней' }
    [pscustomobject]@{Title=$label; Arguments=@('fence','create','--title',$label,'--smart-folder',$Folder,'--within-days','7')}
}
function Read-DeskTitles([string]$Json) {
    $raw = $Json.Trim()
    if (!$raw.StartsWith('[')) { throw 'Неизвестный формат списка PecoFence.' }
    $list = $raw | ConvertFrom-Json -ErrorAction Stop
    if ($null -eq $list -and $raw -notmatch '^\[\s*\]$') { throw 'Неизвестный формат данных PecoFence.' }
    foreach ($item in $list) {
        if ($null -eq $item -or $item.PSObject.Properties.Name -notcontains 'id' -or
            $item.PSObject.Properties.Name -notcontains 'title' -or $null -eq $item.id -or
            $item.title -isnot [string]) { throw 'Неизвестный формат группы PecoFence.' }
        $item.title.Trim()
    }
}
function Find-DeskFence {
    $running = @(Get-Process -Name pecofence -ErrorAction SilentlyContinue)
    if (!$running.Count) { throw 'Сначала запустите PecoFence и завершите первую настройку.' }
    foreach ($process in $running) {
        if (!$process.Path) { continue }
        $neighbor = Join-Path (Split-Path $process.Path -Parent) 'pecofence-cli.exe'
        if (Test-Path -LiteralPath $neighbor -PathType Leaf) { return $neighbor }
    }
    $cmd = Get-Command pecofence-cli.exe -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($cmd) { return $cmd.Source }
    throw 'Не найден pecofence-cli.exe. Проверьте версию PecoFence и PATH.'
}
function Invoke-DeskFence($Exe,[string[]]$Params) {
    $output = & $Exe @Params --ascii
    if ($LASTEXITCODE -ne 0) { throw "PecoFence вернул $LASTEXITCODE. Проверьте группы перед повтором." }
    $output -join [Environment]::NewLine
}
function Set-DeskTiles($Tiles,[string]$Exe,[string]$State) {
    $titles = @(Read-DeskTitles (Invoke-DeskFence $Exe @('fence','list','--fields','id,title')))
    $missing = @($Tiles | Where-Object { $_.Title -notin $titles })
    if (!$missing.Count) { 'Все группы уже есть.'; return }
    [void][IO.Directory]::CreateDirectory($State)
    $export = Join-Path $State ('Peco-' + (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [guid]::NewGuid().ToString('N') + '.json')
    Invoke-DeskFence $Exe @('config','export',$export) | Out-Null
    if (!(Test-Path -LiteralPath $export -PathType Leaf)) { throw 'Нет резервной копии. Остановка.' }
    $backup = Get-Content -LiteralPath $export -Raw -Encoding UTF8 | ConvertFrom-Json -ErrorAction Stop
    if ($backup -isnot [pscustomobject] -or @($backup.PSObject.Properties).Count -eq 0) {
        throw 'Не удалось проверить резервную копию. Остановка.'
    }
    "Копия настроек PecoFence — $export"
    foreach ($tile in $missing) {
        Invoke-DeskFence $Exe $tile.Arguments | Out-Null
        "Добавлено — $($tile.Title)"
    }
}

function Measure-DeskItems([object[]]$Items, [datetime]$Now) {
    $files = 0; $links = 0; $dirs = 0; $recent = 0; $older = 0; $bytes = 0L
    foreach ($item in $Items) {
        if ($item.PSIsContainer) { $dirs++; continue }
        $bytes += $item.Length
        $files++
        if ($item.Extension -in @('.lnk','.url')) { $links++ }
        if ($item.CreationTime -ge $Now.AddDays(-7) -or $item.LastWriteTime -ge $Now.AddDays(-7)) { $recent++ }
        if ($item.CreationTime -lt $Now.AddDays(-30) -and $item.LastWriteTime -lt $Now.AddDays(-30)) { $older++ }
    }
    [pscustomobject]@{Files=$files; Folders=$dirs; Shortcuts=$links; Recent=$recent; Older=$older; MiB=[math]::Round($bytes/1MB,1)}
}
