from pathlib import Path
import json,sys,hashlib,subprocess,tempfile,os,time
repo=Path(__file__).resolve().parents[2];qa=Path(__file__).resolve().parent;sdk=Path(sys.argv[1]);v=json.loads((qa/'VERIFICATION.json').read_text());plan=[('GenericNewQuestCore', 'server-business/GenericQuestCore/core', []), ('All31MonsterRegistry', 'server-business/All31MonsterRegistry/src', []), ('Quest1201FrozenModel', 'server-business/Quest1201/model', []), ('QuestStoreDurability', 'server-business/Quest1201/durability', []), ('QuestStore', 'server-business/Quest1201/storage', ['Quest1201FrozenModel', 'QuestStoreDurability']), ('QuestAuthority', 'server-business/Quest1201/authority', ['QuestStore', 'Quest1201FrozenModel', 'QuestStoreDurability']), ('NewManualLevelLedger', 'server-business/ManualLevelLedger/core', ['GenericNewQuestCore']), ('All31Combat', 'server-business/All31Combat/core', ['All31MonsterRegistry']), ('All31ManualLevelAggregate', 'server-business/All31ManualLevelAggregate/store', ['GenericNewQuestCore', 'All31MonsterRegistry', 'Quest1201FrozenModel', 'QuestStoreDurability', 'QuestStore', 'QuestAuthority', 'NewManualLevelLedger', 'All31Combat'])]
for pin in v['sourcePins']:
 assert hashlib.sha256((repo/pin['path']).read_bytes()).hexdigest()==pin['sha256'],pin['path']
env=dict(os.environ,DOTNET_GCHeapHardLimit='0x20000000',DOTNET_CLI_TELEMETRY_OPTOUT='1');started=time.monotonic()
def invoke(args):subprocess.run([str(sdk/'dotnet')]+args,env=env,timeout=max(1,44-(time.monotonic()-started)),check=True)
with tempfile.TemporaryDirectory() as td:
 out=Path(td);globalfile=out/'ImplicitUsings.cs';globalfile.write_text(''.join('global using '+n+';\n' for n in ['System','System.Collections.Generic','System.IO','System.Linq','System.Net.Http','System.Threading','System.Threading.Tasks']))
 refs=['/reference:'+str(p) for p in (sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll')]
 for name,d,deps in plan:
  files=[repo/p['path'] for p in v['sourcePins'] if str(Path(p['path']).parent)==d]+[globalfile]
  rsp=out/(name+'.rsp');rsp.write_text('\n'.join(['/nologo','/target:library','/nullable:enable','/langversion:preview','/warnaserror+','/out:'+str(out/(name+'.dll'))]+(['/checked+'] if name=='All31Combat' else [])+refs+['/reference:'+str(out/(dep+'.dll')) for dep in deps]+list(map(str,files))))
  invoke([str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'/noconfig','@'+str(rsp)])
 source=repo/'server-business/All31ManualLevelAggregate/store';files=[source/'OrdinaryKillExperience.cs',source/'OrdinaryKillExperienceSource.cs',source/'OrdinaryKillExperienceProjection.cs',qa/'ProjectionChecks.cs',globalfile]
 rsp=out/'pure.rsp';rsp.write_text('\n'.join(['/nologo','/target:exe','/nullable:enable','/langversion:preview','/warnaserror+','/out:'+str(out/'PureChecks.dll')]+refs+['/reference:'+str(out/n) for n in ['All31Combat.dll','All31MonsterRegistry.dll']]+list(map(str,files))))
 invoke([str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'/noconfig','@'+str(rsp)])
 (out/'PureChecks.runtimeconfig.json').write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.34'}}}))
 invoke([str(out/'PureChecks.dll'),str(qa/'source-row.json')])
# No Store/Main/Auth output is loaded or executed. No embedded resources are included.
