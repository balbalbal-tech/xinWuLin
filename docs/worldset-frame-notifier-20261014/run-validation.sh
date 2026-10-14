#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
D="${DOTNET:-dotnet}"
TMP="$(mktemp -d)"
trap '"$D" build-server shutdown; rm -f "$TMP/NuGet.Config"; rmdir "$TMP"' EXIT
printf '%s\n' '<configuration><packageSources><clear /></packageSources></configuration>' > "$TMP/NuGet.Config"
for C in Debug Release; do
 "$D" build "$ROOT/tests/WorldSetFrameNotifier/WorldSetFrameNotifier.csproj" -c "$C" --configfile "$TMP/NuGet.Config" -m:1 -nr:false -p:UseSharedCompilation=false
 "$D" "$ROOT/tests/WorldSetFrameNotifier/bin/$C/net8.0/WorldSetFrameNotifier.dll"
done
python3 "$(dirname "$0")/verify-source.py"
