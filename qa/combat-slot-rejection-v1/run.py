from pathlib import Path
import os,subprocess,tempfile,sys,json
repo=Path(__file__).resolve().parents[2];qa=Path(__file__).resolve().parent;old=repo/'qa/combat-skill-record-v1';sdk=Path(sys.argv[1]);godot=Path(sys.argv[2])
# Only controlled core uses fake Godot inputs. Actual Godot API output is never executed.
with tempfile.TemporaryDirectory() as td:
 out=Path(td);hud=repo/'client/UI/GameUi.CombatTestSkillHud.cs';inp=repo/'client/UI/GameUi.CombatTestSkillInput.cs';book=repo/'client/Business/CombatTestSkillBook.cs'
 s=hud.read_text();body=s[s.index('    private bool CurrentCombatTestHudSlot'):s.index('    private void EnsureCombatTestSkillHud')]
 dispatch=out/'Dispatch.cs';dispatch.write_text('using Godot;using Jianxia2.Client.Business;namespace Jianxia2.Client.UI;public partial class GameUi{'+body+'}')
 refs=['/reference:'+str(p) for p in (sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll')];env=dict(os.environ,DOTNET_GCHeapHardLimit='0x20000000',DOTNET_CLI_TELEMETRY_OPTOUT='1')
 for name,files,kind,extra in [('core',[old/'Global.cs',old/'SharedDtos.cs',book,inp,dispatch,qa/'PureFacade.cs',qa/'Checks.cs'],'exe',[]),('api',[old/'Global.cs',old/'SharedDtos.cs',book,inp,hud,repo/'qa/combat-slot-hotkeys-v1/UiFacade.cs'],'library',['/reference:'+str(godot)])]:
  rsp=out/(name+'.rsp');rsp.write_text('\n'.join(['/nologo','/langversion:preview','/nullable:enable','/target:'+kind,'/out:'+str(out/(name+'.dll'))]+refs+extra+[str(p) for p in files]))
  subprocess.run([str(sdk/'dotnet'),str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'/noconfig','@'+str(rsp)],env=env,timeout=15,check=True)
 (out/'core.runtimeconfig.json').write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.34'}}}))
 subprocess.run([str(sdk/'dotnet'),str(out/'core.dll')],env=env,timeout=5,check=True)
