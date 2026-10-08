#!/usr/bin/env python3
"""Bounded production TCP appearance wiring. Requires an existing granted display."""
import os,json,pathlib,subprocess,tempfile,time,re,hashlib,sys
root=pathlib.Path(__file__).resolve().parents[2]
output=pathlib.Path(sys.argv[1]).resolve();output.mkdir(parents=True,exist_ok=False)
tools=json.loads(pathlib.Path(sys.argv[2]).read_text())
sha=lambda p:hashlib.sha256(pathlib.Path(p).read_bytes()).hexdigest()
assert sha(tools['native'])==tools['nativeSha256']
assert os.environ.get('DISPLAY') or os.environ.get('WAYLAND_DISPLAY'),'existing_display_required'
os.umask(0o077)
host=client=None
report={'success':False,'scope':'Fresh normal male/female creation and actual TCP role-bag appearance binding; no story progression or seed','originalGsExecuted':False}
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
  env.update({'XDG_DATA_HOME':str(private/'data'),'XDG_CACHE_HOME':str(private/'cache'),'XDG_CONFIG_HOME':str(private/'config'),'ROLE_BAG_LIVE_OUTPUT':str(output),'DOTNET_ROOT':str(pathlib.Path(tools['dotnet']).parent),'LD_LIBRARY_PATH':str(pathlib.Path(tools['native']).parent)})
  hostdll=root/'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll'
  clientdll=root/'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll'
  report['binaries']={str(p):sha(p)for p in [hostdll,clientdll,pathlib.Path(tools['native'])]}
  cmd=[tools['dotnet'],str(hostdll),'--business-data',str(root/'server-business/ModernLua/data/npc-learning'),'--maps',tools['maps'],'--data-dir',str(private/'save'),'--adventure-navigation',str(root/'client/assets/maps/10025_quanzhou/navigation.json.gz'),'--starter-story-data',str(root/'server-business/Online/StarterStory/Resources'),'--city-tour-data',str(root/'server-business/Online/CityTour/Resources'),'--starter-training-data',str(root/'server-business/Online/StarterTraining/Resources'),'--starter-town-data',str(root/'server-business/Online/StarterTown/Resources'),'--starter-town-teacher-policy','new-local-teacher-anti-enthrallment0-v1','--ordinary-growth-data',str(root/'server-business/ModernLua/data/player-growth'),'--ordinary-growth-experience-data',str(root/'server-business/Online/WantedCombat/ExperienceSources'),'--novice-hunting-data',str(root/'server-business/Online/NoviceHunting/Resources'),'--ordinary-crafting-data',str(root/'server-business/Online/OrdinaryCrafting/Resources'),'--enable-starter-story','--port','0']
  with (output/'host.log').open('w')as h,(output/'client.log').open('w')as c:
   host=subprocess.Popen(cmd,cwd=root,env=env,stdout=h,stderr=subprocess.STDOUT)
   deadline=time.monotonic()+60;port=None
   while time.monotonic()<deadline:
    if host.poll() is not None:raise RuntimeError('host_failed')
    match=re.search(r'business-ui listening 127\.0\.0\.1:(\d+)',(output/'host.log').read_text())
    if match:port=match.group(1);break
    time.sleep(.1)
   if port is None:raise RuntimeError('host_health_timeout')
   client=subprocess.Popen([tools['godot'],'--audio-driver','Dummy','--path',str(root/'client'),'res://QA/RoleBagPreviewLiveAcceptance.tscn','--','--business-port',port],cwd=root,env=env,stdout=c,stderr=subprocess.STDOUT)
   client.wait(timeout=420);report['clientExitCode']=client.returncode
   if client.returncode:raise RuntimeError('client_failed')
   stop(host);report['hostExitCode']=host.returncode
   live=json.loads((output/'live-report.json').read_text());assert live['success']
   saved=json.loads((private/'save/business-world.json').read_text());players=saved['AdventurePlayers'];assert len(players)==2
   report['savedPlayers']=[{'characterId':int(k),'appearanceId':p['AppearanceId'],'gender':p['Gender'],'experience':p['Experience'],'level':saved['Gameplay']['Actors'][k]['Level']}for k,p in players.items()]
   assert sorted(p['gender']for p in report['savedPlayers'])==['female','male']
   assert all(p['level']==1 and p['experience']==0 for p in report['savedPlayers'])
   report['success']=True;report['checks']=len(live['cases']);report['credentials']='Random QA credentials kept only in client memory; private temporary server save removed at end; no user account used'
finally:
 stop(client);stop(host)
 (output/'runner-report.json').write_text(json.dumps(report,ensure_ascii=False,indent=2))
print('ROLE_BAG_PRODUCTION_LIVE_PASS',report.get('checks'))
