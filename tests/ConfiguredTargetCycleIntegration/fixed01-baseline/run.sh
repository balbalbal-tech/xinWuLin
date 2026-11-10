set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/ConfiguredTargetCycleIntegration/tmp"
export XDG_DATA_HOME="$PWD/tests/ConfiguredTargetCycleIntegration/userdata"
export XDG_CACHE_HOME="$PWD/tests/ConfiguredTargetCycleIntegration/cache"
export XDG_CONFIG_HOME="$PWD/tests/ConfiguredTargetCycleIntegration/userconfig"
mkdir -p "$TMPDIR" "$XDG_DATA_HOME" "$XDG_CACHE_HOME" "$XDG_CONFIG_HOME"
export CYCLE_REGISTRY="$PWD/config/new-configured-world/all31-monster-registry.v1.json"
python tests/ConfiguredTargetCycleIntegration/verify_inputs.py
dotnet build tests/ConfiguredTargetCycleIntegration/ConfiguredTargetCycleIntegration.csproj -c Debug -m:1 -p:UseSharedCompilation=false --configfile tests/ConfiguredTargetCycleIntegration/NuGet.Config -v:q
set +e
"$GODOT_MONO" --headless --path tests/ConfiguredTargetCycleIntegration --quit-after 120 > tests/ConfiguredTargetCycleIntegration/engine-${2:-first}.log 2>&1
result=$?
set -e
cat tests/ConfiguredTargetCycleIntegration/engine-${2:-first}.log
test "$result" -eq 0
grep -Eq '^PASS [0-9]+ integrated candidate handler/source-click/basic/input/real-All31-state checks' tests/ConfiguredTargetCycleIntegration/engine-${2:-first}.log
