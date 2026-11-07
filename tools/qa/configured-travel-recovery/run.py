"""Bounded real Main recovery after a committed Travel reply is lost."""
from pathlib import Path
import argparse,os,subprocess,time,socket,json,shutil
p=argparse.ArgumentParser();p.add_argument('--client-project',type=Path,required=True);p.add_argument('--host-bin',type=Path,required=True);p.add_argument('--controller',type=Path,required=True);p.add_argument('--output',type=Path,required=True);p.add_argument('--godot',required=True);p.add_argument('--dotnet',required=True);args=p.parse_args()
client=args.client_project.resolve();host=args.host_bin.resolve();controller=args.controller.resolve();session=args.output.resolve();source=Path(__file__).resolve().parent
for f in [client/'project.godot',client/'QA/ConfiguredTravelRecovery.gd',controller,host/'Jianxia2.BusinessHost.dll',source/'proxy.py']:
 assert f.is_file(),f
session.mkdir(parents=True,exist_ok=False)
for a,n in [(Path(__file__),'executed-runner.py'),(source/'proxy.py','executed-proxy.py'),(client/'QA/ConfiguredTravelRecovery.gd','executed-driver.gd')]:shutil.copyfile(a,session/n)
def port():
 with socket.socket() as s:s.bind(('127.0.0.1',0));return s.getsockname()[1]
host_port=port();proxy_port=port();assert host_port!=proxy_port
base=dict(os.environ,HOST_BIN=str(host),SCENE_SESSION=str(session),SCENE_PORT=str(host_port),SCENE_MAPS=str(client/'assets/maps'))
for key,name in {'HOME':'home','XDG_DATA_HOME':'data','XDG_CONFIG_HOME':'config','XDG_CACHE_HOME':'cache','XDG_RUNTIME_DIR':'xdg','TMPDIR':'tmp','TMP':'tmp','TEMP':'tmp'}.items():
 d=session/'runtime'/name;d.mkdir(parents=True,exist_ok=True,mode=0o700);base[key]=str(d)
overall_deadline=time.monotonic()+65
hp=gp=proxy=None;phase=1;failure=None;hosts=[];warning_prefix='WARNING: NEW 世界未就绪：连接已断开'
def start_host(n):
 env=dict(base,SCENE_PHASE=str(n));log=session/f'host{n:02}.log'
 with log.open('w') as f:proc=subprocess.Popen([args.dotnet,str(controller)],env=env,stdout=f,stderr=subprocess.STDOUT)
 hosts.append(proc)
 deadline=min(time.monotonic()+10,overall_deadline)
 while time.monotonic()<deadline:
  if proc.poll() is not None:raise RuntimeError('Host exited before ready')
  if 'POINT_SCENE_READY' in log.read_text():return proc
  time.sleep(.05)
 raise RuntimeError('Host ready timeout')
