set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/ConfiguredPreparedStrikeHost/tmp"
mkdir -p "$TMPDIR"
python tests/ConfiguredPreparedStrikeHost/verify_inputs.py
dotnet build tests/ConfiguredPreparedStrikeHost/Host.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/ConfiguredPreparedStrikeHost/NuGet.Config -v:q
dotnet tests/ConfiguredPreparedStrikeHost/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll
python tests/ConfiguredPreparedStrikeHost/verify_inputs.py
