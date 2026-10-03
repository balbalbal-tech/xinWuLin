#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
work="$repo/runtime/gs-foundation/lua-stack-storage"
output="$work/acceptance"
mkdir -p "$output"
: "${GS_ELF:?Set GS_ELF to the fixed source ELF}"
python3 -B "$repo/tests/GsFoundation.LuaStackStorage/prepare-dependencies.py" --foundation "$foundation" --output "$work"
python3 -B "$repo/tests/GsFoundation.LuaStackStorage/prepare-dependencies.py" --foundation "$work/integrated" --output "$work/reimport-after"
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.LuaStackStorage/GsFoundation.LuaStackStorage.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false "-p:GsFreshTableProjectPath=$work/integrated/server/GS/LuaFreshTable/GsFoundation.LuaFreshTable.csproj" "-p:GsContextArrayOwnedProjectPath=$work/integrated/server/GS/LuaContextArrayOwned/GsFoundation.LuaContextArrayOwned.csproj" > "$output/build.raw.txt" 2>&1
"$dotnet_bin" "$work/bin/tests/Release/net8.0/GsFoundation.LuaStackStorage.Tests.dll" "$output" | tee "$output/tests.txt"
# The original tag aggregate runs unchanged against its exact two-source historical assembly.
GS_FOUNDATION_REPO="$work/historical" bash "$work/historical/tests/GsFoundation.LuaTagTable/run-tests.sh" > "$output/historical-tag-run.txt" 2>&1
cat "$output/historical-tag-run.txt"
for pair in 'LuaContextSelection lua-context-selection' 'LuaFreshTable lua-fresh-table' 'LuaContextArray lua-context-array' 'LuaContextArrayOwned lua-context-array-owned' 'LuaTagTable lua-tag-table'; do
 read -r name stem <<< "$pair"
 "$dotnet_bin" build "$work/integrated/tests/GsFoundation.$name/GsFoundation.$name.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false >> "$output/build.raw.txt" 2>&1
 mkdir -p "$output/integrated/$stem"
 "$dotnet_bin" "$work/integrated/runtime/gs-foundation/$stem/bin/tests/Release/net8.0/GsFoundation.$name.Tests.dll" "$output/integrated/$stem" > "$output/integrated/$stem/tests.txt"
done
python3 -B "$repo/tests/GsFoundation.LuaStackStorage/verify-original.py" --elf "$GS_ELF" --foundation-repo "$work/integrated" --vectors "$output/stack-vectors.json" --arithmetic-vectors "$output/arithmetic-vectors.json" --output "$output/original-evidence.json" | tee "$output/original-evidence.txt"
python3 -B "$repo/tests/GsFoundation.LuaStackStorage/test-compatibility.py" --historical "$work/historical" --output-dir "$output/compatibility" | tee "$output/compatibility.txt"
python3 -B "$repo/tests/GsFoundation.LuaStackStorage/collect-evidence.py" --elf "$GS_ELF" --output-dir "$output/regenerated" | tee "$output/regenerated.txt"
default_repo="$work/default-project"
python3 - "$repo" "$work/integrated" "$default_repo" <<'PY'
from pathlib import Path
import json,sys
repo,integrated,out=map(Path,sys.argv[1:]);c=json.loads((repo/'docs/gs-foundation/lua-stack-storage/evidence/stack-storage-compatibility.json').read_text())
paths=[r['path']for r in json.loads((repo/'docs/gs-foundation/lua-stack-storage/evidence/dependency-baseline.json').read_text())['files']]+[r['path']for r in c['requiredNewSources']]+['docs/gs-foundation/lua-stack-storage/evidence/stack-storage-compatibility.json']
for path in paths:
 dst=out/path;dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes((integrated/path).read_bytes())
for p in (repo/'tests/GsFoundation.LuaStackStorage').glob('*'):
 if p.suffix in ['.cs','.csproj']:
  dst=out/p.relative_to(repo);dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(p.read_bytes())