try:
 hp=start_host(1)
 with (session/'proxy.log').open('w') as f:proxy=subprocess.Popen(['python3',str(source/'proxy.py'),str(session),str(proxy_port),str(host_port)],env=base,stdout=f,stderr=subprocess.STDOUT)
 deadline=min(time.monotonic()+5,overall_deadline)
 while not(session/'proxy-ready.json').exists():
  assert time.monotonic()<deadline and proxy.poll() is None,'proxy startup failed';time.sleep(.02)
 command=[args.godot,'--headless','--path',str(client),'--script','res://QA/ConfiguredTravelRecovery.gd','--','--configured-world-profile','new-configured-world-v1','--configured-world-config',str(session/'configuration.json'),'--configured-world-population',str(session/'population.json'),'--configured-world-token-file',str(session/'save/new-configured-world.access-token'),'--port',str(proxy_port)]
 with (session/'godot.log').open('w') as f:gp=subprocess.Popen(command,env=base,stdout=f,stderr=subprocess.STDOUT)
 deadline=overall_deadline
 while time.monotonic()<deadline:
  log=(session/'godot.log').read_text(errors='replace')
  if 'ERROR:' in log or 'SCRIPT ERROR' in log or 'InputRejected' in log:raise RuntimeError('first client error: stop without reload')
  warnings=[line for line in log.splitlines() if line.startswith('WARNING:')]
  if warnings and (not(session/'dropped-committed-state.json').exists() or len(warnings)>1 or any(not line.startswith(warning_prefix) for line in warnings)):raise RuntimeError('unexpected client warning')
  if any('NEW 世界未就绪' in line and not line.startswith(warning_prefix) for line in log.splitlines()):raise RuntimeError('unexpected client failure')
  if (session/'proxy-failure.json').exists() or proxy.poll() is not None:raise RuntimeError('proxy failure')
  if phase==1 and (session/'dropped-committed-state.json').exists():
   (session/'stop-1.signal').touch();hp.wait(timeout=4);assert hp.returncode==0,'first Host shutdown'
   persisted=json.loads((session/'save/new-configured-world.character.json').read_text())['position'];assert(persisted['clientMapId'],persisted['mapEpoch'],persisted['revision'])==(8,12,22)
   (session/'cold-before.json').write_text(json.dumps(persisted,indent=2));phase=2;hp=start_host(2)
   loaded=json.loads((session/'host-phase-2-loaded.json').read_text());assert loaded==persisted
   assert hosts[0].pid!=hp.pid,'fresh Host must be a distinct process'
   (session/'cold-host-ready.json').write_text(json.dumps({'firstPid':hosts[0].pid,'secondPid':hp.pid,'differentProcesses':hosts[0].pid!=hp.pid,'loadedPosition':loaded},indent=2))
  if gp.poll() is not None:break
  time.sleep(.05)
 else:raise RuntimeError('bounded scene timeout')
 assert gp.returncode==0 and phase==2,'client did not complete recovery'
 assert json.loads((session/'MAIN-RECOVERY-RESULT.json').read_text())['passed']
 log=(session/'godot.log').read_text();assert len([x for x in log.splitlines() if x.startswith(warning_prefix)])==1
 (session/'stop-2.signal').touch();hp.wait(timeout=4);assert hp.returncode==0
 position=json.loads((session/'save/new-configured-world.character.json').read_text())['position'];target=json.loads((session/'target.json').read_text())
 assert(position['clientMapId'],position['mapEpoch'],position['revision'])==(25,14,24)
 assert abs(position['x']-target['startX'])<.01 and abs(position['z']-target['startZ'])<.01
 events=json.loads((session/'transport-events.json').read_text());travels=[e for e in events if e['event']=='travel-request'];assert len(travels)==2 and [e['connection'] for e in travels]==[1,2]
 assert len([e for e in events if e['event']=='drop-and-close'])==1 and len([e for e in events if e['event']=='connected'])==2
 drop_index=next(i for i,e in enumerate(events)if e['event']=='drop-and-close');assert not any(e['event']=='state-forwarded' and e['position']['clientMapId']==8 for e in events[:drop_index])
 assert not(session/'proxy-failure.json').exists() and proxy.poll() is None
 assert 'Traceback' not in (session/'proxy.log').read_text(errors='replace')
 proof={'passed':True,'actualMainToHost':True,'freshHostProcess':True,'droppedCommittedPosition':json.loads((session/'cold-before.json').read_text()),'persistedFinalPosition':position,'travelRequests':travels,'expectedDisconnectWarnings':1,'syntheticConfigurationPopulationInitialSave':True,'originalMap25And8Assets':True}
 (session/'PERSISTED-RECOVERY-RESULT.json').write_text(json.dumps(proof,indent=2));print(json.dumps(proof),flush=True)
except BaseException as e:
 failure=repr(e);print(failure,flush=True)
 if(session/'godot.log').exists():print((session/'godot.log').read_text(errors='replace')[-8000:],flush=True)
 raise
finally:
 if gp is not None and gp.poll() is None:
  (session/'abort.signal').touch()
  try:gp.wait(timeout=1.5)
  except subprocess.TimeoutExpired:
   gp.terminate()
   try:gp.wait(timeout=2)
   except subprocess.TimeoutExpired:gp.kill();gp.wait()
 for n,proc in enumerate(hosts,1):
  (session/f'stop-{n}.signal').touch()
  if proc.poll() is None:
   try:proc.wait(timeout=3)
   except subprocess.TimeoutExpired:proc.terminate();proc.wait(timeout=3)
 if proxy is not None and proxy.poll() is None:
  proxy.terminate()
  try:proxy.wait(timeout=2)
  except subprocess.TimeoutExpired:proxy.kill();proxy.wait()
 (session/'RESULT.json').write_text(json.dumps({'failure':failure,'hostBin':str(host),'controller':str(controller),'godotExit':None if gp is None else gp.returncode,'hostExits':[h.returncode for h in hosts],'hostPids':[h.pid for h in hosts],'proxyExit':None if proxy is None else proxy.returncode},indent=2))
