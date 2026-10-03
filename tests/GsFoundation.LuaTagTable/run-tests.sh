#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
work="$repo/runtime/gs-foundation/lua-tag-table"
output="$work/acceptance"
mkdir -p "$output"
: "${GS_ELF:?Set GS_ELF to the fixed ELF}"
python3 -B "$repo/tests/GsFoundation.LuaTagTable/prepare-dependencies.py" --foundation "$foundation" --output "$work"
python3 -B "$repo/tests/GsFoundation.LuaTagTable/prepare-dependencies.py" --foundation "$work/integrated" --output "$work/reimport-after"
python3 - "$repo" "$work" <<'PY_AFTER'
from pathlib import Path
import json,sys
repo,work=map(Path,sys.argv[1:])
for row in json.loads((repo/'docs/gs-foundation/lua-tag-table/evidence/dependency-baseline.json').read_text())['files']:
 if (work/'historical'/row['path']).read_bytes()!=(work/'reimport-after/historical'/row['path']).read_bytes():raise AssertionError('After-foundation reconstruction mismatch')
print('REVIEWED_AFTER_FOUNDATION_PASS:74 exact historical files reconstructed from integrated foundation')
PY_AFTER
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.LuaTagTable/GsFoundation.LuaTagTable.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false "-p:GsFreshTableProjectPath=$work/integrated/server/GS/LuaFreshTable/GsFoundation.LuaFreshTable.csproj" "-p:GsContextArrayOwnedProjectPath=$work/integrated/server/GS/LuaContextArrayOwned/GsFoundation.LuaContextArrayOwned.csproj" > "$output/build.raw.txt" 2>&1
"$dotnet_bin" "$work/bin/tests/Release/net8.0/GsFoundation.LuaTagTable.Tests.dll" "$output" | tee "$output/tests.txt"
for pair in 'LuaContextSelection lua-context-selection selection' 'LuaFreshTable lua-fresh-table table' 'LuaContextArray lua-context-array word' 'LuaContextArrayOwned lua-context-array-owned array'; do
 read -r name stem vector <<< "$pair"
 for flavor in historical integrated; do
  "$dotnet_bin" build "$work/$flavor/tests/GsFoundation.$name/GsFoundation.$name.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false >> "$output/build.raw.txt" 2>&1
  mkdir -p "$output/$flavor/$stem"
  "$dotnet_bin" "$work/$flavor/runtime/gs-foundation/$stem/bin/tests/Release/net8.0/GsFoundation.$name.Tests.dll" "$output/$flavor/$stem" > "$output/$flavor/$stem/tests.txt"
 done
 extra=()
 if [[ "$name" == LuaContextArrayOwned ]]; then extra=(--failures "$output/historical/$stem/failure-vectors.json"); fi
 python3 -B "$work/historical/tests/GsFoundation.$name/verify-original.py" --elf "$GS_ELF" --foundation-repo "$work/historical" --vectors "$output/historical/$stem/$vector-vectors.json" "${extra[@]}" --output "$output/historical/$stem/original-evidence.json" | tee "$output/historical/$stem/original-evidence.txt"
done
python3 -B "$repo/tests/GsFoundation.LuaTagTable/verify-original.py" --elf "$GS_ELF" --foundation-repo "$work/integrated" --vectors "$output/tag-vectors.json" --grow-vectors "$output/grow-vectors.json" --output "$output/original-evidence.json" | tee "$output/original-evidence.txt"
python3 -B "$repo/tests/GsFoundation.LuaTagTable/test-compatibility.py" --output-dir "$output/compatibility" | tee "$output/compatibility.txt"
python3 -B "$repo/tests/GsFoundation.LuaTagTable/collect-evidence.py" --elf "$GS_ELF" --output-dir "$output/regenerated" | tee "$output/regenerated.txt"
default_repo="$work/default-project"
python3 - "$repo" "$work/integrated" "$default_repo" <<'PY'
from pathlib import Path
import json,sys
repo,integrated,out=map(Path,sys.argv[1:]);c=json.loads((repo/'docs/gs-foundation/lua-tag-table/evidence/fresh-table-compatibility.json').read_text())
paths=[r['path']for r in json.loads((repo/'docs/gs-foundation/lua-tag-table/evidence/dependency-baseline.json').read_text())['files']]+[r['path']for r in c['requiredNewFiles']]+['docs/gs-foundation/lua-tag-table/evidence/fresh-table-compatibility.json']
for path in paths:
 dst=out/path;dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes((integrated/path).read_bytes())
