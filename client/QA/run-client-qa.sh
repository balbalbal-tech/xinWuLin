#!/usr/bin/env bash
# Runs the actual Godot client twice against one disposable local server save.
# Start server and client from this SAME shell when execution namespaces differ.
set -euo pipefail
umask 077
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
TARGET="$(cd "$HERE/../.." && pwd)"
DOTNET="${DOTNET:-$(command -v dotnet || true)}"
GODOT="${GODOT:-${GODOT_BIN:-$(command -v godot-mono || command -v godot4-mono || true)}}"
[[ -x "$DOTNET" ]] || { echo 'Set DOTNET to the .NET 8 SDK executable' >&2; exit 1; }
[[ -x "$GODOT" ]] || { echo 'Set GODOT_BIN to the Godot 4.6.3 .NET executable' >&2; exit 1; }
if [[ "${QA_MAP_TOUR:-0}" == 1 && "${QA_HEADLESS:-1}" != 0 ]]; then
    echo 'Rendered map tour requires explicit QA_HEADLESS=0 and an available native display' >&2; exit 2
fi
OUT="${1:-$HERE/runs/$(date -u +%Y%m%d-%H%M%S)-$$}"
mkdir -p "$OUT"; OUT="$(cd "$OUT" && pwd)"
export DOTNET_ROOT="$(dirname "$DOTNET")" PATH="$(dirname "$DOTNET"):$PATH"
export DOTNET_CLI_HOME="${DOTNET_CLI_HOME:-/tmp/jianxia2-dotnet-home}"

export NUGET_HTTP_CACHE_PATH="${NUGET_HTTP_CACHE_PATH:-/tmp/jianxia2-nuget-http}" NUGET_SCRATCH="${NUGET_SCRATCH:-/tmp/jianxia2-nuget-scratch}"
export XDG_DATA_HOME="$OUT/xdg-data" XDG_CONFIG_HOME="$OUT/xdg-config" XDG_CACHE_HOME="$OUT/xdg-cache"
mkdir -p "$XDG_DATA_HOME" "$XDG_CONFIG_HOME" "$XDG_CACHE_HOME"
export JIANXIA_QA_USERNAME="qa_$(python3 -c 'import secrets;print(secrets.token_hex(7))')"
export JIANXIA_QA_PASSWORD="$(python3 -c 'import secrets;print("QaLocal!"+secrets.token_hex(20))')"
PORT="$(python3 -c 'import socket;s=socket.socket();s.bind(("127.0.0.1",0));print(s.getsockname()[1]);s.close()')"
SERVER_PID=""
cleanup() {
    if [[ -n "$SERVER_PID" ]] && kill -0 "$SERVER_PID" 2>/dev/null; then
        kill -TERM "$SERVER_PID" 2>/dev/null || true
        for _ in $(seq 1 50); do kill -0 "$SERVER_PID" 2>/dev/null || break; sleep .1; done
        if kill -0 "$SERVER_PID" 2>/dev/null; then kill -KILL "$SERVER_PID" 2>/dev/null || true; fi
        wait "$SERVER_PID" 2>/dev/null || true
    fi
    SERVER_PID=""
}
trap cleanup EXIT INT TERM
if [[ "${QA_BUILD:-1}" == 1 ]]; then
    "$DOTNET" build "$TARGET/server/Jianxia2.Server.csproj" -v minimal >"$OUT/build-server.log" 2>&1
    "$DOTNET" build "$TARGET/client/Jianxia2.Client.csproj" -v minimal >"$OUT/build-client.log" 2>&1
