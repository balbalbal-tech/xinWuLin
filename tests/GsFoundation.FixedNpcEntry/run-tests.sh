#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
output="$repo/runtime/gs-foundation/fixed-npc-entry/acceptance"
deps="$repo/runtime/gs-foundation/fixed-npc-entry/dependencies"
mkdir -p "$output"
: "${GS_ELF:?Set fixed original ELF}"
: "${GS_PAK_INPUTS:?Set original GS package directory}"
python3 - "$repo" "$foundation" "$deps" <<'PY'
from pathlib import Path
import hashlib,json,shutil,sys
repo,root,out=map(Path,sys.argv[1:])
for row in json.loads((repo/'docs/gs-foundation/fixed-npc-entry/evidence/dependency-baseline.json').read_text())['files']:
 p=root/row['path']
 if hashlib.sha256(p.read_bytes()).hexdigest()!=row['sha256']:raise SystemExit('Dependency changed: '+row['path'])
 q=out/row['path'];q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q)
PY
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.FixedNpcEntry/GsFoundation.FixedNpcEntry.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false "-p:GsMapsProjectPath=$deps/server/GS/Maps/Recovered.GsMaps.csproj" "-p:GsPakProjectPath=$deps/server/GS/Pak/Recovered.GsPak.csproj" > "$output/build.raw.txt" 2>&1
"$dotnet_bin" build "$deps/tests/GsFoundation.Maps/Recovered.GsMaps.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false >> "$output/build.raw.txt" 2>&1
"$dotnet_bin" "$repo/runtime/gs-foundation/fixed-npc-entry/bin/tests/Release/net8.0/GsFoundation.FixedNpcEntry.Tests.dll" "$GS_PAK_INPUTS" "$output" | tee "$output/tests.txt"
mkdir -p "$output/maps"
"$dotnet_bin" "$deps/runtime/gs-foundation/maps/bin/tests/Release/net8.0/Recovered.GsMaps.Tests.dll" "$GS_PAK_INPUTS/maps_s.pak" "$output/maps" | tee "$output/maps/tests.txt"
python3 -B "$repo/tests/GsFoundation.FixedNpcEntry/verify-entry.py" --elf "$GS_ELF" --foundation-repo "$foundation" --pak-inputs "$GS_PAK_INPUTS" --output-dir "$output" | tee "$output/entry-evidence.txt"
default_repo="$repo/runtime/gs-foundation/fixed-npc-entry/default-project"
python3 - "$repo" "$deps" "$default_repo" <<'PY'
from pathlib import Path
import json,shutil,sys
repo,deps,out=map(Path,sys.argv[1:])
for row in json.loads((repo/'docs/gs-foundation/fixed-npc-entry/evidence/dependency-baseline.json').read_text())['files']:
 q=out/row['path'];q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(deps/row['path'],q)
for name in ['server/GS/FixedNpcEntry','tests/GsFoundation.FixedNpcEntry']:
 for p in(repo/name).glob('*'):
  if p.suffix not in('.cs','.csproj'):continue
  q=out/p.relative_to(repo);q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q)
PY
"$dotnet_bin" build "$default_repo/tests/GsFoundation.FixedNpcEntry/GsFoundation.FixedNpcEntry.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false > "$output/default-build.raw.txt" 2>&1
mkdir -p "$output/default-project"
"$dotnet_bin" "$default_repo/runtime/gs-foundation/fixed-npc-entry/bin/tests/Release/net8.0/GsFoundation.FixedNpcEntry.Tests.dll" "$GS_PAK_INPUTS" "$output/default-project" | tee "$output/default-project/tests.txt"
python3 - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
repo,out=sys.argv[1:];p=Path(out)
for name in ['build','default-build']:
 s=(p/(name+'.raw.txt')).read_text().replace(repo,'<repo>');(p/(name+'.txt')).write_text(s)
 print(name+': '+str(s.count('Build succeeded.'))+' Release builds; '+str(s.count('0 Warning(s)'))+' zero-warning/'+str(s.count('0 Error(s)'))+' zero-error summaries')
for name in ['tests.json','record-vectors.json','map100-fixed-entry.json']:
 if(p/name).read_bytes()!=(p/'default-project'/name).read_bytes():raise SystemExit('Default reference mismatch '+name)
print('DEFAULT_PROJECT_REFERENCE_PASS:3 deterministic outputs identical')
PY
