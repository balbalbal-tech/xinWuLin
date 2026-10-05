#!/usr/bin/env python3
import hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/epoll-events'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 w=json.loads((DOC/'whitelist.json').read_text());want=set(w['files']);manifest='docs/gs-foundation/epoll-events/PAYLOAD.sha256'
 actual={p.relative_to(ROOT).as_posix() for p in ROOT.rglob('*') if p.is_file() and not any(x in p.relative_to(ROOT).parts for x in ['runtime','__pycache__','.git'])}
 assert actual==want,sorted(actual^want)
 hashes={p:h for h,p in (line.split('  ',1) for line in (ROOT/manifest).read_text().splitlines())};assert set(hashes)==want-{manifest}
 for p,h in hashes.items():assert sha(ROOT/p)==h,p
 b=json.loads((DOC/'baseline.json').read_text());changed=[]
 for row in b['dependencies']:
  assert sha(DOC/'before'/row['path'])==row['sha256'],row['path']
  if sha(ROOT/row['path'])!=row['sha256']:changed.append(row['path'])
 assert set(changed)==set(b['permittedProductionEdits'])|{b['permittedOldTestEdit']['path']} and len(changed)==6
 overlay=json.loads((DOC/'production-overlay.json').read_text());new=set()
 assert not overlay['projectReferenceChanges'] and not overlay['compileRemoveChanges']
 for row in overlay['files']:
  assert sha(ROOT/row['path'])==row['afterSha256'] and (ROOT/row['path']).stat().st_size==row['bytes']
  if row['kind']=='new':new.add(row['path'])
  else:assert sha(DOC/'before'/row['path'])==row['beforeSha256']
 expected={r['path'] for r in b['dependencies'] if r['path'].startswith('server/')}
 assert {p for p in want if p.startswith('server/') and p not in expected}==new and len(new)==2
 delta=json.loads((DOC/'evidence/old-test-delta.json').read_text());old=(DOC/'before'/delta['path']).read_text()
 assert old.count(delta['old'])==1 and old.replace(delta['old'],delta['new'])==(ROOT/delta['path']).read_text()
 assert set(w['payloadFiles'])|set(w['unchangedDependencies'])==want and not set(w['payloadFiles'])&set(w['unchangedDependencies'])
 print(json.dumps({'files':len(want),'payloadFiles':len(w['payloadFiles']),'unchangedDependencies':len(w['unchangedDependencies']),'shared':5,'new':2,'oldTestDeltas':1,'manifestSha256':sha(ROOT/manifest)},sort_keys=True))
if __name__=='__main__':main()
