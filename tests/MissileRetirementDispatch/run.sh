set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/MissileRetirementDispatch/tmp"
mkdir -p "$TMPDIR"
python tests/MissileRetirementDispatch/verify_source.py
dotnet build tests/MissileRetirementDispatch/MissileRetirementDispatch.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/MissileRetirementDispatch/NuGet.Config -v:q
dotnet tests/MissileRetirementDispatch/bin/Release/net8.0/MissileRetirementDispatch.dll
