#!/usr/bin/env bash
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
stage=/workspace/scratch/82170c2f696a/map-coordinate-boundary-thin-stage-20261109
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
python3 - "$stage" <<'PY'
import shutil,sys
from pathlib import Path
assert not Path(sys.argv[1]).exists()
assert shutil.disk_usage(Path(sys.argv[1]).parent).free>2.25*1024**3
PY
python3 "$here/prepare.py" --stage "$stage"
python3 "$here/check.py" "$stage" prepared
export XDG_DATA_HOME="$stage/user-data" XDG_CONFIG_HOME="$stage/user-config" XDG_CACHE_HOME="$stage/user-cache"
dotnet build "$stage/Map518ClientMountAdmission.csproj" -c Debug -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:CreateSymbolicLinksForCopyLocalIfPossible=true
python3 "$here/check.py" "$stage" built
set +e
"$GODOT_MONO" --headless --path "$stage"
status=$?
set -e
python3 "$here/check.py" "$stage" ran
exit "$status"
