#!/usr/bin/env bash
# Run serially while holding the project build/engine lease. No original GS runs.
set -euo pipefail
root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
: "${GODOT_BIN:?Set the verified Godot4.6.3 Mono executable}"
out="${1:?Pass a fresh report directory}"
[[ ! -e "$out" ]] || { echo 'Fresh report directory required' >&2; exit 2; }
mkdir -p "$out"; out="$(cd "$out" && pwd)"; cd "$root"
# Keep analyzers enabled. A full client compile needs a reasonable compiler heap.
export DOTNET_GCHeapHardLimit="${DOTNET_GCHeapHardLimit:-0x80000000}"
export DOTNET_gcServer=0
# Godot and NuGet need writable runtime/cache storage in managed workspaces.
export XDG_DATA_HOME="${XDG_DATA_HOME:-$out/runtime-data}"
mkdir -p "$XDG_DATA_HOME"
python3 tools/verify_luohan_hit_audio.py > "$out/luohan-source.json"
python3 tools/jiaye-visual/verify_source.py --receipt "$out/jiaye-source.json" > "$out/jiaye-source.log"
dotnet build client/Jianxia2.Client.csproj -m:1 -p:UseSharedCompilation=false -nodeReuse:false --verbosity minimal > "$out/build.log" 2>&1
mkdir -p "$out/audio" "$out/luohan" "$out/jiaye"
LUOHAN_HIT_AUDIO_OUTPUT="$out/audio" timeout 90s "$GODOT_BIN" --headless --audio-driver Dummy --path client res://SkillVisual/QA/LuohanHitAudioAcceptance.tscn > "$out/audio.log" 2>&1
LUOHAN_VISUAL_QA_OUTPUT="$out/luohan" LUOHAN_VISUAL_RENDER=0 timeout 90s "$GODOT_BIN" --headless --audio-driver Dummy --path client res://SkillVisual/QA/LuohanUnityVisualAcceptance.tscn > "$out/luohan.log" 2>&1
JIAYE_VISUAL_QA_OUTPUT="$out/jiaye" JIAYE_VISUAL_RENDER=0 timeout 90s "$GODOT_BIN" --headless --audio-driver Dummy --path client res://SkillVisual/QA/JiayeUnityVisualAcceptance.tscn > "$out/jiaye.log" 2>&1

# An assertion pass must not hide engine errors (for example duplicate signal cleanup).
if grep -n '^ERROR:' "$out/audio.log" "$out/luohan.log" "$out/jiaye.log"; then
  echo "Godot engine errors found in acceptance logs" >&2; exit 1
fi
