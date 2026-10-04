#!/usr/bin/env bash
set -euo pipefail
root=$(cd "$(dirname "$0")/../.." && pwd)
cd "$root"
: "${GS_ELF:?Set GS_ELF to the pinned data-only original input}"
dotnet=${DOTNET:-dotnet}
python3 -B tools/gs_raw_ingress/verify_elf.py
python3 -B tests/GsFoundation.RawIngress/test_evidence.py
for config in Debug Release; do
  "$dotnet" build tests/GsFoundation.RawIngress/GsFoundation.RawIngress.Tests.csproj -c "$config" -p:UseSharedCompilation=false -m:1
  "$dotnet" runtime/gs-foundation/raw-ingress/bin/tests/"$config"/net8.0/GsFoundation.RawIngress.Tests.dll
done
"$dotnet" build tools/GsRawIngressInspect/GsRawIngressInspect.csproj -c Release -p:UseSharedCompilation=false -m:1
python3 -B tests/GsFoundation.RawIngress/test_cli.py
