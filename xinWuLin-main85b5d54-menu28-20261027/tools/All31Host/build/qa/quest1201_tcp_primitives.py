#!/usr/bin/env python3
"""Explicit isolated raw TCP test, NOT UI; connects only to an existing loopback host.
Default prints preparation status; --execute enables bounded requests. Never starts/restarts a host.
Capabilities and condition completion nonces remain memory-only; logs contain HMAC aliases.
"""
from pathlib import Path
import argparse,hashlib,json,math,socket,struct,time
from capability_redaction import Redactor,assert_redacted
from health_evidence import HealthEvidence
POLICY='84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7'
SOURCE='320e81ce58726da1cf4b718ab3a8e5444aaa072380bfa288cc6ede4c60120b10'
CONFIG='b4b755eb287ccedc0b648549fd6ba04abad8878fa23351e1b2d42169fbec64a8'
TEXT='[00fc00]PlayerName[-]：师傅，我已准备妥当了。'
TEXT_SHA='9bd866c7a0789892dd5635aba2156b65c4305200498ccab0825627de32042ced'
MODE='NEW-all31-source-gated-combat-quest1201-1203-v1'
GUIDE_MODE='NEW-worlddb-quest1203-explicit-guide2-test-v1'
GUIDE_POLICY='NEW-quest1203-guide2-explicit-confirm-v1'
REGISTRY='a679db3057e01b1f7927ac59f4712f12bf97bcaab2a77d73c2a124ed528fb990'
CONTACTS={13154:(-21.931482315063477,-28.20892333984375),13420:(-26.689899444580078,-27.904599380493163)}
class Client:
 def __init__(self,a,log,redactor,policy=POLICY):
  self.a=a;self.log=log;self.redactor=redactor;self.start=time.monotonic();self.seq=0;self.npc_seq=0;self.position=None;self.entities=[];self.snapshot=None;self.scope=None;self.events=0
  a._connection_counter=getattr(a,'_connection_counter',0)+1;self.session=a._connection_counter
  a._audit_start=getattr(a,'_audit_start',self.start);self.start=a._audit_start
  self.health_view=None;self.health={};self.quest1202=None;self.attack_seq=0;self.kill_seq=0
  registry=Path(a.registry_file);data=registry.read_bytes();assert hashlib.sha256(data).hexdigest()==REGISTRY,'registry_pin';self.target_ids=[r['entityId'] for r in json.loads(data)['monsters'] if r['mapId']==1 and r['sourceJoinCombat'] and not r['sourceUndead']]
  self.sock=socket.create_connection(('127.0.0.1',a.port),timeout=10);self.sock.settimeout(10)
  p=Path(a.token_file).absolute();assert p.name=='all31combat.access-token' and p.stat().st_size<=128 and not any(x.is_symlink() for x in (p,*p.parents)),'fresh_token_path'
  token=p.read_text().strip();assert len(token)==64 and all(c in '0123456789abcdef' for c in token),'token_shape'
  self.send(63000,dict(version=1,profile='new-configured-world-v1',account='local',characterName='新侠客',catalogSha256=CONFIG,accessToken=token,npcSourceSha256=SOURCE,questPolicySha256=policy,combatMode=MODE,combatRegistrySha256=REGISTRY,guideMode=GUIDE_MODE,guidePolicyId=GUIDE_POLICY))
  op,self.join=self.receive();assert op==63001,'expected_join_result'
  if not self.join['accepted']:return
  assert self.join['guideMode']==GUIDE_MODE and self.join['guidePolicyId']==GUIDE_POLICY and self.join['guideConnectionGeneration']>0,'guide_profile_join'
  self.position=self.join['position']
  for _ in range(256):
   op,p=self.receive()
   if op==63006:self.entities.extend(p['entities']);self.send(63007,{'mapEpoch':p['mapEpoch'],'page':p['page']})
   elif op==63003:break
  else:raise AssertionError('roster_budget')
 def record(self,direction,opcode,payload):
  self.events+=1;assert self.events<8192,'wire_frame_budget'
  p=self.redactor.redact(payload)
  assert_redacted(p)
  if opcode==63006:p={'mapEpoch':p['mapEpoch'],'page':p['page'],'pages':p['pages'],'entities':[{'entityId':s['entity']['entityId'],'sourceId':s['entity']['sourceId'],'prototypeId':s['entity']['prototypeId'],'generation':s['generation'],'role':s['entity']['role']} for s in p['entities']]}
  self.log.write(json.dumps({'seconds':round(time.monotonic()-self.start,6),'session':self.session,'direction':direction,'opcode':opcode,'payload':p},ensure_ascii=False)+'\n');self.log.flush()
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
  if op==63029:
   if self.health_view is None:self.health_view=HealthEvidence(self.target_ids,p['combatInstanceId'],p['mapEpoch'],REGISTRY)
   if self.health_view.accept(p):self.health={r['entityId']:r for r in self.health_view.rows}
  if op==63021:self.quest1202=p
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
