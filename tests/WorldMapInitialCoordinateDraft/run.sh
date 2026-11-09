#!/usr/bin/env bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
here="$(cd "$(dirname "$0")" && pwd)"
root="$(cd "$here/../.." && pwd)"
python3 - "$here" <<'PY'
from pathlib import Path
import shutil,sys
p=Path(sys.argv[1]); assert shutil.disk_usage(p).free>2*1024**3+2*1024**2
for d in [p,*p.parents]:
 for name in ['Directory.Build.props','Directory.Build.targets','Directory.Build.rsp','Directory.Packages.props','global.json']:
  assert not (d/name).exists(),str(d/name)
PY
dotnet build "$here/WorldMapInitialCoordinateDraft.csproj" -c Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
dotnet "$here/bin/Release/net8.0/WorldMapInitialCoordinateDraft.dll" "$root/client/UI/ConfiguredWorldMapView.CoordinateWalk.cs" "$root/client/UI/OriginalWorldMapLocalMap.cs" "$here/report.json"
python3 - "$here" <<'PY'
from pathlib import Path
import shutil,sys
p=Path(sys.argv[1]); n=sum(f.stat().st_size for f in p.rglob('*') if f.is_file())
assert n<=2*1024**2,(n,'2MiB total local test budget'); assert shutil.disk_usage(p).free>=2*1024**3
print({'testDirectoryBytes':n,'byteLimit':2*1024**2,'reserveBytes':shutil.disk_usage(p).free})
PY
