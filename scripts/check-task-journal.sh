#!/usr/bin/env bash
# Run only while holding the shared heavy-process lease.
set -euo pipefail
root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
: "${GODOT:?Source the shared toolchain environment}"
: "${MAPS_S_PAK:?Set the verified source maps_s.pak path}"
: "${LD_LIBRARY_PATH:?Set the verified rebuilt ordinary native bridge directory}"
output="${1:?Pass a fresh output directory}"
[[ ! -e "$output" ]] || { echo "fresh report directory required" >&2; exit 2; }
mkdir -p "$output"
output="$(cd "$output" && pwd)"
cd "$root"
dotnet build client/Jianxia2.Client.csproj -m:1 -nodeReuse:false -p:UseSharedCompilation=false > "$output/client-build.log" 2>&1
TASK_JOURNAL_OUTPUT="$output/ui" "$GODOT" --headless --path client res://QA/TaskJournalAcceptance.tscn > "$output/ui.log" 2>&1
dotnet build tests/StarterStoryHost/StarterStoryHost.Tests.csproj -m:1 -nodeReuse:false -p:UseSharedCompilation=false > "$output/host-build.log" 2>&1
dotnet tests/StarterStoryHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll "$root" "$MAPS_S_PAK" "$output/host" > "$output/host.log" 2>&1
