from pathlib import Path
import os,json,hashlib,socket,struct,subprocess,time,uuid,signal
here=Path(__file__).resolve().parent; overlay=here.parents[1];task=overlay.parent;root=task.parent
cfg=overlay/'config/configured-world/maps.NEW168-170.v1.json';assets=task/'build/client';save=task/'build/runtime'/('tcp-save-'+uuid.uuid4().hex);port=19170
cmd=[str(root/'recovery-20261024/sdk/dotnet'),str(task/'build/server/bin/Release/net8.0/Jianxia2.BusinessHost.dll'),'--configured-world-profile','new-configured-world-v1','--configured-world-config',str(cfg),'--configured-world-assets',str(assets),'--configured-world-population',str(root/'semantic-integration-20261025/src/config/new-configured-world/population.packed.v1.json'),'--configured-world-navigation','NEW-map168-map170-point-agent-isolated-test-v1','--configured-world-start-map','170','--data-dir',str(save),'--port',str(port)]
checks=[];states=[];current=None;rosterMaps=[]
def send(s,op,obj):
 b=json.dumps(obj,separators=(',',':'),ensure_ascii=False).encode();s.sendall(struct.pack('<HH',len(b)+4,op)+b)
def exact(s,n):
 b=b''
 while len(b)<n:
  chunk=s.recv(n-len(b))
  if not chunk:raise RuntimeError('socket closed')
  b+=chunk
 return b
def read(s):
 n,op=struct.unpack('<HH',exact(s,4));return op,json.loads(exact(s,n-4))
def until(s,predicate,timeout=30):
 global current,rosterMaps
 deadline=time.monotonic()+timeout
 while time.monotonic()<deadline:
  op,o=read(s)
  if op==63003:current=o['position'];states.append(current)
  if op==63006:
   if o['page']==0:rosterMaps=o['playableMapIds']
   send(s,63007,{'mapEpoch':o['mapEpoch'],'page':o['page']})
  if predicate(op,o):return op,o
 raise TimeoutError('expected protocol outcome')
def connect(token):
 deadline=time.monotonic()+30
 while True:
  try:s=socket.create_connection(('127.0.0.1',port),timeout=30);break
  except ConnectionRefusedError:
   if time.monotonic()>=deadline:raise
   time.sleep(.05)
 send(s,63000,{'version':1,'profile':'new-configured-world-v1','account':'local','characterName':'新侠客','catalogSha256':hashlib.sha256(cfg.read_bytes()).hexdigest(),'accessToken':token})
 return s
log=open(task/'results/tcp-server.log','w');p=subprocess.Popen(cmd,stdout=log,stderr=subprocess.STDOUT,env={**os.environ,'DOTNET_CLI_TELEMETRY_OPTOUT':'1'})
report={'passed':False,'port':port,'checks':checks,'engineExecuted':False,'serverProcessStarted':True,'saveDirectory':str(save),'oldSavesAccessed':False}
try:
 deadline=time.monotonic()+90
 while not (save/'new-configured-world.access-token').exists():
  if p.poll() is not None:raise RuntimeError('server exited '+str(p.returncode))
  if time.monotonic()>deadline:raise TimeoutError('server launch')
  time.sleep(.2)
 token=(save/'new-configured-world.access-token').read_text().strip()
 with connect('0'*64) as s:
  _,reply=until(s,lambda op,o:op==63001);assert reply['accepted'] is False;checks.append('invalid token refused')
 with connect(token) as s:
  _,reply=until(s,lambda op,o:op==63001);assert reply['accepted'] is True
  until(s,lambda op,o:op==63003 and o['position']['clientMapId']==170)
  assert len(rosterMaps)==31 and 168 in rosterMaps and 170 in rosterMaps;checks.append('authenticated170 roster has exactly31 maps')
  first=dict(current);send(s,63002,{'mapEpoch':current['mapEpoch'],'revision':current['revision'],'targetX':10000,'targetZ':10000})
  _,reply=until(s,lambda op,o:op==63005);assert reply['code']=='configured_world_no_path';checks.append('outside move rejected')
  until(s,lambda op,o:op==63003)
  tx=current['x']+.1;tz=current['z']+.1
  send(s,63002,{'mapEpoch':current['mapEpoch'],'revision':current['revision'],'targetX':tx,'targetZ':tz})
  until(s,lambda op,o:op==63003 and abs(o['position']['x']-tx)<1e-9 and abs(o['position']['z']-tz)<1e-9)
  checks.append('actual host double point movement reaches accepted target')
  send(s,63004,{'mapEpoch':current['mapEpoch'],'revision':current['revision'],'portalKey':'NEW-guide:170:25'})
  until(s,lambda op,o:op==63003 and o['position']['clientMapId']==25)
  # Pre-roster State is followed by all roster pages and final State; acknowledge before next command.
  until(s,lambda op,o:op==63003 and o['position']['clientMapId']==25)
  send(s,63004,{'mapEpoch':current['mapEpoch'],'revision':current['revision'],'portalKey':'NEW-guide:25:170'})
  until(s,lambda op,o:op==63003 and o['position']['clientMapId']==170)
  until(s,lambda op,o:op==63003 and o['position']['clientMapId']==170)
  assert current['x']==30.81443920597059 and current['z']==15.549697909108614;checks.append('actual170-25-170 guide roundtrip at unifiedentry')
  send(s,63002,{'mapEpoch':first['mapEpoch'],'revision':first['revision'],'targetX':tx,'targetZ':tz})
  _,reply=until(s,lambda op,o:op==63005);assert reply['code']=='configured_world_stale_scope';checks.append('prior epoch movement rejected after map travel')
  until(s,lambda op,o:op==63003)
 with connect(token) as s:
  until(s,lambda op,o:op==63001)
  until(s,lambda op,o:op==63003)
  assert current['clientMapId']==170;checks.append('reconnect retains combined170 save position')
 report['passed']=True;report['states']=states;report['mapCount']=len(rosterMaps)
finally:
 if p.poll() is None:p.send_signal(signal.SIGTERM)
 try:p.wait(timeout=15)
 except subprocess.TimeoutExpired:p.kill();p.wait(timeout=5)
 log.close();report['serverExitCode']=p.returncode
 (task/'results/tcp-smoke-results.json').write_text(json.dumps(report,indent=2,ensure_ascii=False)+'\n')
print(json.dumps(report,ensure_ascii=False))
