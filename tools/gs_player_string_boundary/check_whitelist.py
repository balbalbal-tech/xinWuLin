#!/usr/bin/env python3
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];MANIFEST='docs/gs-foundation/player-string-boundary/evidence/delivery-whitelist.json'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
p=argparse.ArgumentParser();p.add_argument('--published-root',type=Path,required=True);a=p.parse_args();m=json.loads((ROOT/MANIFEST).read_text())
for row in m['newFiles']:
 if sha(ROOT/row['path'])!=row['sha256']:raise ValueError('delivery mismatch: '+row['path'])
for row in m['dependencies']:
 if sha(a.published_root/row['path'])!=row['sha256']:raise ValueError('dependency mismatch: '+row['path'])
expected={row['path'] for row in m['newFiles']}|{MANIFEST}
actual={str(p.relative_to(ROOT)) for scope in m['scopedDirectories'] for p in (ROOT/scope).rglob('*') if p.is_file()}
if actual!=expected:raise ValueError('unexpected/missing scoped file: '+str(actual^expected))
if m['changedFiles']:raise ValueError('unexpected shared edit')
print(f"PASS: {len(m['newFiles'])} new files, no shared edits, {len(m['dependencies'])} pinned dependency")
