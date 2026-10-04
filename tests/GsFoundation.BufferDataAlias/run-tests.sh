#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
if [[ "${1:-}" != "--managed-only" ]]; then
  : "${GS_ELF:?Set original ELF path, opened as data only}"
  : "${GS_NETWORK_VERIFIER:?Set existing pinned ELF reader path}"
  python3 -B tools/gs_buffer_data_alias/verify_elf.py
  python3 -B tests/GsFoundation.BufferDataAlias/test_evidence.py
fi
for configuration in Debug Release; do
  "${DOTNET:-dotnet}" build tests/GsFoundation.BufferDataAlias/GsFoundation.BufferDataAlias.Tests.csproj -c "$configuration" -m:1 -p:UseSharedCompilation=false
  timeout 30s "${DOTNET:-dotnet}" runtime/gs-foundation/buffer-data-alias/bin/tests/"$configuration"/net8.0/GsFoundation.BufferDataAlias.Tests.dll
done
