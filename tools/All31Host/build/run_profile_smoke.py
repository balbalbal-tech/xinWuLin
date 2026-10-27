#!/usr/bin/env python3
"""Own isolated TCP host only; no engine/9007. Bearers stay memory-only, not logged."""
from pathlib import Path
import json,socket,struct,subprocess,time,signal,hashlib,uuid
W=Path.cwd();T=W/'new-world-all31-combat-host-20261026';run=T/'results'/('tcp-profile-smoke-'+time.strftime('%H%M%S'));run.mkdir();save=run/'fresh-save';port=19190
MODE='NEW-all31-source-gated-combat-quest1201-1203-v1';REG='a679db3057e01b1f7927ac59f4712f12bf97bcaab2a77d73c2a124ed528fb990'
CONFIG='b4b755eb287ccedc0b648549fd6ba04abad8878fa23351e1b2d42169fbec64a8';NPC='320e81ce58726da1cf4b718ab3a8e5444aaa072380bfa288cc6ede4c60120b10';POLICY='84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7';GM='NEW-worlddb-quest1203-explicit-guide2-test-v1';GP='NEW-quest1203-guide2-explicit-confirm-v1'
scopes={r['mapId']:r for r in json.loads((W/'new-world-all31-combat-core-20261026/evidence/tests.json').read_text())['mapScopes']};checks=[];sessions=[]
def check(name,ok,**data):
 checks.append(dict(name=name,passed=bool(ok),**data));assert ok,name
args=[str(W/'recovery-20261024/sdk/dotnet'),str(T/'build/server/bin/Release/net8.0/Jianxia2.BusinessHost.dll'),'--configured-world-profile','new-configured-world-v1','--configured-world-navigation','NEW-map168-map170-point-agent-isolated-test-v1','--configured-world-config',str(W/'experimental-road170-profile-integration-20261026/overlay/config/configured-world/maps.NEW168-170.v1.json'),'--configured-world-assets',str(W/'new-world-quest1201-host-20261026/build/client'),'--configured-world-population',str(W/'semantic-integration-20261025/src/config/new-configured-world/population.packed.v1.json'),'--configured-world-npc-source',str(W/'population-task-acceptance-matrix-20261026/runtime-source-v1/npc-readonly-source.v1.json.gz'),'--configured-world-start-map','1','--configured-world-quest-execution','NEW-worlddb-quest1201-execution-v1','--configured-world-quest-policy',str(W/'new-world-quest-execution-source-20261026/config/quest1201-new-policy.v1.json'),'--configured-world-all31-combat',MODE,'--configured-world-all31-registry',str(W/'new-world-all31-combat-registry-20261026/config/registry.v1.json'),'--data-dir',str(save),'--port',str(port)]

baseargs=list(args);results=[]
for label,start,tokenname,all31,quest in [('all31-start36',36,'all31combat.access-token',True,True),('all31-start168',168,'all31combat.access-token',True,True),('readonly31',25,'new-configured-world.access-token',False,False),('quest1201',1,'quest1201.access-token',False,True)]:
 local=run/label;local.mkdir();savepath=local/'save';opts=dict(zip(baseargs[2::2],baseargs[3::2]));opts['--configured-world-start-map']=str(start);opts['--data-dir']=str(savepath)
 if not all31:opts.pop('--configured-world-all31-combat');opts.pop('--configured-world-all31-registry')
 if not quest:opts.pop('--configured-world-quest-execution');opts.pop('--configured-world-quest-policy')
 command=baseargs[:2]+sum(([k,v] for k,v in opts.items()),[])
 with (local/'host.log').open('w') as log:
  proc=subprocess.Popen(command,stdout=log,stderr=subprocess.STDOUT);sock=None
  try:
   for _ in range(600):
    if proc.poll() is not None:raise RuntimeError((local/'host.log').read_text())
    if 'listening 127.0.0.1:'+str(port) in (local/'host.log').read_text():break
    time.sleep(.1)
   else:raise TimeoutError('startup')
   sock=socket.create_connection(('127.0.0.1',port),10);sock.settimeout(15)
   def send(op,p):
    b=p if isinstance(p,bytes) else json.dumps(p,separators=(',',':')).encode();sock.sendall(struct.pack('<HH',len(b)+4,op)+b)
   def exact(n):
    b=b''
    while len(b)<n:
     x=sock.recv(n-len(b));assert x;b+=x
    return b
   def receive():
    size,op=struct.unpack('<HH',exact(4));return op,json.loads(exact(size-4))
   join=dict(version=1,profile='new-configured-world-v1',account='local',characterName='smoke',catalogSha256=CONFIG,accessToken=(savepath/tokenname).read_text().strip(),npcSourceSha256=NPC)
   if quest:join['questPolicySha256']=POLICY
   if all31:join.update(combatMode=MODE,combatRegistrySha256=REG,guideMode=GM,guidePolicyId=GP)
   send(63000,join);op,j=receive();assert op==63001 and j['accepted'];position=j['position'];assert position['clientMapId']==start;hp=[];rosters=[]
   for _ in range(256):
    op,p=receive()
    if op==63006:rosters.append(p);send(63007,dict(mapEpoch=p['mapEpoch'],page=p['page']))
    if op==63029:hp.append(p)
    if op==63003:position=p['position'];break
   else:raise AssertionError('roster budget')
   assert rosters
   if all31:assert len(hp)==max(1,(scopes[start]['candidates']+31)//32) and sum(len(p['rows']) for p in hp)==scopes[start]['candidates']
   else:assert not hp and not j.get('combatMode') and not j.get('guideMode')
   if all31:
    send(63022,struct.pack('<qqqBBI',1,position['mapEpoch'],position['revision'],0,0,0)+uuid.UUID(int=0).bytes_le)
    reply=None
    for _ in range(32):
     op,p=receive()
     if op==63023:reply=p
     if op==63003 and reply is not None:break
    assert reply is not None and not reply['accepted'] and reply['code']=='world_or_owner'
   results.append(dict(profile=label,accepted=True,startMap=start,healthPages=len(hp),healthRows=sum(len(p['rows']) for p in hp),offmapGuideReadNonfatal=all31,actualTcp=True))
  finally:
   if sock:sock.close()
   if proc.poll() is None:proc.send_signal(signal.SIGTERM)
   try:code=proc.wait(20)
   except subprocess.TimeoutExpired:proc.kill();code=proc.wait()
   assert code==0
(run/'result.json').write_text(json.dumps(dict(status='PASS',tests=results,engine=False),indent=2));print(run)
