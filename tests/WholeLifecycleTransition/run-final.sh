#!/usr/bin/env bash
set -euo pipefail
if [ "$#" -ne 4 ]; then echo 'usage: run-final.sh DOTNET NATIVE_LIBRARY_DIRECTORY MAPS_PAK FRESH_OUTPUT_DIRECTORY' >&2; exit 2; fi
DOTNET=$(realpath "$1"); export LD_LIBRARY_PATH=$(realpath "$2"); MAPS=$(realpath "$3"); OUT=$(realpath -m "$4")
ROOT=$(cd "$(dirname "$0")/../.." && pwd)
if [ -e "$OUT" ]; then echo 'fresh output directory required' >&2; exit 2; fi
mkdir -p "$OUT"
export DOTNET_CLI_HOME="$ROOT/validation/dotnet-home" DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
cd "$ROOT"
for SUITE in WholeLifecycleTransition AtomicWholeTransition LuohanWholeHost OrdinaryCombatHost ActiveSkillHost OrdinaryGrowth OrdinaryProgression OrdinaryCombatPolicy OrdinaryCrafting; do
  PROJECT="tests/$SUITE/$SUITE.Tests.csproj"
  if [ "$SUITE" = OrdinaryCombatPolicy ]; then PROJECT="tests/$SUITE/$SUITE.csproj"; fi
  "$DOTNET" build "$PROJECT" -c Release -m:1 -p:UseSharedCompilation=false --ignore-failed-sources > "$OUT/$SUITE-build.log" 2>&1
  DLL="tests/$SUITE/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll"
  case "$SUITE" in
    WholeLifecycleTransition) "$DOTNET" "$DLL" "$ROOT" "$MAPS" "$OUT/lifecycle.json" > "$OUT/$SUITE.log" 2>&1 ;;
    AtomicWholeTransition) "$DOTNET" "$DLL" "$OUT/atomic.json" > "$OUT/$SUITE.log" 2>&1 ;;
    LuohanWholeHost|OrdinaryCombatHost|ActiveSkillHost) "$DOTNET" "$DLL" "$ROOT" "$MAPS" "$OUT/$SUITE" > "$OUT/$SUITE.log" 2>&1 ;;
    *) "$DOTNET" "$DLL" "$ROOT" "$OUT/$SUITE.json" > "$OUT/$SUITE.log" 2>&1 ;;
  esac
  tail -n 2 "$OUT/$SUITE.log"
done
