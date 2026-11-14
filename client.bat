@echo off
setlocal DisableDelayedExpansion
rem Always use this project root, including paths containing spaces.
set "RESULT=1"
pushd "%~dp0"
if errorlevel 1 goto finish
set "PS=%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe"
rem A 32-bit cmd must use Sysnative to launch 64-bit PowerShell.
if exist "%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe" set "PS=%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe"
if not exist "%PS%" (
    echo Windows PowerShell was not found. Windows x64 is required.
    goto cleanup
)
rem Explicit ordinary mode only; default Configured arguments stay unchanged.
if /I "%~1"=="ordinary" goto ordinary
if not exist "%~dp0scripts\Start-ConfiguredWorld.ps1" (
    echo Start-ConfiguredWorld.ps1 is missing. Restore the complete project.
    goto cleanup
)
"%PS%" -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\Start-ConfiguredWorld.ps1" -Target Client -All31Combat -All31SourceMotion -ManualLevel -RootEntry %*
set "RESULT=%ERRORLEVEL%"
goto cleanup
:ordinary
if not exist "%~dp0scripts\Run-BusinessClient.ps1" (
    echo Run-BusinessClient.ps1 is missing. Restore the complete project.
    goto cleanup
)
rem Consume the literal first word as a validated parameter; preserve percent-star.
"%PS%" -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\Run-BusinessClient.ps1" -LaunchMode %*
set "RESULT=%ERRORLEVEL%"
:cleanup
popd
:finish
if "%RESULT%"=="0" exit /b 0
echo Client startup stopped with error %RESULT%. Read the message above.
rem Set XINWULIN_NO_PAUSE=1 for scripted or non-interactive invocation.
if defined XINWULIN_NO_PAUSE exit /b %RESULT%
pause
exit /b %RESULT%
