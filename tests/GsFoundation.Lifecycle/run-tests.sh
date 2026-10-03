#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
if [[ -n "${GAME_DEV_ENV:-}" ]]; then source "$GAME_DEV_ENV"; fi
: "${DOTNET:?Set DOTNET or source the existing official SDK environment}"
runtime="$root/runtime/gs-foundation/lifecycle"
acceptance="$runtime/acceptance"
export DOTNET_CLI_HOME="$runtime/dotnet-home" NUGET_PACKAGES="$runtime/nuget-packages"
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
mkdir -p "$DOTNET_CLI_HOME" "$NUGET_PACKAGES" "$acceptance"
project="$root/tests/GsFoundation.Lifecycle/GsFoundation.Lifecycle.Tests.csproj"
"$DOTNET" restore "$project" --configfile "$root/tests/GsFoundation.Lifecycle/NuGet.Config" > "$acceptance/build.raw.txt" 2>&1
"$DOTNET" build "$project" --no-restore -m:1 -p:UseSharedCompilation=false -v:minimal >> "$acceptance/build.raw.txt" 2>&1
sed "s|$root|<repo>|g" "$acceptance/build.raw.txt" > "$acceptance/build.txt"
"$DOTNET" run --project "$project" --no-build -- "$acceptance/test-results.json" > "$acceptance/tests.txt" 2>&1
cat "$acceptance/build.txt" "$acceptance/tests.txt"
if [[ -n "${GS_ELF:-}" ]]; then python3 "$root/tests/GsFoundation.Lifecycle/verify-elf.py" "$acceptance/static-evidence.json"; fi
