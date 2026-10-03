#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
output="$repo/runtime/gs-foundation/owned-region-member/acceptance"
deps="$repo/runtime/gs-foundation/owned-region-member/dependencies"
mkdir -p "$output"
: "${GS_ELF:?Set GS_ELF to the fixed original ELF}"
: "${GS_PAK_INPUTS:?Set GS_PAK_INPUTS to original GS packages}"
python3 - "$repo" "$foundation" "$deps" <<'PY'
from pathlib import Path
import hashlib,json,shutil,sys
repo,root,out=map(Path,sys.argv[1:])
for row in json.loads((repo/'docs/gs-foundation/owned-region-member/evidence/dependency-baseline.json').read_text())['files']:
    p=root/row['path']
    if hashlib.sha256(p.read_bytes()).hexdigest()!=row['sha256']:raise SystemExit('Frozen dependency changed: '+row['path'])
    q=out/row['path'];q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q)
PY
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.OwnedRegionMember/GsFoundation.OwnedRegionMember.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false \
 "-p:GsRegionMemberLoadingProjectPath=$deps/server/GS/RegionMemberLoading/GsFoundation.RegionMemberLoading.csproj" \
 "-p:GsPackFileReleaseProjectPath=$deps/server/GS/PackFileRelease/GsFoundation.PackFileRelease.csproj" \
 "-p:GsRegionArrayLayoutProjectPath=$deps/server/GS/RegionArrayLayout/GsFoundation.RegionArrayLayout.csproj" > "$output/build.raw.txt" 2>&1
for name in RegionMemberLoading PackFileRelease; do
 "$dotnet_bin" build "$deps/tests/GsFoundation.$name/GsFoundation.$name.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false >> "$output/build.raw.txt" 2>&1
done
"$dotnet_bin" "$repo/runtime/gs-foundation/owned-region-member/bin/tests/Release/net8.0/GsFoundation.OwnedRegionMember.Tests.dll" "$GS_PAK_INPUTS" "$output" | tee "$output/tests.txt"
for pair in 'RegionMemberLoading region-member-loading' 'PackFileRelease packfile-release'; do
 read -r name stem <<< "$pair";mkdir -p "$output/$stem"
 "$dotnet_bin" "$deps/runtime/gs-foundation/$stem/bin/tests/Release/net8.0/GsFoundation.$name.Tests.dll" "$GS_PAK_INPUTS" "$output/$stem" | tee "$output/$stem/tests.txt"
done
python3 -B "$repo/tests/GsFoundation.OwnedRegionMember/verify-composition.py" --elf "$GS_ELF" --foundation-repo "$foundation" --pak-inputs "$GS_PAK_INPUTS" --output-dir "$output" | tee "$output/composition-evidence.txt"
default_repo="$repo/runtime/gs-foundation/owned-region-member/default-project"
python3 - "$repo" "$deps" "$default_repo" <<'PY'
from pathlib import Path
import json,shutil,sys
repo,deps,out=map(Path,sys.argv[1:])
for row in json.loads((repo/'docs/gs-foundation/owned-region-member/evidence/dependency-baseline.json').read_text())['files']:
    dest=out/row['path'];dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(deps/row['path'],dest)
for name in ['server/GS/OwnedRegionMember','tests/GsFoundation.OwnedRegionMember']:
    for source in(repo/name).glob('*'):
        if source.suffix not in('.cs','.csproj'):continue
        dest=out/source.relative_to(repo);dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,dest)
PY
"$dotnet_bin" build "$default_repo/tests/GsFoundation.OwnedRegionMember/GsFoundation.OwnedRegionMember.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false > "$output/default-build.raw.txt" 2>&1
mkdir -p "$output/default-project"
"$dotnet_bin" "$default_repo/runtime/gs-foundation/owned-region-member/bin/tests/Release/net8.0/GsFoundation.OwnedRegionMember.Tests.dll" "$GS_PAK_INPUTS" "$output/default-project" | tee "$output/default-project/tests.txt"
python3 - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
repo,out=sys.argv[1:];p=Path(out)
for name in ['build','default-build']:
    s=(p/(name+'.raw.txt')).read_text().replace(repo,'<repo>');(p/(name+'.txt')).write_text(s)
    print(name+': '+str(s.count('Build succeeded.'))+' Release builds, '+str(s.count('0 Warning(s)'))+' zero-warning summaries, '+str(s.count('0 Error(s)'))+' zero-error summaries')
for name in ['tests.json','map100-owned-members.json']:
    if(p/name).read_bytes()!=(p/'default-project'/name).read_bytes():raise SystemExit('Default reference mismatch: '+name)
print('DEFAULT_PROJECT_REFERENCE_PASS:2 deterministic outputs identical; no overrides')
PY
