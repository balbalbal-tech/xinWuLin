#!/usr/bin/env bash
set -euo pipefail
here=$(cd -- "$(dirname -- "$0")/../.." && pwd)
: "${PYTHON:?explicit Python executable required}"
operation=${1:?build or run required}
shift
case "$operation" in
 build) exec "$PYTHON" "$here/tools/portable.py" build "$@" ;;
 run) exec "$PYTHON" "$here/tools/portable.py" run-current "$@" ;;
 *) echo 'Unsupported operation' >&2; exit 2 ;;
esac
