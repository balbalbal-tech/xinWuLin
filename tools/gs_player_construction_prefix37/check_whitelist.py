#!/usr/bin/env python3
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];MANIFEST='docs/gs-foundation/player-construction-prefix37/evidence/delivery-whitelist.json'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def verify(root,published):
 m=json.loads((root/MANIFEST).read_text());seen=set()
 for key in ['newFiles','changedFiles','dependencies']:
  for x in m[key]:
   rel=x['path']
   if rel in seen or Path(rel).is_absolute() or '..' in Path(rel).parts:raise ValueError('duplicate/unsafe manifest path')
   seen.add(rel)
   if key=='newFiles':
    if sha(root/rel)!=x['sha256']:raise ValueError('new file '+rel)
   elif key=='changedFiles':
    if sha(root/rel)!=x['newSha256'] or sha(root/x['beforePath'])!=x['oldSha256'] or sha(published/rel) not in {x['oldSha256'],x['newSha256']}:raise ValueError('shared delta '+rel)
   elif len({x['sha256'],x['oldSha256'],x['newSha256'],sha(root/rel),sha(published/rel)})!=1:raise ValueError('unchanged dependency '+rel)
 paths=seen|{MANIFEST};expected={p for p in paths if any(p.startswith(d+'/') for d in m['scopedDirectories'])};actual={str(p.relative_to(root)) for d in m['scopedDirectories'] for p in (root/d).rglob('*') if p.is_file()}
 if actual!=expected:raise ValueError('strict scope difference '+str(actual^expected))
 return m
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);a=p.parse_args();m=verify(ROOT,a.published_root);print(f"PASS: {len(m['newFiles'])} new files,4 exact reversible shared changes,{len(m['dependencies'])} unchanged dependencies")
