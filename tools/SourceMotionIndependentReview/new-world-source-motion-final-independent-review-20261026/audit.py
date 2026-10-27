from pathlib import Path
import json,hashlib,sys
R=Path(__file__).resolve().parent.parent;Q=R/'new-world-source-motion-runtime-qa-20261026';run=Q/'runs/20261026T222136Z';O=Path(__file__).resolve().parent
sys.path.insert(0,str(Q));import replay_motion_poses_r2 as poses;import verify_motion_lifecycle_v2 as life;import replay_guide_wire as guide
report=json.loads((run/'fresh/pointer-result.json').read_text());wire=[json.loads(l) for l in (run/'fresh/wire.jsonl').read_text().splitlines()];out={'numericPoses':poses.verify(report,wire),'lifecycle':life.verify(report)}
a=guide.replay(wire);b=guide.replay([json.loads(l) for l in (run/'reopened/wire.jsonl').read_text().splitlines()],reopened=True)
for k in ('questInstance','explorationEvent','submissionEvent','totalExperience'):assert a[k]==b[k]
out['guideFresh']=a;out['guideReopened']=b
p=json.loads((run/'process-result.json').read_text());assert p['allOwnedProcessesStopped'] and p['frozenInputsUnchanged'] and not p['oldSavesAccessed'] and not p['productBytesModified'];assert all(s['engineExit']==0 for s in p['phases']);assert p['hostRestarts'][0]['previousProcessExitedBeforeRestart'] and p['hostRestarts'][0]['previousPid']!=p['hostRestarts'][0]['newPid']
pinpath=Q/'runtime-pins.json';pins=json.loads(pinpath.read_text());bad=[]
for name,digest in pins['frozenFiles'].items():
 path=R/name
 if hashlib.sha256(path.read_bytes()).hexdigest()!=digest:bad.append(name)
assert not bad
out.update(status='PASS_INDEPENDENT_ACTUAL_REPLAY',runtimePinsSha256=hashlib.sha256(pinpath.read_bytes()).hexdigest(),frozenInputsRehashed=len(pins['frozenFiles']),processTerminal=p['status'],allOwnedProcessesStopped=True,actualChecks=[x['checks'] for x in p['phases']],limits='Read-only replay of root actual engine evidence. Not Windows, GPU-pixel proof, originalGS timing or all31 gameplay acceptance.')
inputs=[run/'fresh/pointer-result.json',run/'fresh/wire.jsonl',run/'reopened/wire.jsonl',run/'process-result.json',Q/'replay_motion_poses_r2.py',Q/'verify_motion_lifecycle_v2.py'];out['evidencePins']=[{'path':str(x.relative_to(R)),'sha256':hashlib.sha256(x.read_bytes()).hexdigest()} for x in inputs]
(O/'results.json').write_text(json.dumps(out,indent=2));print(json.dumps({k:out[k] for k in ('status','runtimePinsSha256','frozenInputsRehashed','actualChecks')},indent=2));print('lifecycle',[(x['entity'],x['finishedEvent']['observationOrder'],x['firstHiddenOrder'],x['finishedEvent']['actorVisibleAtSignal']) for x in out['lifecycle']['naturalCorpseTransitions']])
