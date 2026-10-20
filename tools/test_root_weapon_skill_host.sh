#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
if [[ $# -lt 2 || $# -gt 3 ]]; then echo "usage: $0 ORIGINAL_MAPS_PAK FRESH_PRIVATE_OUTPUT [primary|compatibility]" >&2; exit 2; fi
MAPS="$(realpath "$1")"; OUT="$(realpath -m "$2")"; MODE="${3:-primary}"
[[ -f "$MAPS" && ! -e "$OUT" ]] || { echo 'original map file and fresh output required' >&2; exit 2; }
case "$MODE" in primary) NAME=RootWeaponSkillHost;; compatibility) NAME=RootWeaponSkillCompatibilityHost;; *) exit 2;; esac
DOTNET="${DOTNET:-dotnet}"
# Only the NEW reconstructed Host is executed. Build Host/client separately and serialize production builds.
[[ -f "$ROOT/server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll" ]] || { echo 'build NEW Host first' >&2; exit 2; }
"$DOTNET" build "$ROOT/tests/$NAME/$NAME.csproj" --nologo -m:1
"$DOTNET" "$ROOT/tests/$NAME/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$MAPS" "$OUT"
# OUT includes generated credentials, private durable saves and pending copies. Never publish it wholesale.
