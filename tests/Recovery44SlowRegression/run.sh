#!/usr/bin/env bash
set -euo pipefail
[[ $# -eq 10 ]] || { echo 'Usage: run.sh MODE DOTNET ROOT HOST_SNAPSHOT NETWORKING MAPS NATIVE_LUA NUGET_SOURCE CLIENT_DLL_DIRECTORY FRESH_OUTPUT' >&2;exit 2; }
MODE=$1;DOTNET=$2;ROOT=$3;HOST=$4;NETWORK=$5;MAPS=$6;LUA=$7;NUGET=$8;CLIENT=$9;OUT=${10}
case "$MODE" in compile|standard|endurance|field);;*)exit 2;;esac
[[ -x "$DOTNET" && -d "$ROOT" && -f "$HOST/Jianxia2.BusinessHost.dll" && -d "$NETWORK" && -f "$MAPS" && -f "$LUA/libbusiness_lua.so" && -d "$NUGET" && -f "$CLIENT/Jianxia2.Client.dll" && ! -e "$OUT" ]] || { echo 'Explicit inputs missing or output not fresh' >&2;exit 2; }
D=$(cd "$(dirname "$0")" && pwd);mkdir -p "$OUT"
finish(){ local primary=$?;trap - EXIT;set +e;python3 "$D/verify_inputs.py" "$ROOT" "$HOST" "$NETWORK" "$MAPS" "$LUA" "$CLIENT" > "$OUT/final-audit.log" 2>&1;local audit=$?;echo "$audit" > "$OUT/final-audit.exit";echo "$primary" > "$OUT/child.exit";local result=$primary;[[ "$result" != 0 ]] || result=$audit;echo "$result" > "$OUT/pipeline.exit";exit "$result"; };trap finish EXIT
python3 "$D/verify_inputs.py" "$ROOT" "$HOST" "$NETWORK" "$MAPS" "$LUA" "$CLIENT" > "$OUT/inputs-before.log" 2>&1
export DOTNET_ROOT="$(dirname "$DOTNET")" DOTNET_CLI_HOME="$OUT/dotnet-home" DOTNET_PROCESSOR_COUNT=2 NUGET_PACKAGES="$NUGET" LD_LIBRARY_PATH="$LUA${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}" QI24_OBSERVER=1
unset QI24_PRIOR23 QI28_PRIOR27
build(){ local suite=$1;set +e;"$DOTNET" build "$D/$suite/$suite.csproj" -m:1 --disable-build-servers -p:UseSharedCompilation=false -p:BuildInParallel=false -p:BuildProjectReferences=false --source "$NUGET" -p:NuGetAudit=false -p:RepoRoot="$ROOT" -p:HostSnapshot="$HOST" -p:ClientSnapshot="$NETWORK" > "$OUT/$suite.build.log" 2>&1;local code=$?;set -e;echo "$code" > "$OUT/$suite.build.exit";[[ "$code" == 0 ]] || exit "$code"; }
if [[ "$MODE" == compile ]];then build SlowHost;build SlowField;echo 'TWO_REFERENCE_PROJECTS_COMPILED_ONLY';exit 0;fi
if [[ "$MODE" == field ]];then SUITE=SlowField;export QI24_MODE=standard;else SUITE=SlowHost;export QI24_MODE="$MODE";fi
build "$SUITE"
set +e;"$DOTNET" "$D/$SUITE/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$MAPS" "$OUT/run" > "$OUT/run.log" 2>&1;code=$?;set -e;echo "$code" > "$OUT/run.exit";exit "$code"
