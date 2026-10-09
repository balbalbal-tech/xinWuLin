#!/usr/bin/env bash
set -euo pipefail
ROOT=/workspace/scratch/82170c2f696a
source "$ROOT/shared-game-dev-tools-20261009/env.sh"
SRC="$ROOT/avatar-locomotion-live-20261009/main15583"
OUT="${1:?output directory}"
HOST_DLL="${2:-$SRC/server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll}"
PORT=19531
mkdir -p "$OUT/home" "$OUT/xdg-data"
DOTNET_GCHeapHardLimit=0x40000000 dotnet "$HOST_DLL" \
 --business-data "$SRC/server-business/ModernLua/data/npc-learning" --maps "$MAPS_S_PAK" \
 --data-dir "$OUT/save" --adventure-navigation "$SRC/server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz" --port "$PORT" > "$OUT/host.log" 2>&1 & HPID=$!
cleanup(){ kill -TERM "$HPID" 2>/dev/null || true; wait "$HPID" 2>/dev/null || true; }
trap cleanup EXIT
for i in $(seq 1 100); do if grep -q 'listening' "$OUT/host.log"; then break; fi; if ! kill -0 "$HPID" 2>/dev/null; then cat "$OUT/host.log"; exit 1; fi; sleep .1; done
grep -q listening "$OUT/host.log"
HOME="$OUT/home" XDG_DATA_HOME="$OUT/xdg-data" MOVEMENT_TCP_PORT="$PORT" MOVEMENT_TCP_OUTPUT="$OUT" DOTNET_GCHeapHardLimit=0x40000000 \
 "$GODOT_BIN" --headless --max-fps 60 --path "$ROOT/avatar-locomotion-live-20261009/main15583/client" res://QA/MovementTcpCadenceProbe.tscn > "$OUT/client.log" 2>&1
cat "$OUT/client.log"
