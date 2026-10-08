#!/usr/bin/env bash
# Run only while holding the project heavy-process lease. Caller sources toolchain.
set -euo pipefail
root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
: "${GODOT:?Source the verified toolchain environment}"
out="${1:?Pass a fresh output directory}"
[[ ! -e "$out" ]] || { echo 'fresh report directory required' >&2; exit 2; }
mkdir -p "$out";out="$(cd "$out" && pwd)";cd "$root"
export DOTNET_GCHeapHardLimit=0x50000000
dotnet build client/Jianxia2.Client.csproj -m:1 -p:UseSharedCompilation=false -nodeReuse:false --verbosity minimal > "$out/client-build.log" 2>&1
dotnet build tests/OrdinaryCombatClientWire/OrdinaryCombatClientWire.Tests.csproj -m:1 -p:UseSharedCompilation=false -nodeReuse:false --verbosity minimal > "$out/wire-build.log" 2>&1
dotnet tests/OrdinaryCombatClientWire/bin/Debug/net8.0/OrdinaryCombatClientWire.Tests.dll "$out/wire-report.json" > "$out/wire.log" 2>&1
"$GODOT" --headless --audio-driver Dummy --path client res://QA/OrdinaryCombatUiChecks.tscn > "$out/ui-headless.log" 2>&1
