#!/usr/bin/env python3
import hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/async-resource-release'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 w=json.loads((DOC/'whitelist.json').read_text());want=set(w['files'])
 actual={p.relative_to(ROOT).as_posix() for p in ROOT.rglob('*') if p.is_file() and not any(x in p.relative_to(ROOT).parts for x in ['runtime','__pycache__','.git'])}
 if actual!=want:raise ValueError('inventory '+repr(sorted(actual^want)))
 manifest='docs/gs-foundation/async-resource-release/PAYLOAD.sha256';hashes={}
 for line in (ROOT/manifest).read_text().splitlines():h,p=line.split('  ',1);hashes[p]=h
 if set(hashes)!=want-{manifest}:raise ValueError('hash inventory')
 for p,h in hashes.items():
  if sha(ROOT/p)!=h:raise ValueError('payload '+p)
 b=json.loads((DOC/'baseline.json').read_text());changes=[]
 for r in b['files']:
  if sha(DOC/'before'/r['path'])!=r['sha256']:raise ValueError('before '+r['path'])
  if sha(ROOT/r['path'])!=r['sha256']:changes.append(r['path'])
 if sorted(changes)!=sorted(b['permittedProductionEdits']):raise ValueError('two-file shared scope')
 overlay=json.loads((DOC/'production-overlay.json').read_text());new=set()
 for r in overlay['files']:
  if sha(ROOT/r['path'])!=r['afterSha256']:raise ValueError('overlay after')
  if r['kind']=='new':new.add(r['path'])
  elif sha(DOC/'before'/r['path'])!=r['beforeSha256']:raise ValueError('overlay before')
 base={r['path'] for r in b['files']}
 if {p for p in want if p.startswith('server/') and p not in base}!=new or len(overlay['files'])!=4:raise ValueError('complete production overlay')
 print(json.dumps({'files':len(want),'productionShared':2,'productionNew':2,'testShared':0,'dependencies':len(b['files']),'manifestSha256':sha(ROOT/manifest)},sort_keys=True))
if __name__=='__main__':main()
