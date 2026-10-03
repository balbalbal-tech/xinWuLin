#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
: "${DOTNET:?}" "${GS_SETTINGS_PAK:?}" "${GS_NPC_PROFILE:?}" "${GS_PACKAGE_INI:?}" "${GS_MAPS_PAK:?}" "${GS_SERVERLIST_PAK:?}" "${GS_NPC_TEMPLATES:?}" "${GS_NPC_RESOURCES:?}" "${GS_NPC_REPLACE_OLD:?}" "${GS_NPC_REPLACE_NEW:?}" "${GS_SCRIPT_INIT:?}" "${GS_ELF:?}"
base="${GS_FOUNDATION_REPO:-$root}";r="$root/runtime/gs-foundation/npc-pool-cli";out="$r/acceptance"
export DOTNET_CLI_HOME="$r/dotnet-home" NUGET_PACKAGES="$r/nuget-packages" DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2 PYTHONDONTWRITEBYTECODE=1
mkdir -p "$out" "$DOTNET_CLI_HOME" "$NUGET_PACKAGES"
python3 "$root/tests/GsNpcPoolInspect/prepare.py" "$base" "$root" > "$out/preparation.txt"
repo="$root/runtime/dependency-repo";deps="$repo/server/GS";nuget="$root/tests/GsNpcPoolInspect/NuGet.Config";project="$root/tests/GsNpcPoolInspect/GsNpcPoolInspect.Tests.csproj"
: > "$out/build.raw.txt"
for config in Debug Release;do
 "$DOTNET" restore "$project" --configfile "$nuget" -m:1 -p:GsFoundationDependenciesRoot="$deps" >> "$out/build.raw.txt" 2>&1
 "$DOTNET" build "$project" --no-restore -c "$config" -m:1 -p:GsFoundationDependenciesRoot="$deps" -p:UseSharedCompilation=false >> "$out/build.raw.txt" 2>&1
 "$DOTNET" "$r/bin/tests/$config/net8.0/GsNpcPoolInspect.Tests.dll" "$GS_SETTINGS_PAK" "$GS_NPC_PROFILE" "$out/unit-$config.json" > "$out/unit-$config.txt"
 python3 "$root/tests/GsNpcPoolInspect/test-cli.py" "$r/bin/tool/$config/net8.0/GsNpcPoolInspect.dll" "$out/cli-$config" > "$out/cli-$config.txt"
done
cmp "$out/unit-Debug.json" "$out/unit-Release.json"
for report in cli-tests first-block full-budget-stop full;do cmp "$out/cli-Debug/$report.json" "$out/cli-Release/$report.json";done
python3 "$root/tests/GsNpcPoolInspect/prepare-default.py" "$root" > "$out/default-preparation.txt"
default="$root/runtime/default-repo";project="$default/tools/GsNpcPoolInspect/GsNpcPoolInspect.csproj"
"$DOTNET" restore "$project" --configfile "$nuget" -m:1 >> "$out/build.raw.txt" 2>&1
"$DOTNET" build "$project" --no-restore -c Release -m:1 -p:UseSharedCompilation=false >> "$out/build.raw.txt" 2>&1
"$DOTNET" "$default/runtime/gs-foundation/npc-pool-cli/bin/tool/Release/net8.0/GsNpcPoolInspect.dll" --settings-pak "$GS_SETTINGS_PAK" --profile "$GS_NPC_PROFILE" > "$out/default-first-block.json"
python3 - "$out" <<'PY'
import pathlib,json,sys
p=pathlib.Path(sys.argv[1]);assert json.loads((p/'default-first-block.json').read_text())==json.loads((p/'cli-Release/first-block.json').read_text());print('DEFAULT_CLI_GRAPH_PASS')
PY
# Original CLI and all seven old mode assertion programs/test-cli suites are copied byte-for-byte.
# The owned-member runner invokes each, plus independent held/grid oracles. It cannot write target.
export GS_BASE_REPO="$repo"
bash "$repo/tests/GsConfig.OwnedMemberInspection/run-tests.sh" > "$out/old-cli-modes.raw.txt" 2>&1
python3 "$repo/tests/GsFoundation.Bootstrap/verify-elf.py" > "$out/old-bootstrap-static.txt"
sed -e "s|$root|<repo>|g" -e "s|$base|<baseline>|g" "$out/build.raw.txt" > "$out/build.txt"
python3 "$root/tests/GsNpcPoolInspect/verify.py" "$root" "$base" > "$out/verification.txt"
cat "$out/unit-Debug.txt" "$out/cli-Debug.txt" "$out/unit-Release.txt" "$out/cli-Release.txt" "$out/verification.txt"
