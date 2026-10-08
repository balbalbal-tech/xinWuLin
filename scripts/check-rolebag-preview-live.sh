#!/bin/bash
set -euo pipefail
ROOT="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
source "$ROOT/../../shared-game-dev-tools-20261004/env.sh"
python3 "$ROOT/tests/RoleBagPreview/run_live.py" "${1:-$ROOT/validation/character-preview-production-live-r1}" "$ROOT/../runtime/ordinary-growth-20261007/render-tools.json"
