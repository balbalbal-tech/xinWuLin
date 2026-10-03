#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
output="$repo/runtime/gs-foundation/lua-context-array-owned/acceptance"
deps="$repo/runtime/gs-foundation/lua-context-array-owned/dependencies"
mkdir -p "$output"
: "${GS_ELF:?Set GS_ELF to the fixed original ELF}"
python3 -B "$repo/tests/GsFoundation.LuaContextArrayOwned/prepare-dependencies.py" --foundation "$foundation" --output "$deps"
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.LuaContextArrayOwned/GsFoundation.LuaContextArrayOwned.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false "-p:GsContextSelectionProjectPath=$deps/server/GS/LuaContextSelection/GsFoundation.LuaContextSelection.csproj" "-p:GsFreshTableProjectPath=$deps/server/GS/LuaFreshTable/GsFoundation.LuaFreshTable.csproj" > "$output/build.raw.txt" 2>&1
"$dotnet_bin" "$repo/runtime/gs-foundation/lua-context-array-owned/bin/tests/Release/net8.0/GsFoundation.LuaContextArrayOwned.Tests.dll" "$output" | tee "$output/tests.txt"
for pair in 'LuaContextSelection lua-context-selection selection' 'LuaFreshTable lua-fresh-table table' 'LuaContextArray lua-context-array word'; do
 read -r name stem vector <<< "$pair"
 "$dotnet_bin" build "$deps/tests/GsFoundation.$name/GsFoundation.$name.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false >> "$output/build.raw.txt" 2>&1
 mkdir -p "$output/$stem"
 "$dotnet_bin" "$deps/runtime/gs-foundation/$stem/bin/tests/Release/net8.0/GsFoundation.$name.Tests.dll" "$output/$stem" | tee "$output/$stem/tests.txt"
 python3 -B "$deps/tests/GsFoundation.$name/verify-original.py" --elf "$GS_ELF" --foundation-repo "$deps" --vectors "$output/$stem/$vector-vectors.json" --output "$output/$stem/original-evidence.json" | tee "$output/$stem/original-evidence.txt"
done
python3 -B "$repo/tests/GsFoundation.LuaContextArrayOwned/verify-original.py" --elf "$GS_ELF" --foundation-repo "$deps" --vectors "$output/array-vectors.json" --failures "$output/failure-vectors.json" --output "$output/original-evidence.json" | tee "$output/original-evidence.txt"
python3 -B "$repo/tests/GsFoundation.LuaContextArrayOwned/collect-evidence.py" --elf "$GS_ELF" --output-dir "$output/regenerated" | tee "$output/regenerated.txt"
default_repo="$repo/runtime/gs-foundation/lua-context-array-owned/default-project"
python3 - "$repo" "$deps" "$default_repo" <<'PY'
from pathlib import Path
import json,sys
repo,deps,out=map(Path,sys.argv[1:])
for row in json.loads((repo/'docs/gs-foundation/lua-context-array-owned/evidence/dependency-baseline.json').read_text())['files']:
 dest=out/row['path'];dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes((deps/row['path']).read_bytes())
for root in ['server/GS/LuaContextArrayOwned','tests/GsFoundation.LuaContextArrayOwned']:
 for source in (repo/root).glob('*'):
  if source.suffix in ['.cs','.csproj']:
   dest=out/source.relative_to(repo);dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(source.read_bytes())
PY
"$dotnet_bin" build "$default_repo/tests/GsFoundation.LuaContextArrayOwned/GsFoundation.LuaContextArrayOwned.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false >> "$output/build.raw.txt" 2>&1
mkdir -p "$output/default-project"
"$dotnet_bin" "$default_repo/runtime/gs-foundation/lua-context-array-owned/bin/tests/Release/net8.0/GsFoundation.LuaContextArrayOwned.Tests.dll" "$output/default-project" > "$output/default-project/tests.txt"
python3 -B "$repo/tests/GsFoundation.LuaContextArrayOwned/verify-original.py" --elf "$GS_ELF" --foundation-repo "$default_repo" --vectors "$output/default-project/array-vectors.json" --failures "$output/default-project/failure-vectors.json" --output "$output/default-project/original-evidence.json" > "$output/default-project/original-evidence.txt"
python3 - "$repo" "$foundation" "$output" <<'PY'
from pathlib import Path
import hashlib,json,sys
repo,foundation,out=map(Path,sys.argv[1:]);s=(out/'build.raw.txt').read_text().replace(str(repo),'<repo>').replace(str(foundation),'<foundation>');(out/'build.txt').write_text(s)
for row in json.loads((repo/'docs/gs-foundation/lua-context-array-owned/evidence/dependency-baseline.json').read_text())['files']:
 if hashlib.sha256((foundation/row['path']).read_bytes()).hexdigest()!=row['sha256']:raise SystemExit('Foundation dependency changed during run: '+row['path'])
print('Release builds: '+str(s.count('Build succeeded.'))+', zero-warning summaries: '+str(s.count('0 Warning(s)'))+', zero-error summaries: '+str(s.count('0 Error(s)')))
for name in ['elf-witness.json','selected-instructions.asm']:
 if (repo/'docs/gs-foundation/lua-context-array-owned/evidence'/name).read_bytes()!=(out/'regenerated'/name).read_bytes():raise SystemExit('Regeneration mismatch '+name)
print('REGENERATION_PASS:2 deterministic original-evidence files identical')
for name in ['results.json','array-vectors.json','failure-vectors.json','original-evidence.json']:
 if (out/name).read_bytes()!=(out/'default-project'/name).read_bytes():raise SystemExit('Default reference mismatch '+name)
print('DEFAULT_PROJECT_REFERENCE_PASS:4 deterministic results identical')
print('DEPENDENCY_PRESERVATION_PASS:58 pinned files unchanged')
PY
