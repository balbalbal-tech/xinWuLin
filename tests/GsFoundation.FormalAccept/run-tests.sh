#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
for configuration in Debug Release; do
  "${DOTNET:-dotnet}" build tests/GsFoundation.FormalAccept/GsFoundation.FormalAccept.Tests.csproj -c "$configuration" -m:1 -p:UseSharedCompilation=false
  timeout 120s "${DOTNET:-dotnet}" runtime/gs-foundation/formal-accept/bin/tests/"$configuration"/net8.0/GsFoundation.FormalAccept.Tests.dll
done
