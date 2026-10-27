#!/usr/bin/env python3
"""Own isolated TCP host only; no engine/9007. Bearers stay memory-only, not logged."""
from pathlib import Path
import json,socket,struct,subprocess,time,signal,hashlib,uuid
W=Path.cwd();T=W/'new-world-all31-combat-host-20261026';run=T/'results'/('tcp-all31-'+time.strftime('%H%M%S'));run.mkdir();save=run/'fresh-save';port=19183
MODE='NEW-all31-source-gated-combat-quest1201-1203-v1';REG='a679db3057e01b1f7927ac59f4712f12bf97bcaab2a77d73c2a124ed528fb990'
CONFIG='b4b755eb287ccedc0b648549fd6ba04abad8878fa23351e1b2d42169fbec64a8';NPC='320e81ce58726da1cf4b718ab3a8e5444aaa072380bfa288cc6ede4c60120b10';POLICY='84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7';GM='NEW-worlddb-quest1203-explicit-guide2-test-v1';GP='NEW-quest1203-guide2-explicit-confirm-v1'
scopes={r['mapId']:r for r in json.loads((W/'new-world-all31-combat-core-20261026/evidence/tests.json').read_text())['mapScopes']};checks=[];sessions=[]
def check(name,ok,**data):
 checks.append(dict(name=name,passed=bool(ok),**data));assert ok,name