fi
# Pin server assemblies so a concurrent build cannot change the restart comparison.
cp -a "$TARGET/server/bin/Debug/net8.0" "$OUT/server-build"
(cd "$TARGET"; find client/QA client/UI client/World client/assets/audio/maps shared server -type f \( -name '*.cs' -o -name '*.json' -o -name '*.csproj' \) ! -path '*/obj/*' ! -path '*/bin/*' ! -path '*/QA/runs/*' -print0; printf 'client/Main.cs\0') | sort -z | (cd "$TARGET"; xargs -0 sha256sum) >"$OUT/source-before.sha256"
sha256sum "$OUT/server-build/Jianxia2.Server.dll" "$OUT/server-build/Jianxia2.Shared.dll" "$TARGET/client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll" "$TARGET/client/.godot/mono/temp/bin/Debug/Jianxia2.Shared.dll" >"$OUT/binaries-before.sha256"
if [[ "${QA_MAP_TOUR:-0}" == 1 ]]; then
    (cd "$TARGET"; find client/assets/maps -maxdepth 2 -type f -name '*.json' -print0 | sort -z | xargs -0 sha256sum) >"$OUT/maps-before.sha256"
fi
start_server() {
    "$DOTNET" "$OUT/server-build/Jianxia2.Server.dll" --port "$PORT" \
        --data-dir "$OUT/save" --rules "$TARGET/server/data/game_rules.json" \
        --map "$TARGET/client/assets/maps/10001_wulingmeng/map.json" \
        --catalog "$TARGET/client/assets/maps/catalog.json" --world-rules "$TARGET/server/data/world_rules.json" >"$OUT/server-$1.log" 2>&1 &
    SERVER_PID=$!
    for _ in $(seq 1 600); do
        if grep -q 'ready: 127.0.0.1:' "$OUT/server-$1.log"; then return; fi
        if ! kill -0 "$SERVER_PID" 2>/dev/null; then echo "QA server failed; see $OUT/server-$1.log"; return 1; fi
        sleep .1
    done
    echo "QA server startup timeout; see $OUT/server-$1.log"; return 1
}
run_client() {
    local phase="$1"; local display=(); local extra=(); local timeout_seconds=920
    if [[ "${QA_MAP_TOUR:-0}" == 1 ]]; then extra=(--qa-map-tour); timeout_seconds=1840; fi
    if [[ "${QA_HEADLESS:-1}" == 1 ]]; then display=(--headless); fi
    set +e
    timeout --signal=TERM --kill-after=5s "${timeout_seconds}s" "$GODOT" --verbose --audio-driver "${QA_AUDIO_DRIVER:-Dummy}" "${display[@]}" --path "$TARGET/client" -- \
        "--server=127.0.0.1:$PORT" --qa-suite "--qa-output=$OUT" "--qa-phase=$phase" "${extra[@]}" >"$OUT/client-$phase.log" 2>&1
    local rc=$?; set -e
    grep -E '^QA_(PASS|FAIL|SUITE|PROGRESS|NOT_RUN|MAP_CAPTURE)' "$OUT/client-$phase.log" || true
    if [[ "$rc" != 0 ]]; then echo "QA client $phase failed ($rc); see $OUT/client-$phase.log"; return "$rc"; fi
}
start_server initial
if [[ "${QA_MAP_TOUR:-0}" == 1 ]]; then
    if run_client map-tour; then tour_exit=0; else tour_exit=$?; fi
    printf '%s\n' "$tour_exit" >"$OUT/client-map-tour.exit-code"
    cleanup
else
    run_client exercise
    cleanup
    # This is a real OS process restart, preserving only the disposable disk save.
    start_server restarted
    run_client verify
    cleanup
fi
(cd "$TARGET"; sha256sum --check "$OUT/source-before.sha256") >"$OUT/source-after-check.log" 2>&1 || true
sha256sum --check "$OUT/binaries-before.sha256" >"$OUT/binaries-after-check.log" 2>&1 || true
if [[ -f "$OUT/maps-before.sha256" ]]; then
    (cd "$TARGET"; sha256sum --check "$OUT/maps-before.sha256") >"$OUT/maps-after-check.log" 2>&1 || true
fi
python3 "$HERE/summarize-client-qa.py" "$OUT"
echo "QA artifacts: $OUT"
