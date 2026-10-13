#!/usr/bin/env python3
"""Serial offline Roslyn, explicit pinned net8 refs. No restore/MSBuild/NuGet.
Formal mode resolves every prerequisite within ONE selected repository only.
"""
from pathlib import Path
import argparse,hashlib,json,subprocess,os,fcntl,gzip,shutil,itertools
P=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);ap.add_argument('--overlay',type=Path,default=P.parents[1]);ap.add_argument('--lock-root',type=Path);ap.add_argument('--formal',action='store_true');ap.add_argument('--mode',choices=['all','compile','candidate','composition'],default='all');ap.add_argument('--mutant',type=Path);ap.add_argument('--log-name',default='compile.json');a=ap.parse_args()
R=a.root.resolve();SDK=a.sdk.resolve();O=a.out.resolve();OV=a.overlay.resolve();F=P/'oracle-root/gs-checker-composition-oracle-20261013';L=O/'logs'
from fixture_transport import materialize_tree,dependency_transports
P=materialize_tree(P,O/'transport-docs');F=P/'oracle-root/gs-checker-composition-oracle-20261013'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def info(p):return {'path':str(p),'bytes':p.stat().st_size,'sha256':sha(p)}
paths={}
dependency_manifest=json.loads((P/'DEPENDENCIES.json').read_text())
for d in dependency_manifest['files']:
 choices=[R/d['path']] if a.formal else [R/d['path'],R/d['workspacePath']]
 p=next((p for p in choices if p.is_file()),None)
 if p is None:raise FileNotFoundError(d['path'])
 assert p.stat().st_size==d['bytes'] and sha(p)==d['sha256'],f'prior dependency identity changed: {p}'
 paths[d['path']]=p
dependency_transports(R,O/'dependency-transport',dependency_manifest,paths)
for d in json.loads((P/'SDK_REFERENCES.json').read_text())['files']:assert sha(SDK/d['path'])==d['sha256'],f'SDK identity changed {d["path"]}'
# Fixed fixture freeze is verified before any SDK invocation. The verifier's own
# hash and archive files are authenticated by SOURCE_ARCHIVE.json.
for d in json.loads((P/'SOURCE_ARCHIVE.json').read_text())['files']:
 p=P/'oracle-root'/d['path'];assert p.stat().st_size==d['bytes'] and sha(p)==d['sha256'],f'source freeze changed: {p}'
O.mkdir(parents=True,exist_ok=True);L.mkdir(exist_ok=True)
lockRoot=(a.lock_root or Path(os.environ.get('GS_SDK_LOCK_ROOT',str(R)))).resolve();lock=open(lockRoot/'.sdk-owner.lock','a');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
if subprocess.run(['pgrep','-x','dotnet'],stdout=subprocess.DEVNULL).returncode==0:raise RuntimeError('Existing dotnet; refusing concurrency')
(lockRoot/'.sdk-owner').write_text('checker composition exclusive offline Roslyn window\n')
DOT=SDK/'dotnet';CSC=SDK/'sdk/8.0.425/Roslyn/bincore/csc.dll';REFS=sorted((SDK/'packs/Microsoft.NETCore.App.Ref/8.0.31/ref/net8.0').glob('*.dll'))
env=dict(os.environ,DOTNET_ROOT=str(SDK),DOTNET_CLI_HOME=str(O/'dotnet-home'),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='1',MSBUILDDISABLENODEREUSE='1')
U=O/'ImplicitUsings.g.cs';U.write_text(''.join('global using '+x+';\n' for x in ['System','System.Collections.Generic','System.IO','System.Linq','System.Net.Http','System.Threading','System.Threading.Tasks']))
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
def src(module):return [p for k,p in paths.items() if k.startswith('server/GS/'+module+'/') and k.endswith('.cs')]
def test(suite):return [p for k,p in paths.items() if k.startswith('tests/'+suite+'/') and k.endswith('.cs')]
def run(name,args=(),en=None):
 cp=subprocess.run([str(DOT),str(O/(name+'.dll')),*map(str,args)],env=en or env,text=True,capture_output=True)
 (L/(name+'.stdout.log')).write_text(cp.stdout+cp.stderr);print(cp.stdout,flush=True)
 if cp.returncode:print(cp.stderr,flush=True);raise RuntimeError(name+' failed')
