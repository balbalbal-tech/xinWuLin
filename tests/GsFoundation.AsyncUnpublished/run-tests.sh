#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
if [[ "${1:-}" != "--managed-only" ]]; then
  : "${GS_ELF:?Set pinned original ELF path; read as data only}"
  python3 -B tools/gs_async_unpublished/verify_elf.py
  python3 -B tests/GsFoundation.AsyncUnpublished/test_evidence.py
fi
for configuration in Debug Release; do
  "${DOTNET:-dotnet}" build tests/GsFoundation.AsyncUnpublished/GsFoundation.AsyncUnpublished.Tests.csproj -c "$configuration" -m:1 -p:UseSharedCompilation=false
  timeout 30s "${DOTNET:-dotnet}" runtime/gs-foundation/async-unpublished/bin/tests/"$configuration"/net8.0/GsFoundation.AsyncUnpublished.Tests.dll
done
