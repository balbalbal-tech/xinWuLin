#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
: "${DOTNET:?Source verified SDK env.sh}"
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
out="${1:-$repo/runtime/gs-foundation/lua-stdio-output-aliases/first}"
mkdir -p "$out"
"$DOTNET" build "$repo/tests/GsFoundation.LuaStdioOutputAliases/GsFoundation.LuaStdioOutputAliases.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false > "$out/build.txt" 2>&1
"$DOTNET" "$repo/runtime/gs-foundation/lua-stdio-output-aliases/bin/tests/Release/net8.0/GsFoundation.LuaStdioOutputAliases.Tests.dll" "$out" | tee "$out/tests.txt"
