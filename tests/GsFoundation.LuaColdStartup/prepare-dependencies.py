#!/usr/bin/env python3
from pathlib import Path
import argparse,json
from compatibility import contract,validate_payload,validate_foundation,baseline_bytes,sha,MANIFEST
p=argparse.ArgumentParser();p.add_argument('--foundation',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];foundation=Path(a.foundation);out=Path(a.output)
c=contract(repo);validate_payload(repo,c);after=validate_foundation(foundation,c);rows=json.loads((repo/'docs/gs-foundation/lua-cold-startup/evidence/dependency-baseline.json').read_text())['files']
for row in rows:
 data=baseline_bytes(foundation,row['path'],c,after)
 if sha(data)!=row['sha256']:raise ValueError('Changed historical dependency '+row['path'])
 for flavor in ['historical','integrated']:
  dest=out/flavor/row['path'];dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(data)
for path in [r['path']for r in c['changes']+c['requiredNewSources']+c['requiredEvidence']]+[MANIFEST]:
 dest=out/'integrated'/path;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes((repo/path).read_bytes())
print('DEPENDENCIES_PASS: '+str(len(rows))+' exact historical files; exact three production files / one test version delta; foundationAfter='+str(after))
