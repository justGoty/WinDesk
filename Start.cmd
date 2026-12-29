@echo off
setlocal
pushd "%~dp0" || exit /b 1
powershell.exe -NoProfile -File ".\WinDesk.ps1" -Action Plan -Profile Work
set "rc=%errorlevel%"
popd
pause
exit /b %rc%
