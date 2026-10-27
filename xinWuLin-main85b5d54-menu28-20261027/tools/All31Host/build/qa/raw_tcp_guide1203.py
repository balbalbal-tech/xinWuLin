#!/usr/bin/env python3
"""Bounded raw TCP only. Explicit NEW replacement; never starts Host/engine/listener."""
import argparse,json,struct,subprocess,sys,time,uuid
from pathlib import Path
from raw_tcp_combat1202 import CombatClient
from quest1201_tcp_primitives import Redactor,CONTACTS
from guide_codec import MODE,POLICY,SOURCE,ZERO,encode
from audit_protocol_secrets import audit
Q=Path(__file__).resolve().parent;ROOT=Path('/workspace/scratch/82170c2f696a')
class GuideClient(CombatClient):
 def __init__(self,*args,**kwargs):self.guide_seq=0;super().__init__(*args,**kwargs)
 def guide_request(self,operation,action='Accept',token=ZERO,**changes):
  self.guide_seq+=1;p=self.position
  return dict(requestId=self.guide_seq,mapEpoch=p['mapEpoch'],worldRevision=p['revision'],operation=operation,action=action,targetEntityId=0 if operation in ('Read','Cancel') else {'Accept':100013420,'Explore':0,'Submit':100013548}[action],token=token)|changes
 def guide_exchange(self,request):
  body=encode(request);assert len(body)==46;self.record('c2s',63022,request);self.sock.sendall(struct.pack('<HH',50,63022)+body);result=None
  for _ in range(512):
   op,p=self.receive()
   if op==63023 and p['requestId']==request['requestId']:
    assert p['version']==1 and p['mode']==MODE and p['policyId']==POLICY and p['sourceQuestRowSha256']==SOURCE and p['mapId']==p['mapType']==1,'guide_reply_policy_source'
    assert p['serverConnectionGeneration']==self.join['guideConnectionGeneration'] and p['mapEpoch']==self.position['mapEpoch'],'guide_reply_connection_scope'
    if p['accepted'] and request['targetEntityId']:
     npc=p['sourceNpc'];spawn=13420 if request['action']=='Accept' else 13548;expected=self.npc(spawn);e=expected['entity']
     assert npc['entityId']==request['targetEntityId']==e['entityId'] and npc['spawnId']==spawn and npc['prototypeId']==e['prototypeId'] and npc['sourceRecordSha256']==e['sourceRecordSha256'] and npc['generation']==expected['generation'] and npc['alive'] and npc['role']=='Npc' and npc['sourceTable']=='creature_spawn','guide_actual_source_npc'
    prompt=p.get('prompt')
    if prompt:
     assert p['accepted'] and p['code']=='prompt' and prompt['action']==request['action'] and prompt['targetEntityId']==request['targetEntityId'] and prompt['expiresAfterMilliseconds']==10000,'guide_prompt_scoped10s'
     assert prompt['serverConnectionGeneration']==self.join['guideConnectionGeneration'] and prompt['mapEpoch']==request['mapEpoch'] and prompt['worldRevision']==request['worldRevision'],'guide_prompt_world_fence'
     assert '临时NEW' in prompt['notice'] and '确认' in prompt['buttonText'],'explicit_NEW_notice_and_confirmation_button'
     if request['action']=='Explore':assert prompt['sourceTargetId']==2 and prompt['sourceTargetSha256']=='8f7197ba348f5c177b03ab9de23fe63352c2b8759747f6368c93d24462313682' and prompt['hashDomain']=='CanonicalDecodedLandmarkRowSha256' and p['sourceNpc'] is None and '尚未恢复原版剧情或战斗' in prompt['notice'] and '到达、打开窗口不算完成' in prompt['notice'],'guide2_landmark_not_npc_or_original_story'
    result=p
   if result is not None and op==63003:return result
  raise AssertionError('guide_response_budget')
 def guide(self,operation,action='Accept',token=ZERO,**changes):
  req=self.guide_request(operation,action,token,**changes);return req,self.guide_exchange(req)
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--execute',action='store_true');ap.add_argument('--phase',choices=['fresh','reopened'],default='fresh');ap.add_argument('--port',type=int,default=19172);ap.add_argument('--token-file',type=Path);ap.add_argument('--out',type=Path);ap.add_argument('--expect-fresh',type=Path);ap.add_argument('--registry-file',type=Path,default=ROOT/'new-world-authoritative-combat-core-20261026/config/monster1087-registry.v1.json');ap.add_argument('--protocol-file',type=Path,default=ROOT/'new-world-quest1203-host-20261026/overlay/shared/New_ConfiguredGuide1203Protocol.cs');a=ap.parse_args();proof=audit(a.protocol_file)
 if not a.execute:print(json.dumps({'status':'PREPARED_RAW_GUIDE1203_NOT_EXECUTED','protocolSha256':proof['sourceSha256'],'binaryActionBytes':46,'mode':MODE,'engineStarted':False,'listenersStarted':False},indent=2));return 0
 assert a.out and a.token_file and a.port not in (9007,9008) and 1024<=a.port<=65535,'explicit_endpoint_required';a.out.mkdir(parents=True,exist_ok=False);started=time.monotonic();checks=[];c=None
 def check(name,value,**detail):checks.append({'name':name,'passed':bool(value),**detail});assert value,name
 def state(phase,xp):
  _,r=c.guide('Read');check('read_'+phase+'_xp'+str(xp),r['accepted'] and r['code']=='state' and r['view']['phase']==phase and r['view']['totalExperience']==xp and r['receipt'] is None and r['prompt'] is None);return r
 def denied(name,r):check(name,not r['accepted'] and r['receipt'] is None and r['prompt'] is None,code=r['code'])
 result=None
 try:
  if a.phase=='fresh':
   cmd=[sys.executable,'-B',str(Q/'raw_tcp_combat1202.py'),'--execute','--phase','fresh','--port',str(a.port),'--token-file',str(a.token_file),'--out',str(a.out/'actual-prerequisite1201-1202'),'--registry-file',str(a.registry_file)]
   with (a.out/'prerequisite.stdout').open('w') as log:p=subprocess.run(cmd,stdout=log,stderr=subprocess.STDOUT,timeout=180)
   check('actual_fresh1201_and1202_not_seeded',p.returncode==0)
   prior=json.loads((a.out/'actual-prerequisite1201-1202/result.json').read_text());check('actual_prerequisite_completed270',prior['status']=='PASS_RAW_TCP_COMBAT1202_FRESH_NOT_UI' and prior['finalExperience']==270)
  with (a.out/'wire.jsonl').open('w') as log:
   redactor=Redactor();c=GuideClient(a,log,redactor);check('authenticated_NEW_guide_profile',c.join['accepted'] and c.join['guideMode']==MODE and c.join['guidePolicyId']==POLICY)
   if a.phase=='reopened':
    assert a.expect_fresh;prior=json.loads(a.expect_fresh.read_text());assert prior['status']=='PASS_RAW_TCP_GUIDE1203_FRESH_NOT_UI'
    r=state('Completed',920);check('same_persisted_submission_and_quest_instance',r['view']['submissionEvent']==prior['submissionEvent'] and r['view']['explorationEvent']==prior['explorationEvent'] and r['view']['questInstance']==prior['questInstance'])
    check('actual_new_connection_generation',c.join['guideConnectionGeneration']>prior['serverConnectionGeneration'])
    _,bad=c.guide('Open','Submit');denied('reopened_completed_no_new_submit_prompt',bad);_,bad=c.guide('Confirm','Submit',str(uuid.UUID(int=1)));denied('reopened_no_bearer_no_duplicate_reward',bad);r=state('Completed',920)
   else:
    r=state('NotAccepted',270);c.move(CONTACTS[13420]);_,opened=c.guide('Open','Accept');check('OpenAccept_not_accepted_yet',opened['accepted'] and opened['view']['phase']=='NotAccepted' and opened['view']['totalExperience']==270 and opened['receipt'] is None)
    old=opened['prompt']['token'];c.guide('Cancel');_,bad=c.guide('Confirm','Accept',old);denied('cancelled_accept_capability_rejected',bad);state('NotAccepted',270)
    _,opened=c.guide('Open','Accept');_,accepted=c.guide('Confirm','Accept',opened['prompt']['token']);check('explicit_accept_committed_active_no_reward',accepted['accepted'] and accepted['code']=='committed' and accepted['view']['phase']=='Active' and accepted['view']['totalExperience']==270 and accepted['receipt']['persistenceAcknowledged'] and accepted['receipt']['experienceDelta']==0)
    plan=json.loads((Q/'native-contact-plan.json').read_text());point=plan['routes'][0]['contact'];c.move((point['x'],point['z']));r=state('Active',270);check('arrival_is_not_exploration',r['view']['explorationEvent'] is None)
    _,opened=c.guide('Open','Explore');check('OpenPrompt_is_not_exploration',opened['accepted'] and opened['view']['phase']=='Active' and opened['view']['explorationEvent'] is None and opened['receipt'] is None);old=opened['prompt']['token'];state('Active',270)
    _,cancel=c.guide('Cancel');check('cancel_only_retires_capability',cancel['accepted'] and cancel['code']=='cancelled' and cancel['view']['phase']=='Active');_,bad=c.guide('Confirm','Explore',old);denied('cancelled_exploration_token_rejected',bad);state('Active',270)
    _,opened=c.guide('Open','Explore');old=opened['prompt']['token'];time.sleep(10.25);_,bad=c.guide('Confirm','Explore',old);denied('expired10s_exploration_token_rejected',bad);state('Active',270)
    _,opened=c.guide('Open','Explore');old=opened['prompt']['token'];generation=c.join['guideConnectionGeneration'];c.close();c=GuideClient(a,log,redactor);check('actual_reconnect_new_connection_generation',c.join['guideConnectionGeneration']>generation);_,bad=c.guide('Confirm','Explore',old);denied('reconnect_old_capability_rejected',bad);state('Active',270)
    _,opened=c.guide('Open','Explore');explore_request,r=c.guide('Confirm','Explore',opened['prompt']['token']);check('explicit_confirm_only_ready_no_reward',r['accepted'] and r['code']=='committed' and r['view']['phase']=='Ready' and r['view']['totalExperience']==270 and r['view']['explorationEvent'] is not None and r['receipt']['persistenceAcknowledged'] and r['receipt']['experienceDelta']==0);denied('exploration_request_replay_rejected',c.guide_exchange(explore_request))
    point=plan['routes'][1]['contact'];c.move((point['x'],point['z']));state('Ready',270);_,opened=c.guide('Open','Submit');check('submit_prompt_not_reward',opened['accepted'] and opened['view']['phase']=='Ready' and opened['view']['totalExperience']==270 and opened['receipt'] is None);old=opened['prompt']['token'];c.guide('Cancel');_,bad=c.guide('Confirm','Submit',old);denied('cancelled_submit_token_rejected',bad);state('Ready',270)
    _,opened=c.guide('Open','Submit');submit_request,r=c.guide('Confirm','Submit',opened['prompt']['token']);receipt=r['receipt'];check('explicit650_receipt_total920_once',r['accepted'] and r['code']=='committed' and r['view']['phase']=='Completed' and r['view']['totalExperience']==920 and receipt['persistenceAcknowledged'] and receipt['action']=='Submit' and receipt['experienceDelta']==650 and receipt['totalExperienceAfter']==920 and receipt['aggregateSha256']==r['view']['aggregateSha256'] and receipt['storeRevision']==r['view']['storeRevision'] and receipt['eventId']==r['view']['submissionEvent']);denied('submit_request_replay_rejected',c.guide_exchange(submit_request));r=state('Completed',920)
   result={'status':'PASS_RAW_TCP_GUIDE1203_'+a.phase.upper()+'_NOT_UI','checks':checks,'totalExperience':r['view']['totalExperience'],'questInstance':r['view']['questInstance'],'explorationEvent':r['view']['explorationEvent'],'submissionEvent':r['view']['submissionEvent'],'serverConnectionGeneration':c.join['guideConnectionGeneration'],'elapsedSeconds':round(time.monotonic()-started,3),'engineStarted':False,'listenersStarted':False,'bearersPersisted':False,'originalEscortOrCombatRecovered':False}
 except Exception as e:result={'status':'FAIL','checks':checks,'errorType':type(e).__name__,'error':str(e) if isinstance(e,AssertionError) else 'transport_or_input_failure','engineStarted':False,'listenersStarted':False}
 finally:
  if c:c.close()
 (a.out/'result.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print(json.dumps(result,ensure_ascii=False,indent=2));return result['status']=='FAIL'
if __name__=='__main__':raise SystemExit(main())
