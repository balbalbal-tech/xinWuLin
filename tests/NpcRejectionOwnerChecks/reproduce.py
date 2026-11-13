#!/usr/bin/env python3
"""Prepare-only portable recipe. Requires an installed SDK; never starts a process."""
import argparse,hashlib,json
from pathlib import Path
R=Path(__file__).resolve().parent
def main():
 p=argparse.ArgumentParser(description='Generate pinned compiler inputs and command text only; no compilation or execution.')
 p.add_argument('--dotnet-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True)
 a=p.parse_args();sdk=a.dotnet_root.resolve();out=a.output.resolve()
 assert not out.exists(),'use a fresh preparation directory'
 dotnet=sdk/'dotnet';csc=sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'
 refs=sorted((sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'))
 record=json.loads((R/'RECORDED.json').read_bytes())
 assert dotnet.is_file() and csc.is_file() and len(refs)==163,'required installed SDK/ref pack missing'
 assert hashlib.sha256(csc.read_bytes()).hexdigest()==record['compiler_sha256'],'compiler differs from recorded build'
 sources=[R/x['path'] for x in record['compiled_sources']]
 for f,x in zip(sources,record['compiled_sources']):assert hashlib.sha256(f.read_bytes()).hexdigest()==x['sha256'] and f.stat().st_size==x['bytes']
 out.mkdir(parents=True);(out/'bin').mkdir()
 dll=out/'bin/NpcRejectionOwnerRegression.dll';pdb=dll.with_suffix('.pdb')
 cfg={'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.34'},'rollForward':'Disable','configProperties':{'System.GC.Server':False,'System.Reflection.Metadata.MetadataUpdater.IsSupported':False,'System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization':False}}}
 dll.with_suffix('.runtimeconfig.json').write_text(json.dumps(cfg,indent=2)+'\n')
 rsp=['/nostdlib+','/target:exe','/deterministic+','/nullable:enable','/warnaserror+','/langversion:12.0','/debug:portable','/optimize-','/checksumalgorithm:SHA256','/embed','/out:"'+str(dll)+'"','/pdb:"'+str(pdb)+'"','/pathmap:"'+str(R)+'=/src/npc-rejection-owner"']+['/reference:"'+str(f)+'"' for f in refs]+['"'+str(f)+'"' for f in sources]
 (out/'compile.rsp').write_text('\n'.join(rsp)+'\n')
 env={'DOTNET_ROOT':str(sdk),'DOTNET_ROOT_X64':str(sdk),'DOTNET_MULTILEVEL_LOOKUP':'0','DOTNET_ROLL_FORWARD':'Disable','DOTNET_CLI_TELEMETRY_OPTOUT':'1','DOTNET_EnableDiagnostics':'0','MSBUILDDISABLENODEREUSE':'1','DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1','DOTNET_NOLOGO':'1','DOTNET_CLI_UI_LANGUAGE':'en-US','DOTNET_SYSTEM_GLOBALIZATION_INVARIANT':'1','DOTNET_GCHeapHardLimit':'0x10000000','LANG':'C.UTF-8','LC_ALL':'C.UTF-8'}
 for key in ['HOME','DOTNET_CLI_HOME','XDG_CONFIG_HOME','XDG_DATA_HOME','XDG_CACHE_HOME','XDG_RUNTIME_DIR','TMPDIR','TMP','TEMP']:
  env[key]=str(out/('environment/'+key.lower()))
 commands=[{'name':'compile','argv':[str(dotnet),str(csc),'/noconfig','@'+str(out/'compile.rsp')],'intended_timeout_seconds':30},{'name':'regression','argv':[str(dotnet),str(dll)],'intended_timeout_seconds':15}]
 (out/'ENVIRONMENT.json').write_text(json.dumps(env,indent=2,sort_keys=True)+'\n')
 (out/'COMMANDS.json').write_text(json.dumps({'status':'PREPARED_NOT_EXECUTED','cwd':str(out),'environment_file':'ENVIRONMENT.json','commands':commands,'expected_new_outputs':[str(dll),str(pdb)],'requires_separate_supervised_execution':True},indent=2)+'\n')
 (out/'COMMANDS.txt').write_text('PREPARE ONLY. Nothing was compiled or executed.\nUse a separately reviewed supervisor with ENVIRONMENT.json; create its environment directories first.\n'+ '\n'.join(c['name']+': '+json.dumps(c['argv']) for c in commands)+'\nBudgets are intended metadata, not enforced by this generator.\n')
 print(json.dumps({'status':'PREPARED_NOT_EXECUTED','compiled_sources':len(sources),'references':len(refs),'prepared_directory':str(out),'SDK_started':False}))
if __name__=='__main__':main()
