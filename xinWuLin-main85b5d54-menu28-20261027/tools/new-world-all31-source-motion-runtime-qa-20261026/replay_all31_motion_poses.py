"""Independent All31 typed-wire authority + original-source actual local-pose replay.
No old 63017/18/19, old 210-row registry, or integer life identity dependency.
"""
import json,sys,math
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
from capability_redaction import assert_redacted
from health_evidence_all31 import HealthEvidence,load_inputs
from replay_all31_wire import replay as replay_all31
from source_pose_math import load_fixture,compare_sample,need,finite,FIXTURE_SHA,IMPORT_CONTRACT_SHA

def correlate(rows,root=ROOT):
 inputs=load_inputs(root);requests={};commits={};complete={};assemblers={};ordered=[];rejected=[]
 for index,row in enumerate(rows):
  p=row['payload'];op=row['opcode'];session=row.get('session',1);seq=row.get('seq',index+1)
  if row['direction']=='c2s' and op==63028:requests[(session,p['requestSequence'])]=p
  if row['direction']=='s2c' and op==63030:
   key=(session,p['requestSequence']);need(key in requests,'unissued_result')
   if p['code']=='Committed':
    need(key not in commits,'duplicate_committed_owner');req=requests[key];need(all(p[k]==req[k] for k in ['mapId','mapEpoch','worldRevision']),'result_request_scope');commits[key]={'request':req,'result':p,'seq':seq};ordered.append(key)
   else:rejected.append(key)
  if row['direction']=='s2c' and op==63029:
   scope,ids=inputs[p['mapId']];key=(session,p['mapId'],p['mapEpoch'],p['combatInstanceId']);a=assemblers.setdefault(key,HealthEvidence(scope,ids,p['mapEpoch'],p['combatInstanceId']))
   if a.accept(p):
    k=key+(p['combatRevision'],);snap=(seq,{x['entityId']:x for x in a.rows},dict(a.snapshot))
    if k not in complete:complete[k]=snap
 return commits,ordered,complete,rejected

def verify(report,wire_rows,source_root=None,workspace=None):
 root=Path(workspace) if workspace else ROOT;rows=list(wire_rows);assert_redacted(report);assert_redacted(rows)
 authority=replay_all31(rows,workspace=root,stage='full');need(authority['acceptedHits']==13 and authority['uniqueDeaths']==3,'actual_all31_13hits_3deaths')
 fixture,source_error=load_fixture(source_root);commits,ordered,complete,rejected=correlate(rows,root)
 need(len(ordered)==13,'exact13_committed');need(commits[ordered[0]]['request']['entityId']==100013304,'fourth_monster_first')
 cancelled=ordered[9];need(commits[cancelled]['request']['entityId']==100046417,'explicit_tenth_cancel_target')
 required=set(ordered)-{cancelled};groups={};count=tracks=0;maximum=0;connections={}
 for s in report.get('motionPoseSamples',[]):
  source=s.get('source');need(source in fixture['clips'],'unknown_source');hero=source=='act_k1_m1'
  key=(s.get('session',1),s['request']);need(key in commits,'motion_without_committed_owner');r=commits[key];req=r['request'];result=r['result'];fullkey=(key[0],result['mapId'],result['mapEpoch'],result['combatInstanceId'],result['combatRevision']);full=complete.get(fullkey)
  need(full is not None and s['wireSeq']>=max(full[0],r['seq']),'motion_before_full_typed_authority')
  row=full[1][req['entityId']];need(full[2]['checkpoint']==result['checkpoint'] and full[2]['worldRevision']==result['worldRevision'],'health_result_checkpoint')
  need(finite(s['logicalPosition'],3) and finite(s['scale'],3) and max(abs(v-1) for v in s['scale'])<1e-6,'logical_transform')
  sampler=s.get('sampler');animation=s.get('animation')or{}
  active=(isinstance(sampler,dict) and sampler.get('finished') is False) if hero else animation.get('playing') is True and animation.get('name','').split('/')[-1] in ('hurt','death')
  if s.get('cancelled'):
   need(not active,'cancelled_actor_active')
   continue
  if not active:continue
  need(key!=cancelled,'late_cancelled_result_reanimated')
  need(s.get('motionLife')==row['lifeId'] and type(s.get('motionLife')) is str and s.get('motionGeneration')==row['generation'],'all31_string_life_identity')
  need(s.get('motionMapId')==req['mapId'] and s.get('motionRuntimeMapId')==1000000+req['mapId'] and s.get('motionMapEpoch')==req['mapEpoch'] and s.get('motionCombatInstanceId')==result['combatInstanceId'] and s.get('motionCheckpoint')==result['checkpoint'] and s.get('motionCombatRevision')==result['combatRevision'],'all31_owner_scope')
  connection=s.get('motionConnection');need(type(connection) is int and connection>0,'authenticated_connection');previous=connections.setdefault(key[0],connection);need(connection==previous,'connection_owner_change')
  if hero:need(s['actorEntity']==1,'hero_identity')
  else:
   need(s['actorEntity']==req['entityId'] and s.get('health')==row and s['dead']==(row['hp']==0),'actual_target_server_hp')
   need(source==('die_267' if row['hp']==0 else 'hit_181') and s['actorVisible'] is True,'target_life_clip')
  checked=compare_sample(s,fixture['clips'][source],hero);count+=1;tracks+=checked['tracks'];maximum=max(maximum,checked['maxError']);groups.setdefault((key,'hero' if hero else 'target'),[]).append(checked['time'])
 for key in required:
  for role in ('hero','target'):
   times=groups.get((key,role),[]);need(len(times)>=2 and max(times)-min(times)>=.04,'insufficient_dynamic_samples:'+str((key,role)))
 invariants=report.get('motionLogicalInvariants',[]);need(len(invariants)==13,'thirteen_root_invariants')
 for v in invariants:
  for a,b in [('heroBefore','heroAfter'),('targetBefore','targetAfter')]:need(finite(v[a],3) and finite(v[b],3) and max(abs(x-y) for x,y in zip(v[a],v[b]))<1e-5,'logical_root_motion')
 return {'passed':True,'actualPoseSamples':count,'numericTrackChecks':tracks,'observedRequestGroups':len(groups),'cancelledLateRequest':cancelled[1],'cancelledAcceptedOrdinal':10,'maximumPoseError':maximum,'sourceToGltfMaximumError':source_error,'heroOriginalTracks':123,'wulaiRetainedTracks':99,'godotActualDynamicTracks':{'hurt':22,'death':25},'wulaiMissingOriginalPathsPerClip':7,'fixtureSha256':FIXTURE_SHA,'actualImportContractSha256':IMPORT_CONTRACT_SHA,'authority':authority,'limits':'Original local source curves with All31 server correlation; facing and finish-before-hide require separate actual-node auditors. No GPU pixels or original combat timing claim.'}
