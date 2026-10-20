#!/usr/bin/env bash
set -euo pipefail
ROOT="${1:?checkout root}"; MAPS="${2:?verified maps_s.pak}"; HOST="${3:?matching frozen Host output}"; NATIVE="${4:?source-built modern Lua directory}"; DOTNET="${5:?dotnet executable}"; SAVE="${6:?actual successful post-K TCP save to copy}"; OUT="${7:?fresh tamper output}"
[[ ! -e "$OUT" ]] || { echo 'fresh output required' >&2; exit 2; }
export DOTNET_ROOT="$(dirname "$DOTNET")" LD_LIBRARY_PATH="$NATIVE${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
"$DOTNET" build "$ROOT/tests/WuyingThreeHostColdTamper/ColdTamper.csproj" -m:1 -p:UseSharedCompilation=false -p:BuildInParallel=false -p:HostSnapshot="$HOST" > "$OUT.build.log" 2>&1
set +e
"$DOTNET" "$ROOT/tests/WuyingThreeHostColdTamper/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$MAPS" "$SAVE" "$OUT" > "$OUT.log" 2>&1
rc=$?; echo "$rc" > "$OUT.exit"; exit "$rc"
