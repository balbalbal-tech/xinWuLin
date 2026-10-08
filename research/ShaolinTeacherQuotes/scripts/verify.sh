#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
python3 "$ROOT/scripts/verify_source.py"
# Requires the .NET8 SDK on PATH; no server, Lua runtime or Godot is started.
dotnet build "$ROOT/tests/ShaolinTeacherQuotes.Tests.csproj" --nologo -m:1 -nr:false -p:UseSharedCompilation=false
dotnet "$ROOT/tests/bin/Debug/net8.0/ShaolinTeacherQuotes.Tests.dll" "$ROOT"
