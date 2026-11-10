set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/ConfiguredBasicAttackKeyOwnership/tmp"
export XDG_DATA_HOME="$PWD/tests/ConfiguredBasicAttackKeyOwnership/userdata"
export XDG_CACHE_HOME="$PWD/tests/ConfiguredBasicAttackKeyOwnership/cache"
export XDG_CONFIG_HOME="$PWD/tests/ConfiguredBasicAttackKeyOwnership/userconfig"
mkdir -p "$TMPDIR" "$XDG_DATA_HOME" "$XDG_CACHE_HOME" "$XDG_CONFIG_HOME"
python tests/ConfiguredBasicAttackKeyOwnership/verify_inputs.py
dotnet build tests/ConfiguredBasicAttackKeyOwnership/ConfiguredBasicAttackKeyOwnership.csproj -c Debug -m:1 -p:UseSharedCompilation=false --configfile tests/ConfiguredBasicAttackKeyOwnership/NuGet.Config -v:q
set +e
"$GODOT_MONO" --headless --path tests/ConfiguredBasicAttackKeyOwnership --quit-after 120 > tests/ConfiguredBasicAttackKeyOwnership/engine-first.log 2>&1
result=$?
set -e
cat tests/ConfiguredBasicAttackKeyOwnership/engine-first.log
test "$result" -eq 0
grep -Eq '^PASS [0-9]+ native ordinary attack key ownership checks' tests/ConfiguredBasicAttackKeyOwnership/engine-first.log
