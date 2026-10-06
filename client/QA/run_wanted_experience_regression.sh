#!/usr/bin/env bash
# Run only while holding the shared serial build/engine lease.
set -euo pipefail
: "${DOTNET_ROOT:?Point to the approved .NET SDK}"
: "${GODOT_BIN:?Point to the approved Godot .NET executable}"
: "${NUGET_PACKAGES:?Point to the existing approved package cache}"
root="$(cd "$(dirname "$0")/../.." && pwd)"
out="${1:-$root/client/QA/experience-results}"
mkdir -p "$out"
out="$(cd "$out" && pwd)"
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
export DOTNET_GENERATE_ASPNET_CERTIFICATE=false
# This already rebuilds once and retains the full combat/replay/legacy suites.
bash "$root/client/QA/run_wanted_combat_regression.sh" "$out/regressions"
export PATH="$DOTNET_ROOT:$PATH"
export DOTNET_CLI_HOME="$root/runtime/wanted-experience-client/dotnet-home"
export XDG_DATA_HOME="$root/runtime/wanted-experience-client/data"
export XDG_CONFIG_HOME="$root/runtime/wanted-experience-client/config"
export XDG_CACHE_HOME="$root/runtime/wanted-experience-client/cache"
mkdir -p "$DOTNET_CLI_HOME" "$XDG_DATA_HOME" "$XDG_CONFIG_HOME" "$XDG_CACHE_HOME"
env "WANTED_EXPERIENCE_QA_REPORT=$out/WantedExperienceEnvelopeReport.json" \
    timeout --signal=TERM --kill-after=5s 180 "$GODOT_BIN" --headless --path "$root/client" \
    res://QA/WantedExperienceEnvelopeAcceptance.tscn > "$out/WantedExperienceEnvelopeRun.log" 2>&1
python3 - "$out/WantedExperienceEnvelopeReport.json" <<'PY'
import json,sys
report=json.load(open(sys.argv[1]))
assert report['success'], report
print(str(report['assertions'])+' experience boundary assertions passed')
PY
if rg -n '^ERROR:|Unhandled exception' "$out/WantedExperienceEnvelopeRun.log"; then exit 1; fi
