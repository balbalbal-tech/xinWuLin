#!/usr/bin/env bash
# Run only while holding the shared serial build/engine lease.
set -euo pipefail
: "${DOTNET_ROOT:?Point to the approved .NET SDK}"
: "${GODOT_BIN:?Point to the approved Godot .NET executable}"
: "${NUGET_PACKAGES:?Point to the existing approved package cache}"
root="$(cd "$(dirname "$0")/../.." && pwd)"
out="${1:-$root/client/QA/warrant-results}"
mkdir -p "$out"
out="$(cd "$out" && pwd)"
# Retain the preceding experience, combat/replay and dialogue/lifecycle checks.
bash "$root/client/QA/run_wanted_experience_regression.sh" "$out/regressions"
export PATH="$DOTNET_ROOT:$PATH"
export DOTNET_CLI_HOME="$root/runtime/wanted-warrant-client/dotnet-home"
export XDG_DATA_HOME="$root/runtime/wanted-warrant-client/data"
export XDG_CONFIG_HOME="$root/runtime/wanted-warrant-client/config"
export XDG_CACHE_HOME="$root/runtime/wanted-warrant-client/cache"
mkdir -p "$DOTNET_CLI_HOME" "$XDG_DATA_HOME" "$XDG_CONFIG_HOME" "$XDG_CACHE_HOME"
env "WANTED_WARRANT_QA_REPORT=$out/WantedWarrantEnvelopeReport.json" \
    timeout --signal=TERM --kill-after=5s 180 "$GODOT_BIN" --headless --path "$root/client" \
    res://QA/WantedWarrantEnvelopeAcceptance.tscn > "$out/WantedWarrantEnvelopeRun.log" 2>&1
python3 - "$out/WantedWarrantEnvelopeReport.json" <<'PY'
import json,sys
report=json.load(open(sys.argv[1]))
assert report['success'], report
print(str(report['assertions'])+' warrant boundary assertions passed')
PY
if rg -n '^ERROR:|Unhandled exception' "$out/WantedWarrantEnvelopeRun.log"; then exit 1; fi
