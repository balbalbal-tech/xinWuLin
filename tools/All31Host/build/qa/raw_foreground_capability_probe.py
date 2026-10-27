#!/usr/bin/env python3
"""Actual Host-loop background Read/Cancel must preserve foreground capabilities. No listeners."""
import argparse,json,time
from pathlib import Path
from raw_tcp_guide1203 import GuideClient
from quest1201_tcp_primitives import Redactor,CONTACTS,TEXT,TEXT_SHA
Q=Path(__file__).resolve().parent

def main():
 p=argparse.ArgumentParser();p.add_argument('--execute',action='store_true');p.add_argument('--port',type=int,default=19172);p.add_argument('--token-file',type=Path);p.add_argument('--out',type=Path);p.add_argument('--registry-file',type=Path,default=Q.parent/'new-world-authoritative-combat-core-20261026/config/monster1087-registry.v1.json');a=p.parse_args()
 if not a.execute:print(json.dumps({'status':'PREPARED_HOST_LOOP_FOREGROUND_CAPABILITY_PRESERVATION','engineStarted':False,'listenersStarted':False}));return 0
 assert a.out and a.token_file and a.port not in (9007,9008);a.out.mkdir(parents=True,exist_ok=False);checks=[];c=None
 def check(name,okay,**detail):checks.append({'name':name,'passed':bool(okay),**detail});assert okay,name
 def background(label):
  original=dict(c.position)
  for operation in ('Read','Cancel'):
   _,r=c.guide(operation);check(label+'_background_'+operation+'_no_quest_action',r['accepted'] and r['prompt'] is None and r['receipt'] is None and r['view']['phase']=='NotAccepted' and c.position==original)
 try:
  with (a.out/'wire.jsonl').open('w') as log:
   c=GuideClient(a,log,Redactor());publisher,verifier=c.npc(13154),c.npc(13420);c.move(CONTACTS[13154])
   menu=c.readonly_menu(publisher);check('original_NPC_menu_capability_issued',menu['kind']=='Menu' and menu['menuToken'])
   token=menu['menuToken'];background('NPC_menu');c.npc_seq+=1;e=publisher['entity'];pos=c.position;key='quest:1201:publisher';request=dict(requestId=c.npc_seq,mapEpoch=pos['mapEpoch'],revision=pos['revision'],clientMapId=pos['clientMapId'],entityId=e['entityId'],sourceSpawnId=e['sourceId'],prototypeId=e['prototypeId'],generation=publisher['generation'],menuToken=token,choiceKey=key,page=0);c.send(63009,request)
   response=None
   for _ in range(64):
    op,r=c.receive()
    if op==63005:raise AssertionError('NPC_menu_capability_invalidated_by_background')
    if op==63010 and r['requestId']==request['requestId']:response=r;break
   check('original_NPC_menu_token_still_reads_source',response is not None and response['choiceKey']==key and response['executionEnabled'] is False)
   c.inspect(publisher);check('genuine1201_fresh_NotAccepted',c.snapshot['phase']=='NotAccepted' and c.snapshot['experience']==0);cap=c.snapshot['capability']['opaqueToken'];background('1201_Accept');_,r=c.action(publisher,'Accept',cap=cap);check('original1201_Accept_cap_still_commits',r['status']=='Committed' and c.snapshot['phase']=='Active')
   c.move(CONTACTS[13420]);c.inspect(verifier);cap=c.snapshot['capability']['opaqueToken'];background('1201_BeginTalk');_,r=c.action(verifier,'BeginTalk',63013,cap=cap);page=r['page'];check('original1201_BeginTalk_cap_still_issues_source_page',r['status']=='PageIssued' and page['sourceText']==TEXT and page['sourceTextSha256']==TEXT_SHA)
   background('1201_completion_nonce');r=c.exchange(63014,c.fenced(verifier,deliveryId=page['deliveryId'],pageIndex=0,completionNonce=page['completionNonce']));check('original1201_nonce_still_commits_Ready',r['status']=='Committed' and c.snapshot['phase']=='Ready')
   c.inspect(verifier);cap=c.snapshot['capability']['opaqueToken'];background('1201_Submit');_,r=c.action(verifier,'Submit',cap=cap);check('original1201_Submit_cap_still_commits70',r['status']=='Committed' and c.snapshot['phase']=='Completed' and c.snapshot['experience']==70)
   _,r=c.kill(verifier,'Inspect');cap=r['capability'];check('1202_Accept_cap_issued_after_actual1201',r['phase']=='NotAccepted' and r['totalExperience']==70 and r['capabilityAction']=='Accept' and bool(cap));background('1202_Accept');_,r=c.kill(verifier,'Accept',cap);check('original1202_Accept_cap_still_commits',r['code']=='Accepted' and r['phase']=='Active' and r['killCount']==0 and r['totalExperience']==70)
   result={'status':'PASS_ACTUAL_HOST_LOOP_BACKGROUND_PRESERVES_NPC_1201_1202_CAPABILITIES','checks':checks,'totalExperience':70,'guideQuestNotAccepted':True,'combatKills':0,'engineStarted':False,'listenersStarted':False}
 except Exception as e:result={'status':'FAIL','checks':checks,'errorType':type(e).__name__,'error':str(e) if isinstance(e,AssertionError) else 'transport_or_input_failure','engineStarted':False,'listenersStarted':False}
 finally:
  if c:c.close()
 (a.out/'result.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2));return result['status']=='FAIL'
if __name__=='__main__':raise SystemExit(main())
