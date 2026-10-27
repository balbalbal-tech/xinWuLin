#!/usr/bin/env python3
"""Bounded raw TCP integration, not UI. Never starts a host or engine. Bearers stay memory-only."""
import argparse,json,time
from pathlib import Path
from quest1201_tcp_primitives import Client,Redactor,POLICY,SOURCE,MODE,REGISTRY,CONTACTS,TEXT,TEXT_SHA
from audit_protocol_secrets import audit
Q=Path(__file__).resolve().parent
class CombatClient(Client):
 def kill_request(self,npc,action,capability='',**overrides):
  self.kill_seq+=1;p=self.position
  return dict(version=1,requestId=self.kill_seq,mapEpoch=p['mapEpoch'],worldRevision=p['revision'],entityId=npc['entity']['entityId'],generation=npc['generation'],action=action,capability=capability)|overrides
 def kill_exchange(self,request):
  self.send(63020,request)
  for _ in range(1024):
   op,p=self.receive()
   if op==63021 and p['requestId']==request['requestId'] and p.get('kind')=='Response':
    if p['code'] in ('Snapshot','Accepted','Completed'):
     npc=self.npc(13420)['entity']
     assert p['mode']==MODE and p['registrySha256']==REGISTRY and p['sourceQuestSha256']=='3c348b913aeaed6515a4acb0a2e1e22351818414515c154c48ea239ad22575e6','quest1202_source_policy_response'
     assert p['entityId']==request['entityId']==npc['entityId'] and p['generation']==request['generation'] and p['sourceSpawnId']==13420 and p['prototypeId']==npc['prototypeId'] and p['sourceNpcRecordSha256']==npc['sourceRecordSha256'],'quest1202_source_npc_response'
     assert p['mapEpoch']==request['mapEpoch'] and p['worldRevision']==request['worldRevision'] and p['mapId']==1,'quest1202_scope_response'
    return p
  raise AssertionError('quest1202_response_budget')
 def kill(self,npc,action,capability='',**overrides):
  req=self.kill_request(npc,action,capability,**overrides);return req,self.kill_exchange(req)
 def attack_request(self,entity,**overrides):
  self.attack_seq+=1;p=self.position;t=self.health[entity]
  return dict(version=1,requestSequence=self.attack_seq,mapId=p['clientMapId'],mapEpoch=p['mapEpoch'],worldRevision=p['revision'],entityId=entity,generation=t['generation'],targetRevision=t['targetRevision'])|overrides
 def attack_exchange(self,request):
  self.send(63028,request);result=None
  for _ in range(1024):
   op,p=self.receive()
   if op==63030 and p['requestSequence']==request['requestSequence']:result=p
   if result is not None and op==63003:return result
  raise AssertionError('attack_response_budget')
 def wait_respawn(self,entity,generation):
  deadline=time.monotonic()+36
  previous_timeout=self.sock.gettimeout()
  try:
   while time.monotonic()<deadline:
    self.sock.settimeout(max(.1,deadline-time.monotonic()))
    self.receive();row=self.health[entity]
    if row['generation']==generation+1 and row['hp']==100:return row
   raise AssertionError('respawn_observation_deadline')
  finally:self.sock.settimeout(previous_timeout)
