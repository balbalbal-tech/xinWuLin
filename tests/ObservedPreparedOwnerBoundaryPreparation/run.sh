set -eu
export WATCH_RUN="${2:-first}"
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/ObservedPreparedOwnerBoundaryPreparation/tmp"
mkdir -p "$TMPDIR"
python tests/ObservedPreparedOwnerBoundaryPreparation/verify_inputs.py
dotnet build tests/ObservedPreparedOwnerBoundaryPreparation/Owner.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/ObservedPreparedOwnerBoundaryPreparation/NuGet.Config -v:q
dotnet tests/ObservedPreparedOwnerBoundaryPreparation/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll candidate
python tests/ObservedPreparedOwnerBoundaryPreparation/verify_inputs.py
