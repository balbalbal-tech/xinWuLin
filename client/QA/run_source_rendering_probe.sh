#!/usr/bin/env bash
# Isolated single-map/headless resource and real input routing probe.
# Its asset links are added AFTER tiny script import, never whole-project import.
set -euo pipefail
if [[ -n "${GAME_DEV_ENV:-}" ]]; then source "$GAME_DEV_ENV"; fi
: "${DOTNET:?Source shared game-dev env first}"; : "${GODOT_BIN:?Source shared game-dev env first}"
root="$(cd "$(dirname "$0")/../.." && pwd)";probe="$root/runtime/source-rendering-probe";evidence="$root/docs/reverse-engineering/probe-results"
mkdir -p "$probe"/{World,QA} "$evidence"
cp "$root"/client/World/{MapLoader,SourceGroundSampler,SourceMaterials,SourceRenderOrder,SourceClickGesture}.cs "$probe/World/"
cp "$root"/client/QA/SourceRenderingProbe.{cs,tscn} "$probe/QA/"
# Remove only this probe's asset symlink before a repeated tiny editor import.
if [[ -L "$probe/assets" ]]; then unlink "$probe/assets"; fi
cat > "$probe/project.godot" <<'EOF'
config_version=5
[application]
config/name="Source Rendering Probe"
run/main_scene="res://QA/SourceRenderingProbe.tscn"
config/features=PackedStringArray("4.6", "C#", "GL Compatibility")
[display]
window/size/viewport_width=800
window/size/viewport_height=600
[dotnet]
project/assembly_name="SourceRenderingProbe"
[rendering]
renderer/rendering_method="gl_compatibility"
EOF
cat > "$probe/SourceRenderingProbe.csproj" <<'EOF'
<Project Sdk="Godot.NET.Sdk/4.6.3"><PropertyGroup><TargetFramework>net8.0</TargetFramework><EnableDynamicLoading>true</EnableDynamicLoading><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup><ItemGroup><ProjectReference Include="../../shared/Jianxia2.Shared.csproj"/></ItemGroup></Project>
EOF
export XDG_DATA_HOME="$root/runtime/source-rendering-user/data" XDG_CONFIG_HOME="$root/runtime/source-rendering-user/config"
mkdir -p "$XDG_DATA_HOME" "$XDG_CONFIG_HOME"
"$DOTNET" build "$probe/SourceRenderingProbe.csproj" -m:1 -p:UseSharedCompilation=false -v:q > "$evidence/source-rendering-build.log" 2>&1
"$GODOT_BIN" --headless --path "$probe" --editor --import > "$evidence/source-rendering-import.log" 2>&1
ln -s "$root/client/assets" "$probe/assets"
timeout 180 "$GODOT_BIN" --headless --path "$probe" res://QA/SourceRenderingProbe.tscn > "$evidence/source-rendering-probe.log" 2>&1
cat "$evidence/source-rendering-probe.log"
! grep -E '(^ERROR:|Unhandled exception|PROBE FAIL)' "$evidence/source-rendering-probe.log"
grep -q 'SOURCE_RENDERING_PROBE PASS' "$evidence/source-rendering-probe.log"
