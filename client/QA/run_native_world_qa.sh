#!/usr/bin/env bash
# Actual rendered client and standalone TCP server, disposable local account/save.
# Start from the cloud desktop terminal when its display/network namespace differs.
set -euo pipefail
umask 077
TARGET="$(cd "$(dirname "$0")/../.." && pwd)"
DOTNET="${DOTNET:-$(command -v dotnet || true)}"
GODOT_BIN="${GODOT_BIN:-$(command -v godot-mono || true)}"
[[ -x "$DOTNET" && -x "$GODOT_BIN" ]] || { echo 'Set DOTNET and GODOT_BIN to the approved development tools'; exit 2; }
[[ -n "${DISPLAY:-}${WAYLAND_DISPLAY:-}" ]] || { echo 'Rendered test requires an actual desktop display'; exit 2; }
OUT="${1:-$TARGET/client/QA/runs/native-$(date -u +%Y%m%d-%H%M%S)}"
mkdir -p "$OUT"; OUT="$(cd "$OUT" && pwd)"
export DOTNET_PROCESSOR_COUNT="${DOTNET_PROCESSOR_COUNT:-2}"
export DOTNET_GCHeapHardLimit="${DOTNET_GCHeapHardLimit:-0x40000000}"
export JIANXIA_QA_USERNAME="native_$(python3 -c 'import secrets;print(secrets.token_hex(7))')"
export JIANXIA_QA_PASSWORD="$(python3 -c 'import secrets;print("LocalOnly!"+secrets.token_hex(20))')"
export XDG_DATA_HOME="$OUT/xdg-data" XDG_CONFIG_HOME="$OUT/xdg-config" XDG_CACHE_HOME="$OUT/xdg-cache"
mkdir -p "$XDG_DATA_HOME" "$XDG_CONFIG_HOME" "$XDG_CACHE_HOME"
if [[ "${QA_BUILD:-1}" == 1 ]]; then
  "$DOTNET" build "$TARGET/server/Jianxia2.Server.csproj" --no-restore --disable-build-servers -m:1 -v quiet >"$OUT/server-build.log" 2>&1
  "$DOTNET" build "$TARGET/client/Jianxia2.Client.csproj" --no-restore --disable-build-servers -m:1 -v quiet >"$OUT/client-build.log" 2>&1
fi
SERVER_BUILD="${QA_SERVER_BUILD_DIR:-$TARGET/server/bin/Debug/net8.0}"
[[ -f "$SERVER_BUILD/Jianxia2.Server.dll" ]] || { echo 'Verified server assembly is missing'; exit 2; }
cp -a "$SERVER_BUILD" "$OUT/server-build"
PORT="$(python3 -c 'import socket;s=socket.socket();s.bind(("127.0.0.1",0));print(s.getsockname()[1]);s.close()')"
SERVER_PID=""
cleanup() {
  if [[ -n "$SERVER_PID" ]] && kill -0 "$SERVER_PID" 2>/dev/null; then
    kill -TERM "$SERVER_PID"; wait "$SERVER_PID" || true
  fi
}
trap cleanup EXIT INT TERM
"$DOTNET" "$OUT/server-build/Jianxia2.Server.dll" --port "$PORT" --unity-runtime \
  --data-dir "$OUT/save" --unity-data "$TARGET/server/data" \
  --rules "$TARGET/server/data/game_rules.json" --map "$TARGET/client/assets/maps/10001_wulingmeng/map.json" \
  --catalog "$TARGET/client/assets/maps/catalog.json" --world-rules "$TARGET/server/data/world_rules.json" >"$OUT/server.log" 2>&1 &
SERVER_PID=$!
for _ in $(seq 1 600); do
  grep -q 'ready: 127.0.0.1:' "$OUT/server.log" && break
  kill -0 "$SERVER_PID" 2>/dev/null || { echo 'Native server startup failed'; exit 1; }
  sleep .1
done
grep -q 'ready: 127.0.0.1:' "$OUT/server.log" || { echo 'Native server startup timed out'; exit 1; }
(cd "$TARGET"; git rev-parse HEAD; git diff --name-only) >"$OUT/checkpoint-and-working-files.txt"
sha256sum "$OUT/server-build/Jianxia2.Server.dll" "$OUT/server-build/Jianxia2.Shared.dll" \
  "$TARGET/client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll" "$TARGET/client/.godot/mono/temp/bin/Debug/Jianxia2.Shared.dll" >"$OUT/binaries.sha256"
set +e
timeout --signal=TERM --kill-after=5s 920s "$GODOT_BIN" --path "$TARGET/client" --audio-driver Dummy -- \
  "--server=127.0.0.1:$PORT" --qa-native "--qa-output=$OUT" >"$OUT/client.log" 2>&1
RC=$?
set -e
grep -E '^QA_(PASS|FAIL|SUITE|PROGRESS|NOT_RUN)' "$OUT/client.log" || true
if grep -Eq '(^ERROR:|Unhandled exception|^QA_FAIL )' "$OUT/client.log"; then RC=1; fi
if ! grep -q '^QA_SUITE PASS native-world' "$OUT/client.log"; then RC=1; fi
printf '%s\n' "$RC" >"$OUT/client.exit-code"
sha256sum -c "$OUT/binaries.sha256" >"$OUT/binaries-after.txt" 2>&1 || true
echo "Rendered native QA artifacts: $OUT"
exit "$RC"
