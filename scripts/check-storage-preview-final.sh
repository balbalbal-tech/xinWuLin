#!/bin/bash
set -euo pipefail
ROOT="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
source "$ROOT/../../shared-game-dev-tools-20261004/env.sh"
bash "$ROOT/scripts/check-rolebag-preview-display.sh" "$ROOT/validation/storage-preview-integration/rendered-final"
bash "$ROOT/scripts/check-rolebag-preview-live.sh" "$ROOT/validation/storage-preview-integration/production-preview-final"
