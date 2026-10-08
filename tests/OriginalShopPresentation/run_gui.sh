#!/usr/bin/env bash
# Launch from the existing authorized graphical terminal after lease grant.
set -euo pipefail
[[ "${1:-}" == --lease-granted ]] || { echo 'exclusive_build_display_lease_required' >&2; exit 2; }
root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/../.." && pwd)"
project="${2:?prepared isolated project required}"
output="${3:?fresh screenshot output required}"
[[ -n "${DISPLAY:-}" || -n "${WAYLAND_DISPLAY:-}" ]] || { echo 'existing_native_display_required' >&2; exit 2; }
[[ -d "$project" && ! -e "$output" ]]
source "$root/../../shared-game-dev-tools-20261004/env.sh"
export DOTNET_PROCESSOR_COUNT=2
export ORIGINAL_SHOP_UI_OUTPUT="$output"
set +e
timeout --signal=TERM 120 "$GODOT" --path "$project" --rendering-method gl_compatibility --audio-driver Dummy > "$project/engine-run.log" 2>&1
code=$?
printf '%s\n' "$code" > "$project/engine-exit-code.txt"
echo "ORIGINAL_SHOP_UI_EXIT=$code"
exit "$code"
