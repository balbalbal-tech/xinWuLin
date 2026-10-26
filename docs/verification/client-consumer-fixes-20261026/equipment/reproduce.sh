#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
source cumulative-compile-20261025/env.sh
p="$PWD/repair-equipment-presentation-revised-20261026"
python3 "$p/tests/audit_source_sprites.py" "$PWD"
dotnet run --project "$p/tests/EquipmentSourceSpriteLookup.Check.csproj" -c Release -p:IconSource="$PWD/map-carrier-consumption-20261025/project-evaluation/client/Business/CombatTestItemIconCatalog.cs" -- "$PWD" baseline
dotnet run --project "$p/tests/EquipmentSourceSpriteLookup.Check.csproj" -c Release -- "$PWD" patched
