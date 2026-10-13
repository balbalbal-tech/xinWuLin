#!/usr/bin/env python3
"""Verify delivered overlay identities without SDK, network or target execution."""
from pathlib import Path
import hashlib,json
p=Path(__file__).resolve().parent;o=p.parents[1]
m=json.loads((p/'MANIFEST.json').read_text())
for f in m['files']:
 q=o/f['path'];assert q.is_file(),f'missing {q}'
 assert q.stat().st_size==f['bytes'] and hashlib.sha256(q.read_bytes()).hexdigest()==f['sha256'],f'payload drift {q}'
print(json.dumps({'status':'PASS','files':len(m['files']),'bytes':sum(f['bytes'] for f in m['files'])}))
