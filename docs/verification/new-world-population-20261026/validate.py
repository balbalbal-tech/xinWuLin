#!/usr/bin/env python3
"""Portable stdlib-only verification of packaged actual31 population evidence.
No engine, network, original workspace, builds, assets, saves or tokens are used.
"""
from pathlib import Path
import gzip,hashlib,json,math,sys
sys.dont_write_bytecode=True
from roster_audit import RosterAudit,identity_digest,unique_json
H=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
def obj(path):
 p=H/path;data=p.read_bytes();return unique_json(gzip.decompress(data) if p.suffix=='.gz' else data)
def near(a,b,tol):return len(a)==len(b)==3 and all(math.isfinite(float(x)) for x in a) and math.dist(a,b)<=tol
def body(a,expected,plan):
 assert a['modelPath']==expected['expectedModelPath'] and a['nativePresentation'] and a['visibleInTree']
 assert a['sourceMeshCount']==a['meshInstanceNodes']==1
 g=a['actualGeometry'];assert g['meshClass']=='ArrayMesh' and g['surfaceCount']==1 and g['vertexCount']==430 and g['indexCount']==1641
 assert all(g[k] is True for k in ['verified','exactSourcePositionMultiset','exactUnorientedSourceTriangleMultiset','nonemptyActualIndexedGeometry'])
 m=a['sourceMaterials'];assert m['verified'] and m['surfaceCount']==m['sourceShaderOverrideCount']==1 and len(m['observations'])==1
 assert m['observations'][0]['sourceShaderOverride'] and m['observations'][0]['sortingUseAabbCenter'] is False
 assert near(a['position'],expected['renderPosition'],plan['positionTolerance'])
 assert abs(float(a['sourceHeadingDegrees'])-expected['sourceHeadingDegrees'])<=.0001

def replay(item,plan):
 audit=RosterAudit(plan,item['route']);wirepath=H/item['files']['wire.jsonl'];raw=gzip.decompress(wirepath.read_bytes());count=0
 for line in raw.splitlines():
  row=unique_json(line);count+=1;assert row['seq']==count and row['session']==1 and row['direction'] in ['c2s','s2c']
  if row['opcode']==63000:assert row['payload']['accessToken']=='[REDACTED]'
  audit.feed(row['direction'],row['opcode'],row['payload'])
 snap=audit.snapshot();saved=obj(item['files']['wire-latest.json'])
 assert snap['completedMaps']==saved['completedMaps'] and snap['frameCount']==saved['frameCount'] and snap['position']==saved['position']
 assert saved['sessions']==1 and saved['byteTransparent'] and saved['tokenPersisted'] is False and not saved['errors']
 return snap,count

