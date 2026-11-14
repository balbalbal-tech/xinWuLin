from pathlib import Path
import os,subprocess,tempfile,sys
# Compile only. Never load/run the Godot output or any server entry point.
repo=Path(__file__).resolve().parents[2];sdk=Path(sys.argv[1]);godot=Path(sys.argv[2]);qa=repo/'qa/combat-skill-record-v1'
with tempfile.TemporaryDirectory() as td:
 out=Path(td);refs=sorted((sdk/'packs/Microsoft.NETCore.App.Ref').glob('*/ref/net8.0/*.dll'))
 files=[qa/'Global.cs',qa/'SharedDtos.cs',Path(__file__).with_name('UiFacade.cs'),repo/'client/Business/CombatTestSkillBook.cs',repo/'client/UI/GameUi.CombatTestSkillHud.cs',repo/'client/UI/GameUi.CombatTestSkillRange.cs']
 rsp=out/'api.rsp';rsp.write_text('\n'.join(['/nologo','/target:library','/langversion:preview','/nullable:enable','/out:'+str(out/'api.dll')]+['/reference:'+str(x) for x in refs]+['/reference:'+str(godot)]+[str(x) for x in files]))
 env=dict(os.environ,DOTNET_GCHeapHardLimit='0x20000000',DOTNET_CLI_TELEMETRY_OPTOUT='1')
 csc=next((sdk/'sdk').glob('*/Roslyn/bincore/csc.dll'))
 v=subprocess.run([str(sdk/'dotnet'),str(csc),'/noconfig','@'+str(rsp)],env=env,timeout=20);raise SystemExit(v.returncode)
