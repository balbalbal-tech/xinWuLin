# Offline direct-csc narrow checks. Never executes Godot or Main.
import argparse,os,json,subprocess,tempfile
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--dotnet-root',required=True);p.add_argument('--godotsharp',required=True);a=p.parse_args();q=Path(__file__).resolve().parent;root=q.parents[1];sdk=Path(a.dotnet_root).resolve();godot=Path(a.godotsharp).resolve();csc=sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll';refs=sorted((sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'));assert len(refs)>100 and csc.is_file() and godot.is_file();env=dict(os.environ,DOTNET_GCHeapHardLimit='0x20000000',DOTNET_CLI_TELEMETRY_OPTOUT='1')
with tempfile.TemporaryDirectory(prefix='target-motion-') as tmp:
 out=Path(tmp);common=[q/'Global.cs',q/'Facades.cs',root/'shared/New_ConfiguredMapScopedFieldPresentation.cs',root/'shared/New_FieldWindupPresentation.cs',root/'client/Business/NewConfiguredTargetHudProjection.cs',root/'client/Business/FieldAi/NewFieldMapScopedSnapshotAssembler.cs']
 for name,files in [('core',common+[q/'Checks.cs']),('api',common+[q/'UiFacade.cs',q/'MainFacade.cs',root/'client/Business/New_ConfiguredWorldMain.TargetHud.cs',root/'client/UI/NewConfiguredSourceHudView.Target.cs'])]:
  lines=['/nologo','/nostdlib+','/nullable:enable','/langversion:12','/target:'+('exe' if name=='core' else 'library'),'/out:'+str(out/(name+'.dll'))]+['/reference:'+str(x) for x in refs]
  if name=='api':lines+=['/reference:'+str(godot)]
  rsp=out/(name+'.rsp');rsp.write_text('\n'.join(lines+list(map(str,files)))+'\n');subprocess.run([str(sdk/'dotnet'),str(csc),'/noconfig','@'+str(rsp)],env=env,check=True,timeout=20)
 (out/'core.runtimeconfig.json').write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.34'}}}));subprocess.run([str(sdk/'dotnet'),str(out/'core.dll')],env=env,check=True,timeout=10)
