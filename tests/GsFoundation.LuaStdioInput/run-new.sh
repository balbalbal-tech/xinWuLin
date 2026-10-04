#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
: "${DOTNET:?Source the verified SDK env.sh first}"
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
out="${1:-$repo/runtime/gs-foundation/lua-stdio-input/first}"
mkdir -p "$out"
"$DOTNET" build "$repo/tests/GsFoundation.LuaStdioInput/GsFoundation.LuaStdioInput.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false > "$out/build.txt" 2>&1
"$DOTNET" "$repo/runtime/gs-foundation/lua-stdio-input/bin/tests/Release/net8.0/GsFoundation.LuaStdioInput.Tests.dll" "$out" | tee "$out/tests.txt"
