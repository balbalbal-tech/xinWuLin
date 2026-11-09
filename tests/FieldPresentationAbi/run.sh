#!/bin/bash
set -euo pipefail
ulimit -c 0
here="$PWD/tests/FieldPresentationAbi"
old=/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0/Jianxia2.Shared.dll
broken="$PWD/tests/WindupPresentationIntegration/shared-output/Jianxia2.Shared.dll"
new="$here/shared-output/Jianxia2.Shared.dll"
dotnet build "$here/Caller.csproj" -c Release -m:1 -p:UseSharedCompilation=false -p:OldShared="$old" -p:OutputPath="$here/old-caller-03" --configfile tests/ActorViewThinBaseline/NuGet.Config -v:q
sha256sum "$here/old-caller-03/Caller.dll" > "$here/caller-before-03.sha256"
export ABI_SHARED_PATH="$old"
dotnet "$here/old-caller-03/Caller.dll" > "$here/old-runtime-03.txt"

export ABI_SHARED_PATH="$broken"
set +e
dotnet "$here/old-caller-03/Caller.dll" > "$here/broken-runtime-03.txt" 2>&1
code=$?
set -e
test "$code" -ne 0
grep -q MissingMethodException "$here/broken-runtime-03.txt"
echo PASS_REPRODUCED_MISSING_FOUR_PARAMETER_ABI
dotnet build shared/Jianxia2.Shared.csproj -c Release -m:1 -p:UseSharedCompilation=false -p:OutputPath="$here/shared-output" --configfile tests/ActorViewThinBaseline/NuGet.Config -v:q

export ABI_SHARED_PATH="$new"
sha256sum -c "$here/caller-before-03.sha256"
dotnet "$here/old-caller-03/Caller.dll" > "$here/fixed-runtime-03.txt"
diff <(grep PASS_OLD "$here/old-runtime-03.txt") <(grep PASS_OLD "$here/fixed-runtime-03.txt")
cat "$here/fixed-runtime-03.txt"
dotnet msbuild "$here/ApiCompat.proj" -t:ReadApi -nologo -v:minimal -p:Old="$old" -p:New="$new"
echo PASS_APICOMPAT_OLD_TO_FIXED
dotnet build "$here/NewCaller.csproj" -c Release -m:1 -p:UseSharedCompilation=false -p:NewShared="$new" -p:OutputPath="$here/new-caller-03" --configfile tests/ActorViewThinBaseline/NuGet.Config -v:q
export ABI_SHARED_PATH="$new"
dotnet "$here/new-caller-03/NewCaller.dll"
