#!/usr/bin/env python3
"""Reserved-display only; fresh normal production TCP craft UI, no player seed."""
import argparse,json,os,re,subprocess,tempfile,time,hashlib
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--tools',type=Path,required=True);p.add_argument('--output',type=Path,required=True);p.add_argument('--female',action='store_true');p.add_argument('--lease-granted',action='store_true');a=p.parse_args()
if not a.lease_granted:raise SystemExit('display lease required')
root=Path(__file__).resolve().parents[2];out=a.output.resolve();out.mkdir(parents=True,exist_ok=False);t=json.loads(a.tools.read_text());env=os.environ.copy();env.update(t['environment'])
if not env.get('DISPLAY'):raise SystemExit('existing display required')
if hashlib.sha256(Path(t['native']).read_bytes()).hexdigest()!=t['nativeSha256']:raise SystemExit('native identity changed')
report={'Passed':False,'Female':a.female,'FreshNormalAccount':True,'OriginalGsExecuted':False};host=client=None
try:
 with tempfile.TemporaryDirectory(prefix='craft-live-private-') as d:
  d=Path(d);env.update({'ORDINARY_CRAFTING_LIVE_OUTPUT':str(out),'ORDINARY_CRAFTING_FEMALE':'1' if a.female else '0','XDG_DATA_HOME':str(d/'data'),'XDG_CONFIG_HOME':str(d/'config'),'XDG_CACHE_HOME':str(d/'cache')})
  cmd=[t['dotnet'],str(root/'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll'),'--business-data',str(root/'server-business/ModernLua/data/npc-learning'),'--maps',t['maps'],'--data-dir',str(d/'save'),'--adventure-navigation',str(root/'client/assets/maps/10025_quanzhou/navigation.json.gz'),'--starter-story-data',str(root/'server-business/Online/StarterStory/Resources'),'--city-tour-data',str(root/'server-business/Online/CityTour/Resources'),'--starter-training-data',str(root/'server-business/Online/StarterTraining/Resources'),'--starter-town-data',str(root/'server-business/Online/StarterTown/Resources'),'--starter-town-teacher-policy','new-local-teacher-anti-enthrallment0-v1','--enable-starter-story','--ordinary-growth-data',str(root/'server-business/ModernLua/data/player-growth'),'--ordinary-growth-experience-data',str(root/'server-business/Online/WantedCombat/ExperienceSources'),'--ordinary-crafting-data',str(root/'server-business/Online/OrdinaryCrafting/Resources'),'--port','0']
  with (out/'host.log').open('w') as hl,(out/'client.log').open('w') as cl:
   host=subprocess.Popen(cmd,cwd=root,env=env,stdout=hl,stderr=subprocess.STDOUT);end=time.monotonic()+60;port=None
   while time.monotonic()<end:
    if host.poll() is not None:raise RuntimeError('host_start_failed')
    match=re.search(r'business-ui listening 127\.0\.0\.1:(\d+)',(out/'host.log').read_text())
    if match:port=match[1];break
    time.sleep(.1)
   if port is None:raise RuntimeError('host_timeout')
   client=subprocess.Popen([t['godot'],'--audio-driver','Dummy','--path',str(root/'client'),'res://QA/OrdinaryCraftingLiveAcceptance.tscn','--','--business-port',port],cwd=root,env=env,stdout=cl,stderr=subprocess.STDOUT)
   report['ClientExit']=client.wait(timeout=420)
   if report['ClientExit']!=0:raise RuntimeError('client_failed')
   saved=json.loads((d/'save/business-world.json').read_text());players=saved['AdventurePlayers'];assert len(players)==1
   player=next(iter(players.values()));craft=player['OrdinaryCrafting'];items=list(player['Inventory']['Items'].values())
   assert craft['Stamina']==98 and [r['Status'] for r in craft['Receipts']]==['cancelled','completed'] and len(items)==1
   report.update(Passed=True,Durable={'Stamina':98,'Receipts':['cancelled','completed'],'Items':[{'InstanceId':i['InstanceId'],'Genre':i['Genre'],'Detail':i['Detail'],'Particular':i['Particular'],'Quantity':i['Quantity']} for i in items]})
except Exception as e:report['Error']=str(e)
finally:
 for process in [client,host]:
  if process is not None and process.poll() is None:
   process.terminate()
   try:process.wait(timeout=10)
   except subprocess.TimeoutExpired:process.kill();process.wait()
 (out/'harness-report.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps(report));raise SystemExit(0 if report['Passed'] else 1)
