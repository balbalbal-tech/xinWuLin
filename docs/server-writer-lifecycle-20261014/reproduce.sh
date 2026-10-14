#!/usr/bin/env bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a
source server-writer-lifecycle-candidate/env.sh
R="$PWD/server-writer-lifecycle-candidate"
project="$R/overlay/tests/ServerWriterLifecycle/ServerWriterLifecycle.csproj"
cp repeated-profile-validation/source/server-business/Online/BusinessServer.cs "$R/source/server-business/Online/BusinessServer.cs"
"$D" build "$project" -c Debug --artifacts-path "$R/artifacts-baseline" -p:SourceRoot="$R/source" --configfile "$R/source/NuGet.Config" -m:1 -nr:false > "$R/logs/build-baseline.log" 2>&1
"$D" "$R/artifacts-baseline/bin/ServerWriterLifecycle/debug/ServerWriterLifecycle.dll" --expect-vulnerable > "$R/logs/run-baseline.log" 2>&1
cat "$R/logs/run-baseline.log"
cp "$R/overlay/server-business/Online/BusinessServer.cs" "$R/source/server-business/Online/BusinessServer.cs"
for configuration in Debug Release; do
 "$D" build "$project" -c "$configuration" --artifacts-path "$R/artifacts-fixed" -p:SourceRoot="$R/source" --configfile "$R/source/NuGet.Config" -m:1 -nr:false > "$R/logs/build-$configuration.log" 2>&1
 "$D" "$R/artifacts-fixed/bin/ServerWriterLifecycle/${configuration,,}/ServerWriterLifecycle.dll" > "$R/logs/run-$configuration.log" 2>&1
 cat "$R/logs/run-$configuration.log"
done
"$D" build-server shutdown > "$R/logs/sdk-shutdown.log" 2>&1
