#!/usr/bin/env bash
# Deliberately never launches the editor or imports resources.
set -euo pipefail
if [[ -n "${GAME_DEV_ENV:-}" ]]; then source "$GAME_DEV_ENV"; fi
: "${DOTNET:?Source the game-dev environment first}"
: "${GODOT_BIN:?Source the game-dev environment first}"
root="$(cd "$(dirname "$0")/../.." && pwd)"
probe="$root/runtime/ui-font-raw-probe"
evidence="$root/docs/source-ui"
if [[ -d "$probe/.godot/imported" ]]; then echo "Expected a project without editor imports" >&2; exit 2; fi
mkdir -p "$probe"/{UI,QA,assets/ui/source,assets/fonts,assets/maps} "$evidence"
cp "$root"/client/UI/*.cs "$probe/UI/"
cp "$root"/client/QA/SourceFontRawProbe.{cs,tscn} "$probe/QA/"
cp "$root"/client/assets/ui/source/* "$probe/assets/ui/source/"
cp "$root"/client/assets/ui/{source_icons.png,loginbg.png} "$probe/assets/ui/"
cp "$root/client/assets/fonts/simhei.ttf" "$probe/assets/fonts/"
cp "$root/client/assets/maps/catalog.json" "$probe/assets/maps/"
cat > "$probe/project.godot" <<'EOF'
config_version=5
[application]
config/name="Exact Source Font Raw Probe"
run/main_scene="res://QA/SourceFontRawProbe.tscn"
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
EOF
cat > "$probe/SourceUiSlice1Probe.csproj" <<'EOF'
<Project Sdk="Godot.NET.Sdk/4.6.3">
<PropertyGroup><TargetFramework>net8.0</TargetFramework><EnableDynamicLoading>true</EnableDynamicLoading><Nullable>enable</Nullable><ImplicitUsings>enable</ImplicitUsings></PropertyGroup>
<ItemGroup><ProjectReference Include="../../shared/Jianxia2.Shared.csproj" /></ItemGroup>
</Project>
EOF
export XDG_DATA_HOME="$root/runtime/ui-probe-user/data" XDG_CONFIG_HOME="$root/runtime/ui-probe-user/config"
mkdir -p "$XDG_DATA_HOME" "$XDG_CONFIG_HOME"
"$DOTNET" build "$probe/SourceUiSlice1Probe.csproj" -m:1 -v:minimal -p:UseSharedCompilation=false > "$evidence/raw-font-build.log" 2>&1
timeout 45 "$GODOT_BIN" --headless --path "$probe" res://QA/SourceFontRawProbe.tscn > "$evidence/raw-font-probe.log" 2>&1
cat "$evidence/raw-font-probe.log"
! grep -E '(^ERROR:|PROBE FAIL|Unhandled exception)' "$evidence/raw-font-probe.log"
grep -q 'SOURCE_FONT_RAW_PROBE PASS' "$evidence/raw-font-probe.log"
