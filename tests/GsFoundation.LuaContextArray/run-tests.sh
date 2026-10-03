#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
output="$repo/runtime/gs-foundation/lua-context-array/acceptance"
deps="$repo/runtime/gs-foundation/lua-context-array/dependencies"
mkdir -p "$output"
: "${GS_ELF:?Set GS_ELF to the fixed original ELF}"
python3 -B "$repo/tests/GsFoundation.LuaContextArray/prepare-dependencies.py" --foundation "$foundation" --output "$deps"
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.LuaContextArray/GsFoundation.LuaContextArray.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false "-p:GsContextSelectionProjectPath=$deps/server/GS/LuaContextSelection/GsFoundation.LuaContextSelection.csproj" > "$output/build.raw.txt" 2>&1
for name in LuaContextSelection LuaFreshTable; do
 "$dotnet_bin" build "$deps/tests/GsFoundation.$name/GsFoundation.$name.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false >> "$output/build.raw.txt" 2>&1
done
"$dotnet_bin" "$repo/runtime/gs-foundation/lua-context-array/bin/tests/Release/net8.0/GsFoundation.LuaContextArray.Tests.dll" "$output" | tee "$output/tests.txt"
for pair in 'LuaContextSelection lua-context-selection selection' 'LuaFreshTable lua-fresh-table table'; do
 read -r name stem vector <<< "$pair";mkdir -p "$output/$stem"
 "$dotnet_bin" "$deps/runtime/gs-foundation/$stem/bin/tests/Release/net8.0/GsFoundation.$name.Tests.dll" "$output/$stem" | tee "$output/$stem/tests.txt"
 python3 -B "$deps/tests/GsFoundation.$name/verify-original.py" --elf "$GS_ELF" --foundation-repo "$deps" --vectors "$output/$stem/$vector-vectors.json" --output "$output/$stem/original-evidence.json" | tee "$output/$stem/original-evidence.txt"
done
python3 -B "$repo/tests/GsFoundation.LuaContextArray/verify-original.py" --elf "$GS_ELF" --foundation-repo "$foundation" --vectors "$output/word-vectors.json" --output "$output/original-evidence.json" | tee "$output/original-evidence.txt"
python3 -B "$repo/tests/GsFoundation.LuaContextArray/test-compatibility.py" --dependencies "$deps" --elf "$GS_ELF" --vectors "$output/lua-fresh-table/table-vectors.json" --output-dir "$output/compatibility" | tee "$output/compatibility.txt"
python3 -B "$repo/tests/GsFoundation.LuaContextArray/collect-evidence.py" --elf "$GS_ELF" --output-dir "$output/regenerated" | tee "$output/regenerated.txt"
default_repo="$repo/runtime/gs-foundation/lua-context-array/default-project"
python3 - "$repo" "$deps" "$default_repo" <<'PY'
from pathlib import Path
import json,shutil,sys
repo,deps,out=map(Path,sys.argv[1:])
for row in json.loads((repo/'docs/gs-foundation/lua-context-array/evidence/dependency-baseline.json').read_text())['files']:
 dest=out/row['path'];dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(deps/row['path'],dest)
for path in ['server/GS/LuaContextSelection/Recovered_ContextProducerWords.cs','docs/gs-foundation/lua-context-array/evidence/context-selection-compatibility.json']:
 dest=out/path;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(repo/path,dest)
for source in(repo/'tests/GsFoundation.LuaContextArray').glob('*'):
 if source.suffix in ['.cs','.csproj']:
  dest=out/source.relative_to(repo);dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,dest)
PY
"$dotnet_bin" build "$default_repo/tests/GsFoundation.LuaContextArray/GsFoundation.LuaContextArray.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false >> "$output/build.raw.txt" 2>&1
mkdir -p "$output/default-project"
"$dotnet_bin" "$default_repo/runtime/gs-foundation/lua-context-array/bin/tests/Release/net8.0/GsFoundation.LuaContextArray.Tests.dll" "$output/default-project" > "$output/default-project/tests.txt"
python3 -B "$repo/tests/GsFoundation.LuaContextArray/verify-original.py" --elf "$GS_ELF" --foundation-repo "$default_repo" --vectors "$output/default-project/word-vectors.json" --output "$output/default-project/original-evidence.json" > "$output/default-project/original-evidence.txt"
python3 - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
repo,out=map(Path,sys.argv[1:]);s=(out/'build.raw.txt').read_text().replace(str(repo),'<repo>');(out/'build.txt').write_text(s)
print('Release builds: '+str(s.count('Build succeeded.'))+', zero-warning summaries: '+str(s.count('0 Warning(s)'))+', zero-error summaries: '+str(s.count('0 Error(s)')))
for name in ['elf-witness.json','selected-instructions.asm']:
 if (repo/'docs/gs-foundation/lua-context-array/evidence'/name).read_bytes()!=(out/'regenerated'/name).read_bytes():raise SystemExit('Regeneration mismatch '+name)
print('REGENERATION_PASS:2 deterministic original-evidence files identical')
for name in ['results.json','word-vectors.json','original-evidence.json']:
 if (out/name).read_bytes()!=(out/'default-project'/name).read_bytes():raise SystemExit('Default reference mismatch '+name)
print('DEFAULT_PROJECT_REFERENCE_PASS:3 deterministic results identical')
PY
