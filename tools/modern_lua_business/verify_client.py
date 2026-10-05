#!/usr/bin/env python3
"""Rebuild and run the explicit Godot UI protocol-state test scene, serially.
This is distinct from documented real mouse/keyboard business acceptance.
"""
import argparse,hashlib,json,os,pathlib,subprocess
p=argparse.ArgumentParser();p.add_argument('--dotnet',type=pathlib.Path,required=True);p.add_argument('--godot',type=pathlib.Path,required=True);p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args()
root=pathlib.Path(__file__).resolve().parents[2];out=a.output.resolve()
if out.exists():raise SystemExit('fresh output required')
out.mkdir(parents=True)
env={**os.environ,'DOTNET_ROOT':str(a.dotnet.resolve().parent),'DOTNET_CLI_HOME':str(out/'dotnet-home'),'DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1','DOTNET_CLI_TELEMETRY_OPTOUT':'1','XDG_CACHE_HOME':str(out/'cache'),'XDG_CONFIG_HOME':str(out/'config'),'XDG_DATA_HOME':str(out/'data'),'BUSINESS_UI_QA_REPORT':str(out/'engine.json')}
env['PATH']=str(a.dotnet.resolve().parent)+os.pathsep+env.get('PATH','')
for key in ['XDG_CACHE_HOME','XDG_CONFIG_HOME','XDG_DATA_HOME']:pathlib.Path(env[key]).mkdir()
def run(command,name):
 r=subprocess.run([str(x) for x in command],cwd=root,env=env,capture_output=True,text=True,timeout=240)
 (out/(name+'.log')).write_text(r.stdout+r.stderr)
 if r.returncode:raise SystemExit(name+' failed; inspect local log')
 return r.stdout
baseline={'client/Jianxia2.Client.csproj':'9f17570d953c07649b791e9b71300790c33706ad','client/Main.cs':'5962d49e71928d38a5fd2740dac56ca1a43baf09','client/Main.tscn':'1700f2608b5c2b2567fb32ff068887eb803c71d8','client/project.godot':'4d363ebc26611a34575eff0bec543a4c6c7701f2','client/Networking/GameConnection.cs':'ac3136ef0f553f4f621c5f53ea767d43f620be51'}
for name,expected in baseline.items():
 b=(root/name).read_bytes();assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==expected,name
version=run([a.godot.resolve(),'--version'],'godot-version').strip()
assert version.startswith('4.6.3.stable.mono.official.')
run([a.dotnet.resolve(),'build',root/'client/Jianxia2.Client.csproj','-t:Rebuild','-m:1','--nologo'],'client-rebuild')
run([a.godot.resolve(),'--headless','--audio-driver','Dummy','--path',root/'client','res://QA/BusinessUiAcceptance.tscn'],'engine-test')
report=json.loads((out/'engine.json').read_text());assert report['scenarios']==12 and report['assertions']==22
files=['client/Business/BusinessMain.cs','client/Business/Business.tscn','client/UI/GameUi.Business.cs','client/UI/GameUi.Source.cs','client/UI/GameUi.SourceCharacters.cs','client/UI/GameUi.Views.cs','client/QA/BusinessMain.Acceptance.cs','client/QA/BusinessUiAcceptance.cs','client/QA/BusinessUiAcceptance.tscn','tools/modern_lua_business/verify_client.py']
summary=dict(godotVersion=version,engine=report,sourceFiles={f:hashlib.sha256((root/f).read_bytes()).hexdigest() for f in files},manualBusinessFlow='See GODOT_BUSINESS_UI_VALIDATION.md; never inferred from this scripted peer test',legacyDefaultEntryUnchanged=True,unchangedOriginalGitBlobs=baseline)
(out/'acceptance.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n');print(json.dumps(summary,ensure_ascii=False,indent=2))
