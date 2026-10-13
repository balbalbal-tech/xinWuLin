#!/usr/bin/env python3
"""Explicit offline Roslyn and pinned net8 reference assemblies, never restore/MSBuild/NuGet."""
from pathlib import Path
import argparse,hashlib,json,subprocess,os,fcntl,gzip,shutil
P=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);ap.add_argument('--overlay',type=Path,default=P.parents[1]);ap.add_argument('--mode',choices=['all','compile','candidate'],default='all');ap.add_argument('--mutant',type=Path);ap.add_argument('--log-name',default='compile.json');a=ap.parse_args()
R=a.root.resolve();SDK=a.sdk.resolve();O=a.out.resolve();O.mkdir(parents=True,exist_ok=True);OV=a.overlay.resolve();L=O/'logs';L.mkdir(exist_ok=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def info(p):return {'path':str(p),'bytes':p.stat().st_size,'sha256':sha(p)}
paths={}
for d in json.loads((P/'DEPENDENCIES.json').read_text())['files']:
 p=next((p for p in [R/d['path'],R/d['workspacePath']] if p.is_file()),None)
 if not p:raise FileNotFoundError(d['path'])
 assert sha(p)==d['sha256'],f'prior dependency identity changed: {p}'
 paths[d['path']]=p
for d in json.loads((P/'SDK_REFERENCES.json').read_text())['files']:
 assert sha(SDK/d['path'])==d['sha256'],f'SDK identity changed: {d["path"]}'
DOT=SDK/'dotnet';CSC=SDK/'sdk/8.0.425/Roslyn/bincore/csc.dll';REFS=sorted((SDK/'packs/Microsoft.NETCore.App.Ref/8.0.31/ref/net8.0').glob('*.dll'))
lock=open(R/'.sdk-owner.lock','a');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
if subprocess.run(['pgrep','-x','dotnet'],stdout=subprocess.DEVNULL).returncode==0:raise RuntimeError('Existing dotnet process; refusing concurrent SDK')
env=dict(os.environ,DOTNET_ROOT=str(SDK),DOTNET_CLI_HOME=str(O/'dotnet-home'),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='1',MSBUILDDISABLENODEREUSE='1')
U=O/'ImplicitUsings.g.cs';U.write_text('global using System;\nglobal using System.Collections.Generic;\nglobal using System.IO;\nglobal using System.Linq;\nglobal using System.Net.Http;\nglobal using System.Threading;\nglobal using System.Threading.Tasks;\n')
commands=[]
def compile(name,sources,references=(),exe=False):
 out=O/(name+'.dll');rsp=O/(name+'.rsp')
 opts=['/nostdlib+','/target:'+('exe' if exe else 'library'),'/langversion:12','/nullable:enable','/warnaserror+','/checked+','/optimize+','/deterministic+','/utf8output','/out:'+str(out)]
 opts+=['/reference:'+str(p) for p in REFS+list(references)]+[str(p) for p in list(sources)+[U]]
 rsp.write_text('\n'.join('"'+v+'"' for v in opts)+'\n')
 cmd=[str(DOT),'exec',str(CSC),'/noconfig','@'+str(rsp)]
 print('CSC',name,flush=True);subprocess.run(cmd,env=env,check=True)
 if exe:(O/(name+'.runtimeconfig.json')).write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.31'}}})+'\n')
 commands.append({'command':cmd,'responseFile':info(rsp),'sources':[info(p) for p in list(sources)+[U]],'references':[info(p) for p in references],'output':info(out)})
 return out
modules=['AttributePackets','ScalarPairAttributeHelpers','IndexedAttributeHelpers','CacheReset','CheckerDrain','Slot0AttributeCaller','Slot9AttributeCaller','InplaceAttributeCallers']
suites=['GsAttributePackets','GsIndexedAttributeHelpers','GsCacheReset','GsCheckerDrain','GsSlot0AttributeCaller','GsSlot9AttributeCaller']
def source(module):return [p for k,p in paths.items() if k.startswith('server/GS/'+module+'/') and k.endswith('.cs')]
def tests(suite):return [p for k,p in paths.items() if k.startswith('tests/'+suite+'/') and k.endswith('.cs')]
def link(src,name):
 dst=O/name
 if dst.exists():assert sha(dst)==sha(src),f'different existing fixture {dst}'
 else:os.link(src,dst)
(R/'.sdk-owner').write_text('checker routing explicit offline Roslyn owner\n')
try:
 prior=[]
 if a.mode=='candidate':
  baseline=json.loads((L/'prerequisite-assemblies.json').read_text())
  for d in baseline:
   p=O/d['name'];assert sha(p)==d['sha256'],f'prerequisite assembly changed: {p}';prior.append(p)
 else:
  for module in modules:prior.append(compile('GsFoundation.'+module,source(module),prior))
  (L/'prerequisite-assemblies.json').write_text(json.dumps([{'name':p.name,'sha256':sha(p)} for p in prior],indent=2)+'\n')
 routingSource=a.mutant.resolve() if a.mutant else OV/'server/GS/CheckerRouting/Recovered_CheckerRoutingSource.cs'
 routing=compile('GsFoundation.CheckerRouting',[routingSource],prior)
 if a.mode!='candidate':
  compile('GsCheckerRouting',sorted((OV/'tests/GsCheckerRouting').glob('*.cs')),prior+[routing],True)
  for suite in suites:compile(suite,tests(suite),prior,True)
 (L/a.log_name).write_text(json.dumps({'route':'Explicit offline Roslyn csc with separate real module assemblies and one raw-interface type owner; standard csproj/MSBuild NOT verified.','orchestrator':info(Path(__file__).resolve()),'sdk':info(DOT),'compiler':info(CSC),'referenceManifest':info(P/'SDK_REFERENCES.json'),'dependencyManifest':info(P/'DEPENDENCIES.json'),'oracleRunner':info(P/'run_oracle.py'),'oracleComparator':info(P/'compare_actual.py'),'commands':commands},indent=2)+'\n')
 if a.mode=='all':
  for name in ['oracle.tsv','goldens.tsv']:link(paths['tests/GsIndexedAttributeHelpers/'+name],name)
  for name in ['scenarios.json','new_exception_boundary_cases.json']:link(paths['tests/GsCheckerDrain/'+name],name)
  link(paths['tests/GsSlot9AttributeCaller/TRACE_SCENARIOS.json'],'TRACE_SCENARIOS.json')
  en=env.copy();en['SLOT0_ORACLE_DIRECTORY']=str(paths['docs/gs-slot0-caller-core-20261013/source/oracle-fixtures.json.gz'].parent);en['SLOT0_ACTUAL_RESULTS']=str(L/'legacy-slot0.actual.json')
  for suite in suites:
   cp=subprocess.run([str(DOT),str(O/(suite+'.dll'))],env=en,check=True,text=True,capture_output=True)
   print(cp.stdout,flush=True);(L/(suite+'.stdout.log')).write_text(cp.stdout+cp.stderr)
  subprocess.run([str(DOT),str(O/'GsCheckerRouting.dll'),'--identity',str(L/'assembly-identity.json')],env=env,check=True)
  cp=subprocess.run([str(DOT),str(O/'GsCheckerRouting.dll'),'--self-test'],env=env,check=True,text=True,capture_output=True);print(cp.stdout,flush=True);(L/'new-guards.stdout.log').write_text(cp.stdout+cp.stderr)
  subprocess.run(['python3',str(P/'run_oracle.py'),'--dotnet',str(DOT),'--harness',str(O/'GsCheckerRouting.dll'),'--fixtures',str(P/'source'),'--out',str(L)],env=env,check=True)
finally:(R/'.sdk-owner').write_text('released checker routing explicit offline Roslyn\n')
