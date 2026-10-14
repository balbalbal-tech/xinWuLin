from pathlib import Path
import json,hashlib,shutil,re
R=Path(__file__).resolve().parent;S=R/'source';O=R/'overlay';D=O/'docs/connection-map-channel-20261014'
def h(b):return hashlib.sha256(b).hexdigest()
def row(p,base):
 b=p.read_bytes();return {'path':str(p.relative_to(base)),'bytes':len(b),'sha256':h(b),'gitBlobSha1':hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()}
fixed=json.loads((R/'review-input-v3/MANIFEST.json').read_text())
for x in fixed:assert h((S/x['path']).read_bytes())==x['sha256']
for x in fixed:
 p=S/x['path'];q=O/x['path'];q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q)
for p in (R/'preimages').rglob('*'):
 if not p.is_file():continue
 q=D/'preimages'/p.relative_to(R/'preimages');q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q)
projects=['MobileReceiveBoundary','MobileAttributeAdmission','MobileAttributeAdmissionServer','MobileBootstrapPresentation','MobileBootstrapGodotControl','MobileMovementClient','MobileRepeatedClient','MobileRunAnimation','MobileClockContract','MobileNativePing','MobileRepeatedProfile','MobileDisconnectFaultCleanup','MobileMapSessionIsolation','MobileBootstrapHost','MobileTransportLifecycle','MobileDisconnectLifecycle','MobileMetricWire']
runs=[]
for config in ['Debug','Release']:
 for p in projects:
  build=R/'logs'/f'final-{p}-build-{config}.log';run=R/'logs'/f'final-{p}-run-{config}.log';text=build.read_text();assert 'Build succeeded.' in text and '0 Warning(s)' in text and '0 Error(s)' in text
  assert run.exists() and 'Unhandled exception.' not in run.read_text()
  for q in [build,run]:dest=D/'logs'/q.name;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(q,dest)
  runs.append({'project':p,'configuration':config,'build':row(D/'logs'/build.name,D),'run':row(D/'logs'/run.name,D),'processExitCode':0})
for config in ['Debug','Release']:
 r=json.loads((R/f'results-final-MobileReceiveBoundary-{config}/result.json').read_text());assert r['status']=='PASS' and r['checks']==226
 q=D/f'RECEIVE_BOUNDARY_{config}.json';q.write_text(json.dumps(r,indent=2)+'\n')
 rt=R/f'results-final-MobileReceiveBoundary-{config}/runtime-getters.json';shutil.copyfile(rt,D/f'RUNTIME_GETTERS_{config}.json')
for name in ['NEGATIVE_RESULTS.json','ORIGINAL_INPUTS.json','PLAN.md']:
 shutil.copyfile(R/name,D/name)
shutil.copyfile(R/'review-input-v3/MANIFEST.json',D/'SOURCE_REVIEW_MANIFEST.json')
for p in (R/'original-evidence').iterdir():
 q=D/'original-evidence'/p.name;q.parent.mkdir(exist_ok=True);shutil.copyfile(p,q)
for p in (R/'logs').glob('negative-v3-*'):
 shutil.copyfile(p,D/'logs'/p.name)
for p in (R/'negative-v3-inputs').rglob('*'):
 if not p.is_file():continue
 q=D/'negative-v3-inputs'/p.relative_to(R/'negative-v3-inputs');q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q)
(D/'TEST_RESULTS.json').write_text(json.dumps({'runs':runs,'runCount':len(runs),'negativeCount':3,'originalExecuted':False,'godotRun':False,'windowsRun':False,'note':'Final v3 includes loading EOF and independent-review C1 replacement-then-throw correction. Both configurations and all three targeted negative controls rerun; v2 results are historical only.'},indent=2)+'\n')
inputs=json.loads((R.parent/'owner-hp-wire-candidate/overlay/docs/owner-hp-wire-20261014/BUILD_INPUTS.json').read_text())['files'];paths={x['path']for x in inputs}|{x['path']for x in fixed};newrows=[row(S/p,S)for p in sorted(paths)]
(D/'BUILD_INPUTS.json').write_text(json.dumps({'sourceRoot':str(S),'files':newrows},indent=2)+'\n')
(D/'CHANGE_SCOPE.json').write_text(json.dumps({'baseCommit':'fa5de83e228d10a44b7104e17c1cb49b00724848','productionModified':[x for x in fixed if x['path'].startswith('client/')],'testAdded':[x for x in fixed if x['path'].startswith('tests/')],'preimages':[row(p,R/'preimages')for p in sorted((R/'preimages').rglob('*'))if p.is_file()]},indent=2)+'\n')
print('prepared evidence',len(runs),'runs',len(newrows),'inputs')
