#!/bin/bash
set -u
ulimit -c 0
P=$(cd "$(dirname "$0")" && pwd)
label=${1:?unique-deployment-label}; shift
D=${DOTNET:-$(command -v dotnet)}
D=$(readlink -f "$D")
export DOTNET_PROCESSOR_COUNT=2 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
export DOTNET_ROOT=$(dirname "$D")
: "${NATIVE_LUA_DIR:?directory-containing-libbusiness_lua-required}"
export LD_LIBRARY_PATH="$NATIVE_LUA_DIR${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
: "${FINAL_SOURCE_ROOT:?final-source-root-required}"
[ ! -e "$P/evidence/$label-run.log" ] || exit 3
printf '%q ' "$D" "$P/equipment262-deployment-$label/Jianxia2.BusinessHost.Tests.dll" "$@" > "$P/evidence/$label-run-command.txt";echo >> "$P/evidence/$label-run-command.txt"
"$D" "$P/equipment262-deployment-$label/Jianxia2.BusinessHost.Tests.dll" "$@" > "$P/evidence/$label-run.log" 2>&1
code=$?;echo "$code" > "$P/evidence/$label-run.exit";tail -35 "$P/evidence/$label-run.log";exit "$code"
