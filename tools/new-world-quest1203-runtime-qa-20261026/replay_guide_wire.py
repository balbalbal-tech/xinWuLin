"""Independent NEW 1203 redacted-wire review. Not a signed log or engine proof.
The decoded request was checked by the separately tested 46-byte observer codec.
No private Guid can be recovered from aliases, including the empty Guid alias.
"""
import argparse,json,math,re,uuid
from pathlib import Path
from capability_redaction import assert_redacted
MODE='NEW-worlddb-quest1203-explicit-guide2-test-v1'
POLICY='NEW-quest1203-guide2-explicit-confirm-v1'
SOURCE='eccd59896f8d0f3474ef558a38d2135609a0ce6507d53b1d3c0a08ee26efe5e0'
# Independently source-audited identities; never learned from this trace.
SOURCES={
 'Accept':(100013420,13420,1002,'4afaf8687a00c1e56a65e732041631b229408b7b9f2c679ef1b576b7122b2fa4','BinarySpawnRowSha256'),
 'Explore':(0,2,None,'8f7197ba348f5c177b03ab9de23fe63352c2b8759747f6368c93d24462313682','CanonicalDecodedLandmarkRowSha256'),
 'Submit':(100013548,13548,1067,'67b43b9122fb5dc96479ac8d2cf5a0bc1ae2c7ff412d29c4f8134e122554dc94','BinarySpawnRowSha256')}
TEXT={
 'Accept':('临时NEW任务：大破辽援。到指定地点后需再次点击确认探索；不代表原版剧情或战斗已恢复。','确认接取（临时NEW任务）'),
 'Explore':('临时NEW规则：确认探索此地点即可完成本任务条件；尚未恢复原版剧情或战斗。到达、打开窗口不算完成。','确认探索（临时NEW规则）'),
 'Submit':('临时NEW规则：向武林盟精英护卫交付，获得650经验；奖励仅记入同一服务器存档一次。','确认交付（650经验）')}
PHASES=['NotAccepted','Active','Ready','Completed']
EVENTS=['questInstance','explorationEvent','submissionEvent']
def need(ok,label):
 if not ok:raise AssertionError(label)
def alias(p):
 a=p.get('tokenAlias','');need(p.get('tokenPresent') is True and re.fullmatch(r'token:[a-f0-9]{64}',a),'missing_safe_token_alias');return a
def guid(value):
 try:return uuid.UUID(value).int!=0
 except (ValueError,TypeError,AttributeError):return False
