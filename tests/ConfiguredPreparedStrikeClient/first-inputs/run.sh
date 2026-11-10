set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/ConfiguredPreparedStrikeClient/tmp"
mkdir -p "$TMPDIR"
python tests/ConfiguredPreparedStrikeClient/verify_inputs.py
dotnet build tests/ConfiguredPreparedStrikeClient/Producer/Producer.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/ConfiguredPreparedStrikeClient/NuGet.Config -v:q
dotnet tests/ConfiguredPreparedStrikeClient/Producer/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll
dotnet build tests/ConfiguredPreparedStrikeClient/Client.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/ConfiguredPreparedStrikeClient/NuGet.Config -v:q
dotnet tests/ConfiguredPreparedStrikeClient/bin/Release/net8.0/Client.dll
python tests/ConfiguredPreparedStrikeClient/verify_inputs.py
