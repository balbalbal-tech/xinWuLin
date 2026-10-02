#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT"
command -v dotnet >/dev/null || { echo '.NET 8 SDK is required' >&2; exit 1; }
GODOT="${GODOT_BIN:-}"
if [[ -z "$GODOT" ]]; then
  for candidate in godot-mono godot4-mono godot; do
    if command -v "$candidate" >/dev/null && "$candidate" --version 2>/dev/null | grep -q mono; then GODOT="$(command -v "$candidate")"; break; fi
  done
fi
[[ -n "$GODOT" && -x "$GODOT" ]] || { echo 'Set GODOT_BIN to the Godot 4.6.3 .NET executable. The standard non-.NET editor cannot run this C# project.' >&2; exit 1; }
dotnet build client/Jianxia2.Client.csproj --nologo --verbosity quiet
"$GODOT" --headless --path client --editor --import --quit
exec "$GODOT" --path client "$@"
