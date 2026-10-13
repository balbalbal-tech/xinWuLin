#!/usr/bin/env python3
"""Same-repository net8 Roslyn reproduction: no restore, MSBuild, NuGet, or downloads."""
import argparse,datetime,fcntl,gzip,hashlib,json,os,resource,subprocess,sys
from pathlib import Path
P=Path(__file__).resolve().parent
sys.dont_write_bytecode=True
from source_io import verify_frozen,decoded_bytes,load_json

def sha(p):
 with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def write(p,data):p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(data,indent=2)+'\n')
def main():
 parser=argparse.ArgumentParser();parser.add_argument('--repository',type=Path,default=P.parents[2]);parser.add_argument('--output',type=Path);parser.add_argument('--sdk',type=Path,required=True);parser.add_argument('--lock-file',type=Path,required=True);parser.add_argument('--inherited-lock-fd',type=int);parser.add_argument('--positive-only',action='store_true');parser.add_argument('--relocate',type=Path);a=parser.parse_args()
 repo=a.repository.resolve();out=(a.output or repo/'runtime/gs-slot4-compressed').resolve();sdk=a.sdk.resolve();out.mkdir(parents=True,exist_ok=True);logs=out/'logs';logs.mkdir(exist_ok=True);bin=out/'assemblies';bin.mkdir(exist_ok=True);rsp=out/'response-files';rsp.mkdir(exist_ok=True)
 if a.inherited_lock_fd is None:
  lock=a.lock_file.open('a');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB);fd=lock.fileno()
 else:
  fd=a.inherited_lock_fd;os.fstat(fd);fcntl.flock(fd,fcntl.LOCK_EX|fcntl.LOCK_NB)
 assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode==1,'existing dotnet process'
 resource.setrlimit(resource.RLIMIT_CORE,(0,0))
 env=os.environ.copy();env.update(PYTHONDONTWRITEBYTECODE='1',DOTNET_ROOT=str(sdk.parent),DOTNET_CLI_HOME=str(out/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBUILDDISABLENODEREUSE='1')
 for key in ('SLOT4_ORACLE_DIRECTORY','SLOT4_ACTUAL_RESULTS'):env.pop(key,None)
 verify_frozen()
 reuse=json.loads((P.parent/'REUSE_IDENTITY.json').read_text())['files']
 for row in reuse:
  path=repo/Path(row['staged']).relative_to('verification-tree');assert path.stat().st_size==row['bytes'] and sha(path)==row['sha256'],('dependency drift',path)
 refs=sorted((sdk.parent/'packs/Microsoft.NETCore.App.Ref/8.0.31/ref/net8.0').glob('*.dll'));assert len(refs)>100
 csc=sdk.parent/'sdk/8.0.425/Roslyn/bincore/csc.dll';assert csc.is_file()
 usings=rsp/'ImplicitUsings.g.cs';usings.write_text('global using System;\nglobal using System.Collections.Generic;\nglobal using System.IO;\nglobal using System.Linq;\nglobal using System.Net.Http;\nglobal using System.Threading;\nglobal using System.Threading.Tasks;\n')
 graph=[('GsFoundation.AttributePackets','server/GS/AttributePackets',[],False),('GsFoundation.ScalarPairAttributeHelpers','server/GS/ScalarPairAttributeHelpers',['GsFoundation.AttributePackets'],False),('GsFoundation.CacheReset','server/GS/CacheReset',[],False),('GsFoundation.Slot4AttributeCaller','server/GS/Slot4AttributeCaller',['GsFoundation.AttributePackets','GsFoundation.ScalarPairAttributeHelpers'],False),('GsAttributePackets','tests/GsAttributePackets',['GsFoundation.AttributePackets'],True),('GsScalarPairAttributeHelpers','tests/GsScalarPairAttributeHelpers',['GsFoundation.AttributePackets','GsFoundation.ScalarPairAttributeHelpers'],True),('GsCacheReset','tests/GsCacheReset',['GsFoundation.AttributePackets','GsFoundation.ScalarPairAttributeHelpers','GsFoundation.CacheReset'],True),('GsSlot4AttributeCaller','tests/GsSlot4AttributeCaller',['GsFoundation.AttributePackets','GsFoundation.ScalarPairAttributeHelpers','GsFoundation.CacheReset','GsFoundation.Slot4AttributeCaller'],True)]
 compile_rows=[]
 def command(args,name,override=None):
  result=subprocess.run([str(s) for s in args],env=override or env,cwd=repo,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
  (logs/(name+'.log')).write_text(result.stdout);return result
 def compile_one(entry,label,source_override=None,output_directory=None):
  target_bin=output_directory or bin;target_bin.mkdir(exist_ok=True)
  name,relative,deps,exe=entry;sources=sorted((repo/relative).glob('*.cs'));assert sources,(name,'no sources')
  if source_override is not None:sources=[source_override]
  args=['/nostdlib+','/nologo','/langversion:12','/nullable:enable','/checked+','/optimize+','/deterministic+','/warnaserror+','/target:'+('exe' if exe else 'library'),'/out:'+str(target_bin/(name+'.dll'))]
  args+=['/reference:'+str(p) for p in refs]+['/reference:'+str(bin/(d+'.dll')) for d in deps]+[str(usings)]+[str(p) for p in sources]
  response=rsp/(name+'.rsp');response.write_text('\n'.join('"'+s+'"' for s in args)+'\n')
  result=command([sdk,csc,'/noconfig','@'+str(response)],label);assert result.returncode==0,(label,result.stdout)
  if exe:write(bin/(name+'.runtimeconfig.json'),{'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.31'}}})
  compile_rows.append({'name':name,'label':label,'exit':result.returncode,'source_files':[{'path':str(p.relative_to(repo)) if p.is_relative_to(repo) else str(p),'sha256':sha(p)} for p in sources],'assembly_path':str((target_bin/(name+'.dll')).relative_to(out)),'assembly_sha256':sha(target_bin/(name+'.dll'))})
 version=command([sdk,'--version'],'sdk-version');assert version.returncode==0 and version.stdout.strip()=='8.0.425'
 for script in ['regenerate_fixtures.py','verify_source.py','verify_arithmetic.py']:
  result=command([sys.executable,P/script],script);assert result.returncode==0,result.stdout
 for entry in graph:compile_one(entry,'build-'+entry[0])
 (bin/'oracle.tsv').write_bytes((repo/'tests/GsScalarPairAttributeHelpers/oracle.tsv').read_bytes())
 def test(name,label,override=None):return command([sdk,bin/(name+'.dll')],label,override)
 positives=[]
 for name in ('GsSlot4AttributeCaller','GsScalarPairAttributeHelpers','GsAttributePackets','GsCacheReset'):
  e=env.copy()
  if name=='GsSlot4AttributeCaller':e['SLOT4_ACTUAL_RESULTS']=str(logs/'actual-slot4-results.json.gz')
  result=test(name,'healthy-'+name,e);assert result.returncode==0,result.stdout;positives.append({'suite':name,'exit':0,'stdout':result.stdout.strip()});print(result.stdout.strip(),flush=True)
 negatives=[];source=repo/'server/GS/Slot4AttributeCaller/Recovered_Slot4AttributeCaller.cs';original=source.read_text();mutated=out/'mutated-caller.cs';reset=repo/'server/GS/CacheReset/Recovered_CheckerDataReset.cs';reset_original=reset.read_text()
 def reject(name,changed,entry=graph[3]):
  mutated.write_text(changed);compile_one(entry,name+'-build',mutated);result=test('GsSlot4AttributeCaller',name+'-test');assert result.returncode!=0,(name,'survived')
  negatives.append({'name':name,'kind':'compiled-semantic-mutation','build_exit':0,'test_exit':result.returncode,'first_failure':result.stdout.splitlines()[0],'mutated_sha256':hashlib.sha256(changed.encode()).hexdigest()});print('REJECTED '+name,flush=True)
 if not a.positive_only:
  for name,before,after in json.loads((P/'SEMANTIC_MUTATIONS.json').read_text()):
   assert before in original,name
   if after is None:
    start=original.index(before);end=original.index('\n    }\n\n    private static ulong',start);changed=original[:start]+'        // mutation omits ninth stage\n'+original[end:]
   else:changed=original.replace(before,after)
   reject(name,changed)
  compile_one(graph[3],'restored-caller-before-reset-build')
  marker='        Write16(checker, 0x18c, 0); // 0x52fc5d';assert marker in reset_original
  reject('partial-reset-incorrectly-clears-104',reset_original.replace(marker,marker+'\n        Write16(checker, 0x104, 0); // incorrect mutation'),graph[2]);compile_one(graph[2],'restored-reset-build')
  for name,x,y in [('true-composite-read-order-swap','ReadAttribute32(0x9e)','ReadAttribute32(0x9d)'),('true-tail-read-order-swap','ReadAttribute32(0x1b)','ReadAttribute32(0x1a)')]:
   assert x in original and y in original;reject(name,original.replace(x,'SLOT4_TEMP_INDEX').replace(y,x).replace('SLOT4_TEMP_INDEX',y))
  compile_one(graph[3],'restored-caller-build')
  oracle=repo/'docs/gs-slot4-caller-core-20261013/source/oracle';names=['source_scenarios.json.gz','linked_scenarios.json.gz','chained_scenarios.json','reset_scenarios.json']
  for filename in names:
   original_fixture=(oracle/filename).read_bytes();tests=[('missing',None,'FileNotFoundException'),('empty',b'','frozen gzip identity' if filename.endswith('.gz') else 'frozen fixture identity')]
   if filename.endswith('.gz'):
    tests += [('truncated',original_fixture[:-8],'frozen gzip identity'),('corrupt',original_fixture[:20]+bytes([original_fixture[20]^255])+original_fixture[21:],'frozen gzip identity'),('corrupt-target',gzip.compress(b'{"scenarios":[]}\n',mtime=0),'frozen gzip identity')]
   for kind,data,expected in tests:
    name=kind+'-'+filename;folder=out/'fixture-negatives'/name;folder.mkdir(parents=True,exist_ok=True)
    for other in names:
     if other!=filename:
      link=folder/other
      if not link.exists():os.link(oracle/other,link)
    target=folder/filename
    if data is not None:target.write_bytes(data)
    else:assert not target.exists()
    e=env.copy();e['SLOT4_ORACLE_DIRECTORY']=str(folder);result=test('GsSlot4AttributeCaller',name,e)
    assert result.returncode!=0 and expected in result.stdout,(name,result.stdout)
    negatives.append({'name':name,'kind':'fixture-fail-closed','test_exit':result.returncode,'target_failure':expected,'first_failure':result.stdout.splitlines()[0]});print('REJECTED '+name,flush=True)
  finalenv=env.copy();finalenv['SLOT4_ACTUAL_RESULTS']=str(logs/'actual-slot4-results.json.gz');result=test('GsSlot4AttributeCaller','restored-final-slot4',finalenv);assert result.returncode==0,result.stdout;print(result.stdout.strip(),flush=True)
 compile_one(('InspectSlot4Il','docs/gs-slot4-caller-core-20261013/repackage',[],True),'build-il-inspector',P/'InspectSlot4Il.cs')
 baseline=P/'old-source-baseline'
 for row in json.loads((baseline/'MANIFEST.json').read_text())['files']:
  assert (baseline/row['path']).stat().st_size==row['bytes'] and sha(baseline/row['path'])==row['sha256']
 basebin=out/'old-source-baseline-assemblies';basebin.mkdir(exist_ok=True)
 for dep in ['GsFoundation.AttributePackets','GsFoundation.ScalarPairAttributeHelpers']:
  target=basebin/(dep+'.dll')
  if not target.exists():os.link(bin/target.name,target)
 compile_one(graph[3],'old-source-baseline-build',baseline/'Recovered_Slot4AttributeCaller.cs',basebin)
 olddll=basebin/'GsFoundation.Slot4AttributeCaller.dll';newdll=bin/olddll.name
 oldil=command([sdk,bin/'InspectSlot4Il.dll',olddll],'old-source-production-method-il');assert oldil.returncode==0,oldil.stdout
 newil=command([sdk,bin/'InspectSlot4Il.dll',newdll],'new-production-method-il');assert newil.returncode==0,newil.stdout
 oldmethods=json.loads(oldil.stdout);newmethods=json.loads(newil.stdout);assert oldmethods==newmethods,'production managed IL differs'
 write(logs/'production-il-identity.json',{'result':'PASS','baseline':'Fresh recompile of unchanged frozen old source under same current Roslyn/reference parameters; not historical MSBuild artifact','methods':[{'method':x['method'],'normalized_sha256':hashlib.sha256(json.dumps(x,sort_keys=True,separators=(',',':')).encode()).hexdigest()} for x in newmethods],'normalization':'Resolve metadata member/string tokens; retain opcodes, offsets, branch bytes, local types, max stack and init-locals. No native GS execution.','old_source_baseline_assembly_sha256':sha(olddll),'new_assembly_sha256':sha(newdll),'normalized_old_il_sha256':hashlib.sha256(oldil.stdout.encode()).hexdigest(),'normalized_new_il_sha256':hashlib.sha256(newil.stdout.encode()).hexdigest()})
 assert sha(source)=='a353b983a083b8b56215bb8b0fe658968c40be4ec6d195f253786b8bda37cace'
 assert sha(reset)=='03a066d2798dc85cbf43b8d1056596768a3148eb32f5c83f2aed704db433d06c'
 actual=load_json(logs/'actual-slot4-results.json.gz');assert actual['source_scenarios']==355 and actual['linked_two_call_scenarios']==84 and actual['chained_three_call_scenarios']==2 and actual['reset_two_call_scenarios']==8 and actual['new_guard_cases']==20 and actual['assertions']==9355
 assert hashlib.sha256(decoded_bytes(logs/'actual-slot4-results.json.gz')).hexdigest()=='25b2457331a3ec2e931e271e79a5aeef760e58165c4caf34dd743c29cddcaebb','current actual differs from frozen historical complete actual'
 result=command([sys.executable,P/'verify_actual.py','--actual',logs/'actual-slot4-results.json.gz'],'verify-current-actual');assert result.returncode==0,result.stdout
 write(logs/'compile-evidence.json',{'result':'PASS','method':'Pure local Roslyn explicit installed net8 reference assemblies; standard csproj/restore not run for repack','sdk_version':version.stdout.strip(),'dotnet_sha256':sha(sdk),'compiler_sha256':sha(csc),'prerequisites':[{'path':str(Path(r['staged']).relative_to('verification-tree')),'bytes':r['bytes'],'sha256':r['sha256']} for r in reuse],'reference_assemblies':[{'name':p.name,'sha256':sha(p)} for p in refs],'nuget_or_restore':False,'assemblies':compile_rows})
 write(logs/'actual-storage-identity.json',{'logical_path':'actual-slot4-results.json','stored_path':'actual-slot4-results.json.gz','decoded_bytes':len(decoded_bytes(logs/'actual-slot4-results.json.gz')),'decoded_sha256':hashlib.sha256(decoded_bytes(logs/'actual-slot4-results.json.gz')).hexdigest(),'stored_bytes':(logs/'actual-slot4-results.json.gz').stat().st_size,'stored_sha256':sha(logs/'actual-slot4-results.json.gz'),'storage':'C# JSON writes directly through GZipStream, no expanded actual disk file'})
 write(logs/'reproduction-result.json',{'result':'PASS','repository':str(repo),'positive_suites':positives,'compiled_mutations':0 if a.positive_only else 25,'negative_results':negatives,'actual_sha256':hashlib.sha256(decoded_bytes(logs/'actual-slot4-results.json.gz')).hexdigest(),'source_sha256':sha(source),'test_sha256':sha(repo/'tests/GsSlot4AttributeCaller/Program.cs'),'standard_csproj_build':'NOT_RUN_FOR_COMPRESSED_REPACK','fixture_discovery':'No SLOT4_ORACLE_DIRECTORY for healthy/final runs; canonical compressed fixtures discovered in same-repository ancestry.'})
 if a.relocate:
  dest=a.relocate.resolve();assert not dest.exists();dest.mkdir(parents=True)
  for branch in ('docs','server','tests'):
   for p in (repo/branch).rglob('*'):
    if p.is_file() and '__pycache__' not in p.parts:
     q=dest/p.relative_to(repo);q.parent.mkdir(parents=True,exist_ok=True);os.link(p,q)
  child=dest/'docs/gs-slot4-caller-core-20261013/repackage/run-portable.py'
  result=subprocess.run([sys.executable,str(child),'--repository',str(dest),'--sdk',str(sdk),'--lock-file',str(a.lock_file),'--inherited-lock-fd',str(fd),'--positive-only'],env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,pass_fds=(fd,))
  (logs/'same-repository-relocation.log').write_text(result.stdout);assert result.returncode==0,result.stdout;print('PASS same-repository relocated script and full four positive suites',flush=True)
 print('PASS compressed slot4 portable reproduction',flush=True)
if __name__=='__main__':main()
