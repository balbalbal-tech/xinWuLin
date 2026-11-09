set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/MobileRootEnemyReturnHomePolicy/tmp"
mkdir -p "$TMPDIR"
dotnet build tests/MobileRootEnemyReturnHomePolicy/MobileRootEnemyReturnHomePolicy.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/MobileRootEnemyReturnHomePolicy/NuGet.Config -v:q
dotnet tests/MobileRootEnemyReturnHomePolicy/bin/Release/net8.0/MobileRootEnemyReturnHomePolicy.dll