PY
"$dotnet_bin" build "$default_repo/tests/GsFoundation.LuaStackStorage/GsFoundation.LuaStackStorage.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false >> "$output/build.raw.txt" 2>&1
mkdir -p "$output/default-project"
"$dotnet_bin" "$default_repo/runtime/gs-foundation/lua-stack-storage/bin/tests/Release/net8.0/GsFoundation.LuaStackStorage.Tests.dll" "$output/default-project" > "$output/default-project/tests.txt"
python3 -B "$repo/tests/GsFoundation.LuaStackStorage/verify-original.py" --elf "$GS_ELF" --foundation-repo "$default_repo" --vectors "$output/default-project/stack-vectors.json" --arithmetic-vectors "$output/default-project/arithmetic-vectors.json" --output "$output/default-project/original-evidence.json" > "$output/default-project/original-evidence.txt"
python3 - "$repo" "$work" "$output" "$GS_ELF" <<'PY'
from pathlib import Path
import json,sys,subprocess,hashlib
repo,work,out,elf=map(Path,sys.argv[1:]);historical=work/'historical/runtime/gs-foundation/lua-tag-table/acceptance';text=(out/'build.raw.txt').read_text().replace(str(repo),'<repo>');(out/'build.txt').write_text(text)
compared=0
for stem in ['lua-context-selection','lua-fresh-table','lua-context-array','lua-context-array-owned']:
 for p in(historical/'integrated'/stem).glob('*.json'):
  if p.name=='original-evidence.json':continue
  if p.read_bytes()!=(out/'integrated'/stem/p.name).read_bytes():raise AssertionError('Old C# behavior changed '+stem+'/'+p.name)
  compared+=1
for name in ['results.json','tag-vectors.json','grow-vectors.json']:
 if (historical/name).read_bytes()!=(out/'integrated/lua-tag-table'/name).read_bytes():raise AssertionError('Old tag behavior changed '+name)
 compared+=1
for name in ['results.json','stack-vectors.json','arithmetic-vectors.json','original-evidence.json']:
 if (out/name).read_bytes()!=(out/'default-project'/name).read_bytes():raise AssertionError('Default reference output changed '+name)
for name in ['elf-witness.json','selected-instructions.asm']:
 if (repo/'docs/gs-foundation/lua-stack-storage/evidence'/name).read_bytes()!=(out/'regenerated'/name).read_bytes():raise AssertionError('Regenerated evidence mismatch '+name)
for row in json.loads((repo/'docs/gs-foundation/lua-stack-storage/evidence/dependency-baseline.json').read_text())['files']:
 if (work/'historical'/row['path']).read_bytes()!=(work/'reimport-after/historical'/row['path']).read_bytes():raise AssertionError('Reviewed-after reconstruction mismatch')
# The frozen tag verifier itself must keep rejecting a third unreviewed source file.
cmd=[sys.executable,'-B',str(work/'historical/tests/GsFoundation.LuaTagTable/verify-original.py'),'--elf',str(elf),'--foundation-repo',str(work/'integrated'),'--vectors',str(out/'integrated/lua-tag-table/tag-vectors.json'),'--grow-vectors',str(out/'integrated/lua-tag-table/grow-vectors.json'),'--output',str(out/'not-produced-tag.json')]
r=subprocess.run(cmd,capture_output=True,text=True)
# That verifier validates its own payload first, then historical_bytes on the supplied foundation.
if r.returncode==0 or not any(s in r.stderr for s in ['Unreviewed additional or missing FreshTable assembly source','Unreviewed assembly source']):raise AssertionError('Frozen tag source-set rejection not reproduced')
(out/'historical-tag-rejection.json').write_text(json.dumps({'unchangedTagVerifierRejectsNewStackSource':True},indent=2)+'\n')
print('HISTORICAL_PROOF_AND_INTEGRATED_BEHAVIOR_PASS: '+str(compared)+' previous C# result files identical')
print('STACK_RELEASE_BUILDS:'+str(text.count('Build succeeded.'))+'; warnings0:'+str(text.count('0 Warning(s)'))+'; errors0:'+str(text.count('0 Error(s)'))+'; published tag aggregate separately built10')
print('DEFAULT_REFERENCE_PASS:4 identical; REGENERATION_PASS:2 identical; REVIEWED_AFTER_RECONSTRUCTION_PASS:93 files; HISTORICAL_TAG_STRICT_REJECTION_PASS')
PY
