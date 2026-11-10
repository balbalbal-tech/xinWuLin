set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/BasicAttackUnavailableHint/tmp"
export XDG_DATA_HOME="$PWD/tests/BasicAttackUnavailableHint/userdata"
export XDG_CACHE_HOME="$PWD/tests/BasicAttackUnavailableHint/cache"
export XDG_CONFIG_HOME="$PWD/tests/BasicAttackUnavailableHint/userconfig"
mkdir -p "$TMPDIR" "$XDG_DATA_HOME" "$XDG_CACHE_HOME" "$XDG_CONFIG_HOME"
python tests/BasicAttackUnavailableHint/verify_inputs.py
dotnet build tests/BasicAttackUnavailableHint/Hint.csproj -c Debug -m:1 -p:UseSharedCompilation=false --configfile tests/BasicAttackUnavailableHint/NuGet.Config -v:q
set +e
"$GODOT_MONO" --headless --path tests/BasicAttackUnavailableHint --quit-after 120 > tests/BasicAttackUnavailableHint/engine-first.log 2>&1
result=$?
set -e
cat tests/BasicAttackUnavailableHint/engine-first.log
test "$result" -eq 0
grep -Eq '^PASS [0-9]+ native basic attack reason/bar checks' tests/BasicAttackUnavailableHint/engine-first.log
python tests/BasicAttackUnavailableHint/verify_inputs.py
