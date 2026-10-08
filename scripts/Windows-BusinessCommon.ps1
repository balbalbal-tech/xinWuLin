# Shared only by the new Business playtest entry points. No legacy script changes.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
function Require-WindowsBusiness {
    if ($env:OS -ne 'Windows_NT' -or -not [Environment]::Is64BitProcess) {
        throw 'Use x64 PowerShell on Windows x64.'
    }
    if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) { throw '.NET SDK 8 is required.' }
    $sdks = & dotnet --list-sdks
    if ($LASTEXITCODE -ne 0 -or -not ($sdks -match '^8\.')) { throw '.NET SDK 8 is required.' }
    $info = & dotnet --info
    if ($LASTEXITCODE -ne 0 -or -not ($info -match 'win-x64')) { throw 'Use the x64 .NET SDK.' }
}
function Require-BusinessPath([string]$Path, [string]$Kind = 'Leaf') {
    if (-not (Test-Path -LiteralPath $Path -PathType $Kind)) { throw "Missing required $Kind path: $Path" }
    return (Resolve-Path -LiteralPath $Path).Path
}
