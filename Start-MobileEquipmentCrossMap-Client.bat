@echo off
setlocal DisableDelayedExpansion
title EXPERIMENTAL two-player equipment preview cross-map25/8 - Client
echo EXPERIMENTAL two-player equipment preview cross-map25/8 - separate save only.
rem Use the BAT location, not the caller's working directory.
set "PS=%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe"
rem A 32-bit cmd must use Sysnative to launch 64-bit PowerShell.
if exist "%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe" set "PS=%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe"
if not exist "%PS%" (
    echo Windows PowerShell was not found. Windows x64 is required.
    pause
    exit /b 1
)
set "EXTRA="
choice /C 12 /N /M "1 = Build/import first client, 2 = Reuse completed build for second client: "
if errorlevel 255 exit /b 1
if errorlevel 2 set "EXTRA=-SkipClientBuild"
"%PS%" -NoLogo -NoProfile -File "%~dp0scripts\Start-MobileRepeatedLocal.ps1" -Target Client -EquipmentCrossMap %EXTRA%
set "RESULT=%ERRORLEVEL%"
echo.
if not "%RESULT%"=="0" echo Client startup stopped with error %RESULT%. Read the message above. If script execution is blocked, review your PowerShell policy.
pause
exit /b %RESULT%