def main():
 p=argparse.ArgumentParser();p.add_argument('--execute',action='store_true');p.add_argument('--phase',choices=['fresh','reopened'],default='fresh');p.add_argument('--port',type=int,default=19172);p.add_argument('--token-file');p.add_argument('--out',type=Path);p.add_argument('--expect-fresh',type=Path);p.add_argument('--registry-file',default=str(Path('/workspace/scratch/82170c2f696a')/'new-world-authoritative-combat-core-20261026/config/monster1087-registry.v1.json'));p.add_argument('--protocol-file',default=str(Path('/workspace/scratch/82170c2f696a')/'new-world-combat-host-20261026/overlay/shared/New_ConfiguredCombatProtocol.cs'));a=p.parse_args()
 secret_proof=audit(Path(a.protocol_file))
 if not a.execute:print(json.dumps({'status':'PREPARED_RAW_TCP_ONLY_NOT_EXECUTED','phase':a.phase,'mode':MODE,'protocolSha256':secret_proof['sourceSha256'],'hostStarted':False,'engineStarted':False},indent=2));return 0
 assert a.token_file and a.out and a.port not in (9007,9008) and 1024<=a.port<=65535,'explicit_isolated_endpoint_required'
 a.out.mkdir(parents=True,exist_ok=False);checks=[];c=None;r=Redactor();started=time.monotonic()
 def check(name,ok,**detail):checks.append({'name':name,'passed':bool(ok),**detail});assert ok,name
 def denied(name,response):check(name,response['code'].startswith('Rejected'),code=response['code'])
 with (a.out/'wire.jsonl').open('w') as log:
  try:
   c=CombatClient(a,log,r);check('exact_authenticated_combat_profile_join',c.join['accepted'] and c.join['combatMode']==MODE and c.join['combatRegistrySha256']==REGISTRY and c.join['questPolicySha256']==POLICY and c.join['npcSourceSha256']==SOURCE)
   check('complete210_health_rows',len(c.health)==210 and c.health_view is not None)
   publisher,verifier=c.npc(13154),c.npc(13420)
   if a.phase=='reopened':
    assert a.expect_fresh and a.expect_fresh.is_file(),'fresh_evidence_required_for_restart';prior=json.loads(a.expect_fresh.read_text());assert prior['status']=='PASS_RAW_TCP_COMBAT1202_FRESH_NOT_UI','fresh_must_have_passed'
    c.move(CONTACTS[13420]);_,state=c.kill(verifier,'Inspect');receipt=state.get('rewardReceipt')
    check('actual_reopened_completed270',state['code']=='Snapshot' and state['phase']=='Completed' and state['killCount']==3 and state['totalExperience']==270 and state['capability']=='')
    check('same_persisted_reward_receipt',receipt is not None and receipt['receiptSha256']==prior['rewardReceiptSha256'] and receipt['persistenceAcknowledged'] and receipt['experienceDelta']==200 and receipt['totalExperienceAfter']==270)
    check('combat_instance_not_reset',state['combatInstanceId']==prior['combatInstanceId'])
    for previous in prior['finalSelectedHealth']:
     actual=c.health[previous['entityId']];check('reopened_target_'+str(previous['entityId']),actual['generation']==previous['generation'] and actual['hp']==previous['hp'],generation=actual['generation'],hp=actual['hp'])
    _,denial=c.kill(verifier,'Submit','0'*64);denied('reopened_submit_no_capability_rejected',denial);_,state=c.kill(verifier,'Inspect');check('reopened_reward_not_regranted',state['totalExperience']==270 and state['phase']=='Completed')
   else:
    check('fresh_all_target_hp100',all(x['hp']==100 and x['generation']==1 for x in c.health.values()))
    c.move(CONTACTS[13420]);_,state=c.kill(verifier,'Inspect');check('1202_prerequisite_not_seeded',state['phase']=='NotAccepted' and state['capability']=='' and state['totalExperience']==0)
    _,bad=c.kill(verifier,'Accept','0'*64);denied('1202_accept_before1201_rejected',bad)
    c.move(CONTACTS[13154]);s=c.inspect(publisher);check('actual1201_initial_notaccepted',s['status']=='Snapshot' and c.snapshot['phase']=='NotAccepted')
    _,s=c.action(publisher,'Accept');check('actual1201_accepted',s['status']=='Committed' and c.snapshot['phase']=='Active')
    c.move(CONTACTS[13420]);c.inspect(verifier);_,page=c.action(verifier,'BeginTalk',63013);delivery=page['page'];check('actual1201_source_condition',delivery['sourceText']==TEXT and delivery['sourceTextSha256']==TEXT_SHA)
    result=c.exchange(63014,c.fenced(verifier,deliveryId=delivery['deliveryId'],pageIndex=0,completionNonce=delivery['completionNonce']));check('actual1201_ready',result['status']=='Committed' and c.snapshot['phase']=='Ready')
    c.inspect(verifier);_,result=c.action(verifier,'Submit');check('actual1201_completed70',result['status']=='Committed' and c.snapshot['phase']=='Completed' and c.snapshot['experience']==70)
    _,state=c.kill(verifier,'Inspect');check('1202_fresh_accept_capability',state['phase']=='NotAccepted' and state['capabilityAction']=='Accept' and len(state['capability'])==64 and state['totalExperience']==70)
    accepted_request,state=c.kill(verifier,'Accept',state['capability']);check('1202_accept_durable_active0',state['code']=='Accepted' and state['phase']=='Active' and state['killCount']==0 and state['totalExperience']==70)
    denied('1202_accept_replay',c.kill_exchange(accepted_request))
    far=c.attack_exchange(c.attack_request(100046417));check('far_target_no_damage_or_credit',far['code']!='Committed' and c.health[100046417]['hp']==100 and c.quest1202['killCount']==0,code=far['code'])
    plan=json.loads((Q/'combat-contact-plan.json').read_text())
    for target_index,target in enumerate(plan['targets']):
     entity=target['source']['entityId'];spawn=target['source']['spawnId'];contact=target['contact'];c.move((contact['x'],contact['z']));initial_generation=c.health[entity]['generation']
     bad=c.attack_request(entity,generation=initial_generation+1);outcome=c.attack_exchange(bad);check('wrong_generation_'+str(spawn),outcome['code']!='Committed' and c.health[entity]['hp']==100,code=outcome['code'])
     if target_index==0:
      stale=c.attack_exchange(c.attack_request(entity,mapEpoch=c.position['mapEpoch']-1));check('stale_world_epoch_no_damage',stale['code']!='Committed' and c.health[entity]['hp']==100)
      portal=c.attack_exchange(c.attack_request(entity,entityId=100000201));check('staticobject1087_collision_not_combat_target',portal['code']!='Committed' and c.health[entity]['hp']==100 and c.quest1202['killCount']==0)
     for hit in range(1,5):
      time.sleep(.80);request=c.attack_request(entity)
      outcome=c.attack_exchange(request);check('actual_damage_'+str(spawn)+'_'+str(hit),outcome['code']=='Committed' and c.health[entity]['hp']==100-hit*25,hp=c.health[entity]['hp'],code=outcome['code'])
      if target_index==0 and hit==1:
       replay=c.attack_exchange(request);check('attack_request_replay_no_damage',replay['code']!='Committed' and c.health[entity]['hp']==75)
       rapid=c.attack_exchange(c.attack_request(entity));check('cooldown_no_extra_damage',rapid['code']!='Committed' and c.health[entity]['hp']==75,code=rapid['code'])
     check('committed_death_exact_progress_'+str(target_index+1),c.quest1202['killCount']==target_index+1 and c.quest1202['totalExperience']==70 and c.quest1202['phase']==('Ready' if target_index==2 else 'Active'))
     time.sleep(.80);dead=c.attack_exchange(c.attack_request(entity));check('dead_target_no_duplicate_credit_'+str(spawn),dead['code']!='Committed' and c.quest1202['killCount']==target_index+1)
     if target['source']['respawn']:
      row=c.wait_respawn(entity,initial_generation);check('actual30s_respawn_new_generation_no_extra_credit',row['hp']==100 and c.quest1202['killCount']==target_index+1 and c.quest1202['totalExperience']==70,generation=row['generation'])
    c.move(CONTACTS[13420]);_,state=c.kill(verifier,'Inspect');check('ready3_no_reward_yet',state['phase']=='Ready' and state['killCount']==3 and state['totalExperience']==70 and state['capabilityAction']=='Submit' and len(state['capability'])==64)
    submit_request,state=c.kill(verifier,'Submit',state['capability']);receipt=state.get('rewardReceipt');check('submit_once_durable200_total270',state['code']=='Completed' and state['phase']=='Completed' and state['totalExperience']==270 and receipt is not None and receipt['persistenceAcknowledged'] and receipt['experienceDelta']==200 and receipt['totalExperienceAfter']==270 and receipt['aggregateSha256']==state['aggregateSha256'] and receipt['storeRevision']==state['storeRevision'])
    denied('submit_request_replay_rejected',c.kill_exchange(submit_request));_,state=c.kill(verifier,'Inspect');check('completed_inspect_no_regrant',state['phase']=='Completed' and state['totalExperience']==270 and state['capability']=='')
   if a.phase=='fresh':
    before_receipt=state['rewardReceipt']['receiptSha256'];before_health={i:dict(c.health[i]) for i in (100046423,100013349,100046417)}
    forged=c.attack_request(100046423);forged.update(damage=999999,hpAfter=0,killed=True);c.send(63028,forged)
    disconnected=False
    try:
     for _ in range(64):c.receive()
    except EOFError:disconnected=True
    check('forged_hp_damage_fields_strict_schema_disconnect',disconnected)
    c.close();c=CombatClient(a,log,r);check('normal_reconnect_after_malformed_packet',c.join['accepted'] and len(c.health)==210)
    verifier=c.npc(13420);c.move(CONTACTS[13420]);_,state=c.kill(verifier,'Inspect')
    check('malformed_packet_no_reward_or_health_write',state['phase']=='Completed' and state['totalExperience']==270 and state['rewardReceipt']['receiptSha256']==before_receipt and all(c.health[i]==row for i,row in before_health.items()))
   selected=[c.health[100000000+spawn] for spawn in (46423,13349,46417)];result={'status':'PASS_RAW_TCP_COMBAT1202_'+a.phase.upper()+'_NOT_UI','checks':checks,'phase':a.phase,'finalPhase':state['phase'],'finalExperience':state['totalExperience'],'killCount':state['killCount'],'rewardReceiptSha256':state['rewardReceipt']['receiptSha256'],'combatInstanceId':state['combatInstanceId'],'finalSelectedHealth':selected,'requiresExternalHostRestartReceipt':a.phase=='reopened','elapsedSeconds':round(time.monotonic()-started,3),'hostStarted':False,'engineStarted':False,'bearersPersisted':False}
  except Exception as e:result={'status':'FAIL','checks':checks,'errorType':type(e).__name__,'error':str(e) if isinstance(e,AssertionError) else 'transport_or_input_failure','elapsedSeconds':round(time.monotonic()-started,3),'hostStarted':False,'engineStarted':False,'bearersPersisted':False}
  finally:
   if c:c.close()
 (a.out/'result.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print(json.dumps(result,ensure_ascii=False,indent=2));return result['status']=='FAIL'
if __name__=='__main__':raise SystemExit(main())
