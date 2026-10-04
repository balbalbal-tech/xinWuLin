#!/usr/bin/env python3
import hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/buffer-data-alias'
def main():
 w=json.loads((DOC/'whitelist.json').read_text());expected=set(w['files'])
 actual={p.relative_to(ROOT).as_posix() for p in ROOT.rglob('*') if p.is_file() and not any(x in p.relative_to(ROOT).parts for x in ['runtime','__pycache__','.git'])}
 if expected!=actual:raise ValueError('payload inventory: '+repr(sorted(expected^actual)))
 hashes={}
 for line in (DOC/'PAYLOAD.sha256').read_text().splitlines():h,p=line.split('  ',1);hashes[p]=h
 manifest='docs/gs-foundation/buffer-data-alias/PAYLOAD.sha256'
 if set(hashes)!=expected-{manifest}:raise ValueError('manifest inventory')
 for p,h in hashes.items():
  if hashlib.sha256((ROOT/p).read_bytes()).hexdigest()!=h:raise ValueError('hash '+p)
 b=json.loads((DOC/'baseline.json').read_text());changes=[]
 for r in b['files']:
  if hashlib.sha256((DOC/'before'/r['path']).read_bytes()).hexdigest()!=r['sha256']:raise ValueError('before '+r['path'])
  if hashlib.sha256((ROOT/r['path']).read_bytes()).hexdigest()!=r['sha256']:changes.append(r['path'])
 if changes!=b['permittedProductionEdits'] or changes!=['server/GS/TransportBuffer/Recovered_KgBufferAllocator.cs']:raise ValueError('shared delta')
 baseline={x['path'] for x in b['files']}
 if any(p.startswith('server/') and p not in baseline for p in expected):raise ValueError('unexpected production addition')
 print(json.dumps(dict(files=len(expected),existingProductionChanges=changes,newProductionFiles=0,manifestSha256=hashlib.sha256((DOC/'PAYLOAD.sha256').read_bytes()).hexdigest()),sort_keys=True))
if __name__=='__main__':main()
