#!/usr/bin/env python3
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];MANIFEST='docs/gs-foundation/package-member-cache/evidence/delivery-whitelist.json'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def verify(root,published):
 m=json.loads((root/MANIFEST).read_text())
 if m['changedFiles']:raise ValueError('shared changes forbidden')
 for r in m['newFiles']:
  if sha(root/r['path'])!=r['sha256']:raise ValueError('new hash '+r['path'])
 for r in m['dependencies']:
  if len({r['sha256'],r['oldSha256'],r['newSha256'],sha(root/r['path']),sha(published/r['path'])})!=1:raise ValueError('dependency identity '+r['path'])
 expected={r['path'] for r in m['newFiles']}|{MANIFEST};actual={str(p.relative_to(root)) for s in m['scopedDirectories'] for p in (root/s).rglob('*') if p.is_file()}
 if expected!=actual:raise ValueError('scoped files differ '+str(expected^actual))
 return m
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);a=p.parse_args();m=verify(ROOT,a.published_root);print(f"PASS:{len(m['newFiles'])} new files,0 shared changes,{len(m['dependencies'])} pinned dependencies")
