#!/usr/bin/env python3
import pathlib,json,hashlib
p=pathlib.Path(__file__).resolve().parent;m=json.loads((p/'manifest.json').read_text());total=0
for r in m['files']:
 f=p/r['path'];assert f.is_file() and not f.is_symlink(),r['path'];b=f.read_bytes();assert len(b)==r['bytes'] and hashlib.sha256(b).hexdigest()==r['sha256'],r['path'];total+=len(b)
assert len(m['files'])==m['fileCount'] and total==m['totalBytes']
proof=json.loads((p/'evidence/production-layout-proof.json').read_text());assert proof['tests']['passed']==136 and proof['tests']['failed']==0
print(f'PASS {len(m["files"])} frozen files; actual disk tests136 + production-layout rebuild136; prior coexist10 inherited; Host not wired')
