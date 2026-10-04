#!/usr/bin/env python3
import hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/formal-accept'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 w=json.loads((DOC/'whitelist.json').read_text());want=set(w['files']);manifest='docs/gs-foundation/formal-accept/PAYLOAD.sha256'
 actual={p.relative_to(ROOT).as_posix() for p in ROOT.rglob('*') if p.is_file() and not any(x in p.relative_to(ROOT).parts for x in ['runtime','__pycache__','.git'])}
 assert actual==want,sorted(actual^want)
 hashes={p:h for h,p in (line.split('  ',1) for line in (ROOT/manifest).read_text().splitlines())};assert set(hashes)==want-{manifest}
 for p,h in hashes.items():assert sha(ROOT/p)==h,p
 base=json.loads((DOC/'baseline.json').read_text());changes=[]
 for row in base['dependencies']:
  assert sha(DOC/'before'/row['path'])==row['sha256'],row['path']
  if sha(ROOT/row['path'])!=row['sha256']:changes.append(row['path'])
 assert set(changes)==set(base['production_shared_before']) and len(changes)==5
 overlay=json.loads((DOC/'production-overlay.json').read_text());new=set()
 for row in overlay['files']:
  assert sha(ROOT/row['path'])==row['afterSha256']
  if row['kind']=='new':new.add(row['path'])
  else:assert sha(DOC/'before'/row['path'])==row['beforeSha256']
 expected={row['path'] for row in base['dependencies'] if row['path'].startswith('server/')}
 assert {p for p in want if p.startswith('server/') and p not in expected}==new and len(new)==3
 assert set(w['payloadFiles'])|set(w['unchangedDependencies'])==want and not set(w['payloadFiles'])&set(w['unchangedDependencies'])
 print(json.dumps({'files':len(want),'payloadFiles':len(w['payloadFiles']),'unchangedDependencies':len(w['unchangedDependencies']),'shared':5,'new':3,'oldTestChanges':0,'manifestSha256':sha(ROOT/manifest)},sort_keys=True))
if __name__=='__main__':main()
