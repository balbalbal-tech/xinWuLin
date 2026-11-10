set -eu
export WATCH_RUN="${2:-first}"
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/ObservedPreparedRouteRetirement/tmp"
mkdir -p "$TMPDIR"
python tests/ObservedPreparedRouteRetirement/verify_inputs.py
dotnet build tests/ObservedPreparedRouteRetirement/Owner.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/ObservedPreparedRouteRetirement/NuGet.Config -v:q
dotnet tests/ObservedPreparedRouteRetirement/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll candidate
python tests/ObservedPreparedRouteRetirement/verify_inputs.py
