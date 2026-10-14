#!/bin/bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a/entity-lifecycle-candidate
export DOTNET_CLI_HOME="$PWD/dotnet-home" NUGET_PACKAGES="$PWD/nuget-packages" MSBUILDDISABLENODEREUSE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_GENERATE_ASPNET_CERTIFICATE=false
D=/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet
python3 source/tests/MobileEntityViewLifecycle/generate_view_methods.py ../mobile-run-animation-candidate/overlay/client/Business/AdventureView.MobileBootstrap.cs source/tests/MobileEntityViewLifecycle/GeneratedViewMethods.cs > logs/red-source-generation.json
set +e
"$D" run --project source/tests/MobileEntityViewLifecycle/MobileEntityViewLifecycle.csproj -c Debug --disable-build-servers > logs/red-view-Debug.log 2>&1
red=$?
set -e
if [ "$red" -eq 0 ]; then echo 'Expected baseline red test unexpectedly passed'; exit 1; fi
if ! grep -q 'sameGUID replacement starts exactly one new actor load' logs/red-view-Debug.log; then cat logs/red-view-Debug.log; exit 1; fi
printf '%s\n' "$red" > logs/red-exit-code.txt
python3 source/tests/MobileEntityViewLifecycle/generate_view_methods.py overlay/client/Business/AdventureView.MobileBootstrap.cs source/tests/MobileEntityViewLifecycle/GeneratedViewMethods.cs > logs/green-source-generation.json
for C in Debug Release; do
 for P in MobileEntityLifecycle MobileEntityViewLifecycle; do
  "$D" run --project "source/tests/$P/$P.csproj" -c "$C" --disable-build-servers > "logs/$P-$C.log" 2>&1
  tail -1 "logs/$P-$C.log"
 done
done
export DOTNET_ROOT=/tmp/jianxia-toolchain-20261014/dotnet-8.0.425
export PATH="$DOTNET_ROOT:$PATH"
cp godot-source/NuGet.Config NuGet.console.Config
cp /tmp/jianxia-godot-toolchain-20261014/NuGet.offline.Config godot-source/NuGet.Config
trap 'cp NuGet.console.Config godot-source/NuGet.Config' EXIT
for C in Debug ExportRelease; do
 "$D" build godot-source/client/Jianxia2.Client.csproj -c "$C" --configfile godot-source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false > "logs/Godot-$C.log" 2>&1
 tail -6 "logs/Godot-$C.log"
done
"$D" build-server shutdown > logs/build-server-shutdown.log 2>&1
