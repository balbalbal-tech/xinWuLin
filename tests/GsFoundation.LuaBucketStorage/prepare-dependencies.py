#!/usr/bin/env python3
from pathlib import Path
import argparse,json
from compatibility import contract,validate_payload,validate_foundation,sha,MANIFEST
p=argparse.ArgumentParser();p.add_argument('--foundation',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];foundation=Path(a.foundation);out=Path(a.output)
c=contract(repo);validate_payload(repo,c);after=validate_foundation(foundation,c)
rows=json.loads((repo/'docs/gs-foundation/lua-bucket-storage/evidence/dependency-baseline.json').read_text())['files']
for row in rows:
 if sha((foundation/row['path']).read_bytes())!=row['sha256']:raise ValueError('Changed frozen dependency '+row['path'])
for flavor in ['historical','integrated']:
 for row in rows:
  dest=out/flavor/row['path'];dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes((foundation/row['path']).read_bytes())
 if flavor=='integrated':
  for path in [r['path']for r in c['requiredNewSources']]+[MANIFEST]:
   dest=out/flavor/path;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes((repo/path).read_bytes())
print('DEPENDENCIES_PASS: '+str(len(rows))+' exact published-stack files; reviewed bucket partial added only to integrated; foundationAfter='+str(after))
