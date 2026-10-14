#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
D="${DOTNET:-dotnet}"
WORK="$(mktemp -d "$ROOT/core-gate-validation.XXXXXX")"
export DOTNET_CLI_HOME="$WORK/home" TMPDIR="$WORK/tmp" NUGET_PACKAGES="$WORK/nuget" MSBUILDDISABLENODEREUSE=1 DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
mkdir -p "$TMPDIR"
printf '%s\n' '<configuration><packageSources><clear /></packageSources></configuration>' > "$WORK/NuGet.Config"
for C in Debug Release; do
 "$D" build "$ROOT/tests/CoreFrameGate/CoreFrameGate.csproj" -c "$C" --configfile "$WORK/NuGet.Config" -m:1 -nr:false -p:UseSharedCompilation=false
 "$D" "$ROOT/tests/CoreFrameGate/bin/$C/net8.0/CoreFrameGate.dll"
done
python3 "$(dirname "$0")/verify-source.py"
printf 'Validation work retained at %s\n' "$WORK"
