param(
    [Parameter(Mandatory=$true)][string]$Godot,
    [ValidateRange(1024,65535)][int]$Port = 9001,
    [switch]$MobileBootstrap,
    [ValidateSet('ordinary')][string]$LaunchMode
)
if ($LaunchMode -eq 'ordinary' -and $MobileBootstrap) { throw 'Explicit ordinary mode cannot use MobileBootstrap.' }
. (Join-Path $PSScriptRoot 'Windows-BusinessCommon.ps1')
Require-WindowsBusiness
$Root = Split-Path $PSScriptRoot -Parent
$Godot = Require-BusinessPath $Godot
$Version = & $Godot --version
if ($LASTEXITCODE -ne 0 -or ($Version -join '') -notmatch '^4\.6\.3\..*mono') {
    throw 'Use Godot 4.6.3 .NET (mono), Windows x64, matching the client SDK.'
}
$null = Require-BusinessPath (Join-Path $Root 'client/Business/Business.tscn')
Push-Location $Root
try {
    & dotnet build client/Jianxia2.Client.csproj -c Debug -m:1 --nologo
    if ($LASTEXITCODE -ne 0) { throw 'Client build failed.' }
    & $Godot --headless --path (Join-Path $Root 'client') --editor --import --quit
    if ($LASTEXITCODE -ne 0) { throw 'Godot import failed.' }
    $ClientArguments = @('--path', (Join-Path $Root 'client'), 'res://Business/Business.tscn', '--', '--business-port', "$Port")
    if ($MobileBootstrap) { $ClientArguments += @('--business-world-profile', 'mobile-decompressed-bootstrap-v1') }
    & $Godot @ClientArguments
    if ($LASTEXITCODE -ne 0) { throw "Business client exited with code $LASTEXITCODE" }
} finally { Pop-Location }

