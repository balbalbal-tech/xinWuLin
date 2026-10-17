@echo off
setlocal DisableDelayedExpansion
title NEW DaxumiCombat test - Server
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
"%PS%" -NoLogo -NoProfile -File "%~dp0scripts\Start-MobileRepeatedLocal.ps1" -Target Server -DaxumiCombatPreset
set "RESULT=%ERRORLEVEL%"
echo.
if not "%RESULT%"=="0" echo DaxumiCombat startup stopped with error %RESULT%. Read the path or capability message above.
echo Help: docs\mobile-daxumi-combat-launcher\README.md
pause
exit /b %RESULT%