def link(src,name):
 dst=O/name
 if dst.exists():
  if sha(dst)==sha(src):return
  dst.unlink() # only this build-owned fixture name, required for legacy TSV collision
 os.link(src,dst)
def compress(path):
 if path.exists():
  with path.open('rb') as s,(Path(str(path)+'.gz')).open('wb') as f,gzip.GzipFile(fileobj=f,mode='wb',mtime=0,compresslevel=9) as z:shutil.copyfileobj(s,z)
  path.unlink()
def comparison(expected,actual,output):
 subprocess.run(['python3',str(P/'compare_exact.py'),str(expected),str(actual),'--output',str(output)],check=True)
def composition():
 # Own harness accepts inputs only. Source expected is compared by a separate process.
 generation=json.loads((F/'GENERATION.json').read_text());hashes={x['path']:x['sha256'] for x in generation['files']}
 for group in ['source','instrumentation']:
  run('GsCheckerComposition',[F/(group+'.inputs.jsonl.gz'),L/(group+'.actual.jsonl.gz'),hashes[group+'.inputs.jsonl.gz']])
  comparison(F/(group+'.expected.jsonl.gz'),L/(group+'.actual.jsonl.gz'),L/(group+'.comparison.json'))
 run('GsCheckerComposition',['--identity',L/'assembly-identity.json'])
