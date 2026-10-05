#!/usr/bin/env python3
"""Serial original-resource, legacy UI and station-lifecycle acceptance.
Import UI resources with the official Godot editor first. Build caches, test
credentials and save fixtures are never deliverables. Real mouse QA is separate.
"""
import argparse, hashlib, json, os, pathlib, subprocess
p=argparse.ArgumentParser()
p.add_argument('--dotnet',type=pathlib.Path,required=True)
p.add_argument('--godot',type=pathlib.Path,required=True)
p.add_argument('--output',type=pathlib.Path,required=True)
a=p.parse_args();root=pathlib.Path(__file__).resolve().parents[2];out=a.output.resolve()
if out.exists():raise SystemExit('fresh output required')
out.mkdir(parents=True)
env={**os.environ,'DOTNET_ROOT':str(a.dotnet.resolve().parent),'DOTNET_CLI_HOME':str(out/'dotnet-home'),'DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1','DOTNET_CLI_TELEMETRY_OPTOUT':'1','XDG_CACHE_HOME':str(out/'cache'),'XDG_CONFIG_HOME':str(out/'config'),'XDG_DATA_HOME':str(out/'data'),'STATION_QA_REPORT':str(out/'station-engine.json')}
env['PATH']=str(a.dotnet.resolve().parent)+os.pathsep+env.get('PATH','')
for k in ['XDG_CACHE_HOME','XDG_CONFIG_HOME','XDG_DATA_HOME']:pathlib.Path(env[k]).mkdir()
def run(cmd,name):
 q=subprocess.run([str(x) for x in cmd],cwd=root,env=env,capture_output=True,text=True,timeout=300)
 log=q.stdout+q.stderr;(out/(name+'.log')).write_text(log)
 if q.returncode or any(line.startswith('ERROR:') for line in log.splitlines()):raise SystemExit(name+' failed; see local log')
 return q.stdout
for tool,folder in [('verify_quanzhou_visual.py','original-scene'),('verify_client.py','legacy-ui')]:
 run(['python3',root/'tools/modern_lua_business'/tool,'--dotnet',a.dotnet.resolve(),'--godot',a.godot.resolve(),'--output',out/folder],folder)
 for log in (out/folder).glob('*.log'):
  assert not any(x.startswith('ERROR:') for x in log.read_text().splitlines()),str(log)
run([a.godot.resolve(),'--headless','--audio-driver','Dummy','--path',root/'client','res://QA/StationPresentationAcceptance.tscn'],'station-engine')
engine=json.loads((out/'station-engine.json').read_text());assert engine['scenarios']==12 and engine['assertions']==29 and engine['controllerAssertions']==8
config=root/'client/Business/presentation-station.json';sha=hashlib.sha256(config.read_bytes()).hexdigest()
assert sha=='e82ed8eb53829e81cc78f55b5f8a18d8f9e4e7e8bb2f89cddc22dbb02dfdfa52'
files=['client/Business/BusinessMain.cs','client/Business/StationView.cs','client/Business/StationAssets.cs','client/Business/presentation-station.json','client/UI/GameUi.Business.cs','client/QA/StationPresentationAcceptance.cs','client/QA/StationPresentationAcceptance.tscn','client/QA/BusinessMain.StationAcceptance.cs','shared/BusinessProtocol.cs','server-business/Online/BusinessServer.cs','tests/BusinessHost/Program.cs','tools/modern_lua_business/verify_station.py']
summary=dict(engine=engine,configurationSha256=sha,originalScene=json.loads((out/'original-scene/acceptance.json').read_text()),legacyUi=json.loads((out/'legacy-ui/acceptance.json').read_text()),sourceFiles={f:hashlib.sha256((root/f).read_bytes()).hexdigest() for f in files},network='Run verify_online.py separately against the same source',actualMouse='Separate live loopback scene click and business workflow evidence; not inferred from engine gates')
(out/'acceptance.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n');print(json.dumps({k:v for k,v in summary.items() if k not in ['sourceFiles','originalScene','legacyUi']},ensure_ascii=False,indent=2))
