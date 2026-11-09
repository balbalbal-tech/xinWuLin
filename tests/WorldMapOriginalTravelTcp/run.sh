#!/usr/bin/env bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
root="$(cd "$(dirname "$0")/../.." && pwd)"
host=/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0
python3 - "$root" "$host" <<'PY'
import sys,json,hashlib
from pathlib import Path
root,host=map(Path,sys.argv[1:]);pins=json.loads((root/'tests/Map518StartupContract/host-pins.json').read_text())
for name,digest in pins.items():assert hashlib.sha256((host/name).read_bytes()).hexdigest()==digest,name
print('Established Host dependency hashes verified; actual configured Host source module checked by PDB before startup.')
PY
python3 "$root/tests/WorldMapOriginalTravelTcp/prepare.py"
dotnet build "$root/tests/WorldMapOriginalTravelTcp/WorldMapOriginalTravelTcp.csproj" -c Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:HostAssemblyDirectory="$host"
dotnet "$root/tests/WorldMapOriginalTravelTcp/bin/Release/net8.0/WorldMapOriginalTravelTcp.dll" "$root" /workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108 "$1" "$2" "${@:3}"
