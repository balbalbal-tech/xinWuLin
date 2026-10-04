#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
for configuration in Debug Release; do
  "${DOTNET:-dotnet}" build tests/GsFoundation.AcceptBatch/GsFoundation.AcceptBatch.Tests.csproj -c "$configuration" -m:1 -p:UseSharedCompilation=false
  timeout 120s "${DOTNET:-dotnet}" runtime/gs-foundation/accept-batch/bin/tests/"$configuration"/net8.0/GsFoundation.AcceptBatch.Tests.dll
done
