set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/ConfiguredPreparedStrikeCurrentOwner/tmp"
mkdir -p "$TMPDIR"
python tests/ConfiguredPreparedStrikeCurrentOwner/verify_inputs.py
dotnet build tests/ConfiguredPreparedStrikeCurrentOwner/CurrentOwner.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/ConfiguredPreparedStrikeCurrentOwner/NuGet.Config -v:q
dotnet tests/ConfiguredPreparedStrikeCurrentOwner/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll
python tests/ConfiguredPreparedStrikeCurrentOwner/verify_inputs.py
