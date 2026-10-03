#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
output="$repo/runtime/gs-foundation/region-placement/acceptance"
deps="$repo/runtime/gs-foundation/region-placement/dependencies"
mkdir -p "$output/previous"
: "${GS_ELF:?Set GS_ELF to the fixed original read-only ELF}"
python3 - "$repo" "$foundation" "$deps" <<'PY'
from pathlib import Path
import hashlib,json,shutil,sys
repo,root,out=map(Path,sys.argv[1:]);e=repo/'docs/gs-foundation/region-placement/evidence'
for row in json.loads((e/'dependency-baseline.json').read_text())['files']:
    source=root/row['path'];target=out/row['path']
    if hashlib.sha256(source.read_bytes()).hexdigest()!=row['sha256']:raise SystemExit('Unchanged dependency mismatch: '+row['path'])
    target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,target)
for row in json.loads((e/'changed-file-baseline.json').read_text())['files']:
    if hashlib.sha256((root/row['path']).read_bytes()).hexdigest()not in(row['beforeSha256'],row['afterSha256']):raise SystemExit('Unrecognized base revision: '+row['path'])
    source=repo/row['path']
    if hashlib.sha256(source.read_bytes()).hexdigest()!=row['afterSha256']:raise SystemExit('Staged revision mismatch: '+row['path'])
    target=out/row['path'];target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,target)
PY
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.RegionPlacement/GsFoundation.RegionPlacement.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false \
 "-p:GsRegionConstructionProjectPath=$deps/server/GS/RegionConstruction/GsFoundation.RegionConstruction.csproj" > "$output/build.raw.txt" 2>&1
"$dotnet_bin" build "$deps/tests/GsFoundation.RegionConstruction/GsFoundation.RegionConstruction.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false >> "$output/build.raw.txt" 2>&1
python3 - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
repo,out=sys.argv[1:];p=Path(out);s=(p/'build.raw.txt').read_text().replace(repo,'<repo>');(p/'build.txt').write_text(s);print(s)
PY
"$dotnet_bin" "$repo/runtime/gs-foundation/region-placement/bin/tests/Release/net8.0/GsFoundation.RegionPlacement.Tests.dll" "$output" | tee "$output/tests.txt"
"$dotnet_bin" "$deps/runtime/gs-foundation/region-construction/bin/tests/Release/net8.0/GsFoundation.RegionConstruction.Tests.dll" "$output/previous" | tee "$output/previous/tests.txt"
python3 -B "$deps/tests/GsFoundation.RegionConstruction/verify-original.py" --elf "$GS_ELF" --foundation-repo "$deps" --output "$output/previous/original-evidence.json" | tee "$output/previous/original-evidence.txt"
python3 -B "$repo/tests/GsFoundation.RegionPlacement/verify-original.py" --elf "$GS_ELF" --foundation-repo "$foundation" --output "$output/original-evidence.json" | tee "$output/original-evidence.txt"
