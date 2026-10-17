@echo off
setlocal DisableDelayedExpansion
title NEW FieldCombat test - Server
echo NEW FieldCombat test: 29 wanderers, three received-hit chasers, HP/MP shortcuts.
echo This paired preset uses a separate save; no old settings or progress are migrated.
set "PS=%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe"
if exist "%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe" set "PS=%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe"
if not exist "%PS%" (
    echo Windows PowerShell was not found. Windows x64 is required.
    pause
    exit /b 1
)
"%PS%" -NoLogo -NoProfile -File "%~dp0scripts\Start-MobileRepeatedLocal.ps1" -Target Server -FieldCombatPreset
set "RESULT=%ERRORLEVEL%"
echo.
if not "%RESULT%"=="0" echo FieldCombat startup stopped with error %RESULT%. Read the path or capability message above.
echo Help: docs\mobile-field-combat-launcher\README.md
pause
exit /b %RESULT%
