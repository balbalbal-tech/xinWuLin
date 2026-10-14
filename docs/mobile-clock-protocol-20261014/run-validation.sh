#!/bin/bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a/clock-protocol-candidate
export DOTNET_CLI_HOME="$PWD/dotnet-home" NUGET_PACKAGES="$PWD/nuget-packages" MSBUILDDISABLENODEREUSE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_GENERATE_ASPNET_CERTIFICATE=false
D=/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet
for C in Debug Release; do
 "$D" run --project source/tests/MobileClockContract/MobileClockContract.csproj -c "$C" --disable-build-servers > "logs/clock-$C.log" 2>&1
 tail -1 "logs/clock-$C.log"
done
"$D" build-server shutdown > logs/build-server-shutdown.log 2>&1
