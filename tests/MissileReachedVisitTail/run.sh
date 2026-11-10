set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/MissileReachedVisitTail/tmp"
mkdir -p "$TMPDIR"
python tests/MissileReachedVisitTail/verify_source.py
dotnet build tests/MissileReachedVisitTail/MissileReachedVisitTail.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/MissileReachedVisitTail/NuGet.Config -v:q
dotnet tests/MissileReachedVisitTail/bin/Release/net8.0/MissileReachedVisitTail.dll
