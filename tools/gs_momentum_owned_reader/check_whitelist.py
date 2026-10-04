#!/usr/bin/env python3
import argparse,hashlib,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
import delta
ROOT=Path(__file__).resolve().parents[2];MANIFEST='docs/gs-foundation/momentum-owned-reader/evidence/delivery-whitelist.json'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def verify(root,published):
 delta.verify(root);m=json.loads((root/MANIFEST).read_text())
 if {r['path'] for r in m['changedFiles']}!={delta.GENERAL,delta.SPECIFIED}:raise ValueError('shared scope')
 for r in m['newFiles']:
  if sha(root/r['path'])!=r['sha256']:raise ValueError('new hash '+r['path'])
 for r in m['changedFiles']:
  if sha(root/r['path'])!=r['newSha256'] or sha(published/r['path']) not in [r['oldSha256'],r['newSha256']]:raise ValueError('shared identity '+r['path'])
 for r in m['dependencies']:
  if len({r['sha256'],r['oldSha256'],r['newSha256'],sha(root/r['path']),sha(published/r['path'])})!=1:raise ValueError('unchanged dependency '+r['path'])
 expected={r['path'] for r in m['newFiles']}|{MANIFEST};actual={str(p.relative_to(root)) for s in m['scopedDirectories'] for p in (root/s).rglob('*') if p.is_file()}
 if actual!=expected:raise ValueError('scoped files differ '+str(actual^expected))
 return m
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);a=p.parse_args();m=verify(ROOT,a.published_root);print(f"PASS:{len(m['newFiles'])} new files,2 exact shared deltas,{len(m['dependencies'])} unchanged dependencies")
