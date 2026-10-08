#!/usr/bin/env python3
"""Native rabbit acceptance. Exclusive lease, exact successful real-TCP earned fixture, no save edits."""
from pathlib import Path
from contextlib import ExitStack
import argparse,hashlib,json,os,re,shutil,subprocess,tempfile,time,threading,signal,datetime
def load_tools(args):
 config_path=Path(args.config).resolve() if args.config else None
 config=json.loads(config_path.read_text()) if config_path else {}
 if not isinstance(config,dict):raise ValueError('tool config must be a JSON object')
 allowed={'schema','godot','dotnet','ffmpeg','ffprobe','native','nativeSha256','maps','mapsSha256','importProof'}
 if set(config)-allowed:raise ValueError('unknown tool-config fields')
 if config and config.get('schema')!='live-rabbit-native-tools-v1':raise ValueError('unsupported tool-config schema')
 settings={key:config.get(key) for key in allowed if key!='schema'}
 for key,field in [('godot','godot'),('dotnet','dotnet'),('ffmpeg','ffmpeg'),('ffprobe','ffprobe'),('native','native_library'),('nativeSha256','native_sha256'),('maps','maps'),('mapsSha256','maps_sha256'),('importProof','import_proof')]:
  value=getattr(args,field)
  if value is not None:settings[key]=value
 for key in ['godot','dotnet','ffmpeg','ffprobe']:
  value=settings.get(key)
  if not isinstance(value,str) or not value:raise ValueError(key+' executable is required')
  resolved=shutil.which(value)
  if resolved is None:raise ValueError(key+' executable was not found')
  settings[key]=str(Path(resolved).resolve())
 for key in ['native','maps','importProof']:
  value=settings.get(key)
  if not isinstance(value,str) or not value:raise ValueError(key+' file is required')
  path=Path(value)
  if not path.is_absolute() and config_path is not None and getattr(args,{'native':'native_library','maps':'maps','importProof':'import_proof'}[key]) is None:path=config_path.parent/path
  path=path.resolve()
  if not path.is_file():raise ValueError(key+' file was not found')
  settings[key]=str(path)
 if Path(settings['native']).name!='libbusiness_lua.so':raise ValueError('native library must be named libbusiness_lua.so')
 for file,key in [('native','nativeSha256'),('maps','mapsSha256')]:
  value=settings.get(key)
  if not isinstance(value,str) or re.fullmatch(r'[0-9a-fA-F]{64}',value) is None:raise ValueError(key+' must be the caller-supplied expected SHA256')
  settings[key]=value.lower()
  if sha(settings[file])!=settings[key]:raise ValueError(file+' identity changed')
 if Path(settings['maps']).stat().st_size!=27162910:raise ValueError('original maps byte size changed')
 return settings

p=argparse.ArgumentParser(description='Run acceptance with caller-supplied local tools, original maps and an earned fixture.')
p.add_argument('output',nargs='?');p.add_argument('fixture',nargs='?')
p.add_argument('--config',help='Optional portable tool configuration; CLI flags override its values')
for option in ['godot','dotnet','ffmpeg','ffprobe','native-library','native-sha256','maps','maps-sha256','import-proof']:p.add_argument('--'+option)
p.add_argument('--headless',action='store_true');p.add_argument('--lease-granted',action='store_true')
p.add_argument('--check-config',action='store_true',help='Validate tool paths and hashes only; launch nothing and create no output')
a=p.parse_args();sha=lambda x:hashlib.sha256(Path(x).read_bytes()).hexdigest()
try:tools=load_tools(a)
except (OSError,ValueError,json.JSONDecodeError) as error:raise SystemExit('tool configuration: '+str(error))
if a.check_config:
 print(json.dumps({'valid':True,'programsLaunched':False,'outputCreated':False}));raise SystemExit(0)
