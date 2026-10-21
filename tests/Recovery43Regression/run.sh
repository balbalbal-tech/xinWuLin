#!/usr/bin/env bash
set -euo pipefail
# This is a reproducible Linux test runner, not a private scheduler entry point.
[[ $# -eq 10 ]] || { echo 'Usage: run.sh KIND DOTNET REPO_ROOT HOST_SNAPSHOT NETWORKING MAPS NATIVE_LUA NUGET_SOURCE FRESH_OUTPUT INPUT' >&2;exit 2; }
KIND=$1;DOTNET=$2;ROOT=$3;HOST=$4;NETWORK=$5;MAPS=$6;NATIVE=$7;NUGET=$8;OUT=$9;INPUT=${10}
# Ten explicit arguments include an INPUT value. Use a literal - for suites without a historical input.
[[ -x "$DOTNET" && -d "$ROOT" && -f "$HOST/Jianxia2.BusinessHost.dll" && -d "$NETWORK" && -f "$MAPS" && -d "$NATIVE" && -d "$NUGET" && ! -e "$OUT" ]] || { echo 'Required explicit inputs invalid, output not fresh, or unexpected argument' >&2;exit 2; }
HERE=$(cd "$(dirname "$0")" && pwd);mkdir -p "$OUT"
finish(){ local primary=$?;trap - EXIT;set +e;python3 "$HERE/verify_inputs.py" "$ROOT" "$HOST" "$NETWORK" "$MAPS" > "$OUT/final-audit.log" 2>&1;local audit=$?;echo "$audit" > "$OUT/final-audit.exit";echo "$primary" > "$OUT/child.exit";if [[ "$primary" != 0 ]];then exit "$primary";fi;exit "$audit"; };trap finish EXIT
python3 "$HERE/verify_inputs.py" "$ROOT" "$HOST" "$NETWORK" "$MAPS" > "$OUT/inputs-before.log"
export DOTNET_ROOT="$(dirname "$DOTNET")" DOTNET_CLI_HOME="$OUT/dotnet-home" DOTNET_PROCESSOR_COUNT=2 NUGET_PACKAGES="$NUGET" LD_LIBRARY_PATH="$NATIVE${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}" QI24_OBSERVER=1
unset QI24_PRIOR23 QI28_PRIOR27
case "$KIND" in
 policy) SUITE=Tcp/Recovery43CausalAuditPolicy;ARGS=();export QI24_MODE=standard;;
 standard|endurance) SUITE=Tcp/Recovery43SlowHost;ARGS=("$ROOT" "$MAPS" "$OUT/run");export QI24_MODE="$KIND";;
 field) SUITE=Tcp/Recovery43SlowField;ARGS=("$ROOT" "$MAPS" "$OUT/run");export QI24_MODE=standard;;
 movement) SUITE=Lifecycle/Recovery43SlowMovement;ARGS=("$ROOT" "$MAPS" "$OUT/run");export QI24_MODE=endurance;;
 reentry) SUITE=Lifecycle/Recovery43SlowReentry;ARGS=("$ROOT" "$MAPS" "$OUT/run");export QI24_MODE=standard;;
 cross) SUITE=Cross/Recovery43SlowCrossPlayer;export QI24_MODE=endurance;;
 zero) SUITE=Zero/Recovery43SlowZeroPeer;export QI24_MODE=endurance;;
 cold254) [[ -d "$INPUT" ]] || exit 2;SUITE=Store/Recovery43Mixed254Cold;ARGS=("$ROOT" "$MAPS" "$INPUT" "$OUT/run");;
 foreign42) [[ -d "$INPUT" ]] || exit 2;SUITE=Store/Recovery43Foreign42Cold;ARGS=("$ROOT" "$INPUT" "$OUT/run");;
 whole) [[ -f "$INPUT" ]] || exit 2;SUITE=Store/Recovery43WholeStore
 python3 - "$INPUT" "$OUT/v3-pins.json" <<'PYINPUT'
from pathlib import Path
import hashlib,json,sys
p=Path(sys.argv[1]).resolve();h=hashlib.sha256(p.read_bytes()).hexdigest();assert h=='2d331d986977b16e6accbb0b846fee65a2e82ad756338d88c97dad5b4b651350','exact source-generated official250 v3 required'
Path(sys.argv[2]).write_text(json.dumps([{'label':'v3','path':str(p),'sha256':h}]))
PYINPUT
 ARGS=("$ROOT" "$OUT/v3-pins.json" "$MAPS" "$OUT/run");;
 *)exit 2;;
esac
if [[ "$KIND" == cross || "$KIND" == zero ]];then
 python3 "$HERE/$SUITE/run_bounded.py" "$ROOT" "$MAPS" "$HOST" "$NETWORK" "$NATIVE" "$OUT/bounded" "$DOTNET" > "$OUT/driver-console.log" 2>&1;exit $?
fi
PROJ="$HERE/$SUITE/$(basename "$SUITE").csproj"
"$DOTNET" build "$PROJ" -m:1 --disable-build-servers -p:UseSharedCompilation=false -p:BuildInParallel=false --source "$NUGET" -p:NuGetAudit=false -p:RepoRoot="$ROOT" -p:HostSnapshot="$HOST" -p:ClientSnapshot="$NETWORK" > "$OUT/build.log" 2>&1
"$DOTNET" "$HERE/$SUITE/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "${ARGS[@]}" > "$OUT/run.log" 2>&1
