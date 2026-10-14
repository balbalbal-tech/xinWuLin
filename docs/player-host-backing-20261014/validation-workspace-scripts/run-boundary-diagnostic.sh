#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"; source env.sh
tag=${1:-boundary-v8}
"$D" build diagnostics/MetricBoundaryTrace/MetricBoundaryTrace.csproj -c Release --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false --disable-build-servers > "logs/$tag-build-Release.log" 2>&1
"$D" diagnostics/MetricBoundaryTrace/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/results-$tag-Release" > "logs/$tag-run-Release.log" 2>&1
cat "logs/$tag-run-Release.log"
