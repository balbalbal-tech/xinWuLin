set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/ConfiguredTargetCycleVisibility/tmp"
export XDG_DATA_HOME="$PWD/tests/ConfiguredTargetCycleVisibility/userdata"
export XDG_CACHE_HOME="$PWD/tests/ConfiguredTargetCycleVisibility/cache"
export XDG_CONFIG_HOME="$PWD/tests/ConfiguredTargetCycleVisibility/userconfig"
mkdir -p "$TMPDIR" "$XDG_DATA_HOME" "$XDG_CACHE_HOME" "$XDG_CONFIG_HOME"
python tests/ConfiguredTargetCycleVisibility/verify_inputs.py
dotnet build tests/ConfiguredTargetCycleVisibility/ConfiguredTargetCycleVisibility.csproj -c Debug -m:1 -p:UseSharedCompilation=false --configfile tests/ConfiguredTargetCycleVisibility/NuGet.Config -v:q
set +e
"$GODOT_MONO" --headless --path tests/ConfiguredTargetCycleVisibility --quit-after 120 > tests/ConfiguredTargetCycleVisibility/engine-first.log 2>&1
result=$?
set -e
cat tests/ConfiguredTargetCycleVisibility/engine-first.log
test "$result" -eq 0
grep -Eq '^PASS [0-9]+ actual Godot Camera/source-mesh/picker candidate visibility checks' tests/ConfiguredTargetCycleVisibility/engine-first.log
