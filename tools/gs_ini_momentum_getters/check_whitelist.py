#!/usr/bin/env python3
import argparse,difflib,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];MANIFEST='docs/gs-foundation/ini-momentum-getters/evidence/delivery-whitelist.json';CHANGED='server/GS/Configuration/KIniFile.cs'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def verify(root,published):
 m=json.loads((root/MANIFEST).read_text());delta=json.loads((root/'docs/gs-foundation/ini-momentum-getters/evidence/shared-delta.json').read_text());before=(root/delta['beforeCopy']).read_bytes();after=(root/CHANGED).read_bytes()
 if m['changedFiles']!=[dict(path=CHANGED,oldSha256=delta['beforeSha256'],newSha256=delta['afterSha256'])]:raise ValueError('shared delta inventory')
 if hashlib.sha256(before).hexdigest()!=delta['beforeSha256'] or hashlib.sha256(after).hexdigest()!=delta['afterSha256']:raise ValueError('shared byte identity')
 if sha(published/CHANGED) not in [delta['beforeSha256'],delta['afterSha256']]:raise ValueError('published shared version unapproved')
 if not(after.startswith(before[:-2]) and after.endswith(b'}\n') and before.endswith(b'}\n')):raise ValueError('old methods edited')
 diff=''.join(difflib.unified_diff(before.decode().splitlines(True),after.decode().splitlines(True),fromfile='before/'+CHANGED,tofile='after/'+CHANGED))
 if (root/'docs/gs-foundation/ini-momentum-getters/evidence/KIniFile.cs.diff').read_text()!=diff:raise ValueError('exact shared diff')
 for row in m['newFiles']:
  if sha(root/row['path'])!=row['sha256']:raise ValueError('delivery mismatch: '+row['path'])
 for row in m['dependencies']:
  if row['oldSha256']!=row['sha256'] or row['newSha256']!=row['sha256']:raise ValueError('dependency old/new differs')
  if sha(published/row['path'])!=row['sha256']:raise ValueError('published dependency mismatch: '+row['path'])
  if (root/row['path']).exists() and sha(root/row['path'])!=row['sha256']:raise ValueError('local dependency mismatch: '+row['path'])
 expected={r['path'] for r in m['newFiles']}|{MANIFEST};actual={str(p.relative_to(root)) for scope in m['scopedDirectories'] for p in (root/scope).rglob('*') if p.is_file()}
 if actual!=expected:raise ValueError('unexpected scoped file: '+str(actual^expected))
 return m
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);a=p.parse_args();m=verify(ROOT,a.published_root);print(f"PASS: {len(m['newFiles'])} new files, one exact additive KIni edit, {len(m['dependencies'])} unchanged dependencies")
