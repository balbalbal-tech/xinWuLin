# Shared only by the new Business playtest entry points. No legacy script changes.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
function Require-WindowsBusiness {
    if ($env:OS -ne 'Windows_NT' -or -not [Environment]::Is64BitProcess) {
        throw 'Use x64 PowerShell on Windows x64.'
    }
    $next = "Run 'where.exe dotnet' and 'dotnet --list-sdks' in a new terminal. Use the Windows x64 .NET 8 SDK for this launcher; a .NET runtime alone cannot build the projects. The launcher does not install software or change PATH."
    if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
        throw "The dotnet command was not found in this terminal. $next"
    }
    try { $sdks = @(& dotnet --list-sdks); $sdkExit = $LASTEXITCODE }
    catch { throw "The dotnet command exists but could not query installed SDKs. $next" }
    if ($sdkExit -ne 0) { throw "dotnet --list-sdks failed with exit code $sdkExit. $next" }
    $sdkLines = @($sdks | Where-Object { -not [string]::IsNullOrWhiteSpace([string]$_) })
    if ($sdkLines.Count -eq 0) {
        throw "The dotnet command is present, but it reported no installed SDK. A runtime/host alone is not sufficient. $next"
    }
    if (-not ($sdkLines -match '^8\.')) {
        throw "Installed SDKs were reported, but none is .NET SDK 8. This does not mean dotnet is missing. $next"
    }
    try { $info = & dotnet --info; $infoExit = $LASTEXITCODE }
    catch { throw "The dotnet command reported SDK 8 but could not query its runtime environment. $next" }
    if ($infoExit -ne 0) { throw "dotnet --info failed with exit code $infoExit. $next" }
    if (-not ($info -match 'win-x64')) { throw "SDK 8 was found, but the current dotnet environment does not report win-x64. Use the x64 .NET SDK. $next" }
}
function Require-BusinessPath([string]$Path, [string]$Kind = 'Leaf') {
    if (-not (Test-Path -LiteralPath $Path -PathType $Kind)) { throw "Missing required $Kind path: $Path" }
    return (Resolve-Path -LiteralPath $Path).Path
}
