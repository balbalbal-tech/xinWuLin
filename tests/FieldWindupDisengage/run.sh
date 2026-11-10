set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/FieldWindupDisengage/tmp"
mkdir -p "$TMPDIR"
python tests/FieldWindupDisengage/prepare.py
dotnet msbuild tests/FieldWindupDisengage/FieldWindupDisengage.csproj -getItem:Compile > tests/FieldWindupDisengage/fixed04-evaluated-compile-items.json
python tests/FieldWindupDisengage/verify_compile_items.py
dotnet build tests/FieldWindupDisengage/FieldWindupDisengage.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/FieldWindupDisengage/NuGet.Config -v:q
dotnet tests/FieldWindupDisengage/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll
