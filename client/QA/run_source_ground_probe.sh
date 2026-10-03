#!/usr/bin/env bash
# Two real maps, sequential unload/frame release, no full resource import.
set -euo pipefail
if [[ -n "${GAME_DEV_ENV:-}" ]]; then source "$GAME_DEV_ENV"; fi
: "${DOTNET:?Source game-dev env}"; : "${GODOT_BIN:?Source game-dev env}"
root="$(cd "$(dirname "$0")/../.." && pwd)";probe="$root/runtime/source-ground-probe";evidence="$root/docs/reverse-engineering/probe-results"
mkdir -p "$probe"/{World,QA} "$evidence"
cp "$root"/client/World/{MapLoader,SourceGroundSampler,SourceMaterials,SourceRenderOrder}.cs "$probe/World/"
cp "$root"/client/QA/SourceGroundProbe.{cs,tscn} "$probe/QA/"
if [[ -L "$probe/assets" ]]; then unlink "$probe/assets"; fi
cat > "$probe/project.godot" <<'PROJECT'
config_version=5
[application]
config/name="Source Ground Probe"
run/main_scene="res://QA/SourceGroundProbe.tscn"
config/features=PackedStringArray("4.6", "C#", "GL Compatibility")
[dotnet]
project/assembly_name="SourceGroundProbe"
[rendering]
renderer/rendering_method="gl_compatibility"
PROJECT
cat > "$probe/SourceGroundProbe.csproj" <<'PROJECT'
<Project Sdk="Godot.NET.Sdk/4.6.3"><PropertyGroup><TargetFramework>net8.0</TargetFramework><EnableDynamicLoading>true</EnableDynamicLoading><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup><ItemGroup><ProjectReference Include="../../shared/Jianxia2.Shared.csproj"/></ItemGroup></Project>
PROJECT
export XDG_DATA_HOME="$root/runtime/source-ground-user/data" XDG_CONFIG_HOME="$root/runtime/source-ground-user/config"
mkdir -p "$XDG_DATA_HOME" "$XDG_CONFIG_HOME"
"$DOTNET" build "$probe/SourceGroundProbe.csproj" -m:1 -p:UseSharedCompilation=false -v:q > "$evidence/source-ground-build.log" 2>&1
"$GODOT_BIN" --headless --path "$probe" --editor --import > "$evidence/source-ground-import.log" 2>&1
ln -s "$root/client/assets" "$probe/assets"
timeout 120 "$GODOT_BIN" --headless --path "$probe" res://QA/SourceGroundProbe.tscn > "$evidence/source-ground-probe.log" 2>&1
cat "$evidence/source-ground-probe.log"
! grep -E '(^ERROR:|Unhandled exception|SOURCE_GROUND_GODOT FAIL)' "$evidence/source-ground-probe.log"
grep -q 'SOURCE_GROUND_GODOT PASS' "$evidence/source-ground-probe.log"
