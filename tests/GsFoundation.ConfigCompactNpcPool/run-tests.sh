#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
: "${GS_ELF:?}" "${DOTNET:?}" "${GS_SETTINGS_PAK:?}" "${GS_PACKAGE_DIRECTORY:?}"
: "${GS_FOUNDATION_REPO:?explicit pinned pre-integration baseline required}"
base="$GS_FOUNDATION_REPO";runtime="$root/runtime/gs-foundation/config-compact-npc-pool";out="$runtime/acceptance"
export DOTNET_CLI_HOME="$runtime/dotnet-home" NUGET_PACKAGES="$runtime/nuget-packages" DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2 PYTHONDONTWRITEBYTECODE=1
mkdir -p "$out" "$DOTNET_CLI_HOME" "$NUGET_PACKAGES"
python3 "$root/tests/GsFoundation.ConfigCompactNpcPool/prepare.py" "$base" "$root" > "$out/preparation.txt"
repo="$root/runtime/dependency-repo";deps="$repo/server/GS";baseline="$root/runtime/baseline-repo";test="$root/tests/GsFoundation.ConfigCompactNpcPool/GsFoundation.ConfigCompactNpcPool.Tests.csproj";nuget="$root/tests/GsFoundation.ConfigCompactNpcPool/NuGet.Config"
profile="$repo/server/config/gs-npc-capacity-2000/settings/game_setting.ini";manifest="$repo/server/config/gs-npc-capacity-2000/profile.json"
: > "$out/build.raw.txt"
build(){ "$DOTNET" restore "$1" --configfile "$nuget" -m:1 -p:GsFoundationDependenciesRoot="$2" >> "$out/build.raw.txt" 2>&1; "$DOTNET" build "$1" --no-restore -c "$3" -m:1 -p:GsFoundationDependenciesRoot="$2" -p:UseSharedCompilation=false >> "$out/build.raw.txt" 2>&1; }
for configuration in Debug Release;do
 build "$test" "$deps" "$configuration"
 dll="$runtime/bin/tests/$configuration/net8.0/GsFoundation.ConfigCompactNpcPool.Tests.dll"
 for mode in small full;do "$DOTNET" "$dll" "$mode" "$GS_SETTINGS_PAK" "$profile" "$out/$mode-$configuration.json" > "$out/$mode-$configuration.txt";done
 for name in ConfigNpcPool NpcPoolInitialization NpcBlockMaterialization NpcFreshConstruction ActorPool NpcEntityPrefixIntegration NpcIdentityStore NpcCompactRuntime NpcCapacity2000Override Configuration Files;do
  build "$(find "$repo/tests/GsFoundation.$name" -maxdepth 1 -name '*.csproj')" "$deps" "$configuration"
 done
 "$DOTNET" "$repo/runtime/gs-foundation/config-npc-pool/bin/tests/$configuration/net8.0/GsFoundation.ConfigNpcPool.Tests.dll" "$out/old-config-$configuration.json" > "$out/old-config-$configuration.txt"
 "$DOTNET" "$repo/runtime/gs-foundation/npc-pool-initialization/bin/tests/$configuration/net8.0/GsFoundation.NpcPoolInitialization.Tests.dll" "$out/old-cold-$configuration.json" > "$out/old-cold-$configuration.txt"
 "$DOTNET" "$repo/runtime/gs-foundation/npc-block-materialization/bin/tests/$configuration/net8.0/GsFoundation.NpcBlockMaterialization.Tests.dll" > "$out/old-block-$configuration.txt"
 "$DOTNET" "$repo/runtime/gs-foundation/npc-fresh-construction/bin/tests/$configuration/net8.0/GsFoundation.NpcFreshConstruction.Tests.dll" > "$out/old-fresh-$configuration.txt"
 "$DOTNET" "$repo/runtime/gs-foundation/actor-pool/bin/tests/$configuration/net8.0/GsFoundation.ActorPool.Tests.dll" > "$out/old-actor-$configuration.txt"
 "$DOTNET" "$repo/runtime/gs-foundation/npc-entity-prefix/bin/$configuration/net8.0/GsFoundation.NpcEntityPrefixIntegration.Tests.dll" > "$out/old-prefix-$configuration.txt"
 "$DOTNET" "$repo/runtime/gs-foundation/npc-identity-store/bin/tests/$configuration/net8.0/GsFoundation.NpcIdentityStore.Tests.dll" > "$out/old-identity-$configuration.txt"
 "$DOTNET" "$repo/runtime/gs-foundation/npc-compact-runtime/bin/tests/$configuration/net8.0/GsFoundation.NpcCompactRuntime.Tests.dll" > "$out/old-compact-$configuration.txt"
 "$DOTNET" "$repo/runtime/gs-foundation/npc-capacity-2000-override/bin/tests/$configuration/net8.0/GsFoundation.NpcCapacity2000Override.Tests.dll" "$GS_SETTINGS_PAK" "$profile" "$manifest" "$out/old-override-$configuration.json" > "$out/old-override-$configuration.txt"
 "$DOTNET" "$repo/runtime/gs-foundation/config/bin/tests/$configuration/net8.0/Recovered.GsConfiguration.Tests.dll" "$repo/tests/GsFoundation.Configuration/reference-vectors.json" > "$out/old-reader-$configuration.txt"
 "$DOTNET" "$repo/runtime/gs-foundation/files/bin/tests/$configuration/net8.0/Recovered.GsFiles.Tests.dll" "$GS_PACKAGE_DIRECTORY" "$out/old-files-$configuration.json" > "$out/old-files-$configuration.txt"
