#!/usr/bin/env python3
"""Explicit offline Roslyn, pinned local net8 references. No restore/NuGet/MSBuild."""
from pathlib import Path
import argparse,hashlib,json,subprocess,os,fcntl
P=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);ap.add_argument('--overlay',type=Path,default=P.parents[1]);ap.add_argument('--source',type=Path,default=P/'source');ap.add_argument('--mode',choices=['all','compile','candidate'],default='all');ap.add_argument('--mutant',type=Path);a=ap.parse_args()
R=a.root.resolve();SDK=a.sdk.resolve();O=a.out.resolve();O.mkdir(parents=True,exist_ok=True);OV=a.overlay.resolve();L=O/'logs';L.mkdir(exist_ok=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def info(p):return {'path':str(p),'bytes':p.stat().st_size,'sha256':sha(p)}
paths={}
for d in json.loads((P/'DEPENDENCIES.json').read_text())['files']:
 p=next((p for p in [R/d['path'],R/d['workspacePath']] if p.is_file()),None)
 if not p:raise FileNotFoundError(d['path'])
 assert sha(p)==d['sha256'],f'prior dependency changed: {p}'
 paths[d['path']]=p
for d in json.loads((P/'SDK_REFERENCES.json').read_text())['files']:
 assert sha(SDK/d['path'])==d['sha256'],f'SDK identity changed: {d["path"]}'
DOT=SDK/'dotnet';CSC=SDK/'sdk/8.0.425/Roslyn/bincore/csc.dll';REFS=sorted((SDK/'packs/Microsoft.NETCore.App.Ref/8.0.31/ref/net8.0').glob('*.dll'))
lock=open(R/'.sdk-owner.lock','a');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
if subprocess.run(['pgrep','-x','dotnet'],stdout=subprocess.DEVNULL).returncode==0:raise RuntimeError('Existing dotnet process; no parallel SDK use')
env=dict(os.environ,DOTNET_ROOT=str(SDK),DOTNET_CLI_HOME=str(O/'dotnet-home'),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='1',MSBUILDDISABLENODEREUSE='1')
U=O/'ImplicitUsings.g.cs';U.write_text('global using System;\nglobal using System.Collections.Generic;\nglobal using System.IO;\nglobal using System.Linq;\nglobal using System.Threading;\nglobal using System.Threading.Tasks;\n')
commands=[]
def compile(name,sources,references=(),exe=False):
 out=O/(name+'.dll');rsp=O/(name+'.rsp')
 opts=['/nostdlib+','/target:'+('exe' if exe else 'library'),'/langversion:12','/nullable:enable','/warnaserror+','/checked+','/optimize+','/deterministic+','/utf8output','/out:'+str(out)]
 opts+=['/reference:'+str(p) for p in REFS+list(references)]+[str(p) for p in list(sources)+[U]]
 rsp.write_text('\n'.join('"'+v+'"' for v in opts)+'\n');cmd=[str(DOT),'exec',str(CSC),'/noconfig','@'+str(rsp)]
 print('CSC',name,flush=True);subprocess.run(cmd,env=env,check=True)
 if exe:(O/(name+'.runtimeconfig.json')).write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.31'}}})+'\n')
 commands.append({'command':cmd,'responseFile':info(rsp),'sources':[info(p) for p in list(sources)+[U]],'references':[info(p) for p in references],'output':info(out)})
 return out
modules=['AttributePackets','ScalarPairAttributeHelpers','IndexedAttributeHelpers','CacheReset','CheckerDrain','Slot0AttributeCaller','Slot9AttributeCaller','InplaceAttributeCallers','CheckerRouting']
def source(module):return [p for k,p in paths.items() if k.startswith('server/GS/'+module+'/') and k.endswith('.cs')]
(R/'.sdk-owner').write_text('AOI34 explicit offline Roslyn owner\n')
try:
 prior=[]
 if a.mode=='candidate':
  for d in json.loads((L/'prerequisite-assemblies.json').read_text()):
   p=O/d['name'];assert sha(p)==d['sha256'],f'prerequisite PE changed: {p}';prior.append(p)
 else:
  for module in modules:prior.append(compile('GsFoundation.'+module,source(module),prior))
  (L/'prerequisite-assemblies.json').write_text(json.dumps([{'name':p.name,'sha256':sha(p)} for p in prior],indent=2)+'\n')
 prod=a.mutant.resolve() if a.mutant else OV/'server/GS/Aoi34Fanout/Recovered_Aoi34Fanout.cs'
 kernel=compile('GsFoundation.Aoi34Fanout',[prod],prior)
 if a.mode!='candidate':compile('GsAoi34Fanout',sorted((OV/'tests/GsAoi34Fanout').glob('*.cs')),prior+[kernel],True)
 (L/('mutant-compile.json' if a.mutant else 'compile.json')).write_text(json.dumps({'route':'Explicit offline Roslyn csc with pinned net8 references; standard csproj/MSBuild NOT verified.','orchestrator':info(Path(__file__).resolve()),'sdk':info(DOT),'compiler':info(CSC),'referenceManifest':info(P/'SDK_REFERENCES.json'),'dependencyManifest':info(P/'DEPENDENCIES.json'),'commands':commands},indent=2)+'\n')
 if a.mode=='all':
  subprocess.run([str(DOT),str(O/'GsAoi34Fanout.dll'),'--identity',str(L/'assembly-identity.json')],env=env,check=True)
  cp=subprocess.run([str(DOT),str(O/'GsAoi34Fanout.dll'),'--self-test'],env=env,check=True,text=True,capture_output=True);print(cp.stdout,flush=True);(L/'new-guards.stdout.log').write_text(cp.stdout+cp.stderr)
  fixture=a.source.resolve()/'INPUTS.json';freeze=json.loads((a.source.resolve()/'ORACLE_FREEZE.json').read_text());expected=next(x['sha256'] for x in freeze['files'] if x['path']=='INPUTS.json');assert sha(fixture)==expected
  subprocess.run([str(DOT),str(O/'GsAoi34Fanout.dll'),str(fixture),str(L/'actual.json'),expected],env=env,check=True)
finally:(R/'.sdk-owner').write_text('released AOI34 explicit offline Roslyn\n')
