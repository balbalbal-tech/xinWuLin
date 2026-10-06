#!/usr/bin/env bash
# Run only while holding the shared serial build/engine lease.
set -euo pipefail
: "${DOTNET_ROOT:?Point to the approved .NET SDK}"
: "${GODOT_BIN:?Point to the approved Godot .NET executable}"
: "${NUGET_PACKAGES:?Point to the existing approved package cache}"
root="$(cd "$(dirname "$0")/../.." && pwd)"
out="${1:-$root/client/QA}"
mkdir -p "$out"
out="$(cd "$out" && pwd)"
export PATH="$DOTNET_ROOT:$PATH"
export DOTNET_CLI_HOME="$root/runtime/wanted-combat-client/dotnet-home"
export XDG_DATA_HOME="$root/runtime/wanted-combat-client/data"
export XDG_CONFIG_HOME="$root/runtime/wanted-combat-client/config"
export XDG_CACHE_HOME="$root/runtime/wanted-combat-client/cache"
export NUGET_HTTP_CACHE_PATH="$root/runtime/wanted-combat-client/nuget-http"
mkdir -p "$DOTNET_CLI_HOME" "$XDG_DATA_HOME" "$XDG_CONFIG_HOME" "$XDG_CACHE_HOME" "$NUGET_HTTP_CACHE_PATH"
# Dependencies are the existing pinned cache; this verification is not a
# dependency vulnerability audit or a package installation.
"$DOTNET_ROOT/dotnet" build "$root/client/Jianxia2.Client.csproj" -t:Rebuild -m:1 -p:UseSharedCompilation=false -p:NuGetAudit=false -v:minimal > "$out/WantedCombatBuild.log" 2>&1
run() {
    local scene="$1" envname="$2" report="$3" log="$4"
    env "$envname=$out/$report" timeout --signal=TERM --kill-after=5s 180 "$GODOT_BIN" --headless --path "$root/client" "res://QA/$scene.tscn" > "$out/$log" 2>&1
    python3 - "$out/$report" <<'PY'
import json,sys
report=json.load(open(sys.argv[1]))
assert report['success'], report
print(sys.argv[1]+': '+str(report['assertions'])+' assertions passed')
PY
    if rg -n '^ERROR:|Unhandled exception' "$out/$log"; then return 1; fi
}
run WantedCombatEnvelopeAcceptance WANTED_COMBAT_QA_REPORT WantedCombatEnvelopeReport.json WantedCombatEnvelopeRun.log
run WantedCombatViewAcceptance WANTED_COMBAT_VIEW_REPORT WantedCombatViewReport.json WantedCombatViewRun.log
run WantedCombatReplayAcceptance WANTED_COMBAT_REPLAY_REPORT WantedCombatReplayReport.json WantedCombatReplayRun.log
run WantedEnvelopeAcceptance WANTED_UI_QA_REPORT WantedCombatRegression-WantedEnvelopeAcceptance.json WantedCombatRegression-WantedEnvelopeAcceptance.log
run WantedTurnInEnvelopeAcceptance WANTED_TURNIN_QA_REPORT WantedCombatRegression-WantedTurnInEnvelopeAcceptance.json WantedCombatRegression-WantedTurnInEnvelopeAcceptance.log
run WantedLifecycleEnvelopeAcceptance WANTED_LIFECYCLE_QA_REPORT WantedCombatRegression-WantedLifecycleEnvelopeAcceptance.json WantedCombatRegression-WantedLifecycleEnvelopeAcceptance.log
