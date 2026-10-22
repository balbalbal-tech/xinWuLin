#!/bin/bash
set -u
ulimit -c 0
P=$(cd "$(dirname "$0")" && pwd)
B=${FINAL_BASE:-$P/final-base}
name=${1:?RootCurrent|TaskCurrent|NpcCurrent}; label=${2:?unique-evidence-label}
D=${DOTNET:-$(command -v dotnet)}
D=$(readlink -f "$D")
export DOTNET_PROCESSOR_COUNT=2 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
export DOTNET_ROOT=$(dirname "$D") NUGET_PACKAGES=${NUGET_PACKAGES:-$HOME/.nuget/packages}
export DOTNET_CLI_HOME="$P/.home" HOME="$P/.home"
mkdir -p "$P/.home" "$P/evidence"
[ ! -e "$P/evidence/$label-build.log" ] || exit 3
printf '%q ' "$D" build "$P/$name/$name.csproj" -m:1 --disable-build-servers -p:UseSharedCompilation=false -p:BuildProjectReferences=false -p:FinalBin="$B" > "$P/evidence/$label-command.txt"; echo >> "$P/evidence/$label-command.txt"
"$D" build "$P/$name/$name.csproj" -m:1 --disable-build-servers -p:UseSharedCompilation=false -p:BuildProjectReferences=false -p:FinalBin="$B" > "$P/evidence/$label-build.log" 2>&1
code=$?; echo "$code" > "$P/evidence/$label-build.exit";tail -30 "$P/evidence/$label-build.log";exit "$code"
