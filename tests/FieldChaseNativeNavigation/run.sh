set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/FieldChaseNativeNavigation/tmp"
mkdir -p "$TMPDIR"
python tests/FieldChaseNativeNavigation/verify_inputs.py
dotnet build tests/FieldChaseNativeNavigation/FieldChaseNativeNavigation.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/FieldChaseNativeNavigation/NuGet.Config -v:q
dotnet tests/FieldChaseNativeNavigation/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll
python tests/FieldChaseNativeNavigation/verify_inputs.py
