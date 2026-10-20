#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
if [[ $# -lt 3 ]]; then echo "usage: $0 ORIGINAL_MAPS_PAK ACTUAL_TCP_SAVE FRESH_PRIVATE_OUTPUT [HISTORICAL_SAVE ...]" >&2; exit 2; fi
MAPS="$(realpath "$1")"; SAVE="$(realpath "$2")"; OUT="$(realpath -m "$3")"; shift 3
[[ -f "$MAPS" && -f "$SAVE/business-world.json" && ! -e "$OUT" ]] || { echo 'actual TCP save and fresh output required' >&2; exit 2; }
DOTNET="${DOTNET:-dotnet}"
"$DOTNET" build "$ROOT/tests/RootWeaponSkillColdTamper/RootWeaponSkillColdTamper.csproj" --nologo -m:1
"$DOTNET" "$ROOT/tests/RootWeaponSkillColdTamper/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$MAPS" "$SAVE" "$OUT" "$@"
# Every mutation and historical open targets a private output copy. Input saves stay byte-identical.
