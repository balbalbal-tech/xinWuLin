@echo off
setlocal DisableDelayedExpansion
title NEW IronSpearCombat test - Client
echo NEW IronSpearCombat test: Field15 plus Weituo and one iron spear appearance; claim it from the wild elder.
echo This paired preset uses a separate save; no old settings or progress are migrated.
set "PS=%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe"
if exist "%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe" set "PS=%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe"
if not exist "%PS%" (
    echo Windows PowerShell was not found. Windows x64 is required.
    pause
    exit /b 1
)
echo Start Start-MobileIronSpearCombat-Server.bat first and wait for its listening message.
set "EXTRA="
choice /C 12 /N /M "1 = Build/import first client, 2 = Reuse completed build for second client: "
if errorlevel 255 exit /b 1
if errorlevel 2 set "EXTRA=-SkipClientBuild"
"%PS%" -NoLogo -NoProfile -File "%~dp0scripts\Start-MobileRepeatedLocal.ps1" -Target Client -IronSpearCombatPreset %EXTRA%
set "RESULT=%ERRORLEVEL%"
echo.
if not "%RESULT%"=="0" echo IronSpearCombat startup stopped with error %RESULT%. Read the path or capability message above.
echo Help: docs\mobile-iron-spear-inventory\README.md
pause
exit /b %RESULT%
