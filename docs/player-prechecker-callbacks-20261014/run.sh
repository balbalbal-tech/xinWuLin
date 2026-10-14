#!/bin/bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a/player-callbacks-candidate
export DOTNET_CLI_HOME="$PWD/dotnet-home" NUGET_PACKAGES="$PWD/nuget-packages" MSBUILDDISABLENODEREUSE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
D=/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet
for C in Debug Release; do
 "$D" build source/tests/GsPlayerPreCheckerCallbacks/GsPlayerPreCheckerCallbacks.csproj -c "$C" --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false > "logs/build-$C.log" 2>&1
 DLL="source/tests/GsPlayerPreCheckerCallbacks/bin/$C/net8.0/GsPlayerPreCheckerCallbacks.dll"
 sha256sum "$DLL" > "logs/dll-$C.sha256"
 "$D" "$DLL" > "logs/run-$C.log" 2>&1
 tail -1 "logs/run-$C.log"
done
"$D" build-server shutdown > logs/shutdown.log 2>&1
