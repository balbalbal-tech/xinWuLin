#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
: "${DOTNET:?Use the existing official SDK}" "${NUGET_CONFIG:?Use the existing local package-source config}"
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
out="$root/runtime/gs-foundation/npc-compact-runtime/acceptance"
mkdir -p "$out"
projects=(NpcCompactRuntime NpcFreshConstruction NpcIndexSetup NpcIdentityStore NpcHeartbeatEntry NpcBlockMaterialization NpcPoolInitialization NpcEntityPrefixIntegration ActorPool ActorSubobjects AttributeConstruction AttributeFreshReset Ef8ManagedStorage CharacterConstruction)
for configuration in Debug Release; do
  for name in "${projects[@]}"; do
    project="$root/tests/GsFoundation.$name/GsFoundation.$name.Tests.csproj"
    "$DOTNET" build "$project" -c "$configuration" --configfile "$NUGET_CONFIG" --disable-build-servers -m:1 -p:UseSharedCompilation=false > "$out/$name-$configuration-build.txt" 2>&1
    binary=$("$DOTNET" msbuild "$project" -p:Configuration="$configuration" -getProperty:TargetPath -nologo)
    "$DOTNET" "$binary" > "$out/$name-$configuration-tests.txt"
    tail -1 "$out/$name-$configuration-tests.txt"
  done
done
binary="$root/runtime/gs-foundation/npc-compact-runtime/bin/tests/Release/net8.0/GsFoundation.NpcCompactRuntime.Tests.dll"
"$DOTNET" "$binary" memory 1 4 8 199 > "$out/compact-memory.jsonl"
"$DOTNET" "$binary" pool-memory 1 > "$out/first-block-memory.jsonl"
"$DOTNET" "$binary" pool-memory 10 > "$out/full-pool-memory.jsonl"
cat "$out/first-block-memory.jsonl" "$out/full-pool-memory.jsonl"
