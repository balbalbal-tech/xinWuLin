#!/usr/bin/env bash
# Small isolated UI test: imports no maps or characters. Source the shared
# .NET/Godot env first, or set GAME_DEV_ENV to that env.sh path.
set -euo pipefail
if [[ -n "${GAME_DEV_ENV:-}" ]]; then source "$GAME_DEV_ENV"; fi
: "${DOTNET:?Source the game-dev environment first}"
: "${GODOT_BIN:?Source the game-dev environment first}"
root="$(cd "$(dirname "$0")/../.." && pwd)"
probe="$root/runtime/ui-slice1-probe"
evidence="$root/docs/source-ui"
probe_name="${1:-SourceUiSlice1Probe}"
case "$probe_name" in SourceUiSlice1Probe) prefix="slice1"; marker="SOURCE_UI_SLICE1_PROBE";; SourceUiSlice2Probe) prefix="slice2"; marker="SOURCE_UI_SLICE2_PROBE";; SourceUiSlice3Probe) prefix="slice3"; marker="SOURCE_UI_SLICE3_PROBE";; SourceUiScrollProbe) prefix="scroll"; marker="SOURCE_UI_SCROLL_PROBE";; SourceUiConfigurationProbe) prefix="configuration-ui"; marker="SOURCE_UI_CONFIGURATION_PROBE";; *) echo "Unknown source UI probe" >&2; exit 2;; esac
mkdir -p "$probe"/{UI,QA,assets/ui/source,assets/fonts,assets/maps} "$evidence"
cp "$root"/client/UI/*.cs "$probe/UI/"
cp "$root"/client/QA/SourceUi*Probe.{cs,tscn} "$probe/QA/"
cp "$root"/client/assets/ui/source/* "$probe/assets/ui/source/"
cp "$root"/client/assets/ui/{source_icons.png,loginbg.png} "$probe/assets/ui/"
cp "$root/client/assets/fonts/simhei.ttf" "$probe/assets/fonts/"
cp "$root/client/assets/maps/catalog.json" "$probe/assets/maps/"
cat > "$probe/project.godot" <<'EOF'
config_version=5
[application]
config/name="Source UI Slice 1 Probe"
run/main_scene="res://QA/SourceUiSlice1Probe.tscn"
config/features=PackedStringArray("4.6", "C#", "GL Compatibility")
[display]
window/size/viewport_width=1440
window/size/viewport_height=900
window/size/window_width_override=1440
window/size/window_height_override=900
window/stretch/mode="canvas_items"
[dotnet]
project/assembly_name="SourceUiSlice1Probe"
[rendering]
renderer/rendering_method="gl_compatibility"
renderer/rendering_method.mobile="gl_compatibility"
EOF
cat > "$probe/SourceUiSlice1Probe.csproj" <<'EOF'
<Project Sdk="Godot.NET.Sdk/4.6.3">
<PropertyGroup><TargetFramework>net8.0</TargetFramework><EnableDynamicLoading>true</EnableDynamicLoading><Nullable>enable</Nullable><ImplicitUsings>enable</ImplicitUsings></PropertyGroup>
<ItemGroup><ProjectReference Include="../../shared/Jianxia2.Shared.csproj" /></ItemGroup>
</Project>
EOF
export XDG_DATA_HOME="$root/runtime/ui-probe-user/data" XDG_CONFIG_HOME="$root/runtime/ui-probe-user/config"
mkdir -p "$XDG_DATA_HOME" "$XDG_CONFIG_HOME"
"$DOTNET" build "$probe/SourceUiSlice1Probe.csproj" -m:1 -v:minimal -p:UseSharedCompilation=false > "$evidence/$prefix-probe-build.log" 2>&1
if [[ "$prefix" == "slice1" || "$prefix" == "slice2" ]]; then timeout 120 "$GODOT_BIN" --headless --path "$probe" --editor --import > "$evidence/$prefix-probe-import.log" 2>&1; fi
timeout 90 "$GODOT_BIN" --headless --path "$probe" "res://QA/$probe_name.tscn" > "$evidence/$prefix-probe.log" 2>&1
cat "$evidence/$prefix-probe.log"
if grep -E '(^ERROR:|Unhandled exception|PROBE FAIL)' "$evidence/$prefix-probe.log"; then exit 1; fi
grep -q "$marker PASS" "$evidence/$prefix-probe.log"
