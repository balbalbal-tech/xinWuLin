set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/ConfiguredPreparedStrikeOwner/tmp"
mkdir -p "$TMPDIR"
python tests/ConfiguredPreparedStrikeOwner/verify_inputs.py
dotnet build tests/ConfiguredPreparedStrikeOwner/ConfiguredPreparedStrikeOwner.csproj -c Baseline -p:Baseline=true -m:1 -p:UseSharedCompilation=false --configfile tests/ConfiguredPreparedStrikeOwner/NuGet.Config -v:q
dotnet tests/ConfiguredPreparedStrikeOwner/bin/Baseline/net8.0/Jianxia2.BusinessHost.Tests.dll
dotnet build tests/ConfiguredPreparedStrikeOwner/ConfiguredPreparedStrikeOwner.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/ConfiguredPreparedStrikeOwner/NuGet.Config -v:q
dotnet tests/ConfiguredPreparedStrikeOwner/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll
python tests/ConfiguredPreparedStrikeOwner/verify_inputs.py
