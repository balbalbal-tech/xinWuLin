#!/usr/bin/env bash
# QA only. Does not launch a host, build or modify product code/assets/save files.
# Root must run serially with a fresh isolated host save starting at map25.
set -euo pipefail
p="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
r="$(dirname "$p")"
case "${JX_CONFIGURED_WORLD_BATCH:-}" in 01|02|03|04|05|06) ;; *) echo 'Set JX_CONFIGURED_WORLD_BATCH=01..06' >&2; exit 64;; esac
(($# > 0)) && [[ "$1" == --configured-world-* ]] || { echo 'Supply original strict configured-world CLI arguments only' >&2; exit 64; }
source "$r/cumulative-compile-20261025/env.sh"
engine="$r/godot-mono-smoke-20261026/engine/Godot_v4.6.3-stable_mono_linux_x86_64/Godot_v4.6.3-stable_mono_linux.x86_64"
printf '%s  %s\n' cabf9ac16c55f8ca662da62e1f5908d3c35f765e312be62f104097bd8f78b987 "$engine" | sha256sum --check --status
for config in Release Debug; do
 printf '%s  %s\n' 8a55654f58e0206ee67b50dedc84614ca1e2719603a2de6646287246f7322991 "$p/.godot/mono/temp/bin/$config/Jianxia2.Client.dll" | sha256sum --check --status
done
export HOME="$p/runtime-home" XDG_CACHE_HOME="$p/runtime-cache" XDG_DATA_HOME="$p/runtime-data" XDG_CONFIG_HOME="$p/runtime-config" XDG_STATE_HOME="$p/runtime-state" DOTNET_CLI_HOME="$p/dotnet-home"
mkdir -p "$p/runtime-logs/map-batches"
exec 9> "$p/runtime-logs/map-batches/serial-engine.lock"
flock -n 9 || { echo 'Another map-batch engine is running; run serially' >&2; exit 73; }
export JX_CONFIGURED_WORLD_BATCH_RUN_ID="$(date -u +%Y%m%dT%H%M%SZ)-$$"
stem="$p/runtime-logs/map-batches/batch-$JX_CONFIGURED_WORLD_BATCH-$JX_CONFIGURED_WORLD_BATCH_RUN_ID"
args=(--headless --path "$p" res://qa/map_batches/configured_world_map_batch.tscn -- "$@")
printf '%q ' timeout --signal=TERM --kill-after=3s 117s "$engine" "${args[@]}" > "$stem.log.command"; printf '\n' >> "$stem.log.command"
date -u +%Y-%m-%dT%H:%M:%SZ > "$stem.log.start"
set +e
timeout --signal=TERM --kill-after=3s 117s "$engine" "${args[@]}" 2>&1 | tee "$stem.log"
code=${PIPESTATUS[0]}
set -e
printf '%s\n' "$code" > "$stem.log.engine-exit-code"
if grep -nE '^(ERROR:|SCRIPT ERROR:)' "$stem.log" > "$stem.log.engine-errors"; then
 echo 'Batch engine reported errors; do not count this as a clean pass' >&2
 [[ "$code" != 0 ]] || code=1
fi
if [[ "$code" == 0 ]]; then
 if ! python - "$stem.json" <<'PY'
import json,sys
from pathlib import Path
p=Path(sys.argv[1]);assert p.is_file(),'Missing batch probe report'
x=json.loads(p.read_text());assert x['status']=='PASS' and x['exitCode']==0,x.get('failedCheck')
assert [m['mapId'] for m in x['maps']]==x['plannedRoute']
assert all(m['status']=='PASS' and all(c['passed'] for c in m['checks']) for m in x['maps'])
print('VERIFIED_BATCH_REPORT',x['batchId'],'maps=',x['plannedRoute'],'elapsedMs=',x['elapsedMilliseconds'])
PY
 then code=1; fi
fi
printf '%s\n' "$code" > "$stem.log.exit-code"
date -u +%Y-%m-%dT%H:%M:%SZ > "$stem.log.end"
echo "Batch $JX_CONFIGURED_WORLD_BATCH exited $code; evidence: $stem.json and $stem.log"
exit "$code"
