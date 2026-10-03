#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
output="$repo/runtime/gs-foundation/packfile-release/acceptance"
deps="$repo/runtime/gs-foundation/packfile-release/dependencies"
mkdir -p "$output"
: "${GS_ELF:?Set GS_ELF to the fixed original ELF}"
: "${GS_PAK_INPUTS:?Set GS_PAK_INPUTS to the original package directory}"
python3 - "$repo" "$foundation" "$deps" <<'PY'
from pathlib import Path
import hashlib,json,shutil,sys
repo,root,out=map(Path,sys.argv[1:]);e=repo/'docs/gs-foundation/packfile-release/evidence'
for filename in ['dependency-baseline.json','unchanged-member-boundary.json']:
    for row in json.loads((e/filename).read_text())['files']:
        source=root/row['path']
        if hashlib.sha256(source.read_bytes()).hexdigest()!=row['sha256']:raise SystemExit('Frozen baseline mismatch: '+row['path'])
        if filename=='dependency-baseline.json':
            dest=out/row['path'];dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,dest)
PY
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.PackFileRelease/GsFoundation.PackFileRelease.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false "-p:GsFilesProjectPath=$deps/server/GS/Files/Recovered.GsFiles.csproj" > "$output/build.raw.txt" 2>&1
python3 - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
repo,out=sys.argv[1:];p=Path(out);s=(p/'build.raw.txt').read_text().replace(repo,'<repo>');(p/'build.txt').write_text(s);print(s)
PY
"$dotnet_bin" "$repo/runtime/gs-foundation/packfile-release/bin/tests/Release/net8.0/GsFoundation.PackFileRelease.Tests.dll" "$GS_PAK_INPUTS" "$output" | tee "$output/tests.txt"
python3 -B "$repo/tests/GsFoundation.PackFileRelease/verify-original.py" --elf "$GS_ELF" --foundation-repo "$foundation" --output "$output/original-evidence.json" | tee "$output/original-evidence.txt"
default_repo="$repo/runtime/gs-foundation/packfile-release/default-project"
python3 - "$repo" "$deps" "$default_repo" <<'PY'
from pathlib import Path
import json,shutil,sys
repo,deps,out=map(Path,sys.argv[1:])
for row in json.loads((repo/'docs/gs-foundation/packfile-release/evidence/dependency-baseline.json').read_text())['files']:
    dest=out/row['path'];dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(deps/row['path'],dest)
for name in ['server/GS/PackFileRelease','tests/GsFoundation.PackFileRelease']:
    for source in(repo/name).glob('*'):
        if source.suffix not in('.cs','.csproj'):continue
        dest=out/source.relative_to(repo);dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,dest)
PY
"$dotnet_bin" build "$default_repo/tests/GsFoundation.PackFileRelease/GsFoundation.PackFileRelease.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false > "$output/default-build.raw.txt" 2>&1
python3 - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
repo,out=sys.argv[1:];p=Path(out);s=(p/'default-build.raw.txt').read_text().replace(repo,'<repo>');(p/'default-build.txt').write_text(s);print(s)
PY
mkdir -p "$output/default-project"
"$dotnet_bin" "$default_repo/runtime/gs-foundation/packfile-release/bin/tests/Release/net8.0/GsFoundation.PackFileRelease.Tests.dll" "$GS_PAK_INPUTS" "$output/default-project" | tee "$output/default-project/tests.txt"
python3 - "$output" <<'PY'
from pathlib import Path
import sys
p=Path(sys.argv[1])
for name in ['tests.json','identity-trace.json','source-input.json']:
    if(p/name).read_bytes()!=(p/'default-project'/name).read_bytes():raise SystemExit('Default reference output mismatch: '+name)
print('DEFAULT_PROJECT_REFERENCE_PASS:3 deterministic result files identical; no path overrides')
PY
