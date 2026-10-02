#!/usr/bin/env bash
set -euo pipefail
HERE="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
DOTNET="${DOTNET:-dotnet}"
export DOTNET_CLI_HOME="${DOTNET_CLI_HOME:-/tmp/jianxia2-dotnet-home}"
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
export DOTNET_CLI_TELEMETRY_OPTOUT=1
"$DOTNET" restore "$HERE/ProtocolServerTests.csproj" --configfile "$HERE/NuGet.Config" --disable-parallel -m:1 --verbosity quiet
"$DOTNET" build "$HERE/ProtocolServerTests.csproj" --no-restore --nologo -m:1 --verbosity quiet
"$DOTNET" "$HERE/bin/Debug/net8.0/ProtocolServerTests.dll"
