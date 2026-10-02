param([Parameter(Mandatory=$true)][string]$Godot, [string]$Server='127.0.0.1:9001')
$ErrorActionPreference='Stop'
$Root=Split-Path $PSScriptRoot -Parent
Push-Location $Root
try {
  dotnet build client/Jianxia2.Client.csproj --nologo --verbosity quiet
  if ($LASTEXITCODE -ne 0) { throw 'Client build failed' }
  & $Godot --headless --path client --editor --import --quit
  if ($LASTEXITCODE -ne 0) { throw 'Godot import failed' }
  & $Godot --path client -- "--server=$Server"
} finally { Pop-Location }
