from pathlib import Path
import json,hashlib,sys
R=Path(__file__).resolve().parent.parent;B=R/'new-world-all31-combat-host-20261026';O=Path(__file__).resolve().parent
h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
manifest=json.loads((B/'manifest.json').read_text());assert h(B/'manifest.json')=='d3b5b4ab3fb63ccf9183a40d51b26eac174de3451ada271638c1bdcd318bf641'
for f in manifest['files']:
 p=R/f['sourcePath'];assert h(p)==f['sha256'] and p.stat().st_size==f['bytes']
pins=json.loads((R/'new-world-all31-host-independent-review-20261026/source-pins.json').read_text());assert all(h(R/p['path'])==p['sha256'] for p in pins)
s=json.loads((B/'results/summary.json').read_text());checks=[]
for row in s['actualTcp']:
 p=B/row['path'];assert h(p)==row['sha256'];d=json.loads(p.read_text());assert d['status']==row['status'] and len(d.get('checks',d.get('tests',[])))==row['checks'] and all(x.get('passed',x.get('accepted',False)) for x in d.get('checks',d.get('tests',[])));checks.append({'name':row['name'],'checks':row['checks'],'sha256':h(p)})
f=json.loads((B/'results/travel-fault-final.json').read_text());assert f['assertions']==98 and len(f['tests'])==14
points={'AfterSnapshotHalfWritten','AfterSnapshotDurable','AfterPendingCommitHalfWritten','AfterPendingCommitDurable','BeforeCommitPublish','AfterCommitPublish','AfterCommitDirectorySync'}
for kind in ('Genesis','Resume'):
 cases=[x for x in f['tests'] if x['entryKind']==kind];assert {x['point'] for x in cases}==points
 for x in cases:
  after=x['point'] in ('AfterCommitPublish','AfterCommitDirectorySync');assert x['noTargetFrames'] and x['receivedOpcodes']==[] and x['actualRecoveredMap']==(2 if after else 1);assert x['retainedPartitions']==(2 if kind=='Resume' or after else 1);assert x['actualRecoveredMapEpoch']==(4 if kind=='Resume' else 2)+int(after)
registry=json.loads((R/'new-world-all31-combat-registry-20261026/config/registry.v1.json').read_text());health=[]
for p in sorted((B/'results/tcp-all31-150535').glob('health-*.json')):
 pages=json.loads(p.read_text());first=pages[0];rows=sum((p['rows'] for p in pages),[]);expected=sorted(x['entityId'] for x in registry['monsters'] if x['mapId']==first['mapId'] and x['sourceJoinCombat'] and not x['sourceUndead']);assert [x['entityId'] for x in rows]==expected
 assert len(pages)==max(1,(len(rows)+31)//32) and [p['page'] for p in pages]==list(range(len(pages)))
 whole={k:first[k] for k in ('version','mapId','runtimeMapId','mapEpoch','worldRevision','combatInstanceId','combatRevision','registrySha256','mapSubsetSha256','checkpoint')};whole['rows']=rows;sha=hashlib.sha256(json.dumps(whole,separators=(',',':')).encode()).hexdigest();assert all(p['snapshotSha256']==sha for p in pages)
 health.append({'file':p.name,'map':first['mapId'],'rows':len(rows),'pages':len(pages),'sha256':h(p)})
sys.path.insert(0,str(R/'new-world-quest1203-runtime-qa-20261026'));import replay_guide_wire as g
replays=[]
for phase in ('fresh','reopened'):
 p=B/'results/tcp-all31-quests-150621'/phase/'wire.jsonl';replays.append(g.replay([json.loads(l) for l in p.read_text().splitlines()],reopened=phase=='reopened'))
for k in ('questInstance','explorationEvent','submissionEvent','totalExperience'):assert replays[0][k]==replays[1][k]
out={'status':'PASS_READONLY_EVIDENCE_AUDIT','manifestFilesVerified':len(manifest['files']),'earlierSourcePinsUnchanged':len(pins),'actualTcpResultRecords':checks,'travelFaultMatrix':{'cases':14,'assertions':98,'atomicDiskBeforeAfterVerified':True,'noTargetFramesAll14':True,'limit':'Author actual TCP test evidence independently inspected, not independently rerun'},'independentlyRehashedHealth':health,'independentGuideWireReplays':replays,'limits':'No new build/process/engine/Windows. Stored health examples cover maps1/2/36/67; remaining31 travel is author test result+script review, not retained full wire replay.'};(O/'results.json').write_text(json.dumps(out,indent=2));print(json.dumps({'status':out['status'],'healthExamples':len(health),'tcpResultRecords':len(checks),'pinsUnchanged':len(pins)},indent=2))
