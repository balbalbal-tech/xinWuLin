#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
dotnet=${DOTNET:-dotnet}
python3 -B tests/GsFoundation.SetupPayload/verify_dependencies.py
for configuration in Debug Release; do
  "$dotnet" build tests/GsFoundation.SetupPayload/GsFoundation.SetupPayload.Tests.csproj -c "$configuration" -p:UseSharedCompilation=false -m:1
  timeout 30s "$dotnet" runtime/gs-foundation/setup-payload/bin/tests/"$configuration"/net8.0/GsFoundation.SetupPayload.Tests.dll
done
"$dotnet" build tests/GsFoundation.TransportBuffer/GsFoundation.TransportBuffer.Tests.csproj -c Release -p:UseSharedCompilation=false -m:1
timeout 30s "$dotnet" runtime/gs-foundation/transport-buffer/bin/tests/Release/net8.0/GsFoundation.TransportBuffer.Tests.dll
