#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
DOTNET="${DOTNET:-dotnet}"
# Only the NEW reconstructed Host runs. Never original GS or successor binaries.
# Build production Host separately under the shared serialized fullbuild lock.
if [[ $# -lt 2 ]]; then echo "usage: $0 owner|observer MAPS_PAK FRESH_PRIVATE_OUTPUT; or policy SAVE_JSON; or cold MAPS_PAK ACTUAL_SAVE FRESH_OUTPUT [OLD_SAVE]; or arithmetic ignored" >&2; exit 2; fi
MODE="$1"; shift
case "$MODE" in owner) NAME=QiongtuRootHost;; observer) NAME=QiongtuObserverHost;; policy) NAME=QiongtuRootPolicy;; cold) NAME=QiongtuColdTamper;; arithmetic) NAME=QiongtuArithmeticFromHost;; *) exit 2;; esac
[[ -f "$ROOT/server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll" ]] || { echo 'build NEW Host first' >&2; exit 2; }
"$DOTNET" build "$ROOT/tests/$NAME/$NAME.csproj" --nologo -m:1 -p:UseSharedCompilation=false
case "$MODE" in
 owner|observer|cold) "$DOTNET" "$ROOT/tests/$NAME/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$@";;
 policy) "$DOTNET" "$ROOT/tests/$NAME/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$@";;
 arithmetic) "$DOTNET" "$ROOT/tests/$NAME/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll";;
esac
# Outputs contain generated accounts, durable saves and private pending copies.
# Never publish output folders wholesale. Evidence handoff keeps only allowlisted
# gameplay-wire frames and summaries, never authentication frames or saves.
