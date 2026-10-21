#!/usr/bin/env bash
set -euo pipefail
ROOT="${1:?checkout}"; MAPS="${2:?original maps}"; HOST="${3:?new private33 Host output}"; CLIENT="${4:?matching Networking}"; NATIVE="${5:?source-built native Lua}"; OUT="${6:?fresh output}"; DOTNET="${7:?dotnet}"
[[ ! -e "$OUT" ]] || exit 2
HERE="$(cd -- "$(dirname -- "$0")" && pwd)"
export LD_LIBRARY_PATH="$NATIVE${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
"$DOTNET" build "$HERE/BawangFieldColdDiagnosticHost.csproj" -m:1 -p:UseSharedCompilation=false -p:BuildInParallel=false -p:NuGetAudit=false -p:HostSnapshot="$HOST" -p:ClientSnapshot="$CLIENT" > "$OUT.build.log" 2>&1
sha256sum "$HOST/Jianxia2.BusinessHost.dll" "$HOST/Jianxia2.Shared.dll" > "$OUT.binary.sha256"
set +e
"$DOTNET" "$HERE/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$MAPS" "$OUT" > "$OUT.log" 2>&1
rc=$?;echo "$rc" > "$OUT.exit";exit "$rc"
