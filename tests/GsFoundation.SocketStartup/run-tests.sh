#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
: "${GS_ELF:?Set GS_ELF to the pinned original input, opened as data only}"
dotnet=${DOTNET:-dotnet}
python3 -B tools/gs_listener_startup/verify_elf.py
python3 -B tests/GsFoundation.SocketStartup/test_evidence.py
for configuration in Debug Release; do
  "$dotnet" build tests/GsFoundation.SocketStartup/GsFoundation.SocketStartup.Tests.csproj -c "$configuration" -p:UseSharedCompilation=false -m:1
  timeout 30s "$dotnet" runtime/gs-foundation/listener-startup/bin/tests/"$configuration"/net8.0/GsFoundation.SocketStartup.Tests.dll
done
"$dotnet" build tools/GsRawIngressInspect/GsRawIngressInspect.csproj -c Release -p:UseSharedCompilation=false -m:1
python3 -B tests/GsFoundation.RawIngress/test_cli.py
"$dotnet" build tests/GsFoundation.RawIngress/GsFoundation.RawIngress.Tests.csproj -c Release -p:UseSharedCompilation=false -m:1
timeout 30s "$dotnet" runtime/gs-foundation/raw-ingress/bin/tests/Release/net8.0/GsFoundation.RawIngress.Tests.dll
