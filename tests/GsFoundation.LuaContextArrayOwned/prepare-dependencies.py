#!/usr/bin/env python3
from pathlib import Path
import argparse,hashlib,json
p=argparse.ArgumentParser();p.add_argument('--foundation',required=True);p.add_argument('--output',required=True);a=p.parse_args()
repo=Path(__file__).resolve().parents[2];base=Path(a.foundation);out=Path(a.output)
rows=json.loads((repo/'docs/gs-foundation/lua-context-array-owned/evidence/dependency-baseline.json').read_text())['files']
for row in rows:
 data=(base/row['path']).read_bytes()
 if hashlib.sha256(data).hexdigest()!=row['sha256']:raise SystemExit('Changed dependency: '+row['path'])
for row in rows:
 dest=out/row['path'];dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes((base/row['path']).read_bytes())
print('DEPENDENCY_COPY_PASS: '+str(len(rows))+' exact files; no builds against source repository')
