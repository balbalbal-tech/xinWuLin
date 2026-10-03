#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
output="$repo/runtime/gs-foundation/region-array-layout/acceptance"
deps="$repo/runtime/gs-foundation/region-array-layout/dependencies"
mkdir -p "$output"
: "${GS_ELF:?Set GS_ELF to the fixed original read-only ELF}"
: "${GS_PAK_INPUTS:?Set GS_PAK_INPUTS to the original GS package directory}"
python3 - "$repo" "$foundation" "$deps" <<'PY'
from pathlib import Path
import hashlib,json,shutil,sys
repo,root,out=map(Path,sys.argv[1:])
for row in json.loads((repo/'docs/gs-foundation/region-array-layout/evidence/dependency-baseline.json').read_text())['files']:
    source=root/row['path'];target=out/row['path']
    if hashlib.sha256(source.read_bytes()).hexdigest()!=row['sha256']:raise SystemExit('Unchanged dependency mismatch: '+row['path'])
    target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,target)
PY
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.RegionArrayLayout/GsFoundation.RegionArrayLayout.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false \
 "-p:GsRegionConstructionProjectPath=$deps/server/GS/RegionConstruction/GsFoundation.RegionConstruction.csproj" \
 "-p:GsPathContextProjectPath=$deps/server/GS/PathContext/GsFoundation.PathContext.csproj" \
 "-p:GsPakProjectPath=$deps/server/GS/Pak/Recovered.GsPak.csproj" > "$output/build.raw.txt" 2>&1
for name in RegionConstruction RegionPlacement RegionNeighbors PathContext; do
 "$dotnet_bin" build "$deps/tests/GsFoundation.$name/GsFoundation.$name.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false >> "$output/build.raw.txt" 2>&1
done
python3 - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
repo,out=sys.argv[1:];p=Path(out);s=(p/'build.raw.txt').read_text().replace(repo,'<repo>');(p/'build.txt').write_text(s);print(s)
PY
"$dotnet_bin" "$repo/runtime/gs-foundation/region-array-layout/bin/tests/Release/net8.0/GsFoundation.RegionArrayLayout.Tests.dll" "$GS_PAK_INPUTS" "$output" | tee "$output/tests.txt"
for pair in 'RegionConstruction region-construction' 'RegionPlacement region-placement' 'RegionNeighbors region-neighbors' 'PathContext path-context'; do
 read -r name stem <<< "$pair"
 mkdir -p "$output/$stem"
 "$dotnet_bin" "$deps/runtime/gs-foundation/$stem/bin/tests/Release/net8.0/GsFoundation.$name.Tests.dll" "$output/$stem" | tee "$output/$stem/tests.txt"
done
for pair in 'RegionConstruction region-construction' 'RegionNeighbors region-neighbors' 'PathContext path-context'; do
 read -r name stem <<< "$pair"
 python3 -B "$deps/tests/GsFoundation.$name/verify-original.py" --elf "$GS_ELF" --foundation-repo "$deps" --output "$output/$stem/original-evidence.json" | tee "$output/$stem/original-evidence.txt"
done
python3 -B "$repo/tests/GsFoundation.RegionArrayLayout/verify-original.py" --elf "$GS_ELF" --foundation-repo "$foundation" --output "$output/original-evidence.json" | tee "$output/original-evidence.txt"
# Reproduce ordinary repo-relative ProjectReference resolution with no -p overrides.
default_repo="$repo/runtime/gs-foundation/region-array-layout/default-project"
python3 - "$repo" "$deps" "$default_repo" <<'PY'
from pathlib import Path
import json,shutil,sys
repo,deps,out=map(Path,sys.argv[1:])
paths=[r['path']for r in json.loads((repo/'docs/gs-foundation/region-array-layout/evidence/dependency-baseline.json').read_text())['files']]
for rel in paths:
    dest=out/rel;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(deps/rel,dest)
for name in ['server/GS/RegionArrayLayout','tests/GsFoundation.RegionArrayLayout']:
    for source in (repo/name).glob('*'):
        if source.suffix not in ('.cs','.csproj'):continue
        dest=out/source.relative_to(repo);dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,dest)
PY
"$dotnet_bin" build "$default_repo/tests/GsFoundation.RegionArrayLayout/GsFoundation.RegionArrayLayout.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false > "$output/default-project-build.raw.txt" 2>&1
python3 - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
repo,out=sys.argv[1:];p=Path(out);s=(p/'default-project-build.raw.txt').read_text().replace(repo,'<repo>');(p/'default-project-build.txt').write_text(s);print(s)
PY
mkdir -p "$output/default-project"
"$dotnet_bin" "$default_repo/runtime/gs-foundation/region-array-layout/bin/tests/Release/net8.0/GsFoundation.RegionArrayLayout.Tests.dll" "$GS_PAK_INPUTS" "$output/default-project" | tee "$output/default-project/tests.txt"
python3 - "$output" <<'PY'
from pathlib import Path
import sys
p=Path(sys.argv[1])
for name in ['tests.json','layout-vectors.json','source-inputs.json']:
    if(p/name).read_bytes()!=(p/'default-project'/name).read_bytes():raise SystemExit('Default ProjectReference result mismatch: '+name)
print('DEFAULT_PROJECT_REFERENCE_PASS:3 deterministic result files identical; no project-path overrides')
PY
