# Read-only historical recipe: run at repository root after applying baseline 3c18.
# This script emits the exact original 40-source patch; it does not modify product sources.
from pathlib import Path
import json,hashlib,difflib
B=Path('recovery-2350');BASE=B/'integration-selection-worldmap/stage';OUT=B/'guide1206-paired-release/baseline40-build'
packages=['server/ordinary-guide1206','store/ordinary-guide1206','server/ordinary-guide1206-client','ui-guide1206','server/ordinary-guide1206-paired']
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
rows={};patch=[];components=[]
for name in packages:
 p=B/name/'PUBLICATION_MANIFEST.json';m=json.loads(p.read_text());components.append({'manifest':str(p),'sha256':sha(p)})
 for r in m['files']:
  if r['path'].startswith(('docs/','tests/')) or r['path']=='README.md':continue
  assert r['path'] not in rows
  f=Path(r['source']);assert sha(f)==r['sha256'] and f.stat().st_size==r['bytes'];rows[r['path']]=r
assert len(rows)==40
original=json.loads((OUT/'PRODUCT_INPUTS.json').read_text())['files']
assert {r['path']:r['sha256'] for r in original}=={p:r['sha256'] for p,r in rows.items()}
for p,r in sorted(rows.items()):
 old=BASE/p;source=Path(r['source'])
 patch.extend(difflib.unified_diff(old.read_text().splitlines(True) if old.exists() else [],source.read_text().splitlines(True),fromfile='a/'+p if old.exists() else '/dev/null',tofile='b/'+p))
(OUT/'ORIGINAL40.diff').write_text(''.join(patch))
(OUT/'RECONSTRUCTION.json').write_text(json.dumps({'scope':'Historical negative-control source only. Never apply over final41. No execution claim.','baselineCommit':'3c18c8e652360c2d0ac0af3f581741beca24b2cd','recipe':'Apply ORIGINAL40.diff to the exact baseline checkout; resulting 40 hashes must match original PRODUCT_INPUTS.json. Original component overlays remain immutable. Build commands and dependency inputs are in original STAGE_INPUTS and build logs.','components':components,'products':list(rows.values())},indent=2)+'\n')
print('PASS historical original40 exact source patch',sha(OUT/'ORIGINAL40.diff'))
