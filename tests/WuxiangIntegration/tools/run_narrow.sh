#!/usr/bin/env bash
set -euo pipefail
if [[ $# -lt 5 || $# -gt 6 ]]; then echo 'usage: run_narrow.sh SOURCE_CHECKOUT HOST_BIN CLIENT_BIN MAPS_PAK FRESH_OUTPUT [ACTUAL_OLD23_SAVE]' >&2; exit 2; fi
here=$(cd "$(dirname "$0")/.." && pwd)
source=$(realpath "$1"); host=$(realpath "$2"); client=$(realpath "$3"); maps=$(realpath "$4"); output=$(realpath -m "$5")
[[ ! -e "$output" ]] || { echo 'Fresh private output required' >&2; exit 2; }; mkdir -p "$output"
dotnet=${DOTNET_ROOT:?set DOTNET_ROOT to installed .NET SDK}/dotnet
export DOTNET_PROCESSOR_COUNT=${DOTNET_PROCESSOR_COUNT:-2}
for test in schema50 owner-receiver26 observer-receiver31 owner98 observer155 old23; do
 "$dotnet" build "$here/tests/$test/$test.csproj" -m:1 -p:HostSnapshot="$host" -p:ClientSnapshot="$source/client/Networking" -p:ClientBin="$client" --nologo > "$output/$test-build.log" 2>&1
 if [[ "$test" == schema50 || "$test" == *receiver* ]]; then "$dotnet" "$here/tests/$test/bin/Debug/net8.0/$test.dll" > "$output/$test.log" 2>&1; fi
done
for test in owner98 observer155; do
 "$dotnet" "$here/tests/$test/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$source" "$maps" "$output/$test" > "$output/$test.log" 2>&1
done
"$dotnet" "$here/tests/observer155/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$source" "$maps" "$output/fault32" fault-only > "$output/fault32.log" 2>&1
if [[ $# == 6 ]]; then "$dotnet" "$here/tests/old23/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$source" "$maps" "$(realpath "$6")" "$output/old23" > "$output/old23.log" 2>&1; fi
echo 'Narrow checks completed. Generated private raw TCP/save output is NOT a distributable artifact; use the explicit opcode filter.'
