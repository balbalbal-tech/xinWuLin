"""Prepare-only portable fixture. Never starts a process."""
from pathlib import Path
import argparse,json,hashlib,shlex
def main():
 p=argparse.ArgumentParser();p.add_argument('--sdk',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
 T=Path(__file__).resolve().parent;R=T.parents[1];sdk=a.sdk.resolve();out=a.output.resolve()
 assert not out.exists(),'Choose a fresh output directory; never overwrite'
 c=json.loads((T/'evidence/controlled.json').read_bytes());tc=json.loads((T/'evidence/toolchain.json').read_bytes())
 sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
 for x in c['source_files']:
  p=R/x['path'];assert p.stat().st_size==x['bytes'] and sha(p)==x['sha256'],str(p)
 for x in tc['compiler_and_BCL_pins']:
  p=sdk/x['path'];assert p.stat().st_size==x['bytes'] and sha(p)==x['sha256'],str(p)
 assert (sdk/'dotnet').is_file()
 out.mkdir(parents=True);(out/'bin').mkdir()
 for n in ['home','cli-home','tmp','nuget','xdg/cache','xdg/config','xdg/data','xdg/runtime']:(out/n).mkdir(parents=True,exist_ok=True)
 dll=out/'bin/NpcJournalAwaitingFilterChecks.dll';pdb=dll.with_suffix('.pdb')
 lines=['/nostdlib+','/target:exe','/deterministic+','/nullable:enable','/warnaserror+','/langversion:12.0','/debug:portable','/optimize-','/checksumalgorithm:SHA256','/embed','/out:"'+str(dll)+'"','/pdb:"'+str(pdb)+'"','/pathmap:"'+str(R)+'=/src/repository"']
 lines+=['/reference:"'+str(sdk/x['path'])+'"' for x in tc['compiler_and_BCL_pins'] if '/ref/net8.0/' in x['path']]
 lines+=['"'+str(R/x['path'])+'"' for x in c['source_files']]
 (out/'compile.rsp').write_text('\n'.join(lines)+'\n')
 dll.with_suffix('.runtimeconfig.json').write_text(json.dumps(tc['runtimeconfig'],indent=2)+'\n')
 env={'HOME':str(out/'home'),'DOTNET_CLI_HOME':str(out/'cli-home'),'TMPDIR':str(out/'tmp'),'TMP':str(out/'tmp'),'TEMP':str(out/'tmp'),'NUGET_PACKAGES':str(out/'nuget'),'DOTNET_ROOT':str(sdk),'DOTNET_ROOT_X64':str(sdk),'LANG':'C.UTF-8','LC_ALL':'C.UTF-8'}
 env.update({k:str(out/v) for k,v in {'XDG_CACHE_HOME':'xdg/cache','XDG_CONFIG_HOME':'xdg/config','XDG_DATA_HOME':'xdg/data','XDG_RUNTIME_DIR':'xdg/runtime'}.items()})
 env.update({'DOTNET_CLI_TELEMETRY_OPTOUT':'1','DOTNET_EnableDiagnostics':'0','MSBUILDDISABLENODEREUSE':'1','DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER':'1','DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE':'1','DOTNET_GCHeapHardLimit':'0x10000000','DOTNET_MULTILEVEL_LOOKUP':'0','DOTNET_NOLOGO':'1','DOTNET_ROLL_FORWARD':'Disable','DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1','DOTNET_SYSTEM_GLOBALIZATION_INVARIANT':'1','DOTNET_CLI_UI_LANGUAGE':'en-US'})
 (out/'ENVIRONMENT.json').write_text(json.dumps(env,indent=2)+'\n')
 commands=[[str(sdk/'dotnet'),str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'/noconfig','@'+str(out/'compile.rsp')],[str(sdk/'dotnet'),str(dll)]]
 text='PREPARED ONLY. Not executed. Use a separate supervisor: compile30/run15/whole90, log cap and process-group cleanup.\nUse exactly ENVIRONMENT.json rather than inherit ambient variables.\n'
 text+='\n'.join(shlex.join(c) for c in commands)+'\n'
 (out/'COMMANDS.txt').write_text(text);(out/'EXPECTED-LINES.txt').write_text('\n'.join(c['expected_lines'])+'\n')
 print(json.dumps({'status':'PREPARED_NOT_EXECUTED','sources':9,'BCL_refs':163,'output':str(out)}))
if __name__=='__main__':main()