def digest(value):return isinstance(value,str) and re.fullmatch(r'[a-f0-9]{64}',value)
def replay(rows,reopened=False):
 rows=list(rows);need(rows,'empty_wire');pending={};leases={};joins={};rosters={};used=set();commits=[];rejections=[];last_time=-1;last_view=None;ids={};prompts=0;read_count=0;completed_reads=0;max_epoch=0;max_rev=0
 for row in rows:
  assert_redacted(row);p=row['payload'];op=row['opcode'];direction=row['direction'];session=row.get('session',1);t=row.get('seconds')
  need(type(t) in (int,float) and math.isfinite(t) and t>=last_time,'monotonic_time');last_time=t
  need(direction in ('c2s','s2c') and isinstance(p,dict),'wire_shape')
  if direction=='s2c' and op==63001 and p.get('accepted'):
   need(p.get('guideMode')==MODE and p.get('guidePolicyId')==POLICY,'join_policy');pos=p['position'];need(pos['clientMapId']==1,'join_map')
   joins[session]=(pos['mapEpoch'],p['guideConnectionGeneration']);leases.clear()
  if direction=='s2c' and op==63006:
   for e in p['entities']:
    e=e.get('entity',e);rosters[(session,p['mapEpoch'],e['entityId'])]=e
  if op==63022 and direction=='c2s':
   need(p['requestId']>0 and p['mapEpoch']>0 and p['worldRevision']>0,'request_fence');need(p['operation'] in ('Read','Open','Confirm','Cancel') and p['action'] in SOURCES,'request_enum');alias(p)
   if p['operation'] in ('Read','Cancel'):need(p['action']=='Accept' and p['targetEntityId']==0,'control_shape')
   else:need(p['targetEntityId']==SOURCES[p['action']][0],'request_target')
   key=(session,p['requestId']);need(key not in pending,'unanswered_duplicate_request');pending[key]=(p,t)
   if p['operation'] in ('Open','Cancel'):leases.pop(session,None)
   continue
  if not (op==63023 and direction=='s2c'):continue
  key=(session,p['requestId']);need(key in pending,'unsolicited_guide_reply');req,request_time=pending.pop(key);action=req['action'];operation=req['operation'];v=p.get('view');prompt=p.get('prompt');receipt=p.get('receipt')
  need(p.get('version')==1 and p.get('mode')==MODE and p.get('policyId')==POLICY and p.get('sourceQuestRowSha256')==SOURCE,'reply_source_policy')
  if not p['accepted']:
   need(v is None and prompt is None and receipt is None and p.get('sourceNpc') is None,'rejected_leaked_success');rejections.append(p['code']);continue
  need((p['mapEpoch'],p['serverConnectionGeneration'])==joins.get(session),'reply_connection')
  need(p['mapId']==1 and p['mapType']==1 and p['mapEpoch']==req['mapEpoch'] and p['worldRevision']>=req['worldRevision'],'reply_world_scope');max_epoch=max(max_epoch,p['mapEpoch']);max_rev=max(max_rev,p['worldRevision'])
  need(v and v['phase'] in PHASES and type(v['storeRevision']) is int and v['storeRevision']>0 and digest(v['aggregateSha256']),'view_shape')
  phase=v['phase'];need(v['totalExperience'] in ((0,70,270) if phase=='NotAccepted' else ((920,) if phase=='Completed' else (270,))),'view_xp')
  for i,field in enumerate(EVENTS):
   present=PHASES.index(phase)>i
   need(guid(v.get(field)) if present else v.get(field) in (None,'00000000-0000-0000-0000-000000000000'),'view_event_phase')
   if present:
    need(field not in ids or ids[field]==v[field],'historical_event_changed');ids[field]=v[field]
  need(len(set(ids.values()))==len(ids),'event_id_reuse')
  if last_view:need(v['storeRevision']>=last_view['storeRevision'],'store_revision_regressed')
  if operation in ('Open','Confirm'):
   entity,source,prototype,sha,domain=SOURCES[action];npc=p.get('sourceNpc')
   if action=='Explore':need(npc is None,'landmark_is_not_npc')
   else:
    need(npc is not None,'missing_actual_npc');expected={'entityId':entity,'spawnId':source,'prototypeId':prototype,'mapId':1,'mapEpoch':p['mapEpoch'],'role':'Npc','sourceTable':'creature_spawn','sourceRecordSha256':sha,'alive':True}
    need(all(npc.get(k)==z for k,z in expected.items()) and npc.get('generation',0)>0,'actual_npc_source')
    e=rosters.get((session,p['mapEpoch'],entity));need(e and e['generation']==npc['generation'] and e['role']=='Npc' and e['prototypeId']==prototype and e['sourceId']==source,'actual_npc_roster')
  else:need(p.get('sourceNpc') is None,'control_npc')
  if operation=='Open':
   need(p['code']=='prompt' and prompt and receipt is None,'open_not_commit');need(prompt['action']==action and prompt['targetEntityId']==entity and prompt['sourceTargetId']==source and prompt['sourceTargetSha256']==sha and prompt['hashDomain']==domain,'prompt_source')
   need((prompt['notice'],prompt['buttonText'])==TEXT[action] and prompt['expiresAfterMilliseconds']==10000,'new_notice_or_ttl')
   need(all(prompt[k]==p[k] for k in ('mapEpoch','worldRevision','serverConnectionGeneration')),'prompt_scope')
   a=alias(prompt);need(a!=alias(req) and a not in used,'prompt_token_reused');used.add(a)
   leases[session]=(prompt,t,v,p.get('sourceNpc'));prompts+=1
  elif operation=='Confirm':
   need(p['code']=='committed' and receipt and prompt is None,'confirm_needs_current_receipt');need(not reopened,'restart_new_commit');lease=leases.pop(session,None);need(lease is not None,'commit_without_live_open');cap,issued,before,npc=lease
   need(alias(req)==alias(cap) and action==cap['action'] and req['targetEntityId']==cap['targetEntityId'],'commit_capability')
   need(all(req[k]==cap[k] for k in ('mapEpoch','worldRevision')) and p['serverConnectionGeneration']==cap['serverConnectionGeneration'] and p['worldRevision']==req['worldRevision'] and p.get('sourceNpc')==npc,'commit_exact_scope')
   # Wire arrival has scheduling latency; check send time against issue time, never grant >10s.
   need(0<=request_time-issued<10,'expired_commit')
   need(before['totalExperience']==270,'actual_prerequisite_xp');i=len(commits);need(i<3 and action==('Accept','Explore','Submit')[i] and before['phase']==PHASES[i] and phase==PHASES[i+1],'commit_chain')
   need(v['storeRevision']==before['storeRevision']+1 and v['aggregateSha256']!=before['aggregateSha256'],'commit_atomic_revision')
   need(receipt.get('persistenceAcknowledged') is True and receipt['action']==action and receipt['eventId']==v[EVENTS[i]] and receipt['experienceDelta']==(650 if i==2 else 0),'current_receipt')
   need(receipt['storeRevision']==v['storeRevision'] and receipt['aggregateSha256']==v['aggregateSha256'] and receipt['totalExperienceAfter']==v['totalExperience'],'receipt_same_aggregate');commits.append(action)
  else:
   need(prompt is None and receipt is None and p['code']==('state' if operation=='Read' else 'cancelled'),'readonly_or_cancel_commit');read_count+=operation=='Read'
  if operation!='Confirm' and last_view:need(phase==last_view['phase'],'unconfirmed_phase_transition')
  if operation=='Read' and phase=='Completed':completed_reads+=1
  if reopened:need(phase=='Completed','restart_not_completed')
  last_view=v
 need(not pending,'unanswered_guide_requests');need(last_view and last_view['phase']=='Completed' and completed_reads>0,'missing_final_read')
 need(commits==([] if reopened else ['Accept','Explore','Submit']),'missing_exact_commits')
 return {'passed':True,'rows':len(rows),'reopened':reopened,'commits':commits,'newCommits':len(commits),'rewardDelta':0 if reopened else 650,'totalExperience':920,'questInstance':ids['questInstance'],'explorationEvent':ids['explorationEvent'],'submissionEvent':ids['submissionEvent'],'promptCount':prompts,'readCount':read_count,'rejectionCodes':rejections,'maxMapEpoch':max_epoch,'maxWorldRevision':max_rev,'finalStoreRevision':last_view['storeRevision'],'finalAggregateSha256':last_view['aggregateSha256'],'claim':'independent redacted-wire replay; not original story, signed log, or engine proof'}
def compare_reopen(fresh,reopened):
 for k in EVENTS:need(fresh[k]==reopened[k],'reopen_changed_'+k)
 need(reopened['finalStoreRevision']>fresh['finalStoreRevision'] and reopened['maxMapEpoch']>fresh['maxMapEpoch'],'reopen_revision_epoch')
 return True
def read(path):return [json.loads(x) for x in Path(path).read_text().splitlines() if x.strip()]
def main():
 ap=argparse.ArgumentParser();ap.add_argument('fresh');ap.add_argument('--reopened');ap.add_argument('--output');a=ap.parse_args();result={'fresh':replay(read(a.fresh))}
 if a.reopened:result['reopened']=replay(read(a.reopened),True);compare_reopen(result['fresh'],result['reopened'])
 text=json.dumps(result,ensure_ascii=False,indent=2);print(text)
 if a.output:Path(a.output).write_text(text+'\n')
if __name__=='__main__':main()
