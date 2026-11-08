#!/usr/bin/env bash
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
python3 "$here/prepare.py" --stage "$1"
bash "$here/run.sh" "$1"