for source in(repo/'tests/GsFoundation.LuaTagTable').glob('*'):
 if source.suffix in ['.cs','.csproj']:
  dst=out/source.relative_to(repo);dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(source.read_bytes())
PY
"$dotnet_bin" build "$default_repo/tests/GsFoundation.LuaTagTable/GsFoundation.LuaTagTable.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false >> "$output/build.raw.txt" 2>&1
mkdir -p "$output/default-project"
"$dotnet_bin" "$default_repo/runtime/gs-foundation/lua-tag-table/bin/tests/Release/net8.0/GsFoundation.LuaTagTable.Tests.dll" "$output/default-project" > "$output/default-project/tests.txt"
python3 -B "$repo/tests/GsFoundation.LuaTagTable/verify-original.py" --elf "$GS_ELF" --foundation-repo "$default_repo" --vectors "$output/default-project/tag-vectors.json" --grow-vectors "$output/default-project/grow-vectors.json" --output "$output/default-project/original-evidence.json" > "$output/default-project/original-evidence.txt"
python3 - "$repo" "$work" "$output" "$GS_ELF" <<'PY'
from pathlib import Path
import sys,subprocess,json
repo,work,out,elf=map(Path,sys.argv[1:]);build=(out/'build.raw.txt').read_text().replace(str(repo),'<repo>');(out/'build.txt').write_text(build)
print('Release builds: '+str(build.count('Build succeeded.'))+'; zero-warning: '+str(build.count('0 Warning(s)'))+'; zero-error: '+str(build.count('0 Error(s)')))
compared=0
for stem in ['lua-context-selection','lua-fresh-table','lua-context-array','lua-context-array-owned']:
 for p in(out/'historical'/stem).glob('*.json'):
  if p.name=='original-evidence.json':continue
  if p.read_bytes()!=(out/'integrated'/stem/p.name).read_bytes():raise AssertionError('Integrated old C# output changed '+stem+'/'+p.name)
  compared+=1
print('HISTORICAL_VS_INTEGRATED_PASS: '+str(compared)+' old C# result files identical; historical byte proof reported separately')
for name in ['results.json','tag-vectors.json','grow-vectors.json','original-evidence.json']:
 if (out/name).read_bytes()!=(out/'default-project'/name).read_bytes():raise AssertionError('Default output '+name)
for name in ['elf-witness.json','selected-instructions.asm']:
 if (repo/'docs/gs-foundation/lua-tag-table/evidence'/name).read_bytes()!=(out/'regenerated'/name).read_bytes():raise AssertionError('Evidence regeneration '+name)
print('DEFAULT_REFERENCE_PASS:4 outputs identical; REGENERATION_PASS:2 files identical')
# These historical commands remain strict. Their rejection of the new declaration is expected.
rejections=[]
for module,stem,vector in [('LuaContextArray','lua-context-array','word'),('LuaContextArrayOwned','lua-context-array-owned','array')]:
 cmd=[sys.executable,'-B',str(work/'historical'/f'tests/GsFoundation.{module}/verify-original.py'),'--elf',str(elf),'--foundation-repo',str(work/'integrated'),'--vectors',str(out/'integrated'/stem/f'{vector}-vectors.json'),'--output',str(out/f'not-produced-{module}.json')]
 if module=='LuaContextArrayOwned':cmd+=['--failures',str(out/'integrated'/stem/'failure-vectors.json')]
 r=subprocess.run(cmd,capture_output=True,text=True)
 if r.returncode==0 or 'server/GS/LuaFreshTable/Recovered_FreshTable.cs' not in r.stderr:raise AssertionError('Historical strict checker rejection not reproduced')
 rejections.append({'script':f'tests/GsFoundation.{module}/verify-original.py','rejectedReviewedAfterDeclaration':True})
 cmd=[sys.executable,'-B',str(work/'historical'/f'tests/GsFoundation.{module}/prepare-dependencies.py'),'--foundation',str(work/'integrated'),'--output',str(out/f'rejected-copy-{module}')]
 r=subprocess.run(cmd,capture_output=True,text=True)
 if r.returncode==0 or 'server/GS/LuaFreshTable/Recovered_FreshTable.cs' not in r.stderr:raise AssertionError('Historical strict copy rejection not reproduced')
 rejections.append({'script':f'tests/GsFoundation.{module}/prepare-dependencies.py','rejectedReviewedAfterDeclaration':True})
(out/'historical-command-rejections.json').write_text(json.dumps(rejections,indent=2)+'\n');print('HISTORICAL_STRICT_REJECTION_PASS:4 unchanged scripts reject the new declaration as documented')
PY
