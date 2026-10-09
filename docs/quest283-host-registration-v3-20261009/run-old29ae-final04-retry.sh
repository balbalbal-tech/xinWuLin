#!/usr/bin/env bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a
source shared-game-dev-tools-20261009/env.sh
D=$PWD/quest283-host-registration-v3-20261009
TREE=$D/tree
OUT=$D/logs-final04/old29ae-retry-02
test ! -e "$OUT"
mkdir -p "$OUT" "$OUT/xdg-data" "$OUT/xdg-config" "$OUT/home"
export XDG_DATA_HOME="$OUT/xdg-data" XDG_CONFIG_HOME="$OUT/xdg-config" DOTNET_gcServer=0
sha256sum "$D/old29ae-client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll" > "$OUT/client-dll-before.sha256"
env DOTNET_GCHeapHardLimit=0x08000000 dotnet build "$TREE/tests/PathResyncHost/PathResyncHost.csproj" -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:CscEnvironment=DOTNET_GCHeapHardLimit=0x80000000 -p:NuGetAudit=false -p:UseSharedCompilation=false > "$OUT/build-host.log" 2>&1
PORT=19599
dotnet "$TREE/tests/PathResyncHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$TREE" "$MAPS_S_PAK" "$OUT" "$PORT" > "$OUT/host.log" 2>&1 & HPID=$!
cleanup(){ kill -TERM "$HPID" 2>/dev/null || true; for n in $(seq 1 20); do kill -0 "$HPID" 2>/dev/null || break; sleep .1; done; kill -KILL "$HPID" 2>/dev/null || true; wait "$HPID" 2>/dev/null || true; }
trap cleanup EXIT
for i in $(seq 1 300); do test -f "$OUT/ready" && break; if ! kill -0 "$HPID" 2>/dev/null; then cat "$OUT/host.log"; exit 1; fi; sleep .1; done
test -f "$OUT/ready"
env DOTNET_GCHeapHardLimit=0x08000000 dotnet build "$D/runtime-probes/gc-budget/GcBudgetProbe.csproj" --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:CscEnvironment=DOTNET_GCHeapHardLimit=0x80000000 -p:NuGetAudit=false > "$OUT/build-gc-budget.log" 2>&1
env DOTNET_GCHeapHardLimit=0x60000000 dotnet "$D/runtime-probes/gc-budget/bin/Debug/net8.0/GcBudgetProbe.dll" > "$OUT/effective-coreclr-budget.json"
HOME="$OUT/home" PATH_RESYNC_OUTPUT="$OUT" DOTNET_GCHeapHardLimit=0x60000000 timeout --foreground 150s "$GODOT_BIN" --headless --audio-driver Dummy --max-fps 60 --path "$D/old29ae-client" res://QA/PathResyncPoseProbe.tscn -- --business-port "$PORT" > "$OUT/client.log" 2>&1
for i in $(seq 1 100); do test -f "$OUT/stop" && break; sleep .1; done
test -f "$OUT/stop"
wait "$HPID";trap - EXIT
sha256sum "$D/old29ae-client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll" > "$OUT/client-dll-after.sha256"
cmp "$OUT/client-dll-before.sha256" "$OUT/client-dll-after.sha256"
tail -25 "$OUT/client.log"
