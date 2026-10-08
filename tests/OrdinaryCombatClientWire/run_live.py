#!/usr/bin/env python3
"""Run under the shared heavy-process lease; exact earned fixture, no state edits."""
from pathlib import Path
from contextlib import ExitStack
import argparse,hashlib,json,os,re,shutil,subprocess,tempfile,time,resource,threading,signal,datetime
p=argparse.ArgumentParser();p.add_argument('output');p.add_argument('tools');p.add_argument('fixture');p.add_argument('--headless',action='store_true');p.add_argument('--lease-granted',action='store_true');a=p.parse_args()
if not a.lease_granted:raise SystemExit('exclusive heavy-process lease required')
root=Path(__file__).resolve().parents[2];out=Path(a.output).resolve();out.mkdir(parents=True,exist_ok=False)
fixture=Path(a.fixture).resolve();tools=json.loads(Path(a.tools).read_text());sha=lambda x:hashlib.sha256(Path(x).read_bytes()).hexdigest()
assert sha(tools['native'])==tools['nativeSha256'],'native identity changed'
env=os.environ.copy();env.update(tools['environment']);env['DOTNET_PROCESSOR_COUNT']='2';env['DOTNET_GCHeapHardLimit']='0x30000000';env['DOTNET_GCConserveMemory']='9'
if not a.headless and not (env.get('DISPLAY') or env.get('WAYLAND_DISPLAY')):raise SystemExit('existing native display required for rendered run')
os.umask(0o077);host=client=capture_process=None;capture_thread=None;capture_stop=threading.Event();capture_errors=[]
report={'passed':False,'rendered':not a.headless,'originalGsExecuted':False,'fixtureSha256':sha(fixture/'save/business-world.json')}
def memory_context():
 data={'managedHeapLimit':env.get('DOTNET_GCHeapHardLimit'),'childrenMaxRssKiB':resource.getrusage(resource.RUSAGE_CHILDREN).ru_maxrss}
 try:data['meminfo']={line.split(':')[0]:line.split(':')[1].strip() for line in Path('/proc/meminfo').read_text().splitlines() if line.startswith(('MemTotal:','MemAvailable:','SwapTotal:','SwapFree:'))}
 except OSError as error:data['meminfoUnavailable']=type(error).__name__
 try:
  data['cgroupMemoryEvents']=Path('/sys/fs/cgroup/memory.events').read_text();data['cgroupMemoryMax']=Path('/sys/fs/cgroup/memory.max').read_text().strip()
 except OSError:pass
 return data
report['resourcesBefore']=memory_context()
def stop(proc):
 if proc is not None and proc.poll() is None:
  proc.terminate()
  try:proc.wait(timeout=12)
  except subprocess.TimeoutExpired:proc.kill();proc.wait(timeout=5)
def capture_viewport():
 global capture_process
 try:
  deadline=time.monotonic()+180
  while not (out/'frame-times.json').exists() and not capture_stop.is_set() and time.monotonic()<deadline:time.sleep(.025)
  if capture_stop.is_set():return
  region=json.loads((out/'capture-region.json').read_text());assert region['viewportOnly'] and region['x']>=0 and region['y']>=0 and 100<=region['width']<=3840 and 100<=region['height']<=2160
  display=env.get('DISPLAY');assert display,'verified X11 display required for native video'
  command=['ffmpeg','-nostdin','-y','-hide_banner','-f','x11grab','-framerate','30','-video_size',str(region['width'])+'x'+str(region['height']),'-i',display+'+'+str(region['x'])+','+str(region['y']),'-t','60','-c:v','libx264','-threads','2','-preset','ultrafast','-crf','20','-fps_mode','passthrough',str(out/'native-viewport.mp4')]
  started=datetime.datetime.now(datetime.timezone.utc).isoformat()
  with (out/'native-capture.log').open('w') as log:
   capture_process=subprocess.Popen(command,env=env,stdout=log,stderr=subprocess.STDOUT)
   ready=time.monotonic()+12
   while time.monotonic()<ready and capture_process.poll() is None:
    if 'frame=' in (out/'native-capture.log').read_text():break
    time.sleep(.025)
   if capture_process.poll() is not None or 'frame=' not in (out/'native-capture.log').read_text():raise RuntimeError('native video capture failed before first frame')
   (out/'capture-started.json').write_text(json.dumps({'startedUtc':started,'region':region,'fpsRequest':30}))
   while not (out/'capture-complete.json').exists() and not capture_stop.is_set() and capture_process.poll() is None:time.sleep(.025)
   if capture_process.poll() is None:capture_process.send_signal(signal.SIGINT)
   capture_process.wait(timeout=15)
  (out/'capture-stopped.json').write_text(json.dumps({'exitCode':capture_process.returncode,'stoppedUtc':datetime.datetime.now(datetime.timezone.utc).isoformat()}))
 except Exception as error:
  capture_errors.append(type(error).__name__+': '+str(error));stop(capture_process)
  (out/'capture-stopped.json').write_text(json.dumps({'failed':True,'error':capture_errors[-1]}))
