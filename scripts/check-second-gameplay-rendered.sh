#!/usr/bin/env bash
# Run only in the already-authorized native cloud terminal with root's display lease.
set -euo pipefail
root="$(cd -- "$(dirname -- "$0")/.." && pwd)"
source "$root/../../shared-game-dev-tools-20261004/env.sh"
export DOTNET_PROCESSOR_COUNT=2
[[ -n "${DISPLAY:-}" || -n "${WAYLAND_DISPLAY:-}" ]] || { echo 'existing native display required' >&2; exit 2; }
out="${1:?fresh rendered result directory required}"
identity="${2:?accepted headless binary identity file required}"
[[ ! -e "$out" ]] || { echo 'fresh output required' >&2; exit 2; }
mkdir -p "$out"; out="$(cd "$out" && pwd)"
trap 'code=$?; printf "%s\n" "$code" > "$out/pipeline-exit-code.txt"' EXIT
cd "$root"
sha256sum -c "$identity" > "$out/binaries-before-check.log"
LIFE_SKILL_JOURNAL_SCREENSHOTS="$out/life-journal" "$GODOT" --audio-driver Dummy --path client res://QA/LifeSkillJournalUiChecks.tscn > "$out/life-journal.log" 2>&1
TASK_JOURNAL_OUTPUT="$out/task-journal" "$GODOT" --audio-driver Dummy --path client res://QA/TaskJournalAcceptance.tscn > "$out/task-journal.log" 2>&1
LUOHAN_VISUAL_QA_OUTPUT="$out/effects" LUOHAN_VISUAL_RENDER=1 "$GODOT" --audio-driver Dummy --path client res://SkillVisual/QA/LuohanUnityVisualAcceptance.tscn > "$out/effects.log" 2>&1
python3 client/QA/run_npc_approach_live.py --tools "$root/../runtime/ordinary-growth-20261007/render-tools.json" --output "$out/npc-approach-tcp" --lease-granted > "$out/npc-approach-tcp.log" 2>&1
python3 tests/RoleBagPreview/run_live.py "$out/fresh-tcp-journal-preview" "$root/../runtime/ordinary-growth-20261007/render-tools.json" > "$out/fresh-tcp-journal-preview.log" 2>&1
sha256sum -c "$identity" > "$out/binaries-after-check.log"
if grep -E '^ERROR:|FAILED|_FAIL ' "$out"/*.log; then echo 'Unexpected engine/test errors' >&2; exit 1; fi
echo 'PASS second gameplay same-binary actual X11 and production TCP gates'