if not a.output or not a.fixture:p.error('output and fixture are required for an acceptance run')
if not a.lease_granted:raise SystemExit('exclusive heavy-process lease required')
root=Path(__file__).resolve().parents[2];out=Path(a.output).resolve();out.mkdir(parents=True,exist_ok=False)
fixture=Path(a.fixture).resolve()
provenance=json.loads((fixture/'fixture-evidence.json').read_text())
assert provenance['EntireHostSuitePassed'] and provenance['Stage']=='genuinely-earned-precast' and not provenance['SeedReset'] and not provenance['GrantedStateInjected']
assert sha(fixture/'save/business-world.json')==provenance['SaveSha256'],'earned save identity changed'
env=os.environ.copy();env['LD_LIBRARY_PATH']=str(Path(tools['native']).parent)+(os.pathsep+env['LD_LIBRARY_PATH'] if env.get('LD_LIBRARY_PATH') else '');env['DOTNET_PROCESSOR_COUNT']='2';env['DOTNET_GCHeapHardLimit']='0x30000000';env['DOTNET_GCConserveMemory']='9'
if not a.headless and not (env.get('DISPLAY') or env.get('WAYLAND_DISPLAY')):raise SystemExit('existing native display required for rendered run')
os.umask(0o077);host=client=capture_process=None;capture_thread=None;capture_stop=threading.Event();capture_errors=[]
report={'passed':False,'rendered':not a.headless,'originalGsExecuted':False,'fixtureSha256':sha(fixture/'save/business-world.json'),'fixtureEvidence':provenance,'mapsSha256':tools['mapsSha256'],'nativeSha256':tools['nativeSha256']}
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
  command=[tools['ffmpeg'],'-nostdin','-y','-hide_banner','-f','x11grab','-framerate','30','-video_size',str(region['width'])+'x'+str(region['height']),'-i',display+'+'+str(region['x'])+','+str(region['y']),'-t','90','-c:v','libx264','-threads','2','-preset','ultrafast','-crf','20','-fps_mode','passthrough',str(out/'native-viewport.mp4')]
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
   if not (out/'capture-complete.json').exists():raise RuntimeError('native capture ended before gameplay-complete; video truncated')
   if capture_process.poll() is not None:raise RuntimeError('native capture was already terminal before verified completion')
   capture_process.send_signal(signal.SIGINT)
   capture_process.wait(timeout=15)
   if capture_process.returncode not in (0,255):raise RuntimeError('ffmpeg capture failed with exit '+str(capture_process.returncode))
  (out/'capture-stopped.json').write_text(json.dumps({'exitCode':capture_process.returncode,'stoppedUtc':datetime.datetime.now(datetime.timezone.utc).isoformat()}))
 except Exception as error:
  capture_errors.append(type(error).__name__+': '+str(error));stop(capture_process)
  (out/'capture-stopped.json').write_text(json.dumps({'failed':True,'error':capture_errors[-1]}))
