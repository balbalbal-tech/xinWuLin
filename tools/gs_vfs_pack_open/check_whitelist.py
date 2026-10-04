#!/usr/bin/env python3
import argparse,hashlib,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
import check_shared_delta as delta
ROOT=Path(__file__).resolve().parents[2];MANIFEST='docs/gs-foundation/vfs-pack-open/evidence/delivery-whitelist.json'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def verify(root,published):
 m=json.loads((root/MANIFEST).read_text())
 for r in m['newFiles']:
  if sha(root/r['path'])!=r['sha256']:raise ValueError('new file '+r['path'])
 for r in m['changedFiles']:
  if sha(root/r['path'])!=r['newSha256'] or sha(published/r['path']) not in [r['oldSha256'],r['newSha256']]:raise ValueError('shared identity '+r['path'])
 for r in m['dependencies']:
  if len({r['sha256'],r['oldSha256'],r['newSha256'],sha(root/r['path']),sha(published/r['path'])})!=1:raise ValueError('unchanged dependency '+r['path'])
 delivered={r['path'] for k in ['newFiles','changedFiles','dependencies'] for r in m[k]}|{MANIFEST}
 expected={f for f in delivered if any(f.startswith(d+'/') for d in m['scopedDirectories'])}|set(m['newFilesOutsideScopes'])
 actual={str(p.relative_to(root)) for d in m['scopedDirectories'] for p in (root/d).rglob('*') if p.is_file()}|set(m['newFilesOutsideScopes'])
 if expected!=actual:raise ValueError('strict scope difference '+str(expected^actual))
 delta.check(root);return m
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);a=p.parse_args();m=verify(ROOT,a.published_root);print(f"PASS: {len(m['newFiles'])} new files, {len(m['changedFiles'])} exact shared delta, {len(m['dependencies'])} unchanged dependencies")
