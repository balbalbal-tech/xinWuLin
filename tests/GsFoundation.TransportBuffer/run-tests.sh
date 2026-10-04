#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
: "${GS_ELF:?Set GS_ELF to the pinned original input, opened as data only}"
dotnet=${DOTNET:-dotnet}
python3 -B tools/gs_transport_buffer/verify_elf.py
python3 -B tests/GsFoundation.TransportBuffer/test_evidence.py
for configuration in Debug Release; do
  "$dotnet" build tests/GsFoundation.TransportBuffer/GsFoundation.TransportBuffer.Tests.csproj -c "$configuration" -p:UseSharedCompilation=false -m:1
  timeout 30s "$dotnet" runtime/gs-foundation/transport-buffer/bin/tests/"$configuration"/net8.0/GsFoundation.TransportBuffer.Tests.dll
done
