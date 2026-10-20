#!/usr/bin/env bash
set -euo pipefail
[[ $# == 3 ]] || { echo 'usage: run_native.sh GODOT_MONO CLIENT_ROOT FRESH_OUTPUT' >&2; exit 2; }
godot=$(realpath "$1"); client=$(realpath "$2"); output=$(realpath -m "$3")
[[ ! -e "$output" ]] || { echo 'Fresh output required' >&2; exit 2; }; mkdir -p "$output"
export HOME="$output/home" XDG_DATA_HOME="$output/home/data" XDG_CONFIG_HOME="$output/home/config" XDG_CACHE_HOME="$output/home/cache"
mkdir -p "$HOME" "$XDG_DATA_HOME" "$XDG_CONFIG_HOME" "$XDG_CACHE_HOME"
for test in WuxiangPresentationProbe WuxiangObserverPresentationProbe WuxiangRetainedMenuProbe; do
 "$godot" --headless --audio-driver Dummy --max-fps 30 --path "$client" "res://QA/$test.tscn" > "$output/$test.log" 2>&1
done
echo 'Native checks complete; inspect exit warnings separately from PASS counts. Dummy is not speaker playback verification.'
