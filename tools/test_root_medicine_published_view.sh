#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
if [[ $# -ne 2 ]]; then echo "usage: $0 ORIGINAL_MAPS_PAK FRESH_PRIVATE_OUTPUT" >&2; exit 2; fi
MAPS="$(realpath "$1")"; OUT="$(realpath -m "$2")"
[[ -f "$MAPS" && ! -e "$OUT" && -f "$ROOT/server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll" ]] || { echo 'source-built Host, original maps and fresh output required' >&2; exit 2; }
DOTNET="${DOTNET:-dotnet}"
# Narrow fixture references the already source-built Host and actual Networking.
# It never builds/runs an original GS executable. Caller supplies source-built
# Lua bridge via LD_LIBRARY_PATH. Private outputs contain synthetic accounts;
# publish only the explicitly filtered gameplay wire and summaries, not saves.
"$DOTNET" build "$ROOT/tests/RootMedicineIdleSupplyHost/RootMedicineIdleSupplyHost.csproj" --nologo -m:1 -p:UseSharedCompilation=false
mkdir -p "$OUT"
for mode in normal before after guards; do
 "$DOTNET" "$ROOT/tests/RootMedicineIdleSupplyHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$MAPS" "$OUT/$mode" "$mode" | tee "$OUT/$mode.log"
done
