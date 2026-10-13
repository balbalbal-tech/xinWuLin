#!/usr/bin/env python3
"""Offline explicit Roslyn compile; NO restore/MSBuild/NuGet. Requires prior frozen modules."""
from pathlib import Path
import argparse,hashlib,json,subprocess,os,fcntl,gzip,shutil
P=Path(__file__).resolve().parent
A=argparse.ArgumentParser();A.add_argument('--root',type=Path,required=True);A.add_argument('--sdk',type=Path,required=True);A.add_argument('--out',type=Path,required=True);A.add_argument('--overlay',type=Path,default=P.parents[1]);A.add_argument('--fixtures',type=Path,default=P/'independent');A.add_argument('--formal',action='store_true');A.add_argument('--lock-root',type=Path);A.add_argument('--mode',choices=['all','compile','candidate'],default='all');A.add_argument('--mutant',type=Path);A.add_argument('--log-name',default='compile.json');a=A.parse_args()
R=a.root.resolve();SDK=a.sdk.resolve();O=a.out.resolve();O.mkdir(parents=True,exist_ok=True);OV=a.overlay.resolve();F=a.fixtures.resolve();log=O/'logs';log.mkdir(exist_ok=True)
from fixture_transport import materialize_tree,dependency_transports
SOURCE_P=P;P=materialize_tree(P,O/'transport-docs')
if F==SOURCE_P/'independent':F=P/'independent'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def info(p):return {'path':str(p),'bytes':p.stat().st_size,'sha256':sha(p)}
dependency_manifest=json.loads((P/'DEPENDENCIES.json').read_text());deps=dependency_manifest['files'];paths={}
for d in deps:
 choices=[R/d['path']] if a.formal else [R/d['path'],R/d['workspacePath']];p=next((p for p in choices if p.is_file()),None)
 if not p:raise FileNotFoundError(d['path'])
 assert sha(p)==d['sha256'],f'dependency identity changed: {p}'
 paths[d['path']]=p
dependency_transports(R,O/'dependency-transport',dependency_manifest,paths)
spec=json.loads((P/'SDK_REFERENCES.json').read_text())
for d in spec['files']:
 assert sha(SDK/d['path'])==d['sha256'],f'SDK identity changed {d["path"]}'
DOT=SDK/'dotnet';CSC=SDK/'sdk/8.0.425/Roslyn/bincore/csc.dll';refs=sorted((SDK/'packs/Microsoft.NETCore.App.Ref/8.0.31/ref/net8.0').glob('*.dll'))
lockRoot=(a.lock_root or Path(os.environ.get('GS_SDK_LOCK_ROOT',str(R)))).resolve();lock=open(lockRoot/'.sdk-owner.lock','a');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
if subprocess.run(['pgrep','-x','dotnet'],stdout=subprocess.DEVNULL).returncode==0:raise RuntimeError('Existing dotnet process; refuse concurrency')
env=dict(os.environ,DOTNET_ROOT=str(SDK),DOTNET_CLI_HOME=str(O/'dotnet-home'),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='1',MSBUILDDISABLENODEREUSE='1')
U=O/'ImplicitUsings.g.cs';U.write_text('global using System;\nglobal using System.Collections.Generic;\nglobal using System.IO;\nglobal using System.Linq;\nglobal using System.Net.Http;\nglobal using System.Threading;\nglobal using System.Threading.Tasks;\n')
commands=[]
def compile(name,sources,references=[],exe=False):
 out=O/(name+'.dll');rsp=O/(name+'.rsp');opts=['/nostdlib+','/target:'+('exe' if exe else 'library'),'/langversion:12','/nullable:enable','/warnaserror+','/checked+','/optimize+','/deterministic+','/utf8output','/out:'+str(out)]
 opts+=['/reference:'+str(p) for p in refs+references]+[str(p) for p in sources+[U]]
 rsp.write_text('\n'.join('"'+v+'"' for v in opts)+'\n')
 cmd=[str(DOT),'exec',str(CSC),'/noconfig','@'+str(rsp)];print('CSC',name,flush=True);subprocess.run(cmd,env=env,check=True)
 if exe:(O/(name+'.runtimeconfig.json')).write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.31'}}},indent=2)+'\n')
 commands.append({'command':cmd,'responseFile':info(rsp),'sources':[info(p) for p in sources+[U]],'references':[info(p) for p in references],'output':info(out)})
 return out
