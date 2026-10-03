#!/usr/bin/env python3
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];MANIFEST='docs/gs-foundation/player-independent-87220/evidence/delivery-whitelist.json'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def verify(root,published):
 m=json.loads((root/MANIFEST).read_text())
 for row in m['newFiles']:
  if sha(root/row['path'])!=row['sha256']:raise ValueError('delivery mismatch: '+row['path'])
 for row in m['dependencies']:
  if row['oldSha256']!=row['sha256'] or row['newSha256']!=row['sha256']:raise ValueError('dependency old/new hash differs: '+row['path'])
  if sha(published/row['path'])!=row['sha256']:raise ValueError('published dependency mismatch: '+row['path'])
  if (root/row['path']).exists() and sha(root/row['path'])!=row['sha256']:raise ValueError('local dependency mismatch: '+row['path'])
 expected={r['path'] for r in m['newFiles']}|{MANIFEST};actual={str(p.relative_to(root)) for scope in m['scopedDirectories'] for p in (root/scope).rglob('*') if p.is_file()}
 if actual!=expected:raise ValueError('unexpected/missing scoped file: '+str(actual^expected))
 if m['changedFiles']:raise ValueError('unapproved shared edit')
 return m
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);a=p.parse_args();m=verify(ROOT,a.published_root);print(f"PASS: {len(m['newFiles'])} new files, no shared edits, {len(m['dependencies'])} unchanged dependencies")
