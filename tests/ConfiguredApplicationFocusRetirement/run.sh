set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/ConfiguredApplicationFocusRetirement/tmp"
mkdir -p "$TMPDIR"
python tests/ConfiguredApplicationFocusRetirement/verify_inputs.py
dotnet build tests/ConfiguredApplicationFocusRetirement/ConfiguredApplicationFocusRetirement.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/ConfiguredApplicationFocusRetirement/NuGet.Config -v:q
dotnet tests/ConfiguredApplicationFocusRetirement/bin/Release/net8.0/ConfiguredApplicationFocusRetirement.dll