try:
 with tempfile.TemporaryDirectory(prefix='ordinary-combat-client-') as folder,ExitStack() as cleanup:
  cleanup.callback(lambda:stop(host));cleanup.callback(lambda:stop(client));private=Path(folder)
  shutil.copytree(fixture/'save',private/'save');shutil.copyfile(fixture/'private-login.json',private/'private-login.json')
  for name in ['data','config','cache']:(private/name).mkdir()
  env.update({'ORDINARY_COMBAT_PROFILE':str(private/'private-login.json'),'ORDINARY_COMBAT_OUTPUT':str(out),
   'XDG_DATA_HOME':str(private/'data'),'XDG_CONFIG_HOME':str(private/'config'),'XDG_CACHE_HOME':str(private/'cache')})
  cdll=root/'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll';hdll=root/'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll'
  for binary,dirs in [(cdll,['client']),(hdll,['server-business/Online','server-business/ModernLua','shared'])]:
   sources=[s for d in dirs for s in (root/d).rglob('*.cs') if not {'.godot','bin','obj'}&set(s.parts)]
   assert all(s.stat().st_mtime_ns<=binary.stat().st_mtime_ns for s in sources),'source newer than binary: '+str(binary)
  report['binaries']={str(s.relative_to(root)):sha(s) for s in [cdll,hdll,cdll.parent/'Jianxia2.Shared.dll',hdll.parent/'Jianxia2.Shared.dll']}
  options={'--business-data':'server-business/ModernLua/data/npc-learning','--adventure-navigation':'server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz',
   '--starter-story-data':'server-business/Online/StarterStory/Resources','--city-tour-data':'server-business/Online/CityTour/Resources',
   '--starter-training-data':'server-business/Online/StarterTraining/Resources','--starter-town-data':'server-business/Online/StarterTown/Resources',
   '--novice-hunting-data':'server-business/Online/NoviceHunting/Resources','--ordinary-crafting-data':'server-business/Online/OrdinaryCrafting/Resources',
   '--ordinary-growth-data':'server-business/ModernLua/data/player-growth','--ordinary-growth-experience-data':'server-business/Online/WantedCombat/ExperienceSources'}
  cmd=[tools['dotnet'],str(hdll),'--maps',tools['maps'],'--data-dir',str(private/'save'),'--port','0',
   '--starter-town-teacher-policy','new-local-teacher-anti-enthrallment0-v1','--enable-starter-story','--enable-ordinary-combat','--enable-ordinary-storage']
  for key,value in options.items():cmd += [key,str(root/value)]
  with (out/'host.log').open('w') as hl,(out/'client.log').open('w') as cl:
   host=subprocess.Popen(cmd,cwd=root,env=env,stdout=hl,stderr=subprocess.STDOUT);deadline=time.monotonic()+60;port=None
   while time.monotonic()<deadline:
    if host.poll() is not None:raise RuntimeError('host startup failed')
    match=re.search(r'business-ui listening 127\.0\.0\.1:(\d+)',(out/'host.log').read_text())
    if match:port=match[1];break
    time.sleep(.1)
   if port is None:raise RuntimeError('host startup timed out')
   command=[tools['godot'],'--audio-driver','Dummy','--path',str(root/'client'),'res://QA/OrdinaryCombatLiveAcceptance.tscn','--','--business-port',port]
   if a.headless:command.insert(1,'--headless')
   if not a.headless and env.get('ORDINARY_COMBAT_NATIVE_VIDEO')=='1':
    capture_thread=threading.Thread(target=capture_viewport);capture_thread.start()
   client=subprocess.Popen(command,cwd=root,env=env,stdout=cl,stderr=subprocess.STDOUT)
   client_code=client.wait(timeout=420);report['clientExitCode']=client_code;report['resourcesAfterClient']=memory_context()
   capture_stop.set()
   if capture_thread is not None:capture_thread.join(timeout=20)
   if capture_errors:raise RuntimeError('native capture: '+str(capture_errors))
   if client_code!=0:raise RuntimeError('actual client acceptance failed, exit='+str(client_code))
   acceptance=json.loads((out/'report.json').read_text());assert acceptance['passed'];report['checks']=acceptance['count'];report['passed']=True
  after=json.loads((private/'save/business-world.json').read_text());before=json.loads((fixture/'save/business-world.json').read_text());identity=next(iter(before['AdventurePlayers']))
  player=after['AdventurePlayers'][identity];previous=before['AdventurePlayers'][identity];actor=after['Gameplay']['Actors'][identity];oldactor=before['Gameplay']['Actors'][identity]
  for field in ['Hp','MaxHp','Experience','Inventory']:
   assert player[field]==previous[field],field+' changed during practice'
  for field in ['Skills','Economy','Potential']:
   assert actor.get(field)==oldactor.get(field),field+' changed during practice'
  assert player['CombatResources']['Gas']<10
  report['durableAudit']={'ordinaryHpExperienceInventoryLifeSkillsEconomyPotentialUnchanged':True,'savedPracticeGas':player['CombatResources']['Gas']}
  report['finalSaveSha256']=sha(private/'save/business-world.json')
except Exception as error:
 report['passed']=False;report['error']=type(error).__name__+': '+str(error)
finally:
 capture_stop.set();stop(capture_process)
 if capture_thread is not None:capture_thread.join(timeout=20)
 stop(client);stop(host);report['captureExitCode']=capture_process.poll() if capture_process is not None else None;report['hostExitCode']=host.poll() if host is not None else None;report['ownedProcessesTerminal']=(client is None or client.poll() is not None) and (host is None or host.poll() is not None) and (capture_process is None or capture_process.poll() is not None) and (capture_thread is None or not capture_thread.is_alive());(out/'runner-report.json').write_text(json.dumps(report,ensure_ascii=False,indent=2))
print(json.dumps(report,ensure_ascii=False));raise SystemExit(0 if report['passed'] else 1)
