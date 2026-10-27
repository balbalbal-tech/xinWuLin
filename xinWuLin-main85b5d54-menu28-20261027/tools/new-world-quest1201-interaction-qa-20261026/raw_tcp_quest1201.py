#!/usr/bin/env python3
"""Explicit isolated raw TCP test, NOT UI; connects only to an existing loopback host.
Default prints preparation status; --execute enables bounded requests. Never starts/restarts a host.
Capabilities and condition completion nonces remain memory-only; logs contain HMAC aliases.
"""
from pathlib import Path
import argparse,hashlib,json,math,socket,struct,time
from capability_redaction import Redactor
POLICY='84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7'
SOURCE='320e81ce58726da1cf4b718ab3a8e5444aaa072380bfa288cc6ede4c60120b10'
CONFIG='b4b755eb287ccedc0b648549fd6ba04abad8878fa23351e1b2d42169fbec64a8'
TEXT='[00fc00]PlayerName[-]：师傅，我已准备妥当了。'
TEXT_SHA='9bd866c7a0789892dd5635aba2156b65c4305200498ccab0825627de32042ced'
CONTACTS={13154:(-21.931482315063477,-28.20892333984375),13420:(-25.26776123046875,-26.73748016357422)}
class Client:
 def __init__(self,a,log,redactor,policy=POLICY):
  self.a=a;self.log=log;self.redactor=redactor;self.start=time.monotonic();self.seq=0;self.npc_seq=0;self.position=None;self.entities=[];self.snapshot=None;self.scope=None;self.events=0
  self.sock=socket.create_connection(('127.0.0.1',a.port),timeout=10);self.sock.settimeout(10)
  p=Path(a.token_file).absolute();assert p.name=='quest1201.access-token' and p.stat().st_size<=128 and not any(x.is_symlink() for x in (p,*p.parents)),'fresh_token_path'
  token=p.read_text().strip();assert len(token)==64 and all(c in '0123456789abcdef' for c in token),'token_shape'
  self.send(63000,dict(version=1,profile='new-configured-world-v1',account='local',characterName='新侠客',catalogSha256=CONFIG,accessToken=token,npcSourceSha256=SOURCE,questPolicySha256=policy))
  op,self.join=self.receive();assert op==63001,'expected_join_result'
  if not self.join['accepted']:return
  self.position=self.join['position']
  for _ in range(256):
   op,p=self.receive()
   if op==63006:self.entities.extend(p['entities']);self.send(63007,{'mapEpoch':p['mapEpoch'],'page':p['page']})
   elif op==63003:break
  else:raise AssertionError('roster_budget')
 def record(self,direction,opcode,payload):
  self.events+=1;assert self.events<8192,'wire_frame_budget'
  p=self.redactor.redact(payload)
  if opcode==63006:p={'mapEpoch':p['mapEpoch'],'page':p['page'],'pages':p['pages'],'entities':[{'entityId':s['entity']['entityId'],'sourceId':s['entity']['sourceId'],'prototypeId':s['entity']['prototypeId'],'generation':s['generation'],'role':s['entity']['role']} for s in p['entities']]}
  self.log.write(json.dumps({'seconds':round(time.monotonic()-self.start,6),'direction':direction,'opcode':opcode,'payload':p},ensure_ascii=False)+'\n');self.log.flush()
 def send(self,opcode,payload):
  body=json.dumps(payload,ensure_ascii=False,separators=(',',':')).encode();assert len(body)+4<=65535,'frame_budget';self.record('c2s',opcode,payload);self.sock.sendall(struct.pack('<HH',len(body)+4,opcode)+body)
 def exact(self,n):
  b=b''
  while len(b)<n:
   part=self.sock.recv(n-len(b))
   if not part:raise EOFError('transport_closed')
   b+=part
  return b
 def receive(self):
  size,op=struct.unpack('<HH',self.exact(4));assert 4<=size<=65535,'frame_budget';p=json.loads(self.exact(size-4));self.record('s2c',op,p)
  if op==63003:self.position=p['position']
  return op,p
 def npc(self,spawn):return next(s for s in self.entities if s['entity']['sourceId']==spawn and s['entity']['role']=='Npc')
 def request(self,npc,**extra):
  self.seq+=1;e=npc['entity'];p=self.position
  return dict(version=1,requestId=self.seq,mapEpoch=p['mapEpoch'],worldRevision=p['revision'],clientMapId=p['clientMapId'],entityId=e['entityId'],sourceSpawnId=e['sourceId'],prototypeId=e['prototypeId'],generation=npc['generation'],policySha256=POLICY,questId=1201,expectedQuestRevision=-1,expectedCheckpoint='',action='',capability='',deliveryId='',pageIndex=0,completionNonce='',cancelThroughRequestId=0,**{})|extra
 def exchange(self,op,request):
  self.send(op,request)
  for _ in range(512):
   code,p=self.receive()
   if code==63016 and p['requestId']==request['requestId']:
    if p.get('snapshot') is not None:self.snapshot=p['snapshot'];self.scope=p['scope']
    return p
  raise AssertionError('response_budget')
 def inspect(self,npc):return self.exchange(63011,self.request(npc))
 def fenced(self,npc,**extra):
  assert self.scope is not None,'no_server_scope'
  return self.request(npc,expectedQuestRevision=self.scope['questRevision'],expectedCheckpoint=self.scope['checkpointSha256'],**extra)
 def action(self,npc,name,opcode=63012,cap=None):
  if cap is None:cap=self.snapshot['capability']['opaqueToken']
  req=self.fenced(npc,action=name,capability=cap);return req,self.exchange(opcode,req)
 def move(self,point):
  p=self.position;self.send(63002,dict(mapEpoch=p['mapEpoch'],revision=p['revision'],targetX=point[0],targetZ=point[1]));deadline=time.monotonic()+40
  while time.monotonic()<deadline:
   op,r=self.receive()
   if op==63005:raise AssertionError('authoritative_move_rejected')
   if op==63003 and self.position['revision']>p['revision'] and math.hypot(self.position['x']-point[0],self.position['z']-point[1])<.001:return
  raise AssertionError('move_deadline')
 def readonly_menu(self,npc):
  self.npc_seq+=1;e=npc['entity'];p=self.position;req=dict(requestId=self.npc_seq,mapEpoch=p['mapEpoch'],revision=p['revision'],clientMapId=p['clientMapId'],entityId=e['entityId'],sourceSpawnId=e['sourceId'],prototypeId=e['prototypeId'],generation=npc['generation'],menuToken='',choiceKey='',page=0);self.send(63008,req)
  for _ in range(64):
   op,r=self.receive()
   if op==63010 and r['requestId']==self.npc_seq:return r
  raise AssertionError('readonly_menu_missing')
 def close(self):self.sock.close()
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--execute',action='store_true');ap.add_argument('--phase',choices=['fresh','reopened'],default='fresh');ap.add_argument('--port',type=int,default=19172);ap.add_argument('--token-file');ap.add_argument('--out',type=Path);a=ap.parse_args()
 if not a.execute:print(json.dumps({'status':'PREPARED_NOT_RUN','protocolFrozen':False,'phase':a.phase,'port':a.port,'startsHost':False,'startsEngine':False}));return 0
 assert a.token_file and a.out and a.port not in (9007,9008) and 1024<=a.port<=65535,'explicit_isolated_endpoint_required'
 a.out.mkdir(parents=True,exist_ok=False);checks=[];r=Redactor();c=None
 def check(name,ok,**detail):checks.append(dict(name=name,passed=bool(ok),**detail));assert ok,name
 def rejected(name,response):check(name,response['status']=='Rejected',code=response['code'])
 with (a.out/'wire.jsonl').open('w') as log:
  try:
   if a.phase=='fresh':
    bad=Client(a,log,r,'0'*64);check('policy_handshake_mismatch',not bad.join['accepted']);bad.close()
   c=Client(a,log,r);check('exact_dual_source_policy_join',c.join['accepted'] and c.join['questPolicySha256']==POLICY and c.join['npcSourceSha256']==SOURCE);check('map1_real_population',c.position['clientMapId']==1)
   publisher=c.npc(13154);verifier=c.npc(13420)
   if a.phase=='reopened':
    c.move(CONTACTS[13420]);s=c.inspect(verifier);check('reopened_completed_xp70',s['status']=='Snapshot' and c.snapshot['phase']=='Completed' and c.snapshot['experience']==70 and c.snapshot['capability'] is None)
    rejected('completed_cannot_submit_again',c.action(verifier,'Submit',cap='0'*64)[1]);s=c.inspect(verifier);check('reopened_no_reward_replay',c.snapshot['experience']==70 and c.snapshot['phase']=='Completed')
   else:
    rejected('entry_far_publisher_rejected',c.inspect(publisher));c.move(CONTACTS[13154]);s=c.inspect(publisher);check('fresh_inspect_no_quest_or_xp_write',s['status']=='Snapshot' and c.snapshot['phase']=='NotAccepted' and c.snapshot['experience']==0 and c.scope['questRevision']==0)
    for name,override in [('wrong_generation',{'generation':publisher['generation']+1}),('spawn_not_prototype',{'prototypeId':13154}),('old_epoch',{'mapEpoch':c.position['mapEpoch']-1}),('wrong_quest',{'questId':1202})]:rejected(name,c.exchange(63011,c.request(publisher,**override)))
    menu=c.readonly_menu(publisher);c.inspect(publisher);rejected('readonly_token_not_execution_capability',c.action(publisher,'Accept',cap=menu['menuToken'])[1]);rejected('failed_capability_attempt_consumed',c.action(publisher,'Accept',cap=menu['menuToken'])[1])
    c.inspect(publisher);c.move(CONTACTS[13154]);rejected('actual_move_invalidates_action_capability',c.action(publisher,'Accept')[1]);c.inspect(publisher)
    accept_request,accepted=c.action(publisher,'Accept');check('accept_durable_active_no_reward',accepted['status']=='Committed' and c.snapshot['phase']=='Active' and c.snapshot['experience']==0 and c.snapshot['receipt']['persistenceAcknowledged'] and c.snapshot['receipt']['action']=='Accept')
    rejected('accept_request_replay',c.exchange(63012,accept_request));c.move(CONTACTS[13420]);c.inspect(verifier);begin_request,page=c.action(verifier,'BeginTalk',63013)
    check('actual_pinned_condition_page',page['status']=='PageIssued' and page['page']['sourceGroupId']==1201200 and page['page']['sourceDialogueId']==1201200 and page['page']['pageIndex']==0 and page['page']['pageCount']==1 and page['page']['sourceText']==TEXT and page['page']['sourceTextSha256']==TEXT_SHA and hashlib.sha256(TEXT.encode()).hexdigest()==TEXT_SHA)
    delivery=page['page'];wrong_nonce=('A' if delivery['completionNonce'][0]!='A' else 'B')+delivery['completionNonce'][1:]
    rejected('wrong_completion_nonce',c.exchange(63014,c.fenced(verifier,deliveryId=delivery['deliveryId'],pageIndex=0,completionNonce=wrong_nonce)))
    cancelled=c.exchange(63015,c.request(verifier,cancelThroughRequestId=begin_request['requestId']));check('cancel_after_wrong_nonce',cancelled['status']=='Cancelled')
    rejected('cancel_retires_real_nonce',c.exchange(63014,c.fenced(verifier,deliveryId=delivery['deliveryId'],pageIndex=0,completionNonce=delivery['completionNonce'])))
    c.inspect(verifier);check('cancel_never_advances_condition',c.snapshot['phase']=='Active' and c.snapshot['conditionProgress']==0 and c.snapshot['experience']==0)
    _,page=c.action(verifier,'BeginTalk',63013);delivery=page['page'];ack=c.fenced(verifier,deliveryId=delivery['deliveryId'],pageIndex=0,completionNonce=delivery['completionNonce']);ready=c.exchange(63014,ack)
    check('actual_page_ack_durable_ready',ready['status']=='Committed' and c.snapshot['phase']=='Ready' and c.snapshot['conditionProgress']==1 and c.snapshot['experience']==0 and c.snapshot['receipt']['persistenceAcknowledged'] and c.snapshot['receipt']['action']=='Talk')
    rejected('ack_request_replay',c.exchange(63014,ack));c.inspect(verifier);submit_request,completed=c.action(verifier,'Submit')
    check('submit_exactly_once_durable_xp70',completed['status']=='Committed' and c.snapshot['phase']=='Completed' and c.snapshot['experience']==70 and c.snapshot['receipt']['experienceDelta']==70 and c.snapshot['receipt']['experienceAfter']==70 and c.snapshot['receipt']['persistenceAcknowledged'])
    rejected('submit_request_replay',c.exchange(63012,submit_request));c.inspect(verifier);check('completed_inspect_no_regrant',c.snapshot['phase']=='Completed' and c.snapshot['experience']==70 and c.snapshot['capability'] is None)
   result={'status':'PASS_RAW_TCP_'+a.phase.upper()+'_NOT_UI','checks':checks,'phase':a.phase,'policySha256':POLICY,'sourceSha256':SOURCE,'finalPhase':c.snapshot['phase'],'finalExperience':c.snapshot['experience'],'requiresExternalHostRestartReceipt':a.phase=='reopened','capabilitiesAndNoncePublished':False,'hostStarted':False,'engineStarted':False}
  except Exception as e:result={'status':'FAIL','checks':checks,'errorType':type(e).__name__,'error':str(e) if isinstance(e,AssertionError) else 'transport_or_input_failure','capabilitiesAndNoncePublished':False,'hostStarted':False,'engineStarted':False}
  finally:
   if c:c.close()
 (a.out/'result.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print(json.dumps(result,ensure_ascii=False,indent=2));return result['status']=='FAIL'
if __name__=='__main__':raise SystemExit(main())
