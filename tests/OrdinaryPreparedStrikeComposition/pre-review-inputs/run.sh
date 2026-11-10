set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/OrdinaryPreparedStrikeComposition/tmp"
mkdir -p "$TMPDIR"
python tests/OrdinaryPreparedStrikeComposition/verify_inputs.py
dotnet build tests/OrdinaryPreparedStrikeComposition/Owner.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/OrdinaryPreparedStrikeComposition/NuGet.Config -v:q
dotnet tests/OrdinaryPreparedStrikeComposition/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll candidate
python tests/OrdinaryPreparedStrikeComposition/verify_inputs.py
