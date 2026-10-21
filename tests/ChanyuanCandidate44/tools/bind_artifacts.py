#!/usr/bin/env python3
from pathlib import Path
import json,hashlib,sys
here=Path(__file__).resolve().parents[1];mode=sys.argv[1];kind=sys.argv[2];root=Path(sys.argv[3]).resolve(strict=True);binding=Path(sys.argv[4])
if kind not in('MixedCold','FourRootMixed','TypedForeignCold'):raise SystemExit('exact_project_required')
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
rowsForProject=json.loads((here/'inputs'/f'{kind}.json').read_text())['files']
required={'Jianxia2.BusinessHost.dll','Jianxia2.Shared.dll','GsFoundation.WalkStep.dll','Jianxia2.MobileMetric.dll'}
expected={r['path']:r['sha256']for r in rowsForProject if r['base']=='host44'and r['path']in required}
if set(expected)!=required:raise SystemExit('project_four_pin_set_missing')
for name,value in expected.items():
 if sha(root/name)!=value:raise SystemExit('actual44_dependency_mismatch:'+name)
if mode=='create':
 if binding.exists():raise SystemExit('fresh_binding_required')
 if not(root/'Jianxia2.BusinessHost.Tests.dll').is_file():raise SystemExit('fixture_missing')
 rows=[{'path':str(p.relative_to(root)),'bytes':p.stat().st_size,'sha256':sha(p)}for p in sorted(root.rglob('*'))if p.is_file()]
 binding.write_text(json.dumps({'status':'ACTUAL_NEW_LOCATION_REFERENCE_BINDING_NOT_GAME_RUN','project':kind,'hostFour':expected,'files':rows},indent=2)+'\n')
elif mode=='verify':
 j=json.loads(binding.read_text());rows=j['files']
 if j['project']!=kind or j['hostFour']!=expected:raise SystemExit('binding_hostpins_mismatch')
 if sorted(str(p.relative_to(root))for p in root.rglob('*')if p.is_file())!=sorted(r['path']for r in rows):raise SystemExit('artifact_fileset_changed')
 for r in rows:
  p=root/r['path']
  if p.stat().st_size!=r['bytes']or sha(p)!=r['sha256']:raise SystemExit('artifact_changed:'+r['path'])
else:raise SystemExit('create_or_verify_required')
print('ARTIFACT_BINDING_'+mode.upper()+'_EXACT '+str(len(rows)))
