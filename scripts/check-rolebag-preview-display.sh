#!/bin/bash
set -euo pipefail
ROOT="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
source "$ROOT/../../shared-game-dev-tools-20261004/env.sh"
OUT="${1:-$ROOT/validation/character-preview-rendered-r1}"
if [[ -e "$OUT" ]]; then echo 'Use a fresh evidence directory.' >&2; exit 2; fi
mkdir -p "$OUT"
cd "$ROOT"
ROLE_BAG_PREVIEW_OUTPUT="$OUT" "$GODOT" --audio-driver Dummy --path client res://QA/RoleBagPreviewAcceptance.tscn > "$OUT/run.log" 2>&1
printf '0\n' > "$OUT/exit-code.txt"
