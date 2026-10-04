#!/usr/bin/env python3
from pathlib import Path
import argparse,json
from compatibility import contract,validate_payload,validate_foundation,reverse,MANIFEST,EVIDENCE
p=argparse.ArgumentParser();p.add_argument('--before',required=True);p.add_argument('--current',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];before=Path(a.before);current=Path(a.current);out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);c=contract(repo);checks=[]
def check(v,n):
 if not v:raise AssertionError(n)
 checks.append(n)
def rejects(f,n):
 try:f()
 except (ValueError,FileNotFoundError):checks.append(n);return
 raise AssertionError('Unexpectedly accepted '+n)
def mutate(path,data,f,label):
 existed=path.exists();old=path.read_bytes()if existed else None
 path.parent.mkdir(parents=True,exist_ok=True);path.write_bytes(data)
 try:rejects(f,label)
 finally:
  if existed:path.write_bytes(old)
  else:path.unlink()
check(not validate_foundation(before,c),'exact before foundation accepted');check(validate_foundation(current,c),'exact current foundation accepted');validate_payload(repo,c)
for row in c['changes']:
 check(reverse((current/row['path']).read_bytes(),row)==(before/row['path']).read_bytes(),'whole before recovered '+row['path'])
 mutate(current/row['path'],(before/row['path']).read_bytes(),lambda:validate_foundation(current,c),'mixed before/current rejected '+row['path'])
 mutate(current/row['path'],(current/row['path']).read_bytes()+b'\n// unreviewed\n',lambda:validate_foundation(current,c),'unknown shared mutation rejected '+row['path'])
for row in c['newSources']+c['requiredEvidence']:
 mutate(current/row['path'],(current/row['path']).read_bytes()+b'\n',lambda:validate_foundation(current,c),'payload drift rejected '+row['path'])
mutate(current/'server/GS/LuaFreshTable/NewUnreviewed.cs',b'namespace Unreviewed {}\n',lambda:validate_foundation(current,c),'extra assembly source rejected')
mutate(current/'server/GS/LuaFreshTable/nested/NewUnreviewed.cs',b'namespace Unreviewed {}\n',lambda:validate_foundation(current,c),'nested assembly source rejected')
mutate(current/MANIFEST,(current/MANIFEST).read_bytes()+b' ',lambda:validate_foundation(current,c),'modified manifest bytes rejected')
for path in [MANIFEST]+[r['path']for r in c['newSources']]+['docs/gs-foundation/lua-userdata-library-registration/baseline/'+c['changes'][0]['path']]:
 p=current/path;data=p.read_bytes();p.unlink()
 try:rejects(lambda:validate_foundation(current,c),'missing companion rejected '+path)
 finally:p.write_bytes(data)
mutate(current/'server/GS/LuaFreshTable/GsFoundation.LuaFreshTable.csproj',(current/'server/GS/LuaFreshTable/GsFoundation.LuaFreshTable.csproj').read_bytes()+b'\n',lambda:validate_foundation(current,c),'dependency project drift rejected')
validate_foundation(current,c)
result={'status':'EXACT_COMPATIBILITY_PASS','checks':len(checks),'cases':checks};(out/'results.json').write_text(json.dumps(result,indent=2)+'\n');print('EXACT_COMPATIBILITY_PASS: '+str(len(checks))+' checks')
