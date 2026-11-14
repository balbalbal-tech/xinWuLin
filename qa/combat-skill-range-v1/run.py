# Offline direct-csc narrow check. Does not start Godot, server, network or Store.
import argparse,os,json,subprocess,tempfile
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--dotnet-root',required=True);p.add_argument('--godotsharp',required=True);a=p.parse_args()
q=Path(__file__).resolve().parent;root=q.parents[1];sdk=Path(a.dotnet_root).resolve();godot=Path(a.godotsharp).resolve();csc=sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll';refs=sorted((sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'));assert len(refs)>100 and csc.is_file() and godot.is_file()
env=dict(os.environ,DOTNET_GCHeapHardLimit='0x20000000',DOTNET_CLI_TELEMETRY_OPTOUT='1')
with tempfile.TemporaryDirectory(prefix='range-check-') as tmp:
 out=Path(tmp);packet=out/'PacketFacade.cs';s=(q/'Facades.cs').read_text();packet.write_text(s[s.index('namespace Jianxia2.Shared'):s.index('namespace Jianxia2.BusinessHost.CombatTest')])
 common=[q/'Global.cs',q/'SharedDtos.cs',root/'shared/CombatTestSkillSyncCodec.cs',root/'shared/CombatTestSkillRangeProtocol.cs',root/'client/Business/CombatTestSkillRangeCache.cs']
 core=common+[q/'Facades.cs',q/'Checks.cs',root/'server-business/Online/BusinessServer.CombatTestSkillRange.cs']
 api=common+[packet,q/'ClientFacade.cs',root/'client/Business/BusinessMain.CombatTestSkillRange.cs',root/'client/UI/GameUi.CombatTestSkillRange.cs']
 for name,files in [('core',core),('api',api)]:
  lines=['/nologo','/nostdlib+','/nullable:enable','/langversion:12','/target:'+('exe' if name=='core' else 'library'),'/out:'+str(out/(name+'.dll'))]+['/reference:'+str(x) for x in refs]
  if name=='api':lines+=['/reference:'+str(godot)]
  rsp=out/(name+'.rsp');rsp.write_text('\n'.join(lines+list(map(str,files)))+'\n');subprocess.run([str(sdk/'dotnet'),str(csc),'/noconfig','@'+str(rsp)],env=env,check=True,timeout=20)
 (out/'core.runtimeconfig.json').write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.34'}}}))
 subprocess.run([str(sdk/'dotnet'),str(out/'core.dll')],env=env,check=True,timeout=10)
