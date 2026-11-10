set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/ConfiguredReadOnlyTargetSelection/tmp"
mkdir -p "$TMPDIR"
python tests/ConfiguredReadOnlyTargetSelection/prepare.py
dotnet build tests/ConfiguredReadOnlyTargetSelection/ConfiguredReadOnlyTargetSelection.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/ConfiguredReadOnlyTargetSelection/NuGet.Config -v:q
dotnet tests/ConfiguredReadOnlyTargetSelection/bin/Release/net8.0/ConfiguredReadOnlyTargetSelection.dll
