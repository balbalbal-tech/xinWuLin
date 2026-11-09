#!/usr/bin/env bash
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
stage="$1"
test -f "$stage/receipt.json"
# A prepared stage is owned by this regression; use the unchanged build/run flow.
set +e
bash "$here/../Map518ClientMountAdmission/run.sh" "$stage"
status=$?
set -e
python3 "$here/verify_after.py" "$stage"
exit "$status"
