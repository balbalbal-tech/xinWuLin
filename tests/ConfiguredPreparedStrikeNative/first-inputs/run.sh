set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/ConfiguredPreparedStrikeNative/tmp"
export XDG_DATA_HOME="$PWD/tests/ConfiguredPreparedStrikeNative/userdata"
export XDG_CACHE_HOME="$PWD/tests/ConfiguredPreparedStrikeNative/cache"
export XDG_CONFIG_HOME="$PWD/tests/ConfiguredPreparedStrikeNative/userconfig"
mkdir -p "$TMPDIR" "$XDG_DATA_HOME" "$XDG_CACHE_HOME" "$XDG_CONFIG_HOME"
python tests/ConfiguredPreparedStrikeNative/verify_inputs.py
dotnet build tests/ConfiguredPreparedStrikeNative/ConfiguredPreparedStrikeNative.csproj -c Debug -m:1 -p:UseSharedCompilation=false --configfile tests/ConfiguredPreparedStrikeNative/NuGet.Config -v:q
set +e
"$GODOT_MONO" --headless --path tests/ConfiguredPreparedStrikeNative --quit-after 120 > tests/ConfiguredPreparedStrikeNative/engine-first.log 2>&1
result=$?
set -e
cat tests/ConfiguredPreparedStrikeNative/engine-first.log
test "$result" -eq 0
grep -Eq '^PASS [0-9]+ native prepared input/partial lifecycle checks' tests/ConfiguredPreparedStrikeNative/engine-first.log
python tests/ConfiguredPreparedStrikeNative/verify_inputs.py
