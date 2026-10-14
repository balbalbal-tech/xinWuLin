#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
D=/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet
mkdir -p tmp logs
export TMPDIR="$PWD/tmp" DOTNET_CLI_USE_MSBUILD_SERVER=0
export DOTNET_CLI_HOME="$PWD/dotnet-home" NUGET_PACKAGES="$PWD/nuget-packages" MSBUILDDISABLENODEREUSE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=true
for C in Debug Release; do
 "$D" build source/tests/OrdinaryRenderProjection/OrdinaryRenderProjection.csproj -c "$C" --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false > "logs/pure-build-$C.log" 2>&1
 "$D" source/tests/OrdinaryRenderProjection/bin/$C/net8.0/OrdinaryRenderProjection.dll > "logs/pure-run-$C.log" 2>&1
done
for TREE in adapter-validation; do
 "$D" build "$TREE/client/Jianxia2.Client.csproj" -c Debug --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false > "logs/$TREE-build-Debug.log" 2>&1
done
