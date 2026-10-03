#!/usr/bin/env python3
from pathlib import Path
import argparse,json
from compatibility import contract,validate_after,historical_bytes,MANIFEST
p=argparse.ArgumentParser();p.add_argument('--foundation',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];foundation=Path(a.foundation);out=Path(a.output)
c=contract(repo);validate_after(repo,c)
rows=json.loads((repo/'docs/gs-foundation/lua-tag-table/evidence/dependency-baseline.json').read_text())['files']
verified=[(r['path'],historical_bytes(foundation,r,c)) for r in rows]
for flavor in ['historical','integrated']:
 for path,data in verified:
  dest=out/flavor/path;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(data)
 if flavor=='integrated':
  for path in [c['path']]+[r['path'] for r in c['requiredNewFiles']]+[MANIFEST]:
   dest=out/flavor/path;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes((repo/path).read_bytes())
print('DEPENDENCIES_PASS: '+str(len(rows))+' exact historical files; one reviewed declaration + required partial in integrated tree')
