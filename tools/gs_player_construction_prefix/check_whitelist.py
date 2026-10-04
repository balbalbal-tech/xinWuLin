#!/usr/bin/env python3
import argparse,hashlib,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];MANIFEST='docs/gs-foundation/player-construction-prefix/evidence/delivery-whitelist.json'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def verify(root,published):
 m=json.loads((root/MANIFEST).read_text())
 if m['changedFiles']:raise ValueError('this delivery must be all-new')
 for r in m['newFiles']:
  if sha(root/r['path'])!=r['sha256']:raise ValueError('new file '+r['path'])
 for r in m['dependencies']:
  if len({r['sha256'],r['oldSha256'],r['newSha256'],sha(root/r['path']),sha(published/r['path'])})!=1:raise ValueError('unchanged dependency '+r['path'])
 paths={r['path'] for k in ['newFiles','dependencies'] for r in m[k]}|{MANIFEST};expected={p for p in paths if any(p.startswith(d+'/') for d in m['scopedDirectories'])};actual={str(p.relative_to(root)) for d in m['scopedDirectories'] for p in (root/d).rglob('*') if p.is_file()}
 if actual!=expected:raise ValueError('strict scope difference '+str(actual^expected))
 return m
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);a=p.parse_args();m=verify(ROOT,a.published_root);print(f"PASS: {len(m['newFiles'])} new files,0 shared deltas,{len(m['dependencies'])} exact unchanged dependencies")
