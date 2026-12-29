#requires -Version 5.1
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version 2.0
$Root = Split-Path $PSScriptRoot -Parent
function Test-Condition($ok,[string]$name) {
    if (-not $ok) { throw "FAIL $name" }
    Write-Output "OK $name"
}
function Test-Rejection([scriptblock]$Block, $Pattern) {
    try { & $Block | Out-Null } catch { if ($_.Exception.Message -match $Pattern) { return $true }; throw }
    return $false
}
. (Join-Path $Root 'Desk.Core.ps1')
$catalog = Read-DeskCatalog
$detected = @('rustyfiles','Everything 1.4.1.1032 (x86)','7-Zip 26.01 (x64)','GitHub Desktop','PowerShell 7-x64','Microsoft Visual Studio Code (User)')
$plan = @(Get-DeskPlan $catalog Dev $detected)
Test-Condition ($plan.Count -eq 10) 'Dev has ten distinct entries'
Test-Condition ((@($plan | Where-Object Status -eq 'Present')).Count -eq 5) 'already installed, including x86'
Test-Condition (($plan | Where-Object Key -eq 'Git').Status -eq 'Install') 'GitHub Desktop is not Git'
Test-Condition ((@(Get-DeskPlan $catalog Work @() | Where-Object Status -eq 'Manual')).Count -eq 1) 'RustyFiles is manual on clean hosts'
Test-Condition ((@(Get-DeskPlan $catalog Play @() | Where-Object Key -eq 'PowerToys')).Count -eq 0) 'light profile'
Test-Condition (Test-Rejection { Get-DeskPlan $catalog Play @() @('Git') } 'профил') 'reject package outside profile'
$small = @(Get-DeskPlan $catalog Work $detected @('Tiles','Files','Zip'))
Test-Condition ($small.Count -eq 3) 'explicit selection'
$script:calls = @()
function Invoke-DeskWinGet([string]$Id) { $script:calls += $Id }
Install-DeskApps $small
Test-Condition (($script:calls -join ',') -eq 'DayuanJiang.PecoFence') 'only missing selected packages'
$script:calls = @()
Install-DeskApps @(Get-DeskPlan $catalog Work ($detected + 'PecoFence') @('Tiles','Files','Zip'))
Test-Condition ($script:calls.Count -eq 0) 'second launch skips the same app'
$bad = Get-Content -LiteralPath (Join-Path $Root 'profiles.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$bad.apps.Tiles.id = 'Fake.App'
Test-Condition (Test-Rejection { Get-DeskPlan $bad Work @() } 'ID') 'reject altered package ID'
$tiles = @(Get-DeskTiles $catalog Dev 'C:\Users\Test Name\Downloads')
Test-Condition (($tiles.Title -join ',') -eq 'Код,Проекты,Загрузки за 7 дней') 'tile profile'
$recent = $tiles[-1].Arguments
Test-Condition (($recent -contains 'C:\Users\Test Name\Downloads') -and ($recent -contains '--within-days') -and ($recent[-1] -eq '7')) 'real folder is one argument'
$pictures = @(Get-DeskTiles $catalog Work 'C:\Images\Pictures' Pictures)
Test-Condition ($pictures[-1].Title -eq 'Фото за 7 дней' -and $pictures[-1].Arguments -contains 'C:\Images\Pictures') 'pictures view uses supplied folder'
Test-Condition (@(Get-DeskTiles $catalog Work '' Off).Count -eq 2) 'recent files may be omitted'
Test-Condition ((@(Read-DeskTitles '[]')).Count -eq 0) 'empty desktop'
Test-Condition ((@(Read-DeskTitles '[{"id":2,"title":"\u041a\u043e\u0434"}]'))[0] -eq 'Код') 'ASCII JSON and Cyrillic'
Test-Condition (Test-Rejection { Read-DeskTitles '{"message":"error"}' } 'формат') 'unexpected output stops layout'
Test-Condition (Test-Rejection { Read-DeskTitles '[{"title":"Test"}]' } 'формат') 'no ID stops layout'
$script:log = @()
$script:failExport = $false
$script:live = '[{"id":"a","title":"Код"}]'
function Invoke-DeskFence($Exe, [string[]]$Params) {
    $script:log += ($Params -join ' ')
    if ($Params[1] -eq 'list') { return $script:live }
    if ($Params[1] -eq 'export' -and !$script:failExport) {
        '{"fences":[]}' | Set-Content -LiteralPath $Params[2] -Encoding UTF8
    }
    return '{"ok":true}'
}
$state = Join-Path ([IO.Path]::GetTempPath()) ('WinDesk.Test.' + [guid]::NewGuid().ToString('N'))
try {
    Set-DeskTiles $tiles 'mock' $state | Out-Null
    Test-Condition ($script:log.Count -eq 4 -and $script:log[1] -like 'config export *' -and $script:log[2] -like 'fence create --title Проекты*') 'backup first, skips existing title'
    $script:log = @()
    $script:live = '[{"id":1,"title":"Код"},{"id":2,"title":"Проекты"},{"id":3,"title":"Загрузки за 7 дней"}]'
    Set-DeskTiles $tiles 'mock' $state | Out-Null
    Test-Condition ($script:log.Count -eq 1) 'no duplicate tiles or backups'
    $script:log = @()
    $script:live = '[]'
    $script:failExport = $true
    Test-Condition (Test-Rejection { Set-DeskTiles $tiles 'mock' $state } 'копи') 'missing export halts creation'
    Test-Condition ($script:log.Count -eq 2) 'no mutation on failed backup'
} finally {
    if (Test-Path -LiteralPath $state) {
        Get-ChildItem -LiteralPath $state -File -Filter 'Peco-*.json' | ForEach-Object { Remove-Item -LiteralPath $_.FullName }
        [IO.Directory]::Delete($state, $false)
    }
}
foreach ($mode in @('Plan','Apps','Tiles','Extensions','RestoreExtensions')) {
    $view = & (Join-Path $Root 'WinDesk.ps1') -Profile Work -Action $mode -WhatIf | Out-String
    Test-Condition ($view -match 'ПРОСМОТР') "read-only $mode"
}
$partial = & (Join-Path $Root 'WinDesk.ps1') -Profile Work -Only Zip -WhatIf | Out-String
Test-Condition ($partial -notmatch 'Группы PecoFence') 'skip tile plan if not selected'
$picturesView = & (Join-Path $Root 'WinDesk.ps1') -Profile Work -Recent Pictures | Out-String
Test-Condition ($picturesView -match 'Фото за 7 дней') 'pictures plan'
$now = Get-Date
$fake = @(
    [pscustomobject]@{ Extension='.lnk'; PSIsContainer=$false; Length=2048; CreationTime=$now; LastWriteTime=$now },
    [pscustomobject]@{ Extension='.url'; PSIsContainer=$false; Length=1024; CreationTime=$now; LastWriteTime=$now },
    [pscustomobject]@{ Extension=''; PSIsContainer=$true; CreationTime=$now; LastWriteTime=$now },
    [pscustomobject]@{ Extension='.txt'; PSIsContainer=$false; Length=1MB; CreationTime=$now.AddDays(-40); LastWriteTime=$now.AddDays(-40) },
    [pscustomobject]@{ Extension='.exe'; PSIsContainer=$false; Length=2MB; CreationTime=$now; LastWriteTime=$now.AddDays(-40) }
)
$stats = Measure-DeskItems $fake $now
Test-Condition ($stats.Files -eq 4 -and $stats.Shortcuts -eq 2 -and $stats.Folders -eq 1) 'counts exclude directories and distinguish shortcuts'
Test-Condition ($stats.Recent -eq 3 -and $stats.Older -eq 1 -and $stats.MiB -eq 3) 'recent files use creation and modification'
Test-Condition ((Measure-DeskItems @() $now).Files -eq 0) 'empty folder'
$brief = & (Join-Path $Root 'Review.ps1') | Out-String
Test-Condition ($brief -match 'Свободно' -and !$brief.Contains($env:USERPROFILE)) 'no private paths in overview'
