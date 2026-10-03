#!/usr/bin/env bash
# Build with --prepare-only from exec; actual run requires the real cloud desktop display.
set -euo pipefail
if [[ -n "${GAME_DEV_ENV:-}" ]]; then source "$GAME_DEV_ENV"; fi
: "${DOTNET:?Source approved game-dev env}"; : "${GODOT_BIN:?Source approved game-dev env}"
root="$(cd "$(dirname "$0")/../.." && pwd)";probe="$root/runtime/source-renderer-capacity-probe"
prepare_only=0;if [[ "${1:-}" == --prepare-only ]]; then prepare_only=1;shift;fi
out="${1:-$root/client/QA/runs/renderer-capacity-$(date -u +%Y%m%d-%H%M%S)}"
mkdir -p "$probe"/{World,QA} "$out";out="$(cd "$out" && pwd)"
cp "$root"/client/World/{MapLoader,SourceGroundSampler,SourceMaterials,SourceRenderOrder}.cs "$probe/World/"
cp "$root"/client/QA/SourceRendererCapacityProbe.{cs,tscn} "$probe/QA/"
if [[ -L "$probe/assets" ]]; then unlink "$probe/assets"; fi
cat > "$probe/project.godot" <<'PROJECT'
config_version=5
[application]
config/name="Source Renderer Capacity Probe"
run/main_scene="res://QA/SourceRendererCapacityProbe.tscn"
config/features=PackedStringArray("4.6", "C#", "GL Compatibility")
[display]
window/size/viewport_width=1024
window/size/viewport_height=640
[dotnet]
project/assembly_name="SourceRendererCapacityProbe"
[rendering]
renderer/rendering_method="gl_compatibility"
environment/defaults/default_clear_color=Color(0.04,0.07,0.09,1)
PROJECT
cat > "$probe/SourceRendererCapacityProbe.csproj" <<'PROJECT'
<Project Sdk="Godot.NET.Sdk/4.6.3"><PropertyGroup><TargetFramework>net8.0</TargetFramework><EnableDynamicLoading>true</EnableDynamicLoading><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup><ItemGroup><ProjectReference Include="../../shared/Jianxia2.Shared.csproj"/></ItemGroup></Project>
PROJECT
export XDG_DATA_HOME="$probe/user/data" XDG_CONFIG_HOME="$probe/user/config" XDG_CACHE_HOME="$probe/user/cache"
mkdir -p "$XDG_DATA_HOME" "$XDG_CONFIG_HOME" "$XDG_CACHE_HOME"
"$DOTNET" build "$probe/SourceRendererCapacityProbe.csproj" -m:1 -p:UseSharedCompilation=false -v:q > "$out/build.log" 2>&1
if [[ "$prepare_only" == 1 ]]; then echo "CAPACITY_PROBE_PREPARED $probe build_log=$out/build.log";exit 0;fi
[[ -n "${DISPLAY:-}${WAYLAND_DISPLAY:-}" ]] || { echo 'Actual desktop display required; headless is not visual acceptance';exit 2; }
"$GODOT_BIN" --headless --path "$probe" --editor --import > "$out/tiny-import.log" 2>&1
ln -s "$root/client/assets" "$probe/assets"
sha256sum "$root"/client/World/{MapLoader,SourceMaterials,SourceRenderOrder}.cs "$root/client/QA/SourceRendererCapacityProbe.cs" > "$out/inputs.sha256"
set +e
timeout --signal=TERM --kill-after=5s 180 "$GODOT_BIN" --path "$probe" --audio-driver Dummy -- "--output=$out" > "$out/renderer.log" 2>&1
rc=$?;set -e
cat "$out/renderer.log"
if grep -Eq '(^ERROR:|Unhandled exception|RENDER_CAPACITY FAIL)' "$out/renderer.log";then rc=1;fi
if ! grep -q '^RENDER_CAPACITY PASS ' "$out/renderer.log";then rc=1;fi
printf '%s\n' "$rc" > "$out/exit-code";echo "CAPACITY_PROBE_OUTPUT $out";exit "$rc"
