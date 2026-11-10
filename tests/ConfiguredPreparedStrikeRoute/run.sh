set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/ConfiguredPreparedStrikeRoute/tmp"
mkdir -p "$TMPDIR"
python tests/ConfiguredPreparedStrikeRoute/verify_inputs.py
dotnet build tests/ConfiguredPreparedStrikeRoute/Route.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/ConfiguredPreparedStrikeRoute/NuGet.Config -v:q
dotnet tests/ConfiguredPreparedStrikeRoute/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll
python tests/ConfiguredPreparedStrikeRoute/verify_inputs.py
