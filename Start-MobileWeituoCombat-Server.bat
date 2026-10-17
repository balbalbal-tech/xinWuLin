@echo off
setlocal DisableDelayedExpansion
title NEW WeituoCombat test - Server
echo NEW WeituoCombat test: Field15 plus GS38/11072; learn GS35 then Weituo from the wild elder.
echo This paired preset uses a separate save; no old settings or progress are migrated.
set "PS=%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe"
if exist "%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe" set "PS=%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe"
if not exist "%PS%" (
    echo Windows PowerShell was not found. Windows x64 is required.
    pause
    exit /b 1
)
"%PS%" -NoLogo -NoProfile -File "%~dp0scripts\Start-MobileRepeatedLocal.ps1" -Target Server -WeituoCombatPreset
set "RESULT=%ERRORLEVEL%"
echo.
if not "%RESULT%"=="0" echo WeituoCombat startup stopped with error %RESULT%. Read the path or capability message above.
echo Help: docs\mobile-weituo-combat-launcher\README.md
pause
exit /b %RESULT%
