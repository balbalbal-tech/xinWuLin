#!/usr/bin/env bash
set -euo pipefail
ROOT="${1:?checkout root}"; MAPS="${2:?verified original maps_s.pak}"
HOST="${3:?frozen built Host output}"; CLIENT="${4:?matching client Networking snapshot}"
NATIVE="${5:?modern source-built Lua bridge directory}"; OUT="${6:?fresh private output}"
DOTNET="${7:?dotnet executable}"
shift 7
[[ ! -e "$OUT" ]] || { echo "fresh output required" >&2; exit 2; }
mkdir -p "$OUT"
export DOTNET_ROOT="$(dirname "$DOTNET")" DOTNET_CLI_HOME="$OUT/dotnet-home"
export LD_LIBRARY_PATH="$NATIVE${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
run_logged() {
    local label="$1"; shift
    set +e
    "$@" > "$OUT/$label.log" 2>&1
    local rc=$?
    set -e
    echo "$rc" > "$OUT/$label.exit"
    [[ "$rc" == 0 ]] || { cat "$OUT/$label.log"; exit "$rc"; }
}
run_logged build "$DOTNET" build "$ROOT/tests/AggregatedQiObserverHost/AggregatedQiObserverHost.csproj" \
    -m:1 -p:UseSharedCompilation=false -p:BuildInParallel=false -p:NuGetAudit=false \
    -p:HostSnapshot="$HOST" -p:ClientSnapshot="$CLIENT"
run_logged tcp "$DOTNET" "$ROOT/tests/AggregatedQiObserverHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" \
    "$ROOT" "$MAPS" "$OUT/tcp" "$@"
echo "Completed. Keep generated account/save directories private; do not include them in source delivery."
