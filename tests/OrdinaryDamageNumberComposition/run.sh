set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/OrdinaryDamageNumberComposition/tmp"
export XDG_DATA_HOME="$PWD/tests/OrdinaryDamageNumberComposition/userdata"
export XDG_CACHE_HOME="$PWD/tests/OrdinaryDamageNumberComposition/cache"
export XDG_CONFIG_HOME="$PWD/tests/OrdinaryDamageNumberComposition/userconfig"
mkdir -p "$TMPDIR" "$XDG_DATA_HOME" "$XDG_CACHE_HOME" "$XDG_CONFIG_HOME"
export NUMBER_REGISTRY="$PWD/config/new-configured-world/all31-monster-registry.v1.json"
python tests/OrdinaryDamageNumberComposition/verify_inputs.py
dotnet build tests/OrdinaryDamageNumberComposition/OrdinaryDamageNumberComposition.csproj -c Debug -m:1 -p:UseSharedCompilation=false --configfile tests/OrdinaryDamageNumberComposition/NuGet.Config -v:q
set +e
"$GODOT_MONO" --headless --path tests/OrdinaryDamageNumberComposition --quit-after 1200 > tests/OrdinaryDamageNumberComposition/engine-${2:-first}.log 2>&1
result=$?
set -e
cat tests/OrdinaryDamageNumberComposition/engine-${2:-first}.log
test "$result" -eq 0
grep -Eq '^PASS [0-9]+ ordinary damage proof/Main number/death-retirement composition checks' tests/OrdinaryDamageNumberComposition/engine-${2:-first}.log
