#!/bin/bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a/native-ping-candidate
source env.sh
C=${1:-Debug};TAG=${2:-$C}
"$D" build source/tests/MobileNativePing/MobileNativePing.csproj -c "$C" --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false > "logs/build-$TAG.log" 2>&1
DLL="$PWD/source/tests/MobileNativePing/bin/$C/net8.0/Jianxia2.BusinessHost.Tests.dll"
sha256sum "$DLL" > "logs/pre-run-$TAG.sha256"
"$D" "$DLL" "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/results-$TAG" > "logs/run-$TAG.log" 2>&1
tail -1 "logs/run-$TAG.log"
