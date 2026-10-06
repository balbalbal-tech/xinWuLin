#!/usr/bin/env bash
# Launch from the real cloud desktop, beside the real host, under the serial
# engine lease. Captures the actual Godot window, not reconstructed snapshots.
set -euo pipefail
umask 077
: "${DOTNET_ROOT:?Use the approved .NET SDK}"
: "${GODOT_BIN:?Use the approved Godot .NET executable}"
: "${DISPLAY:?A real existing cloud desktop display is required}"
: "${WANTED_EXPERIENCE_LIVE_CONFIG:?Real host-created private config required}"
: "${WANTED_EXPERIENCE_LIVE_REPORT:?Sanitized client report destination required}"
: "${WANTED_EXPERIENCE_CAPTURE_DIRECTORY:?Capture output directory required}"
root="$(cd "$(dirname "$0")/../.." && pwd)"
mkdir -p "$WANTED_EXPERIENCE_CAPTURE_DIRECTORY"
out="$(cd "$WANTED_EXPERIENCE_CAPTURE_DIRECTORY" && pwd)"
export PATH="$DOTNET_ROOT:$PATH"
private="$(dirname "$WANTED_EXPERIENCE_LIVE_CONFIG")"
export WANTED_EXPERIENCE_RENDER=1
export WANTED_EXPERIENCE_RECORD_READY="$private/recorder-ready-$$"
client_pid="" recorder_pid=""
cleanup() {
    if [[ -n "$recorder_pid" ]] && kill -0 "$recorder_pid" 2>/dev/null; then kill -INT "$recorder_pid" 2>/dev/null || true; wait "$recorder_pid" 2>/dev/null || true; fi
    if [[ -n "$client_pid" ]] && kill -0 "$client_pid" 2>/dev/null; then kill -TERM "$client_pid" 2>/dev/null || true; wait "$client_pid" 2>/dev/null || true; fi
}
trap cleanup EXIT INT TERM
"$GODOT_BIN" --path "$root/client" --audio-driver Dummy --resolution 1280x800 --position 30,80 --max-fps 60 res://QA/WantedExperienceLiveAcceptance.tscn > "$private/client-render.log" 2>&1 &
client_pid=$!
window=""
for attempt in $(seq 1 100); do
    if ! kill -0 "$client_pid" 2>/dev/null; then cat "$private/client-render.log"; exit 1; fi
    window="$(xwininfo -name 'Jianxia2 Wanted Experience Live QA' 2>/dev/null | awk '/Window id:/ {print $4;exit}' || true)"
    [[ -n "$window" ]] && break
    sleep .1
done
[[ "$window" =~ ^0x[0-9a-fA-F]+$ ]] || { echo 'Actual Godot window was not found'; exit 1; }
ffmpeg -hide_banner -nostdin -y -f x11grab -window_id "$((window))" -framerate 30 -draw_mouse 0 -i "$DISPLAY" -an -c:v libx264 -preset veryfast -crf 20 -pix_fmt yuv420p -movflags +faststart -progress "$private/recorder-progress.txt" "$out/wanted-experience-real-server.mp4" > "$private/recorder.log" 2>&1 &
recorder_pid=$!
for attempt in $(seq 1 100); do
    kill -0 "$recorder_pid" 2>/dev/null || { cat "$private/recorder.log"; exit 1; }
    if [[ -s "$private/recorder-progress.txt" ]] && awk -F= '$1 == "frame" && $2+0 > 0 {found=1} END {exit !found}' "$private/recorder-progress.txt"; then
        printf 'recording\n' > "$WANTED_EXPERIENCE_RECORD_READY"; break
    fi
    sleep .1
done
[[ -f "$WANTED_EXPERIENCE_RECORD_READY" ]] || { echo 'Recorder produced no actual frames'; exit 1; }
status=0
wait "$client_pid" || status=$?
client_pid=""
kill -INT "$recorder_pid" 2>/dev/null || true
wait "$recorder_pid" 2>/dev/null || true
recorder_pid=""
ffprobe -v error -show_entries stream=codec_name,width,height,r_frame_rate,nb_frames -show_entries format=duration,size -of json "$out/wanted-experience-real-server.mp4" > "$out/video-probe.json"
python3 - "$WANTED_EXPERIENCE_LIVE_REPORT" "$out/video-probe.json" <<'PY'
import json,sys
report=json.load(open(sys.argv[1])); video=json.load(open(sys.argv[2]))
assert report['success'] and report['rendering'], report.get('error')
assert len(video['streams']) == 1 and video['streams'][0]['codec_name'] == 'h264'
assert video['streams'][0]['width'] >= 800 and float(video['format']['duration']) > 2
print('WANTED_EXPERIENCE_ACTUAL_WINDOW_VIDEO_VERIFIED')
PY
exit "$status"
