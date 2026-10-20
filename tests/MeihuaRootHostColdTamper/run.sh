#!/usr/bin/env bash
set -euo pipefail
ROOT="${1:?checkout root}"; MAPS="${2:?verified original maps_s.pak}"; HOST="${3:?frozen Host output directory}"; NATIVE="${4:?source-built modern Lua bridge directory}"; SAVE="${5:?actual positive Meihua TCP save}"; OUT="${6:?fresh private tamper output path}"; DOTNET="${7:?dotnet executable}"
[[ ! -e "$OUT" ]] || { echo 'fresh output required' >&2; exit 2; }
HERE="$(cd -- "$(dirname -- "$0")" && pwd)"
export DOTNET_ROOT="$(dirname "$DOTNET")" LD_LIBRARY_PATH="$NATIVE${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
"$DOTNET" build "$HERE/MeihuaRootHostColdTamper.csproj" -m:1 -p:UseSharedCompilation=false -p:BuildInParallel=false -p:NuGetAudit=false -p:HostSnapshot="$HOST" > "$OUT.build.log" 2>&1
sha256sum "$HOST/Jianxia2.BusinessHost.dll" "$HOST/Jianxia2.Shared.dll" > "$OUT.binary.sha256"
set +e
"$DOTNET" "$HERE/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$MAPS" "$SAVE" "$OUT" > "$OUT.log" 2>&1
rc=$?; echo "$rc" > "$OUT.exit"; exit "$rc"
