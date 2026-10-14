#!/bin/bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a/entity-lifecycle-candidate
export DOTNET_CLI_HOME="$PWD/dotnet-home" NUGET_PACKAGES="$PWD/nuget-packages" MSBUILDDISABLENODEREUSE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_GENERATE_ASPNET_CERTIFICATE=false
D=/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet
python3 source/tests/MobileEntityViewLifecycle/generate_view_methods.py review-baseline/AdventureView.MobileBootstrap.cs source/tests/MobileEntityViewLifecycle/GeneratedViewMethods.cs > logs/red-late-failure-source-generation.json
set +e
"$D" run --project source/tests/MobileEntityViewLifecycle/MobileEntityViewLifecycle.csproj -c Debug --disable-build-servers -- --late-failure-only > logs/red-late-failure-Debug.log 2>&1
late=$?
set -e
if [ "$late" -eq 0 ]; then echo 'Expected late asset failure baseline unexpectedly passed'; exit 1; fi
if ! grep -q 'late old-creation failure before reconciliation cannot fail replacement' logs/red-late-failure-Debug.log; then cat logs/red-late-failure-Debug.log; exit 1; fi
printf '%s\n' "$late" > logs/red-late-failure-exit-code.txt
python3 source/tests/MobileEntityViewLifecycle/generate_view_methods.py overlay/client/Business/AdventureView.MobileBootstrap.cs source/tests/MobileEntityViewLifecycle/GeneratedViewMethods.cs > logs/green-source-generation.json
"$D" run --project source/tests/MobileEntityViewLifecycle/MobileEntityViewLifecycle.csproj -c Debug --disable-build-servers > logs/MobileEntityViewLifecycle-Debug.log 2>&1
tail -1 logs/MobileEntityViewLifecycle-Debug.log
"$D" build-server shutdown > logs/build-server-shutdown.log 2>&1
