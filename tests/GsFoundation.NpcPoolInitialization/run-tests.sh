#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
: "${DOTNET:?}" "${GS_ELF:?}"
base="${GS_FOUNDATION_REPO:-$root}";runtime="$root/runtime/gs-foundation/npc-pool-initialization";out="$runtime/acceptance"
export DOTNET_CLI_HOME="$runtime/dotnet-home" NUGET_PACKAGES="$runtime/nuget-packages" DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2 PYTHONDONTWRITEBYTECODE=1
mkdir -p "$out" "$DOTNET_CLI_HOME" "$NUGET_PACKAGES"
python3 "$root/tests/GsFoundation.NpcPoolInitialization/prepare.py" "$base" "$root" > "$out/preparation.txt"
deps="$root/runtime/dependency-repo/server/GS";repo="$root/runtime/dependency-repo"
: > "$out/build.raw.txt"
for configuration in Debug Release; do
 for project in "$root/tests/GsFoundation.NpcPoolInitialization/GsFoundation.NpcPoolInitialization.Tests.csproj" "$repo/tests/GsFoundation.ActorPool/GsFoundation.ActorPool.Tests.csproj" "$repo/tests/GsFoundation.ActorSubobjects/GsFoundation.ActorSubobjects.Tests.csproj" "$repo/tests/GsFoundation.NpcFreshConstruction/GsFoundation.NpcFreshConstruction.Tests.csproj" "$repo/tests/GsFoundation.NpcBlockMaterialization/GsFoundation.NpcBlockMaterialization.Tests.csproj" "$repo/tests/GsFoundation.NpcEntityPrefixIntegration/GsFoundation.NpcEntityPrefixIntegration.Tests.csproj"; do
  "$DOTNET" restore "$project" --configfile "$root/tests/GsFoundation.NpcPoolInitialization/NuGet.Config" -m:1 -p:GsFoundationDependenciesRoot="$deps" >> "$out/build.raw.txt" 2>&1
  "$DOTNET" build "$project" --no-restore -c "$configuration" -m:1 -p:GsFoundationDependenciesRoot="$deps" -p:UseSharedCompilation=false >> "$out/build.raw.txt" 2>&1
 done
 "$DOTNET" "$runtime/bin/tests/$configuration/net8.0/GsFoundation.NpcPoolInitialization.Tests.dll" "$out/tests-$configuration.json" > "$out/tests-$configuration.txt"
 "$DOTNET" "$repo/runtime/gs-foundation/actor-pool/bin/tests/$configuration/net8.0/GsFoundation.ActorPool.Tests.dll" > "$out/actor-pool-$configuration.txt"
 "$DOTNET" "$repo/runtime/gs-foundation/actor-subobjects/bin/tests/$configuration/net8.0/GsFoundation.ActorSubobjects.Tests.dll" > "$out/actor-subobjects-$configuration.txt"
 "$DOTNET" "$repo/runtime/gs-foundation/npc-fresh-construction/bin/tests/$configuration/net8.0/GsFoundation.NpcFreshConstruction.Tests.dll" > "$out/npc-fresh-$configuration.txt"
 "$DOTNET" "$repo/runtime/gs-foundation/npc-block-materialization/bin/tests/$configuration/net8.0/GsFoundation.NpcBlockMaterialization.Tests.dll" "$out/block-tests-$configuration.json" > "$out/npc-block-$configuration.txt"
 "$DOTNET" "$repo/runtime/gs-foundation/npc-entity-prefix/bin/$configuration/net8.0/GsFoundation.NpcEntityPrefixIntegration.Tests.dll" > "$out/npc-prefix-$configuration.txt"
done
python3 "$root/tests/GsFoundation.NpcPoolInitialization/prepare-default.py" "$root" > "$out/default-preparation.txt"
default="$root/runtime/default-repo";project="$default/tests/GsFoundation.NpcPoolInitialization/GsFoundation.NpcPoolInitialization.Tests.csproj"
"$DOTNET" restore "$project" --configfile "$root/tests/GsFoundation.NpcPoolInitialization/NuGet.Config" -m:1 >> "$out/build.raw.txt" 2>&1
"$DOTNET" build "$project" --no-restore -c Release -m:1 -p:UseSharedCompilation=false >> "$out/build.raw.txt" 2>&1
"$DOTNET" "$default/runtime/gs-foundation/npc-pool-initialization/bin/tests/Release/net8.0/GsFoundation.NpcPoolInitialization.Tests.dll" "$out/tests-default.json" > "$out/tests-default.txt"
cmp "$out/tests-Release.json" "$out/tests-default.json"
python3 "$root/tests/GsFoundation.NpcPoolInitialization/verify-source.py" "$GS_ELF" "$root" "$out" > "$out/source-tests.txt"
sed -e "s|$root|<repo>|g" -e "s|$base|<baseline>|g" "$out/build.raw.txt" > "$out/build.txt"
cat "$out/tests-Debug.txt" "$out/tests-Release.txt" "$out/source-tests.txt"
tail -n 1 "$out/actor-pool-Release.txt" "$out/actor-subobjects-Release.txt" "$out/npc-fresh-Release.txt" "$out/npc-block-Release.txt" "$out/npc-prefix-Release.txt"