base=[p for k,p in paths.items() if k.startswith('server/') and k.endswith('.cs')]
new=[OV/'server/GS/InplaceAttributeCallers/IRecovered_CheckerRawMemory.cs',a.mutant.resolve() if a.mutant else OV/'server/GS/InplaceAttributeCallers/Recovered_InplaceAttributeCallers.cs']
(lockRoot/'.sdk-owner').write_text('in-place callers offline Roslyn owner\n')
try:
 module=compile('GsInplaceCallers.Candidate',base+new)
 if a.mode!='candidate':
  compile('GsInplaceCallers.Baseline',base)
  compile('GsInplaceAttributeCallers',[OV/'tests/GsInplaceAttributeCallers/Program.cs'],[module],True)
  for s in range(1,7):compile(f'GsSlot{s}AttributeCaller',[p for k,p in paths.items() if k.startswith(f'tests/GsSlot{s}AttributeCaller/') and k.endswith('.cs')],[module],True)
 (log/a.log_name).write_text(json.dumps({'orchestrator':info(Path(__file__).resolve()),'harnessSource':info(OV/'tests/GsInplaceAttributeCallers/Program.cs'),'route':'Explicit offline Roslyn, not standard csproj/MSBuild build','sdk':info(DOT),'compiler':info(CSC),'referencesManifest':info(P/'SDK_REFERENCES.json'),'commands':commands},indent=2)+'\n')
 if a.mode=='all':
  # Existing large fixtures are read in place; no large gzip is expanded on disk.
  # Legacy slot1/2 hardcoded AppContext filenames receive hardlinks, never edited.
  def link(src,name):
   dst=O/name
   if dst.exists():
    assert sha(dst)==sha(src),f'different existing fixture {dst}'
   else:os.link(src,dst)
  for k,p in paths.items():
   if k.startswith('tests/GsSlot1AttributeCaller/') and k.endswith('.json'):link(p,p.name)
  link(paths['docs/gs-slot2-caller-core-20261013/source/oracle/linked_scenarios.json'],'LINKED_FIXTURES.json')
  for s in range(1,7):
   en=env.copy();k=f'docs/gs-slot{s}-caller-core-20261013/source/oracle/'
   if s in [2,3]:en[f'SLOT{s}_FIXTURE']=str(paths[k+('source_scenarios.json.gz' if s==3 else 'source_scenarios.json')])
   if s==3:en['SLOT3_LINKED_FIXTURE']=str(paths[k+'linked_scenarios.json'])
   if s>=4:en[f'SLOT{s}_ORACLE_DIRECTORY']=str(next(v.parent for key,v in paths.items() if key.startswith(k)))
   en[f'SLOT{s}_ACTUAL_RESULTS']=str(log/f'legacy-slot{s}.actual.json')
   cmd=[str(DOT),str(O/f'GsSlot{s}AttributeCaller.dll')];subprocess.run(cmd,env=en,check=True)
   legacy=log/f'legacy-slot{s}.actual.json'
   with legacy.open('rb') as src,(log/f'legacy-slot{s}.actual.json.gz').open('wb') as zipped,gzip.GzipFile(fileobj=zipped,mode='wb',mtime=0,compresslevel=9) as dst:shutil.copyfileobj(src,dst)
   legacy.unlink()
  freeze=json.loads((F/'FREEZE.json').read_text());fhash={d['path']:d['sha256'] for d in freeze['files']}
  for entry in freeze['files']:
   assert sha(F/entry['path'])==entry['sha256'],f'Frozen oracle artifact changed: {entry["path"]}'
  for name in ['source','new_guards']:
   inp=F/(name+'.inputs.jsonl.gz');out=log/(name+'.actual.jsonl.gz')
   subprocess.run([str(DOT),str(O/'GsInplaceAttributeCallers.dll'),str(inp),str(out),fhash[inp.name]],env=env,check=True)
   subprocess.run(['python3',str(P/'compare_actual.py'),str(F/(name+'.expected.jsonl.gz')),str(out),'--output',str(log/(name+'.comparison.json'))],check=True)
  for kind in ['Candidate','Baseline']:subprocess.run([str(DOT),str(O/'GsInplaceAttributeCallers.dll'),'--dump-il',str(log/(kind.lower()+'.il.json')),str(O/f'GsInplaceCallers.{kind}.dll')],env=env,check=True)
  subprocess.run(['python3',str(P/'verify_identity.py'),'--logs',str(log),'--output',str(log/'old-method-identity.json')],check=True)
finally:(lockRoot/'.sdk-owner').write_text('released in-place callers offline Roslyn\n')
