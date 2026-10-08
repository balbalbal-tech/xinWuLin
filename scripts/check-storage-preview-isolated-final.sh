#!/bin/bash
set -euo pipefail
ROOT="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
source "$ROOT/../../shared-game-dev-tools-20261004/env.sh"
bash "$ROOT/scripts/check-rolebag-preview-display.sh" "$ROOT/validation/storage-preview-integration/rendered-world-isolated"
bash "$ROOT/scripts/check-rolebag-preview-live.sh" "$ROOT/validation/storage-preview-integration/production-world-isolated"
for GENDER in male female; do
python3 "$ROOT/tests/StoragePreview/run_focused.py" "$ROOT/validation/storage-preview-integration/focused-$GENDER-isolated" "$ROOT/../runtime/ordinary-growth-20261007/render-tools.json" "${1:?fresh private fixture root}/$GENDER" > "$ROOT/validation/storage-preview-integration/focused-$GENDER-isolated-launch.log" 2>&1
done
