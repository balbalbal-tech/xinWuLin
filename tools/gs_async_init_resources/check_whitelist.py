#!/usr/bin/env python3
import ast,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/async-init-resources'
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def main():
 w=json.loads((DOC/'whitelist.json').read_text());expected=set(w['files'])
 actual={p.relative_to(ROOT).as_posix() for p in ROOT.rglob('*') if p.is_file() and not any(x in p.relative_to(ROOT).parts for x in ['runtime','__pycache__','.git'])}
 if expected!=actual:raise ValueError('inventory mismatch '+repr(sorted(expected^actual)))
 hashes={}
 for line in (DOC/'PAYLOAD.sha256').read_text().splitlines():h,p=line.split('  ',1);hashes[p]=h
 manifest='docs/gs-foundation/async-init-resources/PAYLOAD.sha256'
 if set(hashes)!=expected-{manifest}:raise ValueError('manifest inventory')
 for p,h in hashes.items():
  if sha(ROOT/p)!=h:raise ValueError('hash '+p)
 b=json.loads((DOC/'baseline.json').read_text());changed=[]
 for r in b['files']:
  if sha(DOC/'before'/r['path'])!=r['sha256']:raise ValueError('before '+r['path'])
  if sha(ROOT/r['path'])!=r['sha256']:changed.append(r['path'])
 if sorted(changed)!=sorted(b['permittedProductionEdits']+b['permittedTestEdits']):raise ValueError('shared scope changed')
 overlay=json.loads((DOC/'production-overlay.json').read_text());new=[]
 for r in overlay['files']:
  if sha(ROOT/r['path'])!=r['afterSha256']:raise ValueError('overlay '+r['path'])
  if r['kind']=='new':new.append(r['path'])
  elif sha(DOC/'before'/r['path'])!=r['beforeSha256']:raise ValueError('overlay before')
 baseline={x['path'] for x in b['files']}
 additions={p for p in expected if p.startswith('server/') and p not in baseline}
 if additions!=set(new) or len(overlay['files'])!=10:raise ValueError('complete production overlay')
 migration=json.loads((DOC/'evidence/test-scope-migration.json').read_text());path=migration['path'];before=(DOC/'before'/path).read_text();current=(ROOT/path).read_text()
 if sha(DOC/'before'/path)!=migration['beforeSha256'] or sha(ROOT/path)!=migration['afterSha256']:raise ValueError('test migration pin')
 if before.replace(migration['oldFunction'],migration['newFunction'])!=current:raise ValueError('extra test edits')
 print(json.dumps(dict(files=len(expected),productionShared=7,productionNew=3,testShared=1,manifestSha256=sha(DOC/'PAYLOAD.sha256')),sort_keys=True))
if __name__=='__main__':main()
