#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"; source env.sh
mkdir -p dotnet-home nuget-packages tmp logs
for C in Debug Release; do
 LOG="current-MobileRepeatedProfile-$C"
 test ! -e "logs/$LOG-build.log" && test ! -e "results-$LOG"
 "$D" build source/tests/MobileRepeatedProfile/MobileRepeatedProfile.csproj -c "$C" --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false --disable-build-servers > "logs/$LOG-build.log" 2>&1
 "$D" "source/tests/MobileRepeatedProfile/bin/$C/net8.0/Jianxia2.BusinessHost.Tests.dll" "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/results-$LOG" > "logs/$LOG-run.log" 2>&1
 echo "$C MobileRepeatedProfile"; tail -1 "logs/$LOG-run.log"
done
