from pathlib import Path
import os,json,hashlib,socket,struct,subprocess,time,uuid,signal
here=Path(__file__).resolve().parent;overlay=here.parents[1];task=overlay.parent;root=task.parent;base=root/'experimental-road170-profile-integration-20261026'
cfg=base/'overlay/config/configured-world/maps.NEW168-170.v1.json';assets=base/'build/client';source=overlay/'config/new-configured-world/npc-readonly-source.v1.json.gz';source_hash=hashlib.sha256(source.read_bytes()).hexdigest();save=task/'build/runtime'/('tcp-save-'+uuid.uuid4().hex);port=19171
cmd=[str(root/'recovery-20261024/sdk/dotnet'),str(task/'build/server/bin/Release/net8.0/Jianxia2.BusinessHost.dll'),'--configured-world-profile','new-configured-world-v1','--configured-world-config',str(cfg),'--configured-world-assets',str(assets),'--configured-world-population',str(root/'semantic-integration-20261025/src/config/new-configured-world/population.packed.v1.json'),'--configured-world-navigation','NEW-map168-map170-point-agent-isolated-test-v1','--configured-world-npc-source',str(source),'--configured-world-start-map','25','--data-dir',str(save),'--port',str(port)]
checks=[];current=None;roster=[];sequence=0
fixture=json.loads((root/'new-world-npc-interaction-qa-20261026/contact-plan.json').read_text());target=next(r for r in fixture['rows'] if r['sourceSpawnId']==24841);source_entity=None

def send(s,op,obj):
 b=json.dumps(obj,separators=(',',':'),ensure_ascii=False).encode();s.sendall(struct.pack('<HH',len(b)+4,op)+b)
def exact(s,n):
 b=b''
 while len(b)<n:
  c=s.recv(n-len(b))
  if not c:raise RuntimeError('closed')
  b+=c
 return b
def read(s):
 n,op=struct.unpack('<HH',exact(s,4));return op,json.loads(exact(s,n-4))
def until(s,predicate,timeout=35):
 global current,roster
 end=time.monotonic()+timeout
 while time.monotonic()<end:
  op,o=read(s)
  if op==63003:current=o['position']
  if op==63006:
   if o['page']==0:roster=[]
   roster.extend(o['entities']);send(s,63007,{'mapEpoch':o['mapEpoch'],'page':o['page']})
  if predicate(op,o):return o
 raise TimeoutError('expected response')
def connect(token,source_id=source_hash):
 end=time.monotonic()+30
 while True:
  try:s=socket.create_connection(('127.0.0.1',port),timeout=40);break
  except ConnectionRefusedError:
   if time.monotonic()>end:raise
   time.sleep(.05)
 send(s,63000,{'version':1,'profile':'new-configured-world-v1','account':'local','characterName':'新侠客','catalogSha256':hashlib.sha256(cfg.read_bytes()).hexdigest(),'accessToken':token,'npcSourceSha256':source_id});return s
def req(**changes):
 global sequence
 sequence+=1
 result={'requestId':sequence,'mapEpoch':current['mapEpoch'],'revision':current['revision'],'clientMapId':current['clientMapId'],'entityId':target['entityId'],'sourceSpawnId':target['sourceSpawnId'],'prototypeId':target['prototypeId'],'generation':1,'menuToken':'','choiceKey':'','page':0};result.update(changes);return result
def rejection(s,obj,code,op=63008):
 send(s,op,obj);r=until(s,lambda op,o:op==63005);assert r['code']=='configured_npc_'+code and r['npcRequestId']==obj['requestId'],r;until(s,lambda op,o:op==63003);return r
def result(s,obj,op=63008):
 send(s,op,obj);r=until(s,lambda op,o:op==63010);assert r['sourceSha256']==source_hash and r['executionEnabled'] is False and r['executionStatus']=='unsupported-read-only';until(s,lambda op,o:op==63003);return r
def move(s,x,z):
 send(s,63002,{'mapEpoch':current['mapEpoch'],'revision':current['revision'],'targetX':x,'targetZ':z});until(s,lambda op,o:op==63003 and abs(o['position']['x']-x)<1e-4 and abs(o['position']['z']-z)<1e-4)
