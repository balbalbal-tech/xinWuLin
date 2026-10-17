@echo off
setlocal DisableDelayedExpansion
title NEW DaxumiCombat test - Client
echo NEW DaxumiCombat test: IronSpear17 plus Daxumi. Learn GS35, GS38 and GS41 explicitly after level2.
echo NEW rule: server-resolved Weituo opens four seconds for one Daxumi. Original232 is not restored.
echo This paired preset uses a separate save; no old settings or progress are migrated.
set "PS=%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe"
if exist "%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe" set "PS=%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe"
if not exist "%PS%" (
    echo Windows PowerShell was not found. Windows x64 is required.
    pause
    exit /b 1
)
echo Start Start-MobileDaxumiCombat-Server.bat first and wait for its listening message.
set "EXTRA="
choice /C 12 /N /M "1 = Build/import first client, 2 = Reuse completed build for second client: "
if errorlevel 255 exit /b 1
if errorlevel 2 set "EXTRA=-SkipClientBuild"
"%PS%" -NoLogo -NoProfile -File "%~dp0scripts\Start-MobileRepeatedLocal.ps1" -Target Client -DaxumiCombatPreset %EXTRA%
set "RESULT=%ERRORLEVEL%"
echo.
if not "%RESULT%"=="0" echo DaxumiCombat startup stopped with error %RESULT%. Read the path or capability message above.
echo Help: docs\mobile-daxumi-combat-launcher\README.md
pause
exit /b %RESULT%
