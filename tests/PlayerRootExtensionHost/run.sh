#!/usr/bin/env bash
set -euo pipefail
ROOT="${1:?checkout root}"; MAPS="${2:?verified original maps_s.pak}"; HOST="${3:?frozen built Host output directory}"; CLIENT="${4:?matching frozen client Networking directory}"; NATIVE="${5:?NEW modern Lua bridge directory}"; OUT="${6:?fresh evidence directory}"; DOTNET="${7:?dotnet executable}"
shift 7
[[ ! -e "$OUT" ]] || { echo "fresh evidence directory required" >&2; exit 2; }
mkdir -p "$OUT"
export DOTNET_ROOT="$(dirname "$DOTNET")" DOTNET_CLI_HOME="$OUT/dotnet-home" LD_LIBRARY_PATH="$NATIVE${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
set +e
"$DOTNET" build "$ROOT/tests/PlayerRootExtensionHost/PlayerRootExtensionHost.csproj" -m:1 -p:UseSharedCompilation=false -p:BuildInParallel=false -p:HostSnapshot="$HOST" -p:ClientSnapshot="$CLIENT" > "$OUT/build.log" 2>&1
rc=$?; echo "$rc" > "$OUT/build.exit"; [[ "$rc" == 0 ]] || exit "$rc"
"$DOTNET" "$ROOT/tests/PlayerRootExtensionHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$MAPS" "$OUT/tcp" "$@" > "$OUT/tcp.log" 2>&1
rc=$?; echo "$rc" > "$OUT/tcp.exit"; exit "$rc"
