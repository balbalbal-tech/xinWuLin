#!/bin/bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a/native-ping-candidate
source env.sh
bash run-test.sh Debug sealed-Debug
bash run-test.sh Release sealed-Release
"$D" source/tests/MobileNativePing/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/results-sealed-repeat" > logs/run-sealed-repeat.log 2>&1
tail -1 logs/run-sealed-repeat.log
"$D" build-server shutdown > logs/build-server-shutdown.log 2>&1
