#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"
source env.sh
export DOTNET_ROOT=/tmp/jianxia-toolchain-20261014/dotnet-8.0.425
export PATH="$DOTNET_ROOT:$PATH"
cp source/NuGet.Config NuGet.console.Config
cp /tmp/jianxia-godot-toolchain-20261014/NuGet.offline.Config source/NuGet.Config
trap 'cp NuGet.console.Config source/NuGet.Config' EXIT
for C in Debug ExportRelease; do
 "$D" build source/client/Jianxia2.Client.csproj -t:Rebuild -c "$C" --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false -p:EmitCompilerGeneratedFiles=true "-p:CompilerGeneratedFilesOutputPath=$PWD/source/client/.godot/mono/temp/obj/$C" > "logs/Godot-final-$C.log" 2>&1
 tail -6 "logs/Godot-final-$C.log"
done
