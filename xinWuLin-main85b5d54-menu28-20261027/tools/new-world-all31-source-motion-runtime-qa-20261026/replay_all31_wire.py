"""Independent redacted wire audit for all31 normal-input acceptance. No engine or authority."""
import argparse,json,re,math,hashlib
from pathlib import Path
from health_evidence_all31 import HealthEvidence,load_inputs,REGISTRY_SHA
from capability_redaction import assert_redacted
from replay_guide_wire import replay as guide_replay,MODE as GUIDE_MODE,POLICY as GUIDE_POLICY,SOURCE as GUIDE_SOURCE
MODE='NEW-all31-source-gated-combat-quest1201-1203-v1'
QUEST='3c348b913aeaed6515a4acb0a2e1e22351818414515c154c48ea239ad22575e6'
NPC='4afaf8687a00c1e56a65e732041631b229408b7b9f2c679ef1b576b7122b2fa4'
PERSISTENT_TARGET=100013304

def need(x,label):
 if not x:raise AssertionError(label)
def alias(p,k):
 need(p.get(k+'Present') is True,'missing_capability_'+k);a=p.get(k+'Alias','');need(re.fullmatch('token:[a-f0-9]{64}',a),'invalid_alias_'+k);return a

def replay(rows,reopened=False,workspace=None,stage="full"):
 need(stage in ("full","smoke"),"stage")
 rows=list(rows);root=Path(workspace) if workspace else Path(__file__).resolve().parent.parent;inputs=load_inputs(root)
 plan=json.loads((root/'new-world-all31-normal-input-qa-20261026/coverage-plan.json').read_text());raw=json.loads((root/plan['registryPath']).read_text());source={r['entityId']:r for r in raw['monsters']}
 config=root/'experimental-road170-profile-integration-20261026/overlay/config/configured-world/maps.NEW168-170.v1.json';need(hashlib.sha256(config.read_bytes()).hexdigest()=='b4b755eb287ccedc0b648549fd6ba04abad8878fa23351e1b2d42169fbec64a8','travel_source_config_pin');entries={m['clientMapId']:((m['entryX'],m['entryZ']) if m['entryX'] is not None else (m.get('experimentalNavigation',{}).get('entryX'),m.get('experimentalNavigation',{}).get('entryZ'))) for m in json.loads(config.read_text())['maps']};travels={};travel_contacts=[]
 requests={};caps1201={};pages={};acks={};prereq=[];caps={};used=set();current={};rosters={};assemblers={};latest={};instances={};entry_counts={};health_count=0;commits={};damage=[];deaths={};respawns=[];last_count=0;accepted=[];submitted=[];ready=[];receipts=set();last_time=-1
 for index,row in enumerate(rows):
  assert_redacted(row);p=row['payload'];op=row['opcode'];direction=row['direction'];session=row.get('session',1);seconds=row.get('seconds');need(direction in ('s2c','c2s') and isinstance(p,dict),'wire_shape');need(type(seconds) in (int,float) and math.isfinite(seconds) and seconds>=last_time,'trace_time');last_time=seconds
  if direction=='c2s':
   if op==63004:
    pos=current.get(session);need(pos is not None and p['mapEpoch']==pos['mapEpoch'] and p['revision']==pos['revision'],'travel_source_scope');match=re.fullmatch(r'NEW-guide:(\d+):(\d+)',p['portalKey']);need(match is not None,'travel_expected_NEW_guide');a,b=map(int,match.groups());need(a==pos['clientMapId'] and b in inputs and b!=a,'travel_source_target');x,z=entries[a];distance=math.hypot(pos['x']-x,pos['z']-z);need(distance<=2.0+1e-6,'travel_without_source_guide_contact');need(session not in travels,'overlapping_travel');travels[session]=(a,b,p['mapEpoch'],p['revision']);travel_contacts.append({'sourceMap':a,'targetMap':b,'distance':distance,'sourceEpoch':p['mapEpoch']})
   if op in (63011,63012,63013,63014,63015,63020,63022,63028):requests[(session,op,p.get('requestId',p.get('requestSequence')))]=p
   if op==63014:
    delivery=alias(p,'deliveryId');nonce=alias(p,'completionNonce');need(pages.get((session,delivery))==nonce,'1201_unissued_completion_nonce');acks[(session,p['requestId'])]=True
   continue
  if op==63001 and p.get('accepted'):
   need(p['combatMode']==MODE and p['combatRegistrySha256']==REGISTRY_SHA,'join_mode');pos=p['position'];need(pos['clientMapId'] in inputs,'join_map');current[session]=pos
   need(p['all31MapSubsetSha256']==inputs[pos['clientMapId']][0]['subsetSha256'],'join_subset');need(re.fullmatch('[a-f0-9]{32}',p['all31CombatInstanceId']),'join_instance')
  elif op==63003:
   pos=p['position'];old=current.get(session);need(old is not None and pos['clientMapId'] in inputs and pos['runtimeMapId']==1000000+pos['clientMapId'],'world_scope');need(pos['mapEpoch']>=old['mapEpoch'] and pos['revision']>=old['revision'],'world_regression');need(pos['mapEpoch']!=old['mapEpoch'] or pos['clientMapId']==old['clientMapId'],'map_changed_without_epoch');
   if pos['mapEpoch']!=old['mapEpoch']:
    t=travels.pop(session,None);need(t is not None and pos['clientMapId']==t[1] and pos['mapEpoch']==t[2]+1 and pos['revision']==t[3]+1,'travel_after_without_source_intent')
   current[session]=pos
  elif op==63006:
   pos=current.get(session);need(pos and p['mapEpoch']==pos['mapEpoch'],'roster_old_epoch');key=(session,p['mapEpoch']);bag=rosters.setdefault(key,{'rows':{},'next':0,'pages':p['pages']});need(p['page']==bag['next'] and p['pages']==bag['pages'],'roster_page_order');bag['next']+=1
   for e in p['entities']:
    e=e.get('entity',e);eid=e['entityId'];need(eid not in bag['rows'],'duplicate_roster');bag['rows'][eid]=e
    if eid in source:
     src=source[eid];need(src['mapId']==pos['clientMapId'] and e['role']=='Monster' and e['sourceId']==src['spawnId'] and e['prototypeId']==src['prototypeId'],'roster_source_monster')
  elif op==63030:
   req=requests.get((session,63028,p['requestSequence']));need(req is not None,'unissued_attack_result')
   if p['code']=='Committed':
    need(req['version']==1 and type(req['requestSequence']) is int and req['requestSequence']>0,'attack_request_shape')
    pos=current[session];need(p['mapId']==req['mapId']==pos['clientMapId'] and p['mapEpoch']==req['mapEpoch']==pos['mapEpoch'] and p['worldRevision']==req['worldRevision'],'committed_old_map_epoch');need(req['entityId'] in inputs[p['mapId']][1],'readonly_or_foreign_attack');key=(session,p['mapId'],p['mapEpoch'],p['combatRevision']);need(key not in commits,'duplicate_committed_attack');commits[key]=(req,p)
  elif op==63029:
   pos=current.get(session);need(pos and p['mapId']==pos['clientMapId'] and p['mapEpoch']==pos['mapEpoch'],'health_old_map_epoch');mapid=p['mapId'];scope,ids=inputs[mapid];rk=(session,p['mapEpoch']);roster=rosters.get(rk);need(roster and roster['next']==roster['pages'],'health_before_complete_roster');need({i for i,r in source.items() if r['mapId']==mapid}<=set(roster['rows']),'missing_source_or_readonly_monster_roster')
   for eid in ids:need(roster['rows'][eid]['role']=='Monster','portal_or_npc_as_hp')
   key=(session,mapid,p['mapEpoch']);assembler=assemblers.setdefault(key,HealthEvidence(scope,ids,p['mapEpoch'],p['combatInstanceId']))
   if assembler.accept(p):
    health_count+=1;now={r['entityId']:r for r in assembler.rows};snap=assembler.snapshot;rev=p['combatRevision'];old=latest.get(mapid)
    if mapid in instances:need(instances[mapid]==p['combatInstanceId'],'map_instance_reset')
    else:instances[mapid]=p['combatInstanceId']
    if old is None:
     entry_counts[mapid]=1
     if not reopened:need(all(r['hp']==100 and r['generation']==1 and r['targetRevision']==1 for r in now.values()) and rev==0,'fresh_map_not_genesis')
    else:
     oldkey,oldrev,oldrows,oldcheckpoint=old;changed=[i for i in ids if oldrows[i]!=now[i]]
     if oldkey!=key:
      need(not changed and rev==oldrev+1,'map_return_life_hp_reset');entry_counts[mapid]+=1
     elif rev==oldrev:need(not changed and p['checkpoint']==oldcheckpoint,'same_revision_equivocation')
     else:
      need(rev==oldrev+1 and changed,'combat_revision_gap_or_empty_mutation')
      if all(oldrows[i]['hp']==0 and now[i]['hp']==100 and now[i]['generation']==oldrows[i]['generation']+1 and now[i]['targetRevision']==oldrows[i]['targetRevision']+1 for i in changed):
       need((session,mapid,p['mapEpoch'],rev) not in commits,'attack_claimed_respawn')
       for i in changed:
        need(source[i]['respawn'],'source_nonrespawn_revived');deathkey=(mapid,p['combatInstanceId'],i,oldrows[i]['generation']);need(reopened or deathkey in deaths,'respawn_without_death');elapsed=seconds-deaths[deathkey] if deathkey in deaths else None
        if elapsed is not None:need(elapsed>=29.75,'respawn_earlier_than_source_NEW30s')
        respawns.append({'mapId':mapid,'entityId':i,'generation':now[i]['generation'],'wireElapsedSeconds':elapsed})
      else:
       need(len(changed)==1,'multi_target_damage');i=changed[0];a,b=oldrows[i],now[i];need(a['hp']>0 and b['hp']==a['hp']-25 and b['generation']==a['generation'] and b['lifeId']==a['lifeId'] and b['targetRevision']==a['targetRevision']+1,'invalid_damage_delta');ck=(session,mapid,p['mapEpoch'],rev);pair=commits.get(ck);need(pair is not None,'hp_without_committed_intent');req,result=pair;need(req['entityId']==i and req['generation']==a['generation'] and req['targetRevision']==a['targetRevision'] and result['checkpoint']==p['checkpoint'] and result['combatInstanceId']==p['combatInstanceId'],'attack_health_identity');damage.append(ck)
       if b['hp']==0:
        dk=(mapid,p['combatInstanceId'],i,b['generation']);need(dk not in deaths,'duplicate_death');deaths[dk]=seconds
    latest[mapid]=(key,rev,now,p['checkpoint'])
  elif op==63016:
      need(p.get('questId')==1201,'prerequisite_id')
      scope=p.get('scope')or{};page=p.get('page');snap=p.get('snapshot')or{}
      if snap.get('capability'):
          cap=snap['capability'];caps1201[(session,alias(cap,'opaqueToken'))]=(cap['action'],scope.get('entityId'),scope.get('mapEpoch'),scope.get('worldRevision'))
      if page:
          request=requests.get((session,63013,p['requestId']));need(request is not None,'1201_begin_request');lease=caps1201.get((session,alias(request,'capability')));need(lease==('BeginTalk',scope.get('entityId'),scope.get('mapEpoch'),scope.get('worldRevision')),'1201_begin_capability')
          need(p['status']=='PageIssued' and page['sourceGroupId']==1201200 and page['pageIndex']==0 and page['pageCount']==1,'prerequisite_source_page')
          pages[(session,alias(page,'deliveryId'))]=alias(page,'completionNonce')
      if p.get('status') in ('Committed','PageIssued'):
          need(current[session]['clientMapId']==1 and scope.get('mapEpoch')==current[session]['mapEpoch'],'1201_wrong_map_epoch')
          sourceid=13154 if scope.get('entityId')==100013154 else 13420
          expectedhash='e4a721ee756ebbbe4444f0d496f7a4e59c93f8d9a99ad733511f894650228a17' if sourceid==13154 else NPC
          need(scope.get('entityId')==100000000+sourceid and scope.get('sourceSpawnId')==sourceid and scope.get('prototypeId')==(1001 if sourceid==13154 else 1002) and scope.get('sourceRecordSha256')==expectedhash,'1201_source_identity')
      if p.get('status')=='Committed':
          receipt=snap.get('receipt')or{};action=receipt.get('action');need(receipt.get('persistenceAcknowledged') is True,'prerequisite_durable')
          if action in ('Accept','Submit'):
              req=requests.get((session,63012,p['requestId']));need(req is not None and req.get('action')==action,'1201_action_request');lease=caps1201.get((session,alias(req,'capability')));need(lease==(action,scope.get('entityId'),scope.get('mapEpoch'),scope.get('worldRevision')),'1201_action_capability')
          if action=='Talk':need((session,p['requestId']) in acks,'prerequisite_ack_missing')
          prereq.append(action)
          if action=='Submit':need(snap['phase']=='Completed' and snap['experience']==70 and receipt['experienceDelta']==70 and prereq==['Accept','Talk','Submit'],'actual_prerequisite_chain')
  elif op==63021:
   need(p['mode']==MODE and p['registrySha256']==REGISTRY_SHA and p['sourceQuestSha256']==QUEST,'quest1202_source_profile');pos=current[session];need(p['mapId']==pos['clientMapId'] and p['mapEpoch']==pos['mapEpoch'],'quest1202_current_scope');code=p['code'];phase=p['phase'];count=p['killCount'];need(type(count) is int and last_count<=count<=3,'kill_count_regression');last_count=count
   if not reopened and count:need(count==min(3,len(deaths)),'kill_count_without_unique_server_death')
   if p.get('sourceSpawnId') or p.get('capabilityPresent') or code in ('Accepted','Completed'):
    need(p['mapId']==1 and p['entityId']==100013420 and p['sourceSpawnId']==13420 and p['prototypeId']==1002 and p['sourceNpcRecordSha256']==NPC and p['generation']>0,'quest1202_source13420')
   if p.get('capabilityPresent'):
    token=alias(p,'capability');need(p['expiresAfterSeconds']==30 and p['capabilityAction'] in ('Accept','Submit'),'quest1202_cap_shape');caps[(session,token)]=(p['capabilityAction'],p['mapEpoch'],p['worldRevision'],p['entityId'],p['generation'])
   if code in ('Accepted','Completed'):
    req=requests.get((session,63020,p['requestId']));need(req is not None,'quest1202_unissued_action');token=alias(req,'capability');need((session,token) not in used and caps.get((session,token))==(req['action'],req['mapEpoch'],req['worldRevision'],req['entityId'],req['generation']),'quest1202_unissued_or_reused_cap');used.add((session,token))
    if code=='Accepted':need(not reopened and prereq==['Accept','Talk','Submit'] and phase=='Active' and count==0 and p['totalExperience']==70,'1202_missing_genuine1201');accepted.append(index)
    else:need(req['action']=='Submit' and phase=='Completed' and count==3,'1202_submit_shape');submitted.append(index)
   if phase=='Ready':need(count==3 and p['totalExperience']==70 and p.get('rewardReceipt') is None,'ready_not_reward');ready.append(index)
   reward=p.get('rewardReceipt')
   if reward:
    need(phase=='Completed' and count==3 and p['totalExperience'] in (270,920) and reward['persistenceAcknowledged'] is True and reward['action']=='Submit' and reward['experienceDelta']==200 and reward['totalExperienceAfter']==p['totalExperience'],'reward200_only_current_commit');need(re.fullmatch('[a-f0-9]{64}',reward['receiptSha256']),'reward_sha');need(code=='Completed' or reward['receiptSha256'] in receipts or reopened,'historical_receipt_without_earlier_commit');receipts.add(reward['receiptSha256'])
   if phase=='Completed':need(count==3 and p['totalExperience'] in (270,920),'completed_total_xp')
 need(not travels,'unfinished_travel');need(health_count>0 and all(h.pending is None for h in assemblers.values()),'incomplete_health')
 need(len(commits)==len(damage),'unmatched_committed_attack')
 # Frozen Guide replay expects one authenticated map1 epoch per session; travel after quest completion
 # is separately constrained to readonly state below, never fed as a fake new Join.
 cutoff=next((i for i,r in enumerate(rows) if r['direction']=='s2c' and r['opcode']==63003 and r['payload']['position']['clientMapId']!=1),len(rows))
 if stage=='full':
  guide=guide_replay(rows[:cutoff],reopened=reopened);need(guide['totalExperience']==920,'guide_total920')
 else:guide={'passed':True,'rows':len(rows),'reopened':reopened,'rewardDelta':0,'newCommits':0,'totalExperience':0,'questInstance':None,'explorationEvent':None,'submissionEvent':None}
 tour_read_count=0
 for r in rows[(cutoff if stage=='full' else 0):]:
  if r['direction']!='s2c':continue
  p=r['payload']
  if r['opcode']==63016:need(p.get('status')!='Committed','unexpected1201_after_tour_or_smoke')
  if r['opcode']==63021:need(p['code'] not in ('Accepted','Completed') and p.get('rewardReceipt') is None and p['totalExperience']==(920 if stage=='full' else 0),'unexpected1202_after_tour_or_smoke')
  if r['opcode']==63023:
   need(p.get('version')==1 and p.get('mode')==GUIDE_MODE and p.get('policyId')==GUIDE_POLICY and p.get('sourceQuestRowSha256')==GUIDE_SOURCE,'tour_guide_source')
   req=requests.get((r.get('session',1),63022,p['requestId']));need(req is not None and req['operation'] in ('Read','Cancel') and req['targetEntityId']==0,'tour_unissued_or_nonread_guide')
   need(p.get('receipt') is None and p.get('prompt') is None,'unexpected_guide_commit_or_prompt_during_tour')
   v=p.get('view')
   if p['accepted']:
    tour_read_count+=1
    need(p['mapEpoch']==req['mapEpoch'] and p['worldRevision']>=req['worldRevision'],'tour_guide_scope')
    need(p['mapId']==1 and v is not None and v['phase']==('Completed' if stage=='full' else 'NotAccepted') and v['totalExperience']==(920 if stage=='full' else 0),'guide_readonly_tour_phase')
    for k in ('questInstance','explorationEvent','submissionEvent'):
     need(v.get(k)==guide[k] if stage=='full' else v.get(k) in (None,'00000000-0000-0000-0000-000000000000'),'guide_tour_identity')
   else:need(v is None and p.get('sourceNpc') is None,'rejected_guide_view')
 if stage=='smoke':need(tour_read_count>0,'smoke_requires_readonly_quest_state')
 target=latest.get(1);need(target is not None and target[2][PERSISTENT_TARGET]['hp']==75 and target[2][PERSISTENT_TARGET]['generation']==1 and target[2][PERSISTENT_TARGET]['targetRevision']==2,'persistent_nonquest_target_lost')
 if reopened:need(not commits and not deaths and not prereq and not accepted and not submitted and guide['newCommits']==0,'reopen_new_effects')
 else:
  need(set(latest)==(set(inputs) if stage=='full' else {1,2,36,67,168,170}) and entry_counts[1]>=2,'required_maps_and_return');
  if stage=='full':need(len(commits)==13 and len(deaths)==3 and len(accepted)==1 and len(submitted)==1 and len(receipts)==1 and ready and ready[0]<submitted[0] and respawns,'fresh_scenario_incomplete');need(all(k[1]==1 for k in commits),'combat_outside_planned_map1');need(all(k[0]==1 and source[k[2]]['prototypeId']==1087 for k in deaths),'quest_death_wrong_source')
  else:need(len(commits)==1 and not deaths and not prereq and not accepted and not submitted and not receipts,'smoke_not_one_hit_no_quests')
 return {'passed':True,'rows':len(rows),'reopened':reopened,'acceptedHits':len(commits),'uniqueDeaths':len(deaths),'healthSnapshots':health_count,'visitedMaps':sorted(latest),'mapInstances':{str(k):v for k,v in sorted(instances.items())},'mapEntryCounts':entry_counts,'mapFinalRevisions':{str(k):v[1] for k,v in latest.items()},'mapFinalEpochs':{str(k):v[0][2] for k,v in latest.items()},'travelContacts':travel_contacts,'uiApproachMargin':1.8,'productGuideContactRadius':2.0,'damagedTarget':target[2][PERSISTENT_TARGET],'respawns':respawns,'rewardReceiptSha256':next(iter(receipts)) if receipts else None,'newRewardCommits':len(submitted),'totalExperience':guide['totalExperience'],'stage':stage,'newCommits':guide['newCommits'],'questInstance':guide['questInstance'],'explorationEvent':guide['explorationEvent'],'submissionEvent':guide['submissionEvent'],'guideReplay':guide,'emptyMapCount':sum(not inputs[k][1] for k in latest),'sourceReadonlyEntities':sum(r['mapId'] in latest and (not r['sourceJoinCombat'] or r['sourceUndead']) for r in source.values()),'limits':'Offline wire proof; not engine pixels, original GS or cryptographic log signature.'}

