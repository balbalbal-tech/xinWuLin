#!/usr/bin/env bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
root="$(cd "$(dirname "$0")/../.." && pwd)"
stage="$1"; fixture="$2"; report="$3"
host=/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0
python3 - "$root" "$host" <<'PY'
import sys,json,hashlib
from pathlib import Path
root,host=map(Path,sys.argv[1:])
for name,digest in json.loads((root/'tests/Map518StartupContract/host-pins.json').read_text()).items():assert hashlib.sha256((host/name).read_bytes()).hexdigest()==digest,name
PY
python3 "$root/tests/WorldMapOriginalTravelTcp/prepare.py"
python3 "$root/tests/WorldMapMainPortalDispatch/prepare.py" --stage "$stage"
dotnet build "$root/tests/WorldMapOriginalTravelGodot/WorldMapOriginalTravelGodot.csproj" -c Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:HostAssemblyDirectory="$host"
export XDG_DATA_HOME="$stage/user-data" XDG_CONFIG_HOME="$stage/user-config" XDG_CACHE_HOME="$stage/user-cache"
dotnet build "$stage/Map518ClientMountAdmission.csproj" -c Debug -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
dotnet "$root/tests/WorldMapOriginalTravelGodot/bin/Release/net8.0/WorldMapOriginalTravelGodot.dll" "$root" /workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108 "$fixture" "$report" "${@:4}" &
pid=$!
trap 'if kill -0 "$pid" 2>/dev/null; then touch "$fixture/stop"; wait "$pid" || true; fi' EXIT
for i in $(seq 1 100); do test -f "$fixture/endpoint.json" && break; kill -0 "$pid" 2>/dev/null || { wait "$pid"; exit 1; }; sleep .05; done
test -f "$fixture/endpoint.json"
export MAP_TCP_ENDPOINT="$fixture/endpoint.json"
"$CLOUD_TOOLCHAIN_ROOT/godot/Godot_v4.6.3-stable_mono_linux_x86_64/Godot_v4.6.3-stable_mono_linux.x86_64" --headless --path "$stage"
touch "$fixture/stop"
wait "$pid"
