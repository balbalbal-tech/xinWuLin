@echo off
setlocal DisableDelayedExpansion
title Mobile world entry - Server
echo Enter / 1 = OLD equipment cross-map mode on port 9001.
echo Type 27 at the menu = NEW 31-map combat and source motion on port 9007.
echo Type 26 = NEW read-only 31-map mode; old save profiles are NOT migrated.
rem Use the BAT location, not the caller's working directory.
set "PS=%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe"
rem A 32-bit cmd must use Sysnative to launch 64-bit PowerShell.
if exist "%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe" set "PS=%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe"
if not exist "%PS%" (
    echo Windows PowerShell was not found. Windows x64 is required.
    pause
    exit /b 1
)
"%PS%" -NoLogo -NoProfile -File "%~dp0scripts\Start-MobileEquipmentCrossMapMenu.ps1" -Target Server
set "RESULT=%ERRORLEVEL%"
echo.
if not "%RESULT%"=="0" echo Server startup stopped with error %RESULT%. Read the message above. If script execution is blocked, review your PowerShell policy.
pause
exit /b %RESULT%

