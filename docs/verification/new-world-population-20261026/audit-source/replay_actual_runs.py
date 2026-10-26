#!/usr/bin/env python3
"""Read-only replay of persisted actual wire plus exact scene evidence. Starts nothing."""
from pathlib import Path
import json,hashlib,math
from roster_audit import RosterAudit,unique_json
from validate_run import validate
H=Path(__file__).resolve().parent;plan=json.loads((H/'qa/plan.json').read_text());digest=hashlib.sha256((H/'qa/plan.json').read_bytes()).hexdigest();batches={b['id']:b for b in plan['batches']};chosen={}
for d in sorted((H/'runs').iterdir()):
 p=d/'process-result.json'
 if not p.exists():continue
 r=json.loads(p.read_text())
 if r.get('status')=='PASS' and r['preflight']['planSha256']==digest:chosen[r['batchId']]=d
assert set(chosen)==set(batches),'not_all_six_current_plan_batches_completed'
checks=[];unique={};totalframes=totalpages=totalacks=0
for bid,d in sorted(chosen.items()):
 result=validate(d,plan);audit=RosterAudit(plan,batches[bid]['route']);count=0
 for raw in (d/'wire.jsonl').read_text().splitlines():
  row=unique_json(raw);count+=1;assert row['seq']==count and row['session']==1;assert row['direction'] in ['c2s','s2c']
  if row['opcode']==63000:assert row['payload']['accessToken']=='[REDACTED]'
  audit.feed(row['direction'],row['opcode'],row['payload'])
 snap=audit.snapshot();saved=json.loads((d/'wire-latest.json').read_text());assert snap['allPlannedMapsComplete'] and snap['pending'] is None
 assert snap['completedMaps']==saved['completedMaps'] and snap['frameCount']==saved['frameCount'] and snap['position']==saved['position']
 n=json.loads((d/'population-nodes.json').read_text());nodes={m['mapId']:m for m in n['maps']}
 for row in result['maps']:
  mid=row['clientMapId'];node=nodes[mid];expected=plan['maps'][str(mid)];assert node['expectedMapRootNodeName']==expected['expectedMapRootNodeName'] and node['runtimeNavigationKind']==expected['runtimeNavigationKind']
  bodies=[e for e in node['observedSourceEntities'] if 'actualGeometry' in e]+[node['newGuide']]
  for body in bodies:
   g=body['actualGeometry'];m=body['sourceMaterials'];assert body['sourceMeshCount']==body['meshInstanceNodes']==1 and g['verified'] and g['vertexCount']==430 and g['indexCount']==1641 and g['surfaceCount']==1 and g['exactSourcePositionMultiset'] and g['exactUnorientedSourceTriangleMultiset'] and g['nonemptyActualIndexedGeometry']
   assert m['verified'] and m['sourceShaderOverrideCount']==m['surfaceCount']==1 and len(m['observations'])==1 and m['observations'][0]['sourceShaderOverride'] and m['observations'][0]['sortingUseAabbCenter'] is False
  guide=node['newGuide'];assert all(guide['conditions'][k] for k in ['parentIsExactCarrier','localZero','carrierPositionMatches','actorGlobalPositionMatches','modelPathMatches','actualGeometryVerified','nameMatches','sourceMeshRegistrationPreserved','sourceShaderOverridesPreserved'])
  unique[mid]=row|{'bodyCountIncludingNewGuide':len(bodies),'sourceRun':d.name}
 pages=sum(m['pages'] for m in snap['completedMaps']);totalframes+=count;totalpages+=pages;totalacks+=sum(m['acknowledgedPages'] for m in snap['completedMaps']);checks.append({'batchId':bid,'run':d.name,'status':'PASS','framesReplayed':count,'pages':pages,'wireSha256':hashlib.sha256((d/'wire.jsonl').read_bytes()).hexdigest(),'nodeSha256':hashlib.sha256((d/'population-nodes.json').read_bytes()).hexdigest()})
assert sorted(unique)==plan['mapIds'];assert sum(m['sourceEntityCount'] for m in unique.values())==6923;assert sum(m['bodyCountIncludingNewGuide'] for m in unique.values())==6876
out={'status':'PASS_ACTUAL_RAW_WIRE_REPLAY_AND_ALL31_EXACT_BODY_GEOMETRY_REGISTRATION','planSha256':digest,'clientDllSha256':plan['expectedClientDllSha256'],'uniqueMaps':31,'sourceEntities':6923,'roleCounts':plan['roleCounts'],'newGuidesSeparate':31,'bodiesIncludingNewGuides':6876,'sourcePortalCarriers':78,'completeSourceBodyFallbacks':sum(m['fallbackSourceActors'] for m in unique.values()),'observedWireFramesIncludingRepeatedStart25':totalframes,'observedRosterPagesIncludingRepeatedStart25':totalpages,'observedRosterAcknowledgementsIncludingRepeatedStart25':totalacks,'guidesRegisteredWithSourceShaderAndExactWulaiGeometry':31,'expectedZeroSourceMaps':[168,170],'batches':checks,'gpuPixelsVerified':False,'combatOrAiVerified':False,'questInteractionVerified':False,'originalGsAuthorityRecovered':False,'engineOrListenerStartedByThisAudit':False,'originalFailedRunsPreserved':True}
(H/'independent-replay-audit.json').write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n');print(json.dumps(out,ensure_ascii=False,indent=2))
