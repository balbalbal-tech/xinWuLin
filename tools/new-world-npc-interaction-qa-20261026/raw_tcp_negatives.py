#!/usr/bin/env python3
"""EXPLICIT root-only negative protocol phase; connects to existing QA proxy, starts no server.
Reads the authorized fresh-run token only in memory. Never prints/writes capability values.
"""
import argparse,hashlib,json,math,socket,struct
from pathlib import Path
class Client:
 def __init__(self,args,source_hash):
  self.sock=socket.create_connection(('127.0.0.1',args.port),timeout=10);self.sock.settimeout(10);self.position=None;self.entities=[];self.portals=[];self.seq=0
  token_path=Path(args.token_file);assert token_path.name=='new-configured-world.access-token' and not token_path.is_symlink() and token_path.stat().st_size<=256
  token=token_path.read_text().strip();self.send(63000,{'version':1,'profile':'new-configured-world-v1','account':'local','characterName':'新侠客','catalogSha256':args.catalog_sha,'accessToken':token,'npcSourceSha256':source_hash})
  op,p=self.receive();assert op==63001;self.join=p
  if not p['accepted']:return
  self.position=p['position']
  while True:
   op,p=self.receive()
   if op==63006:
    self.entities.extend(p['entities']);self.portals.extend(p['portals']);self.send(63007,{'mapEpoch':p['mapEpoch'],'page':p['page']})
   elif op==63003:break
 def send(self,opcode,payload):
  body=json.dumps(payload,ensure_ascii=False,separators=(',',':')).encode();assert len(body)+4<=65535;self.sock.sendall(struct.pack('<HH',len(body)+4,opcode)+body)
 def exact(self,n):
  b=b''
  while len(b)<n:
   part=self.sock.recv(n-len(b))
   if not part:raise EOFError('closed')
   b+=part
  return b
 def receive(self):
  length,op=struct.unpack('<HH',self.exact(4));assert 4<=length<=65535;p=json.loads(self.exact(length-4))
  if op==63003:self.position=p['position']
  return op,p
 def request(self,state,**overrides):
  self.seq+=1;e=state['entity'];p=self.position
  return {'requestId':self.seq,'mapEpoch':p['mapEpoch'],'revision':p['revision'],'clientMapId':p['clientMapId'],'entityId':e['entityId'],'sourceSpawnId':e['sourceId'],'prototypeId':e['prototypeId'],'generation':state['generation'],'menuToken':'','choiceKey':'','page':0,**overrides}
 def exchange(self,op,request):
  self.send(op,request)
  for _ in range(128):
   opcode,p=self.receive()
   if opcode==63010 and p['requestId']==request['requestId']:return opcode,p
   if opcode==63005 and p.get('npcRequestId')==request['requestId']:return opcode,p
  raise AssertionError('response_budget')
 def close(self):self.sock.close()
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--port',type=int,required=True);ap.add_argument('--token-file',required=True);ap.add_argument('--catalog-sha',required=True);ap.add_argument('--source-sha',required=True);a=ap.parse_args();checks=[]
 def record(name,condition,**details):
  checks.append({'name':name,'passed':bool(condition),**details});assert condition,name
 bad=Client(a,'0'*64);record('source_hash_handshake_mismatch',not bad.join['accepted'] and bad.join['code']=='profile_or_access_rejected');bad.close()
 c=Client(a,a.source_sha);record('source_hash_handshake_exact',c.join['accepted'] and c.join['npcSourceSha256']==a.source_sha);record('real_map1_roster',c.position['clientMapId']==1 and any(s['entity']['role']=='Monster' for s in c.entities))
 npc=next(s for s in c.entities if s['entity']['entityId']==100013518);monster=next(s for s in c.entities if s['entity']['role']=='Monster');far=next(s for s in c.entities if s['entity']['role']=='Npc' and math.hypot(s['entity']['x']-c.position['x'],s['entity']['z']-c.position['z'])>3)
 def reject(name,request,expected):
  op,p=c.exchange(63008,request);record(name,op==63005 and p['code']==expected,code=p.get('code'),npcRequestId=p.get('npcRequestId'))
 for name,overrides,code in [('old_epoch',{'mapEpoch':c.position['mapEpoch']-1},'configured_npc_stale_scope'),('old_revision',{'revision':c.position['revision']-1},'configured_npc_stale_scope'),('wrong_generation',{'generation':npc['generation']+1},'configured_npc_target_identity'),('forged_spawn',{'sourceSpawnId':npc['entity']['sourceId']+1},'configured_npc_target_identity'),('spawn_not_prototype',{'prototypeId':npc['entity']['sourceId']},'configured_npc_target_identity'),('unknown_entity',{'entityId':99999999},'configured_npc_target_identity')]:reject(name,c.request(npc,**overrides),code)
 reject('actual_same_map_monster',c.request(monster),'configured_npc_target_identity');reject('actual_same_map_far_npc',c.request(far),'configured_npc_too_far')
 guide=next(p['portal'] if 'portal'in p else p for p in c.portals if (p.get('portal',p)).get('key')=='NEW-guide:1:25');reject('live_guide_not_population_npc',c.request(npc,entityId=guide['spawnId'],sourceSpawnId=guide['spawnId'],prototypeId=guide['prototypeId']),'configured_npc_target_identity')
 req=c.request(npc);op,menu=c.exchange(63008,req);record('real_close_contact_no_choice_menu',op==63010 and menu['entityId']==npc['entity']['entityId'] and menu['choices']==[] and not menu['executionEnabled'])
 op,replay=c.exchange(63008,req);record('request_id_replay',op==63005 and replay['code']=='configured_npc_request_replayed')
 req=c.request(npc,menuToken=menu['menuToken'],choiceKey='quest:1284:publisher');op,fail=c.exchange(63009,req);record('unbound_gap_quest_not_injected',op==63005 and fail['code']=='configured_npc_choice_not_bound')
 req=c.request(npc,menuToken=menu['menuToken']);op,fail=c.exchange(63009,req);record('failed_read_consumes_token',op==63005 and fail['code']=='configured_npc_menu_stale_or_replayed')
 op,menu=c.exchange(63008,c.request(npc));record('fresh_open_after_failed_read',op==63010);old_token=menu['menuToken'];old_epoch=c.position['mapEpoch'];c.close()
 c=Client(a,a.source_sha);npc=next(s for s in c.entities if s['entity']['entityId']==100013518);record('new_connection_epoch',c.position['mapEpoch']>old_epoch)
 op,fail=c.exchange(63009,c.request(npc,menuToken=old_token));record('token_cannot_cross_connection',op==63005 and fail['code']=='configured_npc_menu_stale_or_replayed')
 op,menu=c.exchange(63008,c.request(npc));record('new_owner_can_open',op==63010 and menu['menuToken']!=old_token and not menu['executionEnabled']);c.close()
 print(json.dumps({'status':'PASS_EXPLICIT_RAW_TCP_NEGATIVES_NOT_UI','checks':checks,'taskTransitions':0,'rewardWrites':0,'actualTokensPublished':False,'startsServer':False},ensure_ascii=False,indent=2));return 0
if __name__=='__main__':raise SystemExit(main())
