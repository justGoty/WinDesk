#requires -Version 5.1
[CmdletBinding()]
param([string]$OutputDir = (Join-Path $PSScriptRoot '..\.local\bin'),[switch]$Check)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
$fx = Join-Path $env:SystemRoot 'Microsoft.NET\Framework64\v4.0.30319'
$compiler = Join-Path $fx 'csc.exe'
$OutputDir = [IO.Path]::GetFullPath($OutputDir)
[void][IO.Directory]::CreateDirectory($OutputDir)
$common = @('/nologo','/utf8output','/optimize+','/warnaserror+','/codepage:65001','/platform:anycpu',
  "/r:$fx\System.Web.Extensions.dll","/r:$fx\System.Xaml.dll","/r:$fx\WPF\WindowsBase.dll",
  "/r:$fx\WPF\PresentationFramework.dll","/r:$fx\WPF\PresentationCore.dll",
  "/resource:$root\catalog.json,catalog.json","/resource:$PSScriptRoot\Main.xaml,Main.xaml",
  "/resource:$root\assets\sunset.png,sunset.png","/resource:$root\assets\mist.png,mist.png",
  "/resource:$root\assets\night.png,night.png","/win32manifest:$PSScriptRoot\app.manifest",
  "$PSScriptRoot\Core.cs","$PSScriptRoot\Setup.cs","$PSScriptRoot\App.cs")
if ($Check) {
    $tester = Join-Path $OutputDir 'Check.exe'
    & $compiler '/target:exe' '/main:Checks' "/out:$tester" @common "$root\tests\Installer.cs"
    if ($LASTEXITCODE) { throw 'Test build failed.' }
    & $tester $OutputDir
    if ($LASTEXITCODE) { throw 'Installer checks failed.' }
}
$binary = Join-Path $OutputDir 'WinDesk.exe'
& $compiler '/target:winexe' '/main:WinDesk.Desktop' "/out:$binary" @common
if ($LASTEXITCODE) { throw 'Build failed.' }
Get-FileHash -LiteralPath $binary -Algorithm SHA256 | Select-Object Hash,Path
