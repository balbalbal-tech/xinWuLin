from pathlib import Path
import json,hashlib,shutil
R=Path(__file__).resolve().parent;S=R/'source';O=R/'overlay';D=O/'docs/stop-keep-server-moving-20261014'
h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
changes=json.loads((R/'CHANGES.json').read_text());inputs=json.loads((R/'BUILD_INPUTS.json').read_text())
for x in inputs:assert h(S/x['path'])==x['sha256'],x['path']
for x in changes:
 assert h(S/x['path'])==x['sha256'] and h(R/'preimages'/x['path'])==x['preimageSha256']
 dst=O/x['path'];dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(S/x['path'],dst)
preimageProof=[]
base=json.loads((R/'BASELINE.json').read_text());lookup={x['path']:x for x in base['files']}
for x in changes:
 assert lookup[x['path']]['sha256']==x['preimageSha256'];preimageProof.append(lookup[x['path']])
results=[]
for c in ['Debug','Release']:
 for t in ['MobileCriticalPacketContracts','MobileMovementClient','MobileRepeatedClient','MobileMetricWire','MobileRepeatedProfile']:
  build=R/f'logs/{t}-build-{c}.log';run=R/f'logs/{t}-run-{c}.log';text=build.read_text();assert 'Build succeeded.' in text and '0 Warning(s)' in text and '0 Error(s)' in text
  final=run.read_text().splitlines()[-1];assert 'PASS' in final,(t,c,final)
  results.append(dict(test=t,configuration=c,result=final,buildSha256=h(build),runSha256=h(run)))
 new=json.loads((R/f'results-MobileRepeatedProfile-{c}/RESULT.json').read_text());old=json.loads((R.parent/f'owner-hp-wire-candidate/results-final-MobileRepeatedProfile-{c}/RESULT.json').read_text())
 for report in [new,old]:
  row=next(x for x in report['trace'] if x['phase']=='natural49-final-cmd1-dispatched');assert row['display']['X']==77.316 and row['authority']['X']==75.53822411431207
pdb=json.loads((R/'PDB_VERIFICATION.json').read_text());assert pdb['allFinalInputsUnchanged'] and len(pdb['changedInputsCovered'])==6
D.mkdir(parents=True,exist_ok=True)
for name in ['CHANGES.json','STATIC_VERIFICATION.json','PDB_VERIFICATION.json','run.sh','audit_outputs.py','seal.py','migration.patch']:
 shutil.copyfile(R/name,D/name)
shutil.copytree(R/'docs',D,dirs_exist_ok=True);shutil.copytree(R/'logs',D/'logs',dirs_exist_ok=True)
# Source bodies of unchanged dependencies and all preimages stay out of this small publication.
(D/'DEPENDENCIES.tsv').write_text('path\tgitBlobSha1\tsha256\tbytes\n'+''.join(f"{x['path']}\t{x['gitBlobSha1']}\t{x['sha256']}\t{x['bytes']}\n" for x in base['files'] if x['path'] not in {c['path'] for c in changes}))
(D/'PREIMAGES.json').write_text(json.dumps(dict(ref=base['ref'],files=preimageProof,restoration='Read exact paths at fixed ref; no preimage body or unrelated source snapshot bundled.'),indent=2)+'\n')
(D/'RESULTS.json').write_text(json.dumps(dict(status='PASS',runs=results,liveHostRepeated=True,originalDriftTraceUnchanged=True,gameplayBehaviorChanged=False,externalSourceAndJsonPropertyNameChange=True,scope='Semantic field name correction only; no48/54 admission, no49 producer, no prediction/correction change.'),indent=2)+'\n')
(D/'RECOVERY.json').write_text(json.dumps(dict(repository='balbalbal-tech/xinWuLin',baseRef=base['ref'],fixedPublishedHpManifest='208ad7e81afe55656f6e8aa4a4568779a02a156f92b76436e18a84fed0e61488',sourceOverlayFiles=6,dependencyMethod='Retained baseline/HP253 plus publication unchanged-tree proofs for unchanged inputs; two changed Pump dependencies freshly read at fixed4b and blob verified. Not463 fresh fetches.',modifiedSourcesOnly=True,sdkIsolation='m1; no shared compilation; nr:false; independent CLI_HOME/TMPDIR/NUGET/source bin+obj; no global shutdown',requiredRuntime='Existing maps_s.pak and native business_lua library for actual Host test; no binary/assets bundled.'),indent=2)+'\n')
rows=[dict(path=str(p.relative_to(O)),bytes=p.stat().st_size,sha256=h(p)) for p in sorted(O.rglob('*')) if p.is_file()]
(R/'FINAL_MANIFEST.json').write_text(json.dumps(rows,indent=2)+'\n');seal=dict(status='author sealed; independent review pending',manifestSha256=h(R/'FINAL_MANIFEST.json'),files=len(rows),bytes=sum(x['bytes'] for x in rows),modifiedSourceFiles=6,suiteRuns=10,fixedBaseRef='4b4ecfa5017a1c2a1fb0a67a328f14a3fce47a4f',version=2,productionBehaviorUnchanged=True,sdkSlotReleased=True)
(R/'CANDIDATE_SEAL.json').write_text(json.dumps(seal,indent=2)+'\n');print(json.dumps(seal,indent=2))