done
for name in ConfigNpcPool NpcPoolInitialization;do build "$(find "$baseline/tests/GsFoundation.$name" -maxdepth 1 -name '*.csproj')" "$baseline/server/GS" Release;done
"$DOTNET" "$baseline/runtime/gs-foundation/config-npc-pool/bin/tests/Release/net8.0/GsFoundation.ConfigNpcPool.Tests.dll" "$out/baseline-config.json" > "$out/baseline-config.txt"
"$DOTNET" "$baseline/runtime/gs-foundation/npc-pool-initialization/bin/tests/Release/net8.0/GsFoundation.NpcPoolInitialization.Tests.dll" "$out/baseline-cold.json" > "$out/baseline-cold.txt"
cmp "$out/baseline-config.json" "$out/old-config-Release.json";cmp "$out/baseline-cold.json" "$out/old-cold-Release.json";cmp "$out/small-Debug.json" "$out/small-Release.json"
python3 "$root/tests/GsFoundation.ConfigCompactNpcPool/prepare-default.py" "$root" > "$out/default-preparation.txt"
default="$root/runtime/default-repo"
for name in ConfigCompactNpcPool ConfigNpcPool NpcPoolInitialization;do
 project="$(find "$default/tests/GsFoundation.$name" -maxdepth 1 -name '*.csproj')"
 "$DOTNET" restore "$project" --configfile "$nuget" -m:1 >> "$out/build.raw.txt" 2>&1
 "$DOTNET" build "$project" --no-restore -c Release -m:1 -p:UseSharedCompilation=false >> "$out/build.raw.txt" 2>&1
done
"$DOTNET" "$default/runtime/gs-foundation/config-compact-npc-pool/bin/tests/Release/net8.0/GsFoundation.ConfigCompactNpcPool.Tests.dll" small "$GS_SETTINGS_PAK" "$profile" "$out/small-default.json" > "$out/small-default.txt"
"$DOTNET" "$default/runtime/gs-foundation/config-npc-pool/bin/tests/Release/net8.0/GsFoundation.ConfigNpcPool.Tests.dll" "$out/old-config-default.json" > "$out/old-config-default.txt"
"$DOTNET" "$default/runtime/gs-foundation/npc-pool-initialization/bin/tests/Release/net8.0/GsFoundation.NpcPoolInitialization.Tests.dll" "$out/old-cold-default.json" > "$out/old-cold-default.txt"
cmp "$out/small-Release.json" "$out/small-default.json";cmp "$out/old-config-Release.json" "$out/old-config-default.json";cmp "$out/old-cold-Release.json" "$out/old-cold-default.json"
for kind in config cold;do
 if [ "$kind" = config ];then name=ConfigNpcPool;else name=NpcPoolInitialization;fi
 mkdir -p "$out/source-$kind"
 for configuration in Debug Release default;do cp "$out/old-$kind-$configuration.json" "$out/source-$kind/tests-$configuration.json";done
 python3 "$repo/tests/GsFoundation.$name/verify-source.py" "$GS_ELF" "$repo" "$out/source-$kind" > "$out/source-$kind.txt"
done
python3 "$root/tests/GsFoundation.ConfigCompactNpcPool/verify-composition.py" "$root" > "$out/composition-verification.txt"
sed -e "s|$root|<repo>|g" -e "s|$base|<baseline>|g" "$out/build.raw.txt" > "$out/build.txt"
cat "$out/small-Debug.txt" "$out/full-Debug.txt" "$out/small-Release.txt" "$out/full-Release.txt"
