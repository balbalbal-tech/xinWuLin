#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT"
command -v dotnet >/dev/null || { echo '.NET 8 SDK is required (https://dotnet.microsoft.com/download/dotnet/8.0)' >&2; exit 1; }
dotnet build server/Jianxia2.Server.csproj --nologo --verbosity quiet
exec dotnet server/bin/Debug/net8.0/Jianxia2.Server.dll --data-dir "$ROOT/runtime/saves" --rules "$ROOT/server/data/game_rules.json" --map "$ROOT/client/assets/maps/10001_wulingmeng/map.json" --catalog "$ROOT/client/assets/maps/catalog.json" --world-rules "$ROOT/server/data/world_rules.json" "$@"