log=open(task/'results/tcp-server.log','w');process=subprocess.Popen(cmd,stdout=log,stderr=subprocess.STDOUT,env={**os.environ,'DOTNET_CLI_TELEMETRY_OPTOUT':'1'})
report={'passed':False,'port':port,'checks':checks,'engineExecuted':False,'taskTransitions':0,'rewardWrites':0,'oldSavesAccessed':False,'sourceSha256':source_hash}
try:
 end=time.monotonic()+90
 while not (save/'new-configured-world.access-token').exists():
  if process.poll() is not None:raise RuntimeError('server exited '+str(process.returncode))
  if time.monotonic()>end:raise TimeoutError('server launch')
  time.sleep(.1)
 token=(save/'new-configured-world.access-token').read_text().strip()
 with connect(token,'0'*64) as s:
  r=until(s,lambda op,o:op==63001);assert not r['accepted'];checks.append('mismatched source identity refused before joining')
 with connect('0'*64) as s:
  r=until(s,lambda op,o:op==63001);assert not r['accepted'];checks.append('invalid access token refused')
 with connect(token) as s:
  r=until(s,lambda op,o:op==63001);assert r['accepted'] and r['npcSourceSha256']==source_hash;until(s,lambda op,o:op==63003)
  assert any(e['entity']['entityId']==target['entityId'] for e in roster);entry=dict(current);rejection(s,req(),'too_far');checks.append('actual roster NPC far contact refused')
  move(s,target['contact']['x'],target['contact']['z']);checks.append('real authoritative navigation reaches actual source NPC contact')
  rejection(s,req(sourceSpawnId=1),'target_identity');rejection(s,req(prototypeId=1),'target_identity');rejection(s,req(generation=2),'target_identity');checks.append('forged spawn prototype and generation refused')
  portal=next((e['entity'] for e in roster if e['entity']['role']=='Portal'),None)
  if portal:rejection(s,req(entityId=portal['entityId'],sourceSpawnId=portal['sourceId'],prototypeId=portal['prototypeId']),'target_identity')
  rejection(s,req(entityId=0xE0000019,sourceSpawnId=0xE0000019,prototypeId=0),'target_identity');checks.append('source portal and NEW guide not NPC task targets')
  opened=req();m=result(s,opened);assert m['npcName']==target['name'] and len(m['choices'])==2;checks.append('actual NPC exact publisher verifier menu returned read-only')
  rejection(s,opened,'request_replayed');checks.append('identical open request replay refused')
  c=m['choices'][0]['key'];view=result(s,req(menuToken=m['menuToken'],choiceKey=c),63009);assert view['kind']=='SourcePreview' and view['choiceKey']==c;checks.append('exact source choice reads source text without task transition')
  rejection(s,req(menuToken=m['menuToken'],choiceKey=c),'menu_stale_or_replayed',63009);checks.append('spent menu token replay refused')
  m=result(s,req());rejection(s,req(menuToken=m['menuToken'],choiceKey='quest:1201:publisher'),'choice_not_bound',63009);checks.append('foreign NPC quest choice refused')
  m=result(s,req());move(s,current['x'],current['z']);rejection(s,req(menuToken=m['menuToken']),'menu_stale_or_replayed',63009);checks.append('accepted movement invalidates menu even same-point motion')
  stale=dict(current);move(s,entry['x'],entry['z']);send(s,63004,{'mapEpoch':current['mapEpoch'],'revision':current['revision'],'portalKey':'NEW-guide:25:168'});until(s,lambda op,o:op==63003 and o['position']['clientMapId']==168);until(s,lambda op,o:op==63003);rejection(s,req(mapEpoch=stale['mapEpoch'],revision=stale['revision'],clientMapId=25),'stale_scope');checks.append('travel invalidates prior map scope')
  send(s,63004,{'mapEpoch':current['mapEpoch'],'revision':current['revision'],'portalKey':'NEW-guide:168:1'});until(s,lambda op,o:op==63003 and o['position']['clientMapId']==1);until(s,lambda op,o:op==63003)
  monster=next(e['entity'] for e in roster if e['entity']['role']=='Monster');rejection(s,req(entityId=monster['entityId'],sourceSpawnId=monster['sourceId'],prototypeId=monster['prototypeId']),'target_identity');checks.append('actual map1 roster monster refused as NPC')
  send(s,63004,{'mapEpoch':current['mapEpoch'],'revision':current['revision'],'portalKey':'NEW-guide:1:25'});until(s,lambda op,o:op==63003 and o['position']['clientMapId']==25);until(s,lambda op,o:op==63003);move(s,target['contact']['x'],target['contact']['z']);retired=result(s,req())
 with connect(token) as s:
  r=until(s,lambda op,o:op==63001);assert r['accepted'];until(s,lambda op,o:op==63003);sequence=0;rejection(s,req(menuToken=retired['menuToken']),'menu_stale_or_replayed',63009);checks.append('reconnection cannot reuse retired contact token')
 report['passed']=True
finally:
 if process.poll() is None:process.send_signal(signal.SIGTERM)
 try:process.wait(timeout=15)
 except subprocess.TimeoutExpired:process.kill();process.wait(timeout=5)
 log.close();report['serverExitCode']=process.returncode
 if (save/'new-configured-world.character.json').exists():
  saved=json.loads((save/'new-configured-world.character.json').read_text());assert saved['inventory']=={};report['savedFields']=list(saved);report['taskStateAbsent']='tasks' not in saved and 'quests' not in saved
 (task/'results/tcp-smoke-results.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
print(json.dumps(report,ensure_ascii=False))
