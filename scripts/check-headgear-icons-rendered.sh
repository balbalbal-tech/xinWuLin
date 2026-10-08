#!/usr/bin/env bash
set -euo pipefail
root="$(cd -- "$(dirname -- "$0")/.." && pwd)"
out="${1:?fresh output directory required}"
[[ "${2:-}" == '--lease-granted' ]] || { echo 'exclusive heavy/display lease required' >&2; exit 2; }
[[ -n "${DISPLAY:-}" || -n "${WAYLAND_DISPLAY:-}" ]] || { echo 'existing native display required' >&2; exit 2; }
[[ ! -e "$out" ]] || { echo 'fresh output directory required' >&2; exit 2; }
mkdir -p "$out";out="$(cd "$out" && pwd)"
source "$root/../../shared-game-dev-tools-20261004/env.sh"
export DOTNET_PROCESSOR_COUNT=2
cd "$root"
python3 tests/HeadgearIcons/check_static.py > "$out/static.log"
dotnet build client/Jianxia2.Client.csproj -m:1 -p:UseSharedCompilation=false -nodeReuse:false --verbosity minimal > "$out/build.log" 2>&1
HEADGEAR_ICON_OUTPUT="$out" "$GODOT" --audio-driver Dummy --path client res://QA/HeadgearIconPresentationAcceptance.tscn > "$out/run.log" 2>&1
printf '0\n' > "$out/exit-code.txt"
grep 'HEADGEAR_ICON_PRESENTATION_PASS' "$out/run.log"
