#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../../.."
export PYTHONDONTWRITEBYTECODE=1
export TMPDIR="$PWD/docs/world-map-ui/source-path-binding-20261109/tmp"
mkdir -p "$TMPDIR"
python -m unittest discover -s tools/map-source-audit -p 'test_*.py' -v
python tools/map-source-audit/audit.py --output docs/world-map-ui/source-path-binding-20261109/coverage.json
