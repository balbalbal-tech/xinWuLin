@echo off
setlocal DisableDelayedExpansion
title EXPERIMENTAL fresh map8 + repeated movement - Server
echo EXPERIMENTAL fresh map8 + repeated movement - separate save only.
rem Use the BAT location, not the caller's working directory.
set "PS=%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe"
rem A 32-bit cmd must use Sysnative to launch 64-bit PowerShell.
if exist "%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe" set "PS=%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe"
if not exist "%PS%" (
    echo Windows PowerShell was not found. Windows x64 is required.
    pause
    exit /b 1
)
"%PS%" -NoLogo -NoProfile -File "%~dp0scripts\Start-MobileRepeatedLocal.ps1" -Target Server -OrdinaryCreature -MobileMap 8
set "RESULT=%ERRORLEVEL%"
echo.
if not "%RESULT%"=="0" echo Server startup stopped with error %RESULT%. Read the message above. If script execution is blocked, review your PowerShell policy.
pause
exit /b %RESULT%

