from pathlib import Path
import os,subprocess,tempfile,sys,json
repo=Path(__file__).resolve().parents[2];qa=Path(__file__).resolve().parent;sdk=Path(sys.argv[1]);godot=Path(sys.argv[2]);old=repo/'qa/combat-skill-record-v1'
files=[repo/x['path'] for x in json.loads((qa/'VERIFICATION.json').read_text())['sourcePins']]
env=dict(os.environ,DOTNET_GCHeapHardLimit='0x20000000',DOTNET_CLI_TELEMETRY_OPTOUT='1')
with tempfile.TemporaryDirectory() as td:
 out=Path(td);refs=['/reference:'+str(p) for p in (sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll')]
 for mode in ['pure','api']:
  target=out/(mode+'.dll');sources=([repo/'client/Business/CombatTestSkillBook.cs',repo/'client/Business/CombatTestLearnedDirectory.cs',qa/'Checks.cs'] if mode=='pure' else files+[qa/'OuterFacade.cs'])+[old/'Global.cs',old/'SharedDtos.cs']
  rsp=out/(mode+'.rsp');rsp.write_text('\n'.join(['/nologo','/target:'+('exe' if mode=='pure' else 'library'),'/nullable:enable','/langversion:preview','/out:'+str(target)]+refs+([] if mode=='pure' else ['/reference:'+str(godot)])+list(map(str,sources))))
  subprocess.run([str(sdk/'dotnet'),str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'/noconfig','@'+str(rsp)],env=env,timeout=15,check=True)
  if mode=='pure':
   (out/'pure.runtimeconfig.json').write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.34'}}}))
   subprocess.run([str(sdk/'dotnet'),str(target)],env=env,timeout=5,check=True)
# API output is deliberately never executed.