class Client:
 def __init__(self):
  self.s=socket.create_connection(('127.0.0.1',port),10);self.s.settimeout(15);self.p=None;self.rows={};self.pages={};self.entities=[];self.seq=0;self.lasthealth=None
  self.send(63000,dict(version=1,profile='new-configured-world-v1',account='local',characterName='new',catalogSha256=CONFIG,accessToken=(save/'all31combat.access-token').read_text().strip(),npcSourceSha256=NPC,questPolicySha256=POLICY,combatMode=MODE,combatRegistrySha256=REG,guideMode=GM,guidePolicyId=GP))
  op,self.join=self.receive();check('join',op==63001 and self.join['accepted']);self.p=self.join['position'];self.entry=dict(self.p);self.drain_entry()
  check('join_instance_subset',self.join['all31CombatInstanceId']==self.lasthealth['combatInstanceId'] and self.join['all31MapSubsetSha256']==self.lasthealth['mapSubsetSha256'])
 def send(self,op,payload):
  b=payload if isinstance(payload,bytes) else json.dumps(payload,separators=(',',':')).encode();self.s.sendall(struct.pack('<HH',len(b)+4,op)+b)
 def exact(self,n):
  b=b''
  while len(b)<n:
   x=self.s.recv(n-len(b));assert x,'connection_closed';b+=x
  return b
 def receive(self):
  size,op=struct.unpack('<HH',self.exact(4));p=json.loads(self.exact(size-4))
  if op==63003:self.p=p['position']
  if op==63006:
   if p['page']==0:self.entities=[]
   self.entities+=p['entities'];self.send(63007,dict(mapEpoch=p['mapEpoch'],page=p['page']))
  if op==63029:
   scope=scopes[p['mapId']];assert p['registrySha256']==REG and p['mapSubsetSha256']==scope['SubsetSha256'] and p['totalRows']==scope['candidates']
   assert p['runtimeMapId']==1_000_000+p['mapId'] and p['pages']==max(1,(p['totalRows']+31)//32) and 0<=p['page']<p['pages']<=30
   key=(p['mapId'],p['mapEpoch'],p['combatInstanceId'],p['combatRevision'],p['snapshotSha256']);parts=self.pages.setdefault(key,{})
   assert p['page'] not in parts;parts[p['page']]=p
   if len(parts)==p['pages']:
    rows=sum([parts[i]['rows'] for i in range(p['pages'])],[]);assert len(rows)==p['totalRows'] and len({x['entityId'] for x in rows})==len(rows)
    whole={k:p[k] for k in ['version','mapId','runtimeMapId','mapEpoch','worldRevision','combatInstanceId','combatRevision','registrySha256','mapSubsetSha256','checkpoint']};whole['rows']=rows
    assert hashlib.sha256(json.dumps(whole,separators=(',',':')).encode()).hexdigest()==p['snapshotSha256']
    self.rows={r['entityId']:r for r in rows};self.lasthealth=p
    if p['mapId'] in (1,2,36,67):
     (run/f'health-map{p["mapId"]}-epoch{p["mapEpoch"]}-rev{p["combatRevision"]}.json').write_text(json.dumps([parts[i] for i in range(p['pages'])],indent=2))
    del self.pages[key]
  if op==63005:raise AssertionError('rejected '+str(p))
  return op,p
 def drain_entry(self):
  for i in range(200):
   op,p=self.receive()
   if op==63003 and self.lasthealth is not None and self.lasthealth['mapEpoch']==self.p['mapEpoch']:return
  raise AssertionError('entry frame budget')
 def move(self,x,z):
  self.send(63002,dict(mapEpoch=self.p['mapEpoch'],revision=self.p['revision'],targetX=x,targetZ=z));start=time.monotonic()
  while time.monotonic()-start<40:
   op,p=self.receive()
   if op==63003 and abs(self.p['x']-x)<1e-4 and abs(self.p['z']-z)<1e-4:return
  raise AssertionError('move timeout')
 def attack(self,entity,**override):
  self.seq+=1;t=self.rows.get(entity,dict(generation=1,targetRevision=1));r=dict(version=1,requestSequence=self.seq,mapId=self.p['clientMapId'],mapEpoch=self.p['mapEpoch'],worldRevision=self.p['revision'],entityId=entity,generation=t['generation'],targetRevision=t['targetRevision'])|override;self.send(63028,r);answer=None
  for i in range(200):
   op,p=self.receive()
   if op==63030 and p['requestSequence']==r['requestSequence']:answer=p
   if answer is not None and op==63003:return answer
  raise AssertionError('attack budget')
 def travel(self,target):
  old=self.p;self.send(63004,dict(mapEpoch=old['mapEpoch'],revision=old['revision'],portalKey=f'NEW-guide:{old["clientMapId"]}:{target}'));self.drain_entry();check('travel_'+str(target),self.p['clientMapId']==target and self.p['mapEpoch']>old['mapEpoch'] and len(self.rows)==scopes[target]['candidates'])
 def guide_read(self):
  self.send(63022,struct.pack('<qqqBBI',991,self.p['mapEpoch'],self.p['revision'],0,0,0)+uuid.UUID(int=0).bytes_le);answer=None
  for i in range(50):
   op,p=self.receive()
   if op==63023:answer=p
   if answer is not None and op==63003:return answer
  raise AssertionError('guide budget')
 def close(self):self.s.close()
args=[str(W/'recovery-20261024/sdk/dotnet'),str(T/'build/server/bin/Release/net8.0/Jianxia2.BusinessHost.dll'),'--configured-world-profile','new-configured-world-v1','--configured-world-navigation','NEW-map168-map170-point-agent-isolated-test-v1','--configured-world-config',str(W/'experimental-road170-profile-integration-20261026/overlay/config/configured-world/maps.NEW168-170.v1.json'),'--configured-world-assets',str(W/'new-world-quest1201-host-20261026/build/client'),'--configured-world-population',str(W/'semantic-integration-20261025/src/config/new-configured-world/population.packed.v1.json'),'--configured-world-npc-source',str(W/'population-task-acceptance-matrix-20261026/runtime-source-v1/npc-readonly-source.v1.json.gz'),'--configured-world-start-map','1','--configured-world-quest-execution','NEW-worlddb-quest1201-execution-v1','--configured-world-quest-policy',str(W/'new-world-quest-execution-source-20261026/config/quest1201-new-policy.v1.json'),'--configured-world-all31-combat',MODE,'--configured-world-all31-registry',str(W/'new-world-all31-combat-registry-20261026/config/registry.v1.json'),'--data-dir',str(save),'--port',str(port)]
prior=None
try:
 for phase in ['fresh','reopened']:
  with (run/f'host-{phase}.log').open('w') as log:
   proc=subprocess.Popen(args,stdout=log,stderr=subprocess.STDOUT);c=None
   try:
    for _ in range(600):
     if proc.poll() is not None:raise RuntimeError((run/f'host-{phase}.log').read_text()[-3000:])
     if 'listening 127.0.0.1:'+str(port) in (run/f'host-{phase}.log').read_text():break
     time.sleep(.1)
    else:raise TimeoutError('host start')
    c=Client()
    if phase=='fresh':
     check('map1_210_not218',len(c.rows)==210)
     plan=json.loads((W/'new-world-quest1203-runtime-qa-20261026/combat-contact-plan.json').read_text())['targets'][0];target=plan['source']['entityId'];contact=plan['contact'];c.move(contact['x'],contact['z'])
     check('wrong_map_reject',c.attack(target,mapId=3)['code']=='Rejected:scope');check('old_epoch_reject',c.attack(target,mapEpoch=c.p['mapEpoch']-1)['code']=='Rejected:scope')
     undead=next(x['entity']['entityId'] for x in c.entities if x['entity']['role']=='Monster' and x['entity']['entityId'] not in c.rows);check('read_only_reject',c.attack(undead)['code']=='Rejected:source_target')
     check('actual_native_hit',c.attack(target)['code']=='Committed' and c.rows[target]['hp']==75);prior=dict(target=target,hp=75,generation=c.rows[target]['generation'],instance=c.lasthealth['combatInstanceId'],connection=c.join['guideConnectionGeneration'])
     c.move(c.entry['x'],c.entry['z'])
     for mapid in scopes:
      if mapid==1:continue
      c.travel(mapid)
      check('cross_map_target_reject_'+str(mapid),c.attack(target)['code']=='Rejected:source_target')
      if mapid==2:
       reply=c.guide_read();check('offmap_guide_read_safe',not reply['accepted'] and reply['receipt'] is None and reply['prompt'] is None)
     c.travel(1);check('return_preserves_hp_instance',c.rows[target]['hp']==75 and c.lasthealth['combatInstanceId']==prior['instance'])
    else:
     check('restart_preserves_hp_instance',c.rows[prior['target']]['hp']==75 and c.rows[prior['target']]['generation']==prior['generation'] and c.lasthealth['combatInstanceId']==prior['instance']);check('restart_connection_advances',c.join['guideConnectionGeneration']>prior['connection'])
   finally:
    if c:c.close()
    if proc.poll() is None:proc.send_signal(signal.SIGTERM)
    try:code=proc.wait(20)
    except subprocess.TimeoutExpired:proc.kill();code=proc.wait()
    sessions.append(dict(phase=phase,pid=proc.pid,exitCode=code))
   check('host_clean_'+phase,code==0)
 (run/'result.json').write_text(json.dumps(dict(status='PASS',checks=checks,sessions=sessions,actualRestart=True,engine=False,port=port),indent=2));print(run)
except Exception:
 (run/'failure.json').write_text(json.dumps(dict(checks=checks,sessions=sessions),indent=2));raise
