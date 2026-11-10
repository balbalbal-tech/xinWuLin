set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/MissileExpiryDispatch/tmp"
mkdir -p "$TMPDIR"
python docs/feature-gaps/missile-expiry-admission-20261109/verify.py
dotnet build tests/MissileExpiryDispatch/MissileExpiryDispatch.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/MissileExpiryDispatch/NuGet.Config -v:q
dotnet tests/MissileExpiryDispatch/bin/Release/net8.0/MissileExpiryDispatch.dll
