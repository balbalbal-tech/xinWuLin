#!/bin/bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a/native-ping-candidate
source env.sh
bash run-test.sh Debug final-after-negative
bash run-test.sh Release final-Release
for N in 1 2; do
 "$D" source/tests/MobileNativePing/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/results-repeat-$N" > "logs/run-repeat-$N.log" 2>&1
 tail -1 "logs/run-repeat-$N.log"
done
for C in Debug Release; do
 for P in MobileClockContract MobileBootstrapGodotControl MobileBootstrapPresentation; do
  "$D" run --project "source/tests/$P/$P.csproj" -c "$C" --disable-build-servers > "logs/$P-$C.log" 2>&1
  tail -1 "logs/$P-$C.log"
 done
done
export DOTNET_ROOT=/tmp/jianxia-toolchain-20261014/dotnet-8.0.425
export PATH="$DOTNET_ROOT:$PATH"
cp source/NuGet.Config NuGet.console.Config
cp /tmp/jianxia-godot-toolchain-20261014/NuGet.offline.Config source/NuGet.Config
trap 'cp NuGet.console.Config source/NuGet.Config' EXIT
for C in Debug ExportRelease; do
 "$D" build source/client/Jianxia2.Client.csproj -c "$C" --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false > "logs/Godot-$C.log" 2>&1
 tail -6 "logs/Godot-$C.log"
done
"$D" build-server shutdown > logs/build-server-shutdown.log 2>&1
