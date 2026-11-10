set -eu
export WATCH_RUN="${2:-first}"
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/ObservedPreparedStrikeOwner/tmp"
mkdir -p "$TMPDIR"
python tests/ObservedPreparedStrikeOwner/verify_inputs.py
dotnet build tests/ObservedPreparedStrikeOwner/Owner.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/ObservedPreparedStrikeOwner/NuGet.Config -v:q
dotnet tests/ObservedPreparedStrikeOwner/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll candidate
python tests/ObservedPreparedStrikeOwner/verify_inputs.py
