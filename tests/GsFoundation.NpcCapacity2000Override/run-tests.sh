#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
: "${DOTNET:?}" "${GS_SETTINGS_PAK:?}"
base="${GS_FOUNDATION_REPO:-$root}";out="$root/runtime/gs-foundation/npc-capacity-2000-override/acceptance"
export DOTNET_CLI_HOME="$root/runtime/dotnet-home" NUGET_PACKAGES="$root/runtime/nuget-packages" DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2 PYTHONDONTWRITEBYTECODE=1
mkdir -p "$out" "$DOTNET_CLI_HOME" "$NUGET_PACKAGES"
python3 "$root/tests/GsFoundation.NpcCapacity2000Override/prepare.py" "$base" "$root" > "$out/preparation.txt"
deps="$root/runtime/dependency-repo/server/GS";p="$root/tests/GsFoundation.NpcCapacity2000Override/GsFoundation.NpcCapacity2000Override.Tests.csproj"
profile="$root/server/config/gs-npc-capacity-2000/settings/game_setting.ini";manifest="$root/server/config/gs-npc-capacity-2000/profile.json"
: > "$out/build.raw.txt"
for configuration in Debug Release; do
 "$DOTNET" restore "$p" --configfile "$root/tests/GsFoundation.NpcCapacity2000Override/NuGet.Config" -m:1 -p:GsFoundationDependenciesRoot="$deps" >> "$out/build.raw.txt" 2>&1
 "$DOTNET" build "$p" --no-restore -c "$configuration" -m:1 -p:GsFoundationDependenciesRoot="$deps" -p:UseSharedCompilation=false >> "$out/build.raw.txt" 2>&1
 "$DOTNET" "$root/runtime/gs-foundation/npc-capacity-2000-override/bin/tests/$configuration/net8.0/GsFoundation.NpcCapacity2000Override.Tests.dll" "$GS_SETTINGS_PAK" "$profile" "$manifest" "$out/tests-$configuration.json" > "$out/tests-$configuration.txt"
done
cmp "$out/tests-Debug.json" "$out/tests-Release.json"
cat "$out/tests-Debug.txt" "$out/tests-Release.txt"