def main():
 index=obj('package-index.json');files=index['files'];assert len({r['path'] for r in files})==len(files)
 for row in files:
  relative=Path(row['path']);assert not relative.is_absolute() and '..' not in relative.parts
  p=H/relative;assert p.is_file() and not p.is_symlink();raw=p.read_bytes();assert len(raw)==row['bytes'] and sha(raw)==row['sha256']
  assert hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==row['gitBlob']
  if row.get('encoding')=='gzip':
   unpacked=gzip.decompress(raw);assert len(unpacked)==row['decodedBytes'] and sha(unpacked)==row['decodedSha256']
 plan=obj('evidence/plan.json.gz');planraw=gzip.decompress((H/'evidence/plan.json.gz').read_bytes());planhash=sha(planraw)
 assert planhash=='61f8ed85752c9756cc65494700ab566877a5d2f35939cb98f7737a66bee8946e' and plan['qaRevision']==4
 prepared=obj('evidence/prepared-manifest.json');prepared_pins={f['path']:f['sha256'] for f in prepared['files']}
 for original,packed in [('qa/population_acceptance.gd','audit-source/population_acceptance.v4.gd'),('roster_audit.py','roster_audit.py'),('observe_roster.py','audit-source/observe_roster.py'),('run_root_serial.py','audit-source/run_root_serial.py'),('prepare_plan.py','audit-source/prepare_plan.py'),('validate_run.py','audit-source/validate_run.py'),('summarize_runs.py','audit-source/summarize_runs.py'),('tests/test_roster_audit.py','audit-source/test_roster_audit.py')]:assert sha((H/packed).read_bytes())==prepared_pins[original]
 assert prepared_pins['qa/plan.json']==planhash
 assert plan['expectedClientDllSha256']=='43f46587a582ee7076e8133849cc04d1ecea774595f7157a43382722cc3a152e'
 assert plan['baselineMainCommit']=='cbfb4bfba34a4481995b7c17e011d27d86aa5959' and len(plan['mapIds'])==31
 aggregate=obj('evidence/runtime-aggregate.json');independent=obj('evidence/independent-replay-audit.json');matrix=obj('evidence/runtime-population-identity-matrix.json.gz')
 assert aggregate['status']=='PASS_ALL31_SOURCE_POPULATION_WIRE_AND_NODE_ACCEPTANCE' and aggregate['planSha256']==independent['planSha256']==matrix['planSha256']==planhash
 assert len(index['successfulRuns'])==6 and len(index['failedRunsPreserved'])==2
 unique={};frames=pages=acks=0
 for item in index['successfulRuns']:
  expected_batch=next(b for b in plan['batches'] if b['id']==item['batchId']);assert item['route']==expected_batch['route']
  process=obj(item['files']['process-result.json']);nodes=obj(item['files']['population-nodes.json']);auditresult=obj(item['files']['population-audit.json'])
  assert process['status']=='PASS' and process['allOwnedProcessesStopped'] and process['frozenInputsUnchanged'] and process['syntaxCheckExit']==process['engineExit']==0
  assert process['preflight']['planSha256']==planhash and process['preflight']['sourceEntities']==6923 and process['tokenPersistedByObserver'] is False
  assert nodes['status']=='PASS_PENDING_OFFLINE_WIRE_AUDIT' and nodes['exitCode']==0 and nodes['planSha256']==planhash and nodes['expectedClientDllSha256']==plan['expectedClientDllSha256']
  assert all(c['passed'] for c in nodes['checks']) and nodes['gpuPixelsVerified'] is False and nodes['aiCombatVerified'] is False and nodes['questInteractionsVerified'] is False
  assert auditresult['status']=='PASS' and auditresult['route']==item['route']
  snap,count=replay(item,plan);assert snap['allPlannedMapsComplete'] and snap['pending'] is None
  assert [m['mapId'] for m in nodes['maps']]==item['route'];frames+=count
  for n,w in zip(nodes['maps'],snap['completedMaps']):
   mid=n['mapId'];e=plan['maps'][str(mid)];assert n['status']=='PASS' and all(c['passed'] for c in n['checks'])
   assert n['expectedMapRootNodeName']==e['expectedMapRootNodeName'] and n['runtimeNavigationKind']==e['runtimeNavigationKind'] and n['actualMapRootNodePath'].endswith('/'+e['expectedMapRootNodeName'])
   assert n['mapMeshInstances']==e['declaredMapDraws'] and n['sourceRoleCounts']==e['roleCounts']
   expected_kind='NEW-source-road-point-navigation-v1' if mid in [168,170] else 'unity-native-navmesh-v16';assert e['runtimeNavigationKind']==expected_kind
   observed=n['observedSourceEntities'];byid={a['entityId']:a for a in observed};assert len(byid)==len(observed)==len(e['sourceEntities']) and set(byid)=={a['entityId'] for a in e['sourceEntities']}
   assert len({a['nodePath'] for a in observed})==len(observed)
   for row in e['renderEntities']:
    a=byid[row['entityId']];assert a['name']==row['name'] and near(a['position'],row['renderPosition'],plan['positionTolerance'])
    if row['role']=='Portal':assert a['sourceId']==row['sourceId'] and a['newPulseMeshCount']==3 and a['modelClassification']=='source-model0-empty-carrier-with-NEW-provisional-pulse-not-original-FX'
    else:
     body(a,row,plan);assert a['nodeName']==row['expectedNodeName'] and a['expectedFallbackReason']==row['expectedFallbackReason'] and a['knownBindingExpectedPath']==row['knownBindingExpectedPath']
   assert n['fallbackSourceActors']==sum(r['expectedIsFallback'] for r in e['renderEntities'])
   guide=n['newGuide'];body(guide,e['guide'],plan);assert guide['nodeName']==e['guide']['expectedChildActorName'] and guide['sourcePopulationEntity'] is False and guide['nodePath'].endswith('/'+e['guide']['expectedCarrierName']+'/'+e['guide']['expectedChildActorName'])
   assert all(guide['conditions'][k] for k in ['parentIsExactCarrier','localZero','carrierPositionMatches','actorGlobalPositionMatches','modelPathMatches','actualGeometryVerified','nameMatches','sourceMeshRegistrationPreserved','sourceShaderOverridesPreserved'])
   assert guide['conditions']['labelText']=='四海传送使' and near(guide['conditions']['localPosition'],[0,0,0],.0001)
   assert w['identityDigest']==e['expectedIdentityDigest']==identity_digest(e['sourceEntities'])
   if mid in [168,170]:assert not observed and n['sourceRoleCounts']=={'Npc':0,'Monster':0,'Portal':0}
   pages+=w['pages'];acks+=w['acknowledgedPages'];unique[mid]={'sourceCount':len(observed),'digest':w['identityDigest'],'ids':w['observedEntityIds'],'fallback':n['fallbackSourceActors'],'roles':n['sourceRoleCounts']}
  assert aggregate['selectedSuccessfulBatches'][item['batchId']]==item['runId']
 assert sorted(unique)==plan['mapIds'] and sum(r['sourceCount'] for r in unique.values())==6923
 assert sum(r['fallback'] for r in unique.values())==6682 and frames==758 and pages==acks==325
 assert aggregate['uniquePassedMaps']==31 and aggregate['sourceEntityCountAcrossUniquePassedMaps']==6923 and not aggregate['missingMapIds']
 for row in matrix['maps']:
  mid=row['clientMapId'];u=unique[mid];assert row['sourceCount']==u['sourceCount'] and row['roleCounts']==u['roles'] and row['expectedAndObservedIdentityDigest']==u['digest'] and row['observedEntityIds']==u['ids'] and row['newGuideCountSeparate']==1
  assert identity_digest(row['expectedIdentityRows'])==u['digest']
 assert independent['observedWireFramesIncludingRepeatedStart25']==frames and independent['observedRosterPagesIncludingRepeatedStart25']==pages and independent['observedRosterAcknowledgementsIncludingRepeatedStart25']==acks
 for item in index['failedRunsPreserved']:
  process=obj(item['files']['process-result.json']);nodes=obj(item['files']['population-nodes.json']);assert process['status']=='FAIL' and process['allOwnedProcessesStopped'] and nodes['status']=='FAIL' and nodes['failedCheck']==item['failedCheck'] and nodes['planSha256']==item['originalPlanSha256']
  snap,_=replay(item,plan);assert not snap['allPlannedMapsComplete']
  if item['failureClass']=='PRODUCT_GUIDE_LIFECYCLE':
   assert nodes['maps'][0]['newGuide']['sourceMeshCount']==0 and nodes['maps'][0]['newGuide']['meshInstanceNodes']==1
  else:
   assert item['failureClass']=='QA_EXACT_ROAD_NODE_NAME' and [m['mapId'] for m in nodes['maps'] if m['status']=='PASS']==[25,36] and next(m for m in nodes['maps'] if m['status']=='FAIL')['mapId']==170
 return {'status':'PASS_PORTABLE_ALL31_ACTUAL_POPULATION_EVIDENCE','filesVerified':len(files),'successfulBatches':6,'uniqueMaps':31,'sourceEntities':6923,'sourceRoleCounts':{'Npc':748,'Monster':6097,'Portal':78},'newGuidesSeparate':31,'actualBodiesWithSourceGeometryAndRegistration':6876,'rawWireFramesReplayed':frames,'rosterPages':pages,'rosterAcknowledgements':acks,'originalFailuresPreserved':2,'planSha256':planhash,'gpuPixelsVerified':False,'aiCombatVerified':False,'questInteractionsVerified':False,'engineOrListenerStarted':False}
if __name__=='__main__':print(json.dumps(main(),ensure_ascii=False,indent=2))
