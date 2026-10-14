#!/usr/bin/env bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a
source receive-pressure-candidate/env.sh
R="$PWD/receive-pressure-candidate"
for configuration in Debug Release; do
 "$D" build "$R/source/tests/ReceivePressure/ReceivePressure.csproj" -c "$configuration" --artifacts-path "$R/artifacts" --configfile "$R/source/NuGet.Config" -m:1 -nr:false > "$R/logs/build-final-$configuration.log" 2>&1
 "$D" "$R/artifacts/bin/ReceivePressure/${configuration,,}/Jianxia2.BusinessHost.Tests.dll" "$R/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$R/run-final-$configuration" > "$R/logs/run-final-$configuration.log" 2>&1
 cat "$R/logs/run-final-$configuration.log"
done
cp "$R/source/server-business/Online/BusinessServer.cs" "$R/server-before-negative.cs"
sed -i 's/limited=++p.Count>60;/limited=++p.Count>61;/' "$R/source/server-business/Online/BusinessServer.cs"
"$D" build "$R/source/tests/ReceivePressure/ReceivePressure.csproj" -c Debug --artifacts-path "$R/artifacts-negative" --configfile "$R/source/NuGet.Config" -m:1 -nr:false > "$R/logs/build-negative.log" 2>&1
set +e
"$D" "$R/artifacts-negative/bin/ReceivePressure/debug/Jianxia2.BusinessHost.Tests.dll" "$R/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$R/run-negative" > "$R/logs/run-negative.log" 2>&1
status=$?
set -e
printf '%s\n' "$status" > "$R/logs/negative-exit.txt"
cp "$R/server-before-negative.cs" "$R/source/server-business/Online/BusinessServer.cs"
if [ "$status" -eq 0 ]; then echo 'negative control unexpectedly passed'; exit 1; fi
grep 'json 61st bypasses both parsers and retires runtime' "$R/logs/run-negative.log"
"$D" build "$R/source/tests/ReceivePressure/ReceivePressure.csproj" -c Release --artifacts-path "$R/artifacts" --configfile "$R/source/NuGet.Config" -m:1 -nr:false > "$R/logs/build-restored.log" 2>&1
"$D" "$R/artifacts/bin/ReceivePressure/release/Jianxia2.BusinessHost.Tests.dll" "$R/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$R/run-restored" > "$R/logs/run-restored.log" 2>&1
cat "$R/logs/run-restored.log"
"$D" build-server shutdown > "$R/logs/sdk-shutdown.log" 2>&1
