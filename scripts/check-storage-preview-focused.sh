#!/bin/bash
set -euo pipefail
ROOT="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
source "$ROOT/../../shared-game-dev-tools-20261004/env.sh"
FIXTURE="${1:?fresh private backend-earned fixture root required}"
for GENDER in male female; do
python3 "$ROOT/tests/StoragePreview/run_focused.py" "$ROOT/validation/storage-preview-integration/focused-$GENDER-r2" "$ROOT/../runtime/ordinary-growth-20261007/render-tools.json" "$FIXTURE/$GENDER" > "$ROOT/validation/storage-preview-integration/focused-$GENDER-r2-launch.log" 2>&1
done
