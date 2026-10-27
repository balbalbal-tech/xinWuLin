#!/usr/bin/env bash
set -euo pipefail
HERE="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
POLICY="${1:-$HERE/../config/quest1201-new-policy.v1.json}"
DOTNET="${DOTNET:-dotnet}"
# Local build outputs only; never collect this directory into publication/Library source packs.
export DOTNET_CLI_HOME="$HERE/build-artifacts/dotnet-home"
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_GENERATE_ASPNET_CERTIFICATE=false
mkdir -p "$DOTNET_CLI_HOME" "$HERE/results"
"$DOTNET" build "$HERE/tests/QuestModel.Tests.csproj" --configfile "$HERE/NuGet.Config" --nologo > "$HERE/results/build.log" 2>&1
"$DOTNET" "$HERE/build-artifacts/bin/QuestModel.Tests/Debug/net8.0/QuestModel.Tests.dll" "$POLICY" > "$HERE/results/tests.json"
cat "$HERE/results/tests.json"
