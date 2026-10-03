#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
output="$repo/runtime/gs-foundation/region-member-loading/acceptance"
deps="$repo/runtime/gs-foundation/region-member-loading/dependencies"
mkdir -p "$output"
: "${GS_ELF:?Set GS_ELF to the fixed original read-only ELF}"
: "${GS_PAK_INPUTS:?Set GS_PAK_INPUTS to the original GS package directory}"
python3 - "$repo" "$foundation" "$deps" <<'PY'
from pathlib import Path
import hashlib,json,shutil,sys
repo,root,out=map(Path,sys.argv[1:]);e=repo/'docs/gs-foundation/region-member-loading/evidence'
change=json.loads((e/'changed-file-baseline.json').read_text())['files']
allowed={r['path']:r for r in change}
for row in json.loads((e/'dependency-baseline.json').read_text())['files']:
    rel=row['path'];source=root/rel;digest=hashlib.sha256(source.read_bytes()).hexdigest()
    if digest!=row['sha256'] and not(rel in allowed and digest==allowed[rel]['afterSha256']):raise SystemExit('Dependency mismatch: '+rel)
    if rel in allowed:source=repo/rel
    dest=out/rel;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,dest)
for row in change:
    if hashlib.sha256((repo/row['path']).read_bytes()).hexdigest()!=row['afterSha256']:raise SystemExit('Wrong additive revision: '+row['path'])
PY
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.RegionMemberLoading/GsFoundation.RegionMemberLoading.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false \
 "-p:GsRegionConstructionProjectPath=$deps/server/GS/RegionConstruction/GsFoundation.RegionConstruction.csproj" \
 "-p:GsPathContextProjectPath=$deps/server/GS/PathContext/GsFoundation.PathContext.csproj" \
 "-p:GsFilesProjectPath=$deps/server/GS/Files/Recovered.GsFiles.csproj" \
 "-p:GsRegionArrayLayoutProjectPath=$deps/server/GS/RegionArrayLayout/GsFoundation.RegionArrayLayout.csproj" > "$output/build.raw.txt" 2>&1
for name in RegionConstruction RegionPlacement RegionNeighbors PathContext RegionArrayLayout; do
 "$dotnet_bin" build "$deps/tests/GsFoundation.$name/GsFoundation.$name.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false >> "$output/build.raw.txt" 2>&1
done
python3 - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
repo,out=sys.argv[1:];p=Path(out);s=(p/'build.raw.txt').read_text().replace(repo,'<repo>');(p/'build.txt').write_text(s);print(s)
PY
"$dotnet_bin" "$repo/runtime/gs-foundation/region-member-loading/bin/tests/Release/net8.0/GsFoundation.RegionMemberLoading.Tests.dll" "$GS_PAK_INPUTS" "$output" | tee "$output/tests.txt"
for pair in 'RegionConstruction region-construction' 'RegionPlacement region-placement' 'RegionNeighbors region-neighbors' 'PathContext path-context'; do
 read -r name stem <<< "$pair";mkdir -p "$output/$stem"
 "$dotnet_bin" "$deps/runtime/gs-foundation/$stem/bin/tests/Release/net8.0/GsFoundation.$name.Tests.dll" "$output/$stem" | tee "$output/$stem/tests.txt"
done
mkdir -p "$output/region-array-layout"
"$dotnet_bin" "$deps/runtime/gs-foundation/region-array-layout/bin/tests/Release/net8.0/GsFoundation.RegionArrayLayout.Tests.dll" "$GS_PAK_INPUTS" "$output/region-array-layout" | tee "$output/region-array-layout/tests.txt"
for pair in 'RegionConstruction region-construction' 'PathContext path-context'; do
 read -r name stem <<< "$pair"
 python3 -B "$deps/tests/GsFoundation.$name/verify-original.py" --elf "$GS_ELF" --foundation-repo "$deps" --output "$output/$stem/original-evidence.json" | tee "$output/$stem/original-evidence.txt"
done
python3 -B "$repo/tests/GsFoundation.RegionMemberLoading/verify-original.py" --elf "$GS_ELF" --foundation-repo "$foundation" --pak-inputs "$GS_PAK_INPUTS" --output "$output/original-evidence.json" | tee "$output/original-evidence.txt"
# Also verify ordinary repo-relative references against the staged additive held-state revision.
default_repo="$repo/runtime/gs-foundation/region-member-loading/default-project"
python3 - "$repo" "$deps" "$default_repo" <<'PY'
from pathlib import Path
import json,shutil,sys
repo,deps,out=map(Path,sys.argv[1:]);rows=json.loads((repo/'docs/gs-foundation/region-member-loading/evidence/dependency-baseline.json').read_text())['files']
for row in rows:
    rel=row['path'];dest=out/rel;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(deps/rel,dest)
for name in ['server/GS/RegionConstruction','server/GS/RegionMemberLoading','tests/GsFoundation.RegionMemberLoading']:
    for source in(repo/name).glob('*'):
        if source.suffix not in('.cs','.csproj'):continue
        dest=out/source.relative_to(repo);dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,dest)
PY
"$dotnet_bin" build "$default_repo/tests/GsFoundation.RegionMemberLoading/GsFoundation.RegionMemberLoading.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false > "$output/default-build.raw.txt" 2>&1
python3 - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
repo,out=sys.argv[1:];p=Path(out);s=(p/'default-build.raw.txt').read_text().replace(repo,'<repo>');(p/'default-build.txt').write_text(s);print(s)
PY
mkdir -p "$output/default-project"
"$dotnet_bin" "$default_repo/runtime/gs-foundation/region-member-loading/bin/tests/Release/net8.0/GsFoundation.RegionMemberLoading.Tests.dll" "$GS_PAK_INPUTS" "$output/default-project" | tee "$output/default-project/tests.txt"
python3 - "$output" <<'PY'
from pathlib import Path
import sys
p=Path(sys.argv[1])
for name in ['tests.json','map100-members.json']:
    if(p/name).read_bytes()!=(p/'default-project'/name).read_bytes():raise SystemExit('Default reference output mismatch: '+name)
print('DEFAULT_PROJECT_REFERENCE_PASS:2 deterministic result files identical; no project-path overrides')
PY
