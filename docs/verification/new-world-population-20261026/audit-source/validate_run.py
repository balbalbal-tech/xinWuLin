#!/usr/bin/env python3
"""Offline comparison of actual engine node records and independently observed wire roster."""
import pathlib,json,math,sys,hashlib
H=pathlib.Path(__file__).resolve().parent
def validate(run,plan=None):
 p=plan or json.loads((H/'qa/plan.json').read_text());n=json.loads((run/'population-nodes.json').read_text());w=json.loads((run/'wire-latest.json').read_text());batch=next(b for b in p['batches'] if b['id']==n['batchId']);route=batch['route']
 assert n['planSha256']==hashlib.sha256((H/'qa/plan.json').read_bytes()).hexdigest(),'plan_identity'
 assert n['status']=='PASS_PENDING_OFFLINE_WIRE_AUDIT' and n['exitCode']==0 and all(c['passed'] for c in n['checks']),'node_top_checks'
 assert w['status']=='PASS' and not w['errors'] and w['sessions']==1 and w['byteTransparent'] and w['tokenPersisted'] is False,'wire_top_checks'
 assert [m['mapId'] for m in n['maps']]==[m['clientMapId'] for m in w['completedMaps']]==route,'exact_route';rows=[]
 for node,wire in zip(n['maps'],w['completedMaps']):
  mid=node['mapId'];expected=p['maps'][str(mid)];assert node['status']=='PASS' and all(c['passed'] for c in node['checks']),'map_node_checks'
  assert wire['identityDigest']==expected['expectedIdentityDigest'] and wire['sourceEntityTotal']==len(expected['sourceEntities']) and wire['receivedPages']==wire['acknowledgedPages']==wire['pages'],'wire_identity_and_ack'
  observed=node['observedSourceEntities'];byid={x['entityId']:x for x in observed};assert len(byid)==len(observed)==len(expected['sourceEntities']) and set(byid)=={e['entityId'] for e in expected['sourceEntities']},'exact_node_identity_set'
  for e in expected['renderEntities']:
   actual=byid[e['entityId']];assert actual['name']==e['name'],'node_name';assert all(math.isfinite(float(x)) for x in actual['position']) and math.dist(actual['position'],e['renderPosition'])<=p['positionTolerance'],'node_position'
   if e['role']=='Portal':assert actual['newPulseMeshCount']==3 and actual['modelClassification']=='source-model0-empty-carrier-with-NEW-provisional-pulse-not-original-FX','portal_model0_policy'
   else:assert actual['modelPath']==e['expectedModelPath'] and actual['sourceMeshCount']>0 and actual['sourceMaterials']['verified'] and actual['actualGeometry']['verified'] and actual['meshInstanceNodes']>0 and actual['nativePresentation'] and actual['visibleInTree'],'actual_source_actor_model'
  assert node['sourceRoleCounts']==expected['roleCounts'] and node['fallbackSourceActors']==sum(e['expectedIsFallback'] for e in expected['renderEntities']),'counts_and_fallbacks'
  guide=node['newGuide'];assert guide['sourcePopulationEntity'] is False and guide['nodeName']==expected['guide']['expectedChildActorName'] and guide['modelPath']==expected['guide']['expectedModelPath'] and guide['sourceMeshCount']>0 and guide['sourceMaterials']['verified'] and guide['actualGeometry']['verified'] and guide['conditions']['parentIsExactCarrier'] and guide['conditions']['localZero'] and math.dist(guide['position'],expected['guide']['renderPosition'])<=p['positionTolerance'],'new_guide_not_source'
  if mid in [168,170]:assert not byid and all(v==0 for v in node['sourceRoleCounts'].values()),'zero_source_not_fabricated'
  rows.append(dict(clientMapId=mid,status='PASS',sourceEntityCount=len(byid),roleCounts=expected['roleCounts'],identityDigest=wire['identityDigest'],rosterPages=wire['pages'],rosterAcknowledgements=wire['acknowledgedPages'],fallbackSourceActors=node['fallbackSourceActors'],sourcePortalModelPolicy='model0+NEW-pulse-not-original-FX',newGuideCount=1))
 return dict(status='PASS',batchId=batch['id'],route=route,maps=rows,sourceIdentityAndNodePresenceVerified=True,gpuPixelsVerified=False,aiCombatVerified=False,questInteractionVerified=False)
if __name__=='__main__':
 run=pathlib.Path(sys.argv[1]).resolve()
 try:result=validate(run)
 except Exception as exc:result=dict(status='FAIL',error=type(exc).__name__+':'+str(exc))
 (run/'population-audit.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print(json.dumps(result,ensure_ascii=False));raise SystemExit(0 if result['status']=='PASS' else 1)
