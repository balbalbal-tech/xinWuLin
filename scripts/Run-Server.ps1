param([int]$Port=9001)
$ErrorActionPreference='Stop'
$Root=Split-Path $PSScriptRoot -Parent
Push-Location $Root
try {
  dotnet build server/Jianxia2.Server.csproj --nologo --verbosity quiet
  if ($LASTEXITCODE -ne 0) { throw 'Server build failed' }
  dotnet server/bin/Debug/net8.0/Jianxia2.Server.dll --port $Port --data-dir "$Root/runtime/saves" --rules "$Root/server/data/game_rules.json" --map "$Root/client/assets/maps/10001_wulingmeng/map.json" --catalog "$Root/client/assets/maps/catalog.json" --world-rules "$Root/server/data/world_rules.json"
} finally { Pop-Location }
