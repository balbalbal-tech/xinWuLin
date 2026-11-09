set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/FieldWindupImpactWindow/tmp"
mkdir -p "$TMPDIR"
dotnet build tests/FieldWindupImpactWindow/FieldWindupImpactWindow.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/FieldWindupImpactWindow/NuGet.Config -v:q
dotnet tests/FieldWindupImpactWindow/bin/Release/net8.0/FieldWindupImpactWindow.dll
