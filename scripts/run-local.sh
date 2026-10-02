#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
mkdir -p "$ROOT/runtime/logs"
"$ROOT/scripts/run-server.sh" > "$ROOT/runtime/logs/server.log" 2>&1 &
SERVER_PID=$!
cleanup() { kill -TERM "$SERVER_PID" 2>/dev/null || true; wait "$SERVER_PID" 2>/dev/null || true; }
trap cleanup EXIT INT TERM
# Wait for the server build and listener before building the client; both projects
# share a dependency and must not race over its intermediate files on first run.
READY=0
for _ in $(seq 1 900); do
  if grep -q 'ready: 127.0.0.1:' "$ROOT/runtime/logs/server.log"; then READY=1; break; fi
  if ! kill -0 "$SERVER_PID" 2>/dev/null; then cat "$ROOT/runtime/logs/server.log" >&2; exit 1; fi
  sleep .1
done
[[ "$READY" == 1 ]] || { echo 'Server startup timed out; see runtime/logs/server.log' >&2; exit 1; }
# Server and client are launched in one process environment so localhost means the same host.
"$ROOT/scripts/run-client.sh" "$@"
