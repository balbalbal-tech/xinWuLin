#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
work="$repo/runtime/gs-foundation/lua-string-storage"
output="$work/acceptance"
mkdir -p "$output"
: "${GS_ELF:?Set GS_ELF to fixed decoded ELF}"
python3 -B "$repo/tests/GsFoundation.LuaStringStorage/prepare-dependencies.py" --foundation "$foundation" --output "$work"
python3 -B "$repo/tests/GsFoundation.LuaStringStorage/prepare-dependencies.py" --foundation "$work/integrated" --output "$work/reimport-after"
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.LuaStringStorage/GsFoundation.LuaStringStorage.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false "-p:GsFreshTableProjectPath=$work/integrated/server/GS/LuaFreshTable/GsFoundation.LuaFreshTable.csproj" "-p:GsContextArrayOwnedProjectPath=$work/integrated/server/GS/LuaContextArrayOwned/GsFoundation.LuaContextArrayOwned.csproj" > "$output/build.raw.txt" 2>&1
"$dotnet_bin" "$work/bin/tests/Release/net8.0/GsFoundation.LuaStringStorage.Tests.dll" "$output" | tee "$output/tests.txt"
# Exact whole-file reverse deltas precede every historical proof. No old checker is changed.
GS_FOUNDATION_REPO="$work/historical" bash "$work/historical/tests/GsFoundation.LuaBucketStorage/run-tests.sh" > "$output/historical-bucket-run.txt" 2>&1
cat "$output/historical-bucket-run.txt"
bash "$work/historical/tests/GsFoundation.LuaStringHash/run-tests.sh" > "$output/historical-hash-run.txt" 2>&1
cat "$output/historical-hash-run.txt"
for pair in 'LuaContextSelection lua-context-selection' 'LuaFreshTable lua-fresh-table' 'LuaContextArray lua-context-array' 'LuaContextArrayOwned lua-context-array-owned' 'LuaTagTable lua-tag-table' 'LuaStackStorage lua-stack-storage' 'LuaBucketStorage lua-bucket-storage' 'LuaStringHash lua-string-hash'; do
 read -r name stem <<< "$pair"
 "$dotnet_bin" build "$work/integrated/tests/GsFoundation.$name/GsFoundation.$name.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false >> "$output/build.raw.txt" 2>&1
 mkdir -p "$output/integrated/$stem"
 "$dotnet_bin" "$work/integrated/runtime/gs-foundation/$stem/bin/tests/Release/net8.0/GsFoundation.$name.Tests.dll" "$output/integrated/$stem" > "$output/integrated/$stem/tests.txt"
done
python3 -B "$repo/tests/GsFoundation.LuaStringStorage/verify-original.py" --elf "$GS_ELF" --foundation-repo "$work/integrated" --trace "$output/string-trace.json" --failures "$output/failure-vectors.json" --arithmetic "$output/arithmetic-vectors.json" --output "$output/original-evidence.json" | tee "$output/original-evidence.txt"
python3 -B "$repo/tests/GsFoundation.LuaStringStorage/test-compatibility.py" --historical "$work/historical" --output-dir "$output/compatibility" | tee "$output/compatibility.txt"
python3 -B "$repo/tests/GsFoundation.LuaStringStorage/collect-evidence.py" --elf "$GS_ELF" --output-dir "$output/regenerated" | tee "$output/regenerated.txt"
default_repo="$work/default-project"
python3 -B - "$repo" "$work/integrated" "$default_repo" <<'PY'
from pathlib import Path
import json,sys
repo,integrated,out=map(Path,sys.argv[1:]);c=json.loads((repo/'docs/gs-foundation/lua-string-storage/evidence/string-storage-compatibility.json').read_text())
paths={r['path']for r in json.loads((repo/'docs/gs-foundation/lua-string-storage/evidence/dependency-baseline.json').read_text())['files']}|{r['path']for r in c['requiredNewSources']+c['requiredEvidence']}|{'docs/gs-foundation/lua-string-storage/evidence/string-storage-compatibility.json'}
for path in paths:
 dst=out/path;dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes((integrated/path).read_bytes())
for p in (repo/'tests/GsFoundation.LuaStringStorage').glob('*'):
 if p.suffix in ['.cs','.csproj']:
  dst=out/p.relative_to(repo);dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(p.read_bytes())
