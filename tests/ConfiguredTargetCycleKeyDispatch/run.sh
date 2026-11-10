set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/ConfiguredTargetCycleKeyDispatch/tmp"
export XDG_DATA_HOME="$PWD/tests/ConfiguredTargetCycleKeyDispatch/userdata"
export XDG_CACHE_HOME="$PWD/tests/ConfiguredTargetCycleKeyDispatch/cache"
export XDG_CONFIG_HOME="$PWD/tests/ConfiguredTargetCycleKeyDispatch/userconfig"
mkdir -p "$TMPDIR" "$XDG_DATA_HOME" "$XDG_CACHE_HOME" "$XDG_CONFIG_HOME"
python tests/ConfiguredTargetCycleKeyDispatch/verify_inputs.py
dotnet build tests/ConfiguredTargetCycleKeyDispatch/ConfiguredTargetCycleKeyDispatch.csproj -c Debug -m:1 -p:UseSharedCompilation=false --configfile tests/ConfiguredTargetCycleKeyDispatch/NuGet.Config -v:q
set +e
"$GODOT_MONO" --headless --path tests/ConfiguredTargetCycleKeyDispatch --quit-after 120 > tests/ConfiguredTargetCycleKeyDispatch/engine-first.log 2>&1
result=$?
set -e
cat tests/ConfiguredTargetCycleKeyDispatch/engine-first.log
test "$result" -eq 0
grep -Eq '^PASS [0-9]+ real Godot Input-GUI-Unhandled T candidate dispatch checks' tests/ConfiguredTargetCycleKeyDispatch/engine-first.log
