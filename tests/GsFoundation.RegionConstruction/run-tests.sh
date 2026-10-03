#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
output="$repo/runtime/gs-foundation/region-construction/acceptance"
deps="$repo/runtime/gs-foundation/region-construction/dependencies"
mkdir -p "$output"
: "${GS_ELF:?Set GS_ELF to the fixed original read-only ELF}"
python3 - "$repo" "$foundation" "$deps" <<'PY'
from pathlib import Path
import hashlib,json,shutil,sys
repo,root,out=map(Path,sys.argv[1:])
for row in json.loads((repo/'docs/gs-foundation/region-construction/evidence/dependency-baseline.json').read_text())['files']:
    source=root/row['path'];target=out/row['path']
    if hashlib.sha256(source.read_bytes()).hexdigest()!=row['sha256']:raise SystemExit('Dependency baseline changed: '+row['path'])
    target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,target)
PY
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.RegionConstruction/GsFoundation.RegionConstruction.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false \
 "-p:GsRegionGridProjectPath=$deps/server/GS/RegionGrid/Recovered.GsRegionGrid.csproj" \
 "-p:GsIntrusiveListsProjectPath=$deps/server/GS/IntrusiveLists/GsFoundation.IntrusiveLists.csproj" > "$output/build.raw.txt" 2>&1
python3 - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
repo,out=sys.argv[1:];p=Path(out);s=(p/'build.raw.txt').read_text().replace(repo,'<repo>');(p/'build.txt').write_text(s);print(s)
PY
"$dotnet_bin" "$repo/runtime/gs-foundation/region-construction/bin/tests/Release/net8.0/GsFoundation.RegionConstruction.Tests.dll" "$output" | tee "$output/tests.txt"
python3 -B "$repo/tests/GsFoundation.RegionConstruction/verify-original.py" --elf "$GS_ELF" --foundation-repo "$foundation" --output "$output/original-evidence.json" | tee "$output/original-evidence.txt"