try:
 with tempfile.TemporaryDirectory(prefix='live-rabbit-client-') as folder,ExitStack() as cleanup:
  cleanup.callback(lambda:stop(host));cleanup.callback(lambda:stop(client));private=Path(folder)
  shutil.copytree(fixture/'save',private/'save');shutil.copyfile(fixture/'private-login.json',private/'private-login.json')
  shutil.copyfile(fixture/'fixture-evidence.json',out/'fixture-evidence.json')
  for name in ['data','config','cache']:(private/name).mkdir()
  env.update({'LIVE_RABBIT_PROFILE':str(private/'private-login.json'),'LIVE_RABBIT_OUTPUT':str(out),
   'XDG_DATA_HOME':str(private/'data'),'XDG_CONFIG_HOME':str(private/'config'),'XDG_CACHE_HOME':str(private/'cache')})
  cdll=root/'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll';hdll=root/'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll'
  for binary,dirs in [(cdll,['client']),(hdll,['server-business/Online','server-business/ModernLua','shared'])]:
   sources=[s for d in dirs for s in (root/d).rglob('*.cs') if not {'.godot','bin','obj'}&set(s.parts)]
   assert all(s.stat().st_mtime_ns<=binary.stat().st_mtime_ns for s in sources),'source newer than binary: '+str(binary)
  report['binaries']={str(s.relative_to(root)):sha(s) for s in [cdll,hdll,cdll.parent/'Jianxia2.Shared.dll',hdll.parent/'Jianxia2.Shared.dll']}
  report['importProofSha256']=sha(tools['importProof'])
  imports=json.loads(Path(tools['importProof']).read_text());assert imports['passed'] and imports['cleanCandidateImport']
  assert all(sha(root/e['source'])==e['sourceSha256'] and sha(root/e['settings'])==e['settingsSha256'] and sha(root/e['cache'])==e['cacheSha256'] for e in imports['entries']),'clean import closure changed'
  report['sources']={str(s.relative_to(root)):sha(s) for d in ['client','server-business/Online','server-business/ModernLua','shared'] for s in (root/d).rglob('*.cs') if not {'.godot','bin','obj'}&set(s.parts)}
  report['presentationConfigurations']={p:sha(root/p) for p in ['client/SkillVisual/Presentation/luohan-impact-placement-v1.json','client/SkillVisual/Presentation/luohan-rabbit-impact-placement-v1.json']}
  report['sourceAssets']={p:sha(root/p) for p in ['client/assets/characters/monster_10025.gltf','client/assets/characters/monster_10025.bin','client/assets/characters/textures/9e62509d28bf11aa.png']}
  (out/'execution-bindings.json').write_text(json.dumps({k:report[k] for k in ['fixtureSha256','fixtureEvidence','mapsSha256','nativeSha256','binaries','sources','sourceAssets','importProofSha256','presentationConfigurations']},ensure_ascii=False,indent=2))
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
   command=[tools['godot'],'--audio-driver','Dummy','--path',str(root/'client'),'res://QA/LiveRabbitAcceptance.tscn','--','--business-port',port]
   if a.headless:command.insert(1,'--headless')
   if not a.headless and env.get('LIVE_RABBIT_NATIVE_VIDEO')=='1':
    capture_thread=threading.Thread(target=capture_viewport);capture_thread.start()
   client=subprocess.Popen(command,cwd=root,env=env,stdout=cl,stderr=subprocess.STDOUT)
   client_code=client.wait(timeout=420);report['clientExitCode']=client_code
   capture_stop.set()
   if capture_thread is not None:capture_thread.join(timeout=20)
   if capture_errors:raise RuntimeError('native capture: '+str(capture_errors))
   if client_code!=0:raise RuntimeError('actual client acceptance failed, exit='+str(client_code))
   acceptance=json.loads((out/'report.json').read_text());assert acceptance['passed'];report['checks']=acceptance['count'];report['passed']=True
   if capture_thread is not None:
    stopped=json.loads((out/'capture-stopped.json').read_text());assert not stopped.get('failed') and stopped['exitCode'] in (0,255)
    video=out/'native-viewport.mp4';assert video.is_file() and video.stat().st_size>4096
    probe=json.loads(subprocess.check_output([tools['ffprobe'],'-v','error','-count_frames','-select_streams','v:0','-show_entries','stream=width,height,nb_read_frames,duration,avg_frame_rate','-of','json',str(video)]))
    stream=probe['streams'][0];region=json.loads((out/'capture-region.json').read_text());assert stream['width']==region['width'] and stream['height']==region['height'] and int(stream['nb_read_frames'])>=60
    epoch=float(re.search(r'Duration: N/A, start: ([0-9]+\.[0-9]+)',(out/'native-capture.log').read_text())[1]);last=datetime.datetime.fromisoformat(json.loads((out/'frame-times.json').read_text())[-1]['wallUtc']).timestamp()
    assert epoch+float(stream['duration'])>=last-.1,'native video truncated before final gameplay frame'
    report['nativeVideoIntegrity']={'sha256':sha(video),'bytes':video.stat().st_size,'probe':probe,'captureStartEpoch':epoch,'lastGameplayFrameEpoch':last,'expectedSigintExit':stopped['exitCode']}
  after=json.loads((private/'save/business-world.json').read_text());before=json.loads((fixture/'save/business-world.json').read_text());identity=str(provenance['CharacterId'])
  player=after['AdventurePlayers'][identity];previous=before['AdventurePlayers'][identity];actor=after['Gameplay']['Actors'][identity];oldactor=before['Gameplay']['Actors'][identity]
  for field in ['Hp','MaxHp','Tasks']:
   assert player[field]==previous[field],field+' changed unexpectedly'
  for field in ['Skills','Economy','Potential']:
   assert actor.get(field)==oldactor.get(field),field+' changed unexpectedly'
  assert player['CombatResources']['Gas']==previous['CombatResources']['Gas']-1,'single cast must debit precisely one gas'
  assert player['Experience']==previous['Experience']+2,'one rabbit death must grant exactly two EXP'
  rabbits={r['Id']:r for r in player['NoviceHunting']['Rabbits']};oldrabbits={r['Id']:r for r in previous['NoviceHunting']['Rabbits']}
  main=acceptance['mainId'];basic=acceptance['basicId'];assert rabbits[main]['Hp']==0 and oldrabbits[main]['Hp']==50
  assert rabbits[basic]['Hp']==oldrabbits[basic]['Hp']-20
  assert all(rabbits[i]==oldrabbits[i] for i in rabbits if i not in [main,basic])
  olditems=previous['Inventory']['Items'];items=player['Inventory']['Items'];assert all(items[i]==v for i,v in olditems.items())
  added=[v for i,v in items.items() if i not in olditems]
  assert len(added)==int(rabbits[main]['DropsTail']) and all(x['Name']=='兔尾' and x['Quantity']==1 and x['InstanceId']==rabbits[main]['ItemInstance'] for x in added)
  assert player['NoviceHunting']['Completions']==previous['NoviceHunting']['Completions'],'no implicit quest turnin'
  report['durableAudit']={'unchangedPlayerHpTasksSkillsEconomyPotential':True,'gasBefore':previous['CombatResources']['Gas'],'gasAfter':player['CombatResources']['Gas'],'expBefore':previous['Experience'],'expAfter':player['Experience'],'rabbitsBefore':list(oldrabbits.values()),'rabbitsAfter':list(rabbits.values()),'inventoryInstanceIdsBefore':list(olditems),'inventoryInstanceIdsAfter':list(items),'addedItems':added,'questTurninUnchanged':True}
  oldcastids={c['CastId'] for c in before['ActiveSkills'][identity]['Whole']['Casts']}
  casts=[c for c in after['ActiveSkills'][identity]['Whole']['Casts'] if c['CastId'] not in oldcastids]
  assert len(casts)==1 and casts[0]['GasCost']==1 and casts[0]['GasAfter']==casts[0]['GasBefore']-1
  cast=casts[0];slots={s['Slot']:s for s in cast['Slots']}
  assert slots[1]['DueMs']==cast['AcceptedMs']+400 and slots[3]['DueMs']==cast['AcceptedMs']+900
  assert all(s['ResolvedMs']>=s['DueMs'] for s in slots.values() if s['Status']=='resolved')
  receipts=[{k:c[k] for k in ['CastId','AcceptedMs','CasterPosition','GasBefore','GasAfter','GasCost','Status','TerminalReason','CompletedMs','Slots','Events']} for c in casts]
  (out/'durable-cast-receipts.json').write_text(json.dumps(receipts,ensure_ascii=False,indent=2))
  report['finalSaveSha256']=sha(private/'save/business-world.json')
  (out/'durable-audit.json').write_text(json.dumps(report['durableAudit'],ensure_ascii=False,indent=2))
  for collection in ['binaries','sources','sourceAssets','presentationConfigurations']:
   assert all(sha(root/path)==digest for path,digest in report[collection].items()),collection+' changed during native execution'
  assert sha(fixture/'save/business-world.json')==report['fixtureSha256'],'input fixture modified'

except Exception as error:
 report['passed']=False;report['error']=type(error).__name__+': '+str(error)
finally:
 capture_stop.set();stop(capture_process)
 if capture_thread is not None:capture_thread.join(timeout=20)
 stop(client);stop(host);report['captureExitCode']=capture_process.poll() if capture_process is not None else None;report['hostExitCode']=host.poll() if host is not None else None;report['ownedProcessesTerminal']=(client is None or client.poll() is not None) and (host is None or host.poll() is not None) and (capture_process is None or capture_process.poll() is not None) and (capture_thread is None or not capture_thread.is_alive());(out/'runner-report.json').write_text(json.dumps(report,ensure_ascii=False,indent=2))
print(json.dumps({k:v for k,v in report.items() if k not in ['sources','durableAudit']},ensure_ascii=False));raise SystemExit(0 if report['passed'] else 1)
