#!/usr/bin/env python3
"""Bounded production TCP appearance wiring. Requires an existing granted display."""
import os,json,pathlib,subprocess,tempfile,time,re,hashlib,sys,shutil,importlib.util,datetime
root=pathlib.Path(__file__).resolve().parents[2]
output=pathlib.Path(sys.argv[1]).resolve();output.mkdir(parents=True,exist_ok=False)
tools=json.loads(pathlib.Path(sys.argv[2]).read_text())
fixture=pathlib.Path(sys.argv[3]).resolve()
assert str(fixture).startswith('/tmp/') or (fixture.parent.parent==root.parent/'runtime' and fixture.parent.name.startswith('storage-preview-private-')), 'private_fresh_fixture_required'
manifest=json.loads((fixture/'fixture.json').read_text())
assert manifest['schema']=='ordinary-storage-earned-fixture-v1'
assert all(manifest['ready'][k] for k in ['coldLoginVerified','hostDisposed','movementStopped','resumeStorageEnabled'])
assert not manifest['ready']['craftPending'] and not manifest['ready']['growthPending'] and manifest['ready']['storageReceiptCount']==0
now=datetime.datetime.now(datetime.timezone.utc)
assert 0 <= (now-datetime.datetime.fromisoformat(manifest['exportedAtUtc'])).total_seconds() < 3600,'fresh_current_setup_required'
assert now>=datetime.datetime.fromisoformat(manifest['clock']['utcNow'])
assert all(p.stat().st_mode & 0o077 == 0 for p in [fixture,fixture/'auth.json',fixture/'save',fixture/'save/business-world.json'])
assert hashlib.sha256((fixture/'save/business-world.json').read_bytes()).hexdigest()==manifest['save']['sha256']
auth=json.loads((fixture/'auth.json').read_text());assert auth['gender']==manifest['gender'] and auth['characterId']==manifest['characterId'];del auth

spec=importlib.util.spec_from_file_location('storage_live',root/'tests/OrdinaryStorageClient/run_live.py');mod=importlib.util.module_from_spec(spec);spec.loader.exec_module(mod)
sha=lambda p:hashlib.sha256(pathlib.Path(p).read_bytes()).hexdigest()
assert sha(tools['native'])==tools['nativeSha256']
assert os.environ.get('DISPLAY') or os.environ.get('WAYLAND_DISPLAY'),'existing_display_required'
os.umask(0o077)
host=client=None
report={'success':False,'scope':'Focused rendered warehouse and preview lifecycle using newly backend-earned ordinary character; production TCP original QA login; accelerated scheduler only in setup; no historical player import or reward seed','originalGsExecuted':False}
def stop(p):
 if p is not None and p.poll() is None:
  p.terminate()
  try:p.wait(timeout=15)
  except subprocess.TimeoutExpired:p.kill();p.wait(timeout=5)
try:
 env=os.environ.copy();env.update(tools['environment'])
 with tempfile.TemporaryDirectory(prefix='rolebag-live-private-') as temp:
  private=pathlib.Path(temp)
  for name in ['data','cache','config','save']:(private/name).mkdir()
  shutil.copy2(fixture/'save/business-world.json',private/'save/business-world.json')
  report['setupSaveSha256']=sha(private/'save/business-world.json')
  env.update({'XDG_DATA_HOME':str(private/'data'),'XDG_CACHE_HOME':str(private/'cache'),'XDG_CONFIG_HOME':str(private/'config'),'STARTER_TOWN_LIVE_QA_OUTPUT':str(output),'STORAGE_PREVIEW_QA_AUTH':str(fixture/'auth.json'),'STARTER_TOWN_SOURCE_CONTRACT':str(root/'server-business/Online/StarterTown/Resources/source-contract.json'),'DOTNET_ROOT':str(pathlib.Path(tools['dotnet']).parent),'LD_LIBRARY_PATH':str(pathlib.Path(tools['native']).parent)})
  hostdll=root/'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll'
  clientdll=root/'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll'
  report['binaries']={str(p):sha(p)for p in [hostdll,clientdll,pathlib.Path(tools['native'])]}
  cmd=[tools['dotnet'],str(hostdll),'--business-data',str(root/'server-business/ModernLua/data/npc-learning'),'--maps',tools['maps'],'--data-dir',str(private/'save'),'--adventure-navigation',str(root/'client/assets/maps/10025_quanzhou/navigation.json.gz'),'--starter-story-data',str(root/'server-business/Online/StarterStory/Resources'),'--city-tour-data',str(root/'server-business/Online/CityTour/Resources'),'--starter-training-data',str(root/'server-business/Online/StarterTraining/Resources'),'--starter-town-data',str(root/'server-business/Online/StarterTown/Resources'),'--starter-town-teacher-policy','new-local-teacher-anti-enthrallment0-v1','--ordinary-growth-data',str(root/'server-business/ModernLua/data/player-growth'),'--ordinary-growth-experience-data',str(root/'server-business/Online/WantedCombat/ExperienceSources'),'--novice-hunting-data',str(root/'server-business/Online/NoviceHunting/Resources'),'--ordinary-crafting-data',str(root/'server-business/Online/OrdinaryCrafting/Resources'),'--enable-starter-story','--enable-ordinary-storage','--port','0']
  with (output/'host.log').open('w')as h,(output/'client.log').open('w')as c:
   host=subprocess.Popen(cmd,cwd=root,env=env,stdout=h,stderr=subprocess.STDOUT)
   deadline=time.monotonic()+60;port=None
   while time.monotonic()<deadline:
    if host.poll() is not None:raise RuntimeError('host_failed')
    match=re.search(r'business-ui listening 127\.0\.0\.1:(\d+)',(output/'host.log').read_text())
    if match:port=match.group(1);break
    time.sleep(.1)
   if port is None:raise RuntimeError('host_health_timeout')
   client=subprocess.Popen([tools['godot'],'--audio-driver','Dummy','--path',str(root/'client'),'res://QA/StarterTownLiveAcceptance.tscn','--','--business-port',port],cwd=root,env=env,stdout=c,stderr=subprocess.STDOUT)
   client.wait(timeout=420);report['clientExitCode']=client.returncode
   if client.returncode:raise RuntimeError('client_failed')
   stop(host);report['hostExitCode']=host.returncode
   live=json.loads((output/'storage-preview-focused-report.json').read_text());assert live['success']
   storage=json.loads((output/'ordinary-storage-live-report.json').read_text());assert storage['Passed']
   report['durableSummary']=mod.durable_summary(private/'save/business-world.json')
   report['success']=True;report['checks']=len(live['cases']);report['storageChecks']=len(storage['Checks']);report['credentials']='Original random setup QA credentials read only from private fixture; no user account used; private runtime copy removed on completion'

finally:
 stop(client);stop(host)
 (output/'runner-report.json').write_text(json.dumps(report,ensure_ascii=False,indent=2))
print('STORAGE_PREVIEW_FOCUSED_PASS',report.get('checks'))
