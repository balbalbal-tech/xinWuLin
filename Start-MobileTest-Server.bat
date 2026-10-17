@echo off
setlocal DisableDelayedExpansion
title Mobile test menu - Server
set "PS=%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe"
if exist "%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe" set "PS=%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe"
if not exist "%PS%" (
    echo Windows PowerShell was not found. Windows x64 is required.
    pause
    exit /b 1
)
"%PS%" -NoLogo -NoProfile -File "%~dp0scripts\Start-MobileTestMenu.ps1" -Target Server
set "RESULT=%ERRORLEVEL%"
echo.
if not "%RESULT%"=="0" echo Startup stopped with error %RESULT%. See the message above.
pause
exit /b %RESULT%
