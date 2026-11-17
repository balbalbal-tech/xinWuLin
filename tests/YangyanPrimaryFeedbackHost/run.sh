#!/usr/bin/env bash
set -euo pipefail
ROOT="${1:?checkout root}"; MAPS="${2:?verified original maps_s.pak}"; OUT="${3:?fresh private output}"; NATIVE="${4:?verified modern Lua bridge directory}"; DOTNET="${5:?dotnet executable}"
[[ ! -e "$OUT" ]] || { echo 'fresh private output required' >&2; exit 2; }
[[ -f "$MAPS" && -f "$NATIVE/libbusiness_lua.so" ]] || { echo 'verified maps or native Lua bridge missing' >&2; exit 2; }
mkdir -p "$OUT/dotnet-runtime"; chmod 700 "$OUT/dotnet-runtime"
export XDG_RUNTIME_DIR="$OUT/dotnet-runtime" DOTNET_ROOT="$(dirname "$DOTNET")" DOTNET_CLI_HOME="$OUT/dotnet-home"
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_GCHeapHardLimit="${DOTNET_GCHeapHardLimit:-0x180000000}"
export LD_LIBRARY_PATH="$NATIVE${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
echo "$(git -C "$ROOT" rev-parse HEAD)" > "$OUT/source.commit"
sha256sum "$MAPS" "$NATIVE/libbusiness_lua.so" > "$OUT/runtime-inputs.sha256"
run_logged() {
    local label="$1"; shift
    set +e
    "$@" > "$OUT/$label.log" 2>&1
    local rc=$?
    set -e
    echo "$rc" > "$OUT/$label.exit"
    if [[ "$rc" != 0 ]]; then cat "$OUT/$label.log"; exit "$rc"; fi
}
run_logged host-build "$DOTNET" build "$ROOT/server-business/Online/Jianxia2.BusinessHost.csproj" \
    -m:1 -p:UseSharedCompilation=false -p:BuildInParallel=false -p:NuGetAudit=false
HOST="$ROOT/server-business/Online/bin/Debug/net8.0"
sha256sum "$HOST/Jianxia2.BusinessHost.dll" "$HOST/Jianxia2.Shared.dll" > "$OUT/host.sha256"
run_logged fixture-build "$DOTNET" build "$ROOT/tests/YangyanPrimaryFeedbackHost/YangyanPrimaryFeedbackHost.csproj" \
    -m:1 -p:UseSharedCompilation=false -p:BuildInParallel=false -p:NuGetAudit=false -p:HostSnapshot="$HOST"
run_logged tcp "$DOTNET" "$ROOT/tests/YangyanPrimaryFeedbackHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" \
    "$ROOT" "$MAPS" "$OUT/tcp"