def compare_reopen(fresh,reopened):
 need(fresh['mapInstances']['1']==reopened['mapInstances']['1'] and fresh['damagedTarget']==reopened['damagedTarget'],'restart_instance_or_HP_reset')
 need(reopened['mapFinalRevisions']['1']==fresh['mapFinalRevisions']['1']+1 and reopened['mapFinalEpochs']['1']==fresh['mapFinalEpochs']['1']+1,'restart_resume_revision_epoch')
 for key in ('questInstance','explorationEvent','submissionEvent','totalExperience'):need(fresh[key]==reopened[key],'restart_'+key)
 need(reopened['acceptedHits']==0 and reopened['newCommits']==0,'restart_new_effect')
 return {'passed':True,'sameMap1InstanceAndHP75':True,'samePublicQuestEventsAndTotal':True}
def main():
 p=argparse.ArgumentParser();p.add_argument('wire');p.add_argument('--reopened',action='store_true');p.add_argument('--workspace');p.add_argument('--stage',choices=['full','smoke'],default='full');p.add_argument('--output');a=p.parse_args();result=replay([json.loads(l) for l in Path(a.wire).read_text().splitlines() if l.strip()],a.reopened,a.workspace,a.stage);text=json.dumps(result,indent=2)
 if a.output:Path(a.output).write_text(text+'\n')
 print(text)
if __name__=='__main__':main()