try:
 prior=[]
 modules=['AttributePackets','ScalarPairAttributeHelpers','IndexedAttributeHelpers','InplaceAttributeCallers','CheckerDrain','Slot0AttributeCaller','Slot9AttributeCaller','CheckerRouting','RelationVectorBinding']
 if a.mode in ['candidate','composition']:
  for d in json.loads((L/'prerequisite-assemblies.json').read_text()):
   p=O/d['name'];assert sha(p)==d['sha256'],f'prerequisite assembly changed {p}';prior.append(p)
 else:
  for m in modules:
   sources=src(m)
   if m=='RelationVectorBinding':sources+=src('Slot7RelationCaller')+src('CacheReset')
   assert sources,m;prior.append(compile('GsFoundation.'+m,sources,prior))
  # Legacy caller regressions run with same new helper assemblies, no duplicate types.
  for i in range(1,7):prior.append(compile(f'GsFoundation.Slot{i}AttributeCaller',src(f'Slot{i}AttributeCaller'),prior))
  (L/'prerequisite-assemblies.json').write_text(json.dumps([{'name':p.name,'sha256':sha(p)} for p in prior],indent=2)+'\n')
 if a.mode!='composition':
  new=a.mutant.resolve() if a.mutant else OV/'server/GS/CheckerComposition/Recovered_CheckerComposition.cs'
  module=compile('GsFoundation.CheckerComposition',[new],prior)
  if a.mode!='candidate':
   compile('GsCheckerComposition',sorted((OV/'tests/GsCheckerComposition').glob('*.cs')),prior+[module],True)
   suites=['GsAttributePackets','GsScalarPairAttributeHelpers','GsIndexedAttributeHelpers','GsCacheReset','GsCheckerDrain','GsSlot0AttributeCaller','GsSlot7RelationCaller','GsSlot9AttributeCaller','GsRelationVectorBinding','GsCheckerRouting','GsByteCountHelpers','GsInplaceAttributeCallers']+[f'GsSlot{i}AttributeCaller' for i in range(1,7)]
   for suite in suites:compile(suite,test(suite),prior,True)
 (L/a.log_name).write_text(json.dumps({'route':'Offline Roslyn csc with explicit pinned net8 refs; standard csproj/MSBuild NOT verified.','formalSameRepository':a.formal,'orchestrator':info(Path(__file__).resolve()),'dependencyManifest':info(P/'DEPENDENCIES.json'),'sourceArchive':info(P/'SOURCE_ARCHIVE.json'),'sdk':info(DOT),'compiler':info(CSC),'commands':commands},indent=2)+'\n')
 if a.mode=='all':
  for k,p in paths.items():
   if k.startswith('tests/GsSlot1AttributeCaller/') and k.endswith('.json'):link(p,p.name)
  link(paths['docs/gs-slot2-caller-core-20261013/source/oracle/linked_scenarios.json'],'LINKED_FIXTURES.json')
  for name in ['scenarios.json','new_exception_boundary_cases.json']:link(paths['tests/GsCheckerDrain/'+name],name)
  link(paths['tests/GsSlot9AttributeCaller/TRACE_SCENARIOS.json'],'TRACE_SCENARIOS.json')
  for suite in ['GsAttributePackets','GsScalarPairAttributeHelpers','GsIndexedAttributeHelpers','GsCacheReset','GsCheckerDrain','GsSlot9AttributeCaller']:
   for k,p in paths.items():
    if k.startswith('tests/'+suite+'/') and k.endswith('.tsv'):link(p,p.name)
   run(suite)
  for i in range(7):
   en=env.copy();k=f'docs/gs-slot{i}-caller-core-20261013/source/oracle/'
   if i==0:en['SLOT0_ORACLE_DIRECTORY']=str(paths['docs/gs-slot0-caller-core-20261013/source/oracle-fixtures.json.gz'].parent)
   if i in [2,3]:en[f'SLOT{i}_FIXTURE']=str(paths[k+('source_scenarios.json.gz' if i==3 else 'source_scenarios.json')])
   if i==3:en['SLOT3_LINKED_FIXTURE']=str(paths[k+'linked_scenarios.json'])
   if i>=4:en[f'SLOT{i}_ORACLE_DIRECTORY']=str(next(p.parent for key,p in paths.items() if key.startswith(k)))
   actual=L/f'legacy-slot{i}.actual.json';en[f'SLOT{i}_ACTUAL_RESULTS']=str(actual)
   run(f'GsSlot{i}AttributeCaller',en=en);compress(actual)
  en=env.copy();en['SLOT7_SOURCE_DIRECTORY']=str(paths['docs/gs-slot7-caller-core-20261013/source/MANIFEST.json'].parent);en['SLOT7_ACTUAL_RESULTS']=str(L/'legacy-slot7.actual.json')
  run('GsSlot7RelationCaller',en=en);compress(L/'legacy-slot7.actual.json')
  subprocess.run(['python3',str(paths['docs/gs-relation-vector-binding-20261013/prepare-fixtures.py']),'--output',str(O/'binding-fixtures')],check=True)
  en=env.copy();en['BINDING_ORACLE_DIRECTORY']=str(O/'binding-fixtures');en['BINDING_ACTUAL_RESULTS']=str(L/'legacy-binding.actual.json')
  run('GsRelationVectorBinding',en=en);compress(L/'legacy-binding.actual.json')
  run('GsCheckerRouting',['--self-test'])
  subprocess.run(['python3',str(paths['docs/gs-checker-routing-20261013/run_oracle.py']),'--dotnet',str(DOT),'--harness',str(O/'GsCheckerRouting.dll'),'--fixtures',str(paths['docs/gs-checker-routing-20261013/source/MANIFEST.json'].parent),'--out',str(L/'legacy-routing')],env=env,check=True)
  legacy='docs/gs-checker-composition-20261013/legacy/'
  byteInput=paths[legacy+'gs-byte-count-helper-review-20261013/oracle.jsonl.gz'];actual=L/'legacy-bytehelper.actual.jsonl.gz'
  run('GsByteCountHelpers',[byteInput,actual,sha(byteInput)])
  with gzip.open(byteInput,'rt') as e,gzip.open(actual,'rt') as x:
   count=calls=0
   for le,lx in itertools.zip_longest(e,x):
    assert le and lx;ee=json.loads(le);xx=json.loads(lx);assert ee['id']==xx['id'] and [{k:r[k] for k in ('returned','afterHex')} for r in ee['expected']]==xx['steps'];count+=1;calls+=len(xx['steps'])
  (L/'legacy-bytehelper.comparison.json').write_text(json.dumps({'result':'PASS','cases':count,'calls':calls,'scope':'Returned values and full448 bytes; no dynamic stores trace claimed for this old helper regression.','fixture':info(byteInput),'actual':info(actual)},indent=2)+'\n')
  for group in ['source','new_guards']:
   inp=paths[legacy+'gs-inplace-caller-review-20261013/'+group+'.inputs.jsonl.gz'];actual=L/('legacy-inplace-'+group+'.actual.jsonl.gz')
   run('GsInplaceAttributeCallers',[inp,actual,sha(inp)]);comparison(paths[legacy+'gs-inplace-caller-review-20261013/'+group+'.expected.jsonl.gz'],actual,L/('legacy-inplace-'+group+'.comparison.json'))
 if a.mode in ['all','composition']:composition()
finally:(lockRoot/'.sdk-owner').write_text('checker composition script stopped; logical owner retained until explicit release\n')