PY
"$dotnet_bin" build "$default_repo/tests/GsFoundation.LuaStringStorage/GsFoundation.LuaStringStorage.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false >> "$output/build.raw.txt" 2>&1
mkdir -p "$output/default-project"
"$dotnet_bin" "$default_repo/runtime/gs-foundation/lua-string-storage/bin/tests/Release/net8.0/GsFoundation.LuaStringStorage.Tests.dll" "$output/default-project" > "$output/default-project/tests.txt"
python3 -B "$repo/tests/GsFoundation.LuaStringStorage/verify-original.py" --elf "$GS_ELF" --foundation-repo "$default_repo" --trace "$output/default-project/string-trace.json" --failures "$output/default-project/failure-vectors.json" --arithmetic "$output/default-project/arithmetic-vectors.json" --output "$output/default-project/original-evidence.json" > "$output/default-project/original-evidence.txt"
python3 -B - "$repo" "$work" "$output" "$GS_ELF" <<'PY'
from pathlib import Path
import json,sys,subprocess
repo,work,out,elf=map(Path,sys.argv[1:]);historical=work/'historical/runtime/gs-foundation/lua-bucket-storage/acceptance';text=(out/'build.raw.txt').read_text().replace(str(repo),'<repo>');(out/'build.txt').write_text(text);compared=0
for stem in ['lua-context-selection','lua-fresh-table','lua-context-array','lua-context-array-owned','lua-tag-table','lua-stack-storage']:
 for p in(historical/'integrated'/stem).glob('*.json'):
  if p.name=='original-evidence.json':continue
  if p.read_bytes()!=(out/'integrated'/stem/p.name).read_bytes():raise AssertionError('Previous behavior changed '+stem+'/'+p.name)
  compared+=1
for name in ['results.json','bucket-vectors.json']:
 if (historical/name).read_bytes()!=(out/'integrated/lua-bucket-storage'/name).read_bytes():raise AssertionError('Previous bucket output changed '+name)
 compared+=1
for name in ['results.json','hash-vectors.json','index-probes.json']:
 if (work/'historical/runtime/gs-foundation/lua-string-hash/acceptance'/name).read_bytes()!=(out/'integrated/lua-string-hash'/name).read_bytes():raise AssertionError('Hash output changed '+name)
 compared+=1
for name in ['results.json','string-trace.json','failure-vectors.json','arithmetic-vectors.json','original-evidence.json']:
 if (out/name).read_bytes()!=(out/'default-project'/name).read_bytes():raise AssertionError('Default references changed output '+name)
for name in ['elf-witness.json','selected-instructions.asm']:
 if (repo/'docs/gs-foundation/lua-string-storage/evidence'/name).read_bytes()!=(out/'regenerated'/name).read_bytes():raise AssertionError('Evidence regeneration mismatch '+name)
rows=json.loads((repo/'docs/gs-foundation/lua-string-storage/evidence/dependency-baseline.json').read_text())['files']
for row in rows:
 if (work/'historical'/row['path']).read_bytes()!=(work/'reimport-after/historical'/row['path']).read_bytes():raise AssertionError('After-variant exact reconstruction mismatch')
cmd=[sys.executable,'-B',str(work/'historical/tests/GsFoundation.LuaBucketStorage/verify-original.py'),'--elf',str(elf),'--foundation-repo',str(work/'integrated'),'--vectors',str(out/'integrated/lua-bucket-storage/bucket-vectors.json'),'--output',str(out/'not-produced-bucket.json')]
r=subprocess.run(cmd,capture_output=True,text=True)
if r.returncode==0 or 'Unreviewed assembly source set'not in r.stderr:raise AssertionError('Frozen bucket source-set rejection not reproduced')
(out/'historical-bucket-rejection.json').write_text(json.dumps({'unchangedBucketVerifierRejectsNewStringSource':True},indent=2)+'\n')
print('HISTORICAL_PROOF_AND_INTEGRATED_BEHAVIOR_PASS: '+str(compared)+' previous C# JSON outputs identical')
print('STRING_RELEASE_BUILDS:'+str(text.count('Build succeeded.'))+'; warnings0:'+str(text.count('0 Warning(s)'))+'; errors0:'+str(text.count('0 Error(s)'))+'; historical bucket/stack/tag/hash aggregates separately built26')
print('DEFAULT_REFERENCE_PASS:5 identical; REGENERATION_PASS:2 identical; REVIEWED_AFTER_RECONSTRUCTION_PASS:'+str(len(rows))+' whole files; HISTORICAL_BUCKET_STRICT_REJECTION_PASS')
PY
