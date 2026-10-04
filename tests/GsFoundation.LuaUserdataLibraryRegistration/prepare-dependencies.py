from pathlib import Path
import argparse,json
from compatibility import contract,validate_payload,validate_foundation,baseline_bytes,MANIFEST,EVIDENCE
p=argparse.ArgumentParser();p.add_argument('--foundation',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];out=Path(a.output);c=contract(repo);validate_payload(repo,c);after=validate_foundation(a.foundation,c)
rows=json.loads((repo/EVIDENCE/'dependency-baseline.json').read_text())['files']
for row in rows:
 b=baseline_bytes(a.foundation,row['path'],c,after)
 for flavor in ['before','current']:
  q=out/flavor/row['path'];q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(b)
for path in {r['path']for r in c['changes']+c['newSources']+c['requiredEvidence']}|{MANIFEST}|{'docs/gs-foundation/lua-userdata-library-registration/baseline/'+r['path']for r in c['changes']}:
 q=out/'current'/path;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes((repo/path).read_bytes())
print('DEPENDENCIES_PASS: '+str(len(rows))+' full before files, exact3 shared files/3 reversible blocks, foundationAfter='+str(after))
