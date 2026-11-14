from pathlib import Path
import os,subprocess,tempfile,sys,json
repo=Path(__file__).resolve().parents[2];qa=Path(__file__).resolve().parent;sdk=Path(sys.argv[1]);pins=json.loads((qa/'VERIFICATION.json').read_text())['sourcePins']['files']
with tempfile.TemporaryDirectory() as td:
 out=Path(td);contracts=out/'CommonContracts.cs';source=(repo/'server-business/Online/FieldAi/NewFieldAiController.cs').read_text();contracts.write_text(source.split('// No Host/wire hook')[0])
 files=[repo/x['path'] for x in pins]+[contracts,repo/'qa/field-ai-arrival-v1/Global.cs',qa/'Exterior.cs',qa/'Checks.cs']
 refs=['/reference:'+str(p) for p in (sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll')];rsp=out/'core.rsp';rsp.write_text('\n'.join(['/nologo','/target:exe','/nullable:enable','/langversion:preview','/out:'+str(out/'core.dll')]+refs+[str(p) for p in files]))
 env=dict(os.environ,DOTNET_GCHeapHardLimit='0x20000000',DOTNET_CLI_TELEMETRY_OPTOUT='1')
 subprocess.run([str(sdk/'dotnet'),str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'/noconfig','@'+str(rsp)],env=env,timeout=30,check=True)
 (out/'core.runtimeconfig.json').write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.34'}}}))
 subprocess.run([str(sdk/'dotnet'),str(out/'core.dll')],env=env,timeout=10,check=True)
