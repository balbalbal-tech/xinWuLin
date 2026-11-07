from pathlib import Path
import os,sys,subprocess,time,socket,json,shutil
import argparse
parser=argparse.ArgumentParser(description="Native explicit portal round trip through actual configured-world Main and Host")
parser.add_argument('--client-project',type=Path,required=True)
parser.add_argument('--host-bin',type=Path,required=True)
parser.add_argument('--controller',type=Path,required=True)
parser.add_argument('--output',type=Path,required=True,help="Fresh isolated attempt directory; must not exist")
parser.add_argument('--godot',required=True,help="Godot4.6.3 Mono executable")
parser.add_argument('--dotnet',default='dotnet')
args=parser.parse_args()
client=args.client_project.resolve();host=args.host_bin.resolve();controller=args.controller.resolve();session=args.output.resolve()
driver=client/'QA/ConfiguredWorldPortalTravel.gd'
for required in [client/'project.godot',driver,host/'Jianxia2.BusinessHost.dll',host/'Jianxia2.Shared.dll',controller,
                 client/'assets/maps/10025_quanzhou/navigation.json.gz',client/'assets/ui/source/worldmap/local/25.png',client/'assets/maps/10008_quanzhoufuxi/map.json']:
 if not required.is_file():raise SystemExit('Missing required input: '+str(required))
session.mkdir(parents=True,exist_ok=False)
shutil.copyfile(__file__,session/'executed-runner.py');shutil.copyfile(driver,session/'executed-driver.gd')
with socket.socket() as sock:
 sock.bind(('127.0.0.1',0));port=sock.getsockname()[1]
env=dict(os.environ,HOST_BIN=str(host),SCENE_SESSION=str(session),SCENE_PORT=str(port),SCENE_MAPS=str(client/'assets/maps'))
# Keep Linux HOME/XDG/temp writes inside this fresh disposable attempt as well.
for key,folder in {'HOME':'home','XDG_DATA_HOME':'data','XDG_CONFIG_HOME':'config','XDG_CACHE_HOME':'cache','XDG_RUNTIME_DIR':'xdg','TMPDIR':'tmp','TMP':'tmp','TEMP':'tmp'}.items():
 directory=session/'runtime'/folder;directory.mkdir(parents=True,exist_ok=True,mode=0o700);env[key]=str(directory)
hp=None;gp=None;failure=None
try:
 with (session/'host.log').open('w') as log:hp=subprocess.Popen([args.dotnet,str(controller)],env=env,stdout=log,stderr=subprocess.STDOUT)
 end=time.monotonic()+10
 while time.monotonic()<end:
  if hp.poll() is not None:raise RuntimeError('Host exited before ready')
  if 'POINT_SCENE_READY' in (session/'host.log').read_text():break
  time.sleep(.1)
 else:raise RuntimeError('Host startup timeout')
 command=[args.godot,'--headless','--path',str(client),'--script','res://QA/ConfiguredWorldPortalTravel.gd','--',
  '--configured-world-profile','new-configured-world-v1','--configured-world-config',str(session/'configuration.json'),
  '--configured-world-population',str(session/'population.json'),'--configured-world-token-file',str(session/'save/new-configured-world.access-token'),'--port',str(port)]
 with (session/'godot.log').open('w') as log:gp=subprocess.Popen(command,env=env,stdout=log,stderr=subprocess.STDOUT)
 end=time.monotonic()+60
 while time.monotonic()<end:
  content=(session/'godot.log').read_text(errors='replace')
  if any(text in content for text in ['ERROR:','SCRIPT ERROR','InputRejected','NEW 世界未就绪']):raise RuntimeError('first client error: stop without retry')
  if gp.poll() is not None:break
  time.sleep(.1)
 else:raise RuntimeError('bounded scene timeout')
 if gp.returncode!=0:raise RuntimeError('Godot exit '+str(gp.returncode))
 assert json.loads((session/'MAIN-TRAVEL-RESULT.json').read_text())['passed']
 (session/'stop.signal').touch();hp.wait(timeout=4)
 if hp.returncode!=0:raise RuntimeError('Host shutdown exit '+str(hp.returncode))
 target=json.loads((session/'target.json').read_text());saved=json.loads((session/'save/new-configured-world.character.json').read_text())
 position=saved['position']
 assert position['clientMapId']==25 and position['mapEpoch']==13 and position['revision']==23,position
 assert abs(position['x']-target['startX'])<.01 and abs(position['z']-target['startZ'])<.01,position
 proof={'passed':True,'actualMainToHost':True,'persistedFinalPosition':position,'twoExplicitTravelRevisions':True,'noImplicitArrivalTravel':True,'syntheticConfigurationPopulationInitialSave':True,'originalMap25And8Assets':True}
 (session/'PERSISTED-TRAVEL-RESULT.json').write_text(json.dumps(proof,indent=2));print(json.dumps(proof),flush=True)
except BaseException as error:
 failure=repr(error);print(failure,flush=True)
 if (session/'godot.log').exists():print((session/'godot.log').read_text(errors='replace')[-10000:],flush=True)
 if (session/'host.log').exists():print((session/'host.log').read_text(errors='replace')[-4000:],flush=True)
 raise
finally:
 if gp is not None and gp.poll() is None:
  (session/'abort.signal').touch()
  try:gp.wait(timeout=1.5)
  except subprocess.TimeoutExpired:
   gp.terminate()
   try:gp.wait(timeout=2)
   except subprocess.TimeoutExpired:gp.kill();gp.wait()
 (session/'stop.signal').touch()
 if hp is not None and hp.poll() is None:
  try:hp.wait(timeout=3)
  except subprocess.TimeoutExpired:hp.terminate();hp.wait(timeout=3)
 (session/'RESULT.json').write_text(json.dumps({'failure':failure,'hostBin':str(host),'controller':str(controller),'godotExit':None if gp is None else gp.returncode,'hostExit':None if hp is None else hp.returncode},indent=2))
