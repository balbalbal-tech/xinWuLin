#!/usr/bin/env bash
set -euo pipefail
HERE="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
ROOT="$(dirname "$HERE")"
POLICY="${1:?Provide the exact frozen quest1201 policy JSON path}"
DOTNET="${DOTNET:-dotnet}"
export DOTNET_CLI_HOME="$HERE/build-artifacts/dotnet-home"
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_GENERATE_ASPNET_CERTIFICATE=false
mkdir -p "$ROOT/build-artifacts" "$DOTNET_CLI_HOME" "$HERE/results"
flock "$ROOT/build-artifacts/build.lock" "$DOTNET" build "$HERE/tests/QuestAuthority.Tests.csproj" \
  --configfile "$ROOT/NuGet.Config" --nologo -m:1 --disable-build-servers -p:UseSharedCompilation=false > "$HERE/results/build.log" 2>&1
# Test-only fresh save fixtures; keep them but exclude the complete directory from source publication/backup.
fixtures="$HERE/filesystem-fixtures/run-$(date -u +%Y%m%dT%H%M%SZ)-$$"
"$DOTNET" "$ROOT/build-artifacts/bin/QuestAuthority.Tests/Debug/net8.0/QuestAuthority.Tests.dll" "$POLICY" "$fixtures" > "$HERE/results/tests.json"
cat "$HERE/results/tests.json"
