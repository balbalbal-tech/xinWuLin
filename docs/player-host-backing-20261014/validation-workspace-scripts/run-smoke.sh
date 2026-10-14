#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"; source env.sh
C=${1:-Debug}; tag=${2:-initial}
"$D" build source/tests/MobilePlayerBacking/MobilePlayerBacking.csproj -c "$C" --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false --disable-build-servers > "logs/$tag-build-$C.log" 2>&1
"$D" source/tests/MobilePlayerBacking/bin/$C/net8.0/Jianxia2.BusinessHost.Tests.dll "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/results-$tag-$C" > "logs/$tag-run-$C.log" 2>&1
cat "logs/$tag-run-$C.log"
