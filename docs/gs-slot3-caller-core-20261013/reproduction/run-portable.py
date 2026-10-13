#!/usr/bin/env python3
"""Same-repository net8 Roslyn reproduction. No restore, NuGet, MSBuild or installation."""
import argparse,datetime,fcntl,gzip,hashlib,json,os,pathlib,resource,subprocess,sys
P=pathlib.Path(__file__).resolve().parent

def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def write(p,data):p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(data,indent=2)+'\n')
def main():
 parser=argparse.ArgumentParser();parser.add_argument('--repository',type=pathlib.Path,default=P.parents[2]);parser.add_argument('--output',type=pathlib.Path);parser.add_argument('--sdk',type=pathlib.Path,required=True);parser.add_argument('--lock-file',type=pathlib.Path,required=True);parser.add_argument('--inherited-lock-fd',type=int);parser.add_argument('--positive-only',action='store_true');parser.add_argument('--relocate',type=pathlib.Path);a=parser.parse_args()
 repo=a.repository.resolve();out=(a.output or repo/'runtime/gs-slot3-compressed').resolve();sdk=a.sdk.resolve();out.mkdir(parents=True,exist_ok=True);logs=out/'logs';logs.mkdir(exist_ok=True);bin=out/'assemblies';bin.mkdir(exist_ok=True);rsp=out/'response-files';rsp.mkdir(exist_ok=True)
 if a.inherited_lock_fd is None:
  lock=a.lock_file.open('a');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB);fd=lock.fileno()
 else:
  fd=a.inherited_lock_fd;os.fstat(fd);fcntl.flock(fd,fcntl.LOCK_EX|fcntl.LOCK_NB)
 assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode==1,'existing dotnet process'
 resource.setrlimit(resource.RLIMIT_CORE,(0,0))
 env=os.environ.copy();env.update(DOTNET_ROOT=str(sdk.parent),DOTNET_CLI_HOME=str(out/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBUILDDISABLENODEREUSE='1')
 for key in ('SLOT3_FIXTURE','SLOT3_LINKED_FIXTURE','SLOT3_ACTUAL_RESULTS'):env.pop(key,None)
 for row in json.loads((P.parent/'REUSE_IDENTITY.json').read_text())['dependencies']:
  prerequisite=repo/row['path'];assert prerequisite.stat().st_size==row['bytes'] and sha(prerequisite)==row['sha256'],('prerequisite identity',row['path'])
 refs=sorted((sdk.parent/'packs/Microsoft.NETCore.App.Ref/8.0.31/ref/net8.0').glob('*.dll'));assert len(refs)>100
 csc=sdk.parent/'sdk/8.0.425/Roslyn/bincore/csc.dll';assert csc.is_file()
 write(logs/'toolchain-identity.json',{'dotnet':{'path':str(sdk),'sha256':sha(sdk)},'compiler':{'path':str(csc),'sha256':sha(csc)},'references':[{'name':p.name,'bytes':p.stat().st_size,'sha256':sha(p)} for p in refs],'framework':'Microsoft.NETCore.App.Ref/8.0.31/ref/net8.0'})
 usings=rsp/'ImplicitUsings.g.cs';usings.write_text('global using System;\nglobal using System.Collections.Generic;\nglobal using System.IO;\nglobal using System.Linq;\nglobal using System.Net.Http;\nglobal using System.Threading;\nglobal using System.Threading.Tasks;\n')
 graph=[('GsFoundation.AttributePackets','server/GS/AttributePackets',[],False),('GsFoundation.ScalarPairAttributeHelpers','server/GS/ScalarPairAttributeHelpers',['GsFoundation.AttributePackets'],False),('GsFoundation.Slot3AttributeCaller','server/GS/Slot3AttributeCaller',['GsFoundation.AttributePackets','GsFoundation.ScalarPairAttributeHelpers'],False),('GsAttributePackets','tests/GsAttributePackets',['GsFoundation.AttributePackets'],True),('GsScalarPairAttributeHelpers','tests/GsScalarPairAttributeHelpers',['GsFoundation.AttributePackets','GsFoundation.ScalarPairAttributeHelpers'],True),('GsSlot3AttributeCaller','tests/GsSlot3AttributeCaller',['GsFoundation.AttributePackets','GsFoundation.ScalarPairAttributeHelpers','GsFoundation.Slot3AttributeCaller'],True)]
 compile_rows=[]
 def command(args,name,override=None):
  result=subprocess.run([str(s) for s in args],env=override or env,cwd=repo,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
  (logs/(name+'.log')).write_text(result.stdout)
  return result
 def compile_one(entry,label,source_override=None):
  name,relative,deps,exe=entry;sources=sorted((repo/relative).glob('*.cs'));assert sources,(name,'no sources')
  if source_override is not None:sources=[source_override]
  args=['/nostdlib+','/nologo','/langversion:12','/nullable:enable','/checked+','/optimize+','/deterministic+','/warnaserror+','/target:'+('exe' if exe else 'library'),'/out:'+str(bin/(name+'.dll'))]
  args+=['/reference:'+str(p) for p in refs]+['/reference:'+str(bin/(d+'.dll')) for d in deps]+[str(usings)]+[str(p) for p in sources]
  response=rsp/(name+'.rsp');response.write_text('\n'.join('"'+s+'"' for s in args)+'\n')
  result=command([sdk,csc,'/noconfig','@'+str(response)],label);assert result.returncode==0,(label,result.stdout)
  if exe:write(bin/(name+'.runtimeconfig.json'),{'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.31'}}})
  compile_rows.append({'name':name,'label':label,'exit':result.returncode,'source_files':[{'path':str(p.relative_to(repo)) if p.is_relative_to(repo) else str(p),'sha256':sha(p)} for p in sources],'assembly_sha256':sha(bin/(name+'.dll'))})
 for entry in graph:compile_one(entry,'build-'+entry[0])
 # Existing helper requires the unchanged literal TSV beside its executable.
 (bin/'oracle.tsv').write_bytes((repo/'tests/GsScalarPairAttributeHelpers/oracle.tsv').read_bytes())
 def test(name,label,override=None):return command([sdk,bin/(name+'.dll')],label,override)
 positives=[]
 for name in ('GsSlot3AttributeCaller','GsScalarPairAttributeHelpers','GsAttributePackets'):
  e=env.copy()
  if name=='GsSlot3AttributeCaller':e['SLOT3_ACTUAL_RESULTS']=str(logs/'actual-slot3-results.json')
  result=test(name,'healthy-'+name,e);assert result.returncode==0,result.stdout;positives.append({'suite':name,'exit':0,'stdout':result.stdout.strip()});print(result.stdout.strip(),flush=True)
 negatives=[];source=repo/'server/GS/Slot3AttributeCaller/Recovered_Slot3AttributeCaller.cs';original=source.read_text();mutated=out/'mutated-caller.cs'
 if not a.positive_only:
  for name,before,after in json.loads((P/'SEMANTIC_MUTATIONS.json').read_text()):
   assert before in original,name
   if after is None:
    start=original.index(before);end=original.index('\n    }\n\n    private static ulong',start);changed=original[:start]+'        // mutation omits eighth stage\n'+original[end:]
   else:changed=original.replace(before,after)
   if name=='rollback-accepted-prefix':changed=changed.replace('== 0) return;','== 0) { backupCache.AsSpan().CopyTo(cacheAtA8); backupPairs.AsSpan().CopyTo(pendingSlots); count = backupCount; return; }')
   mutated.write_text(changed);compile_one(graph[2],name+'-build',mutated);result=test('GsSlot3AttributeCaller',name+'-test');assert result.returncode!=0,(name,'survived')
   if name=='zeroextend-word-helper-argument':assert 'static IL: second WORD read must sign-extend' in result.stdout
   negatives.append({'name':name,'kind':'compiled-static-il-mutation' if name=='zeroextend-word-helper-argument' else 'compiled-semantic-mutation','build_exit':0,'test_exit':result.returncode,'first_failure':result.stdout.splitlines()[0]});print('REJECTED '+name,flush=True)
  compile_one(graph[2],'restored-caller-build');assert source.read_text()==original
  fixture=repo/'docs/gs-slot3-caller-core-20261013/source/oracle/source_scenarios.json.gz';stored=fixture.read_bytes()
  tests=[('missing-source-gzip',None,'SLOT3_FIXTURE','Required frozen source gzip fixture'),('empty-source-gzip',b'','SLOT3_FIXTURE','must not be empty'),('truncated-source-gzip',stored[:-8],'SLOT3_FIXTURE','corrupted or truncated'),('corrupted-source-gzip',stored[:20]+bytes([stored[20]^255])+stored[21:],'SLOT3_FIXTURE','corrupted or truncated'),('empty-decoded-source-gzip',gzip.compress(b'{"scenarios":[]}\n',mtime=0),'SLOT3_FIXTURE','compressed identity mismatch'),('missing-linked',None,'SLOT3_LINKED_FIXTURE','FileNotFoundException'),('empty-linked',b'{"scenarios":[]}\n','SLOT3_LINKED_FIXTURE','must not be empty')]
  for name,data,var,message in tests:
   p=out/(name+'.fixture');assert data is not None or not p.exists()
   if data is not None:p.write_bytes(data)
   e=env.copy();e[var]=str(p);result=test('GsSlot3AttributeCaller',name,e);assert result.returncode!=0 and message in result.stdout,(name,result.stdout)
   negatives.append({'name':name,'kind':'fixture-fail-closed','test_exit':result.returncode,'target_failure':message,'first_failure':result.stdout.splitlines()[0]});print('REJECTED '+name,flush=True)
  finalenv=env.copy();finalenv['SLOT3_ACTUAL_RESULTS']=str(logs/'actual-slot3-results.json');result=test('GsSlot3AttributeCaller','restored-final-slot3',finalenv);assert result.returncode==0,result.stdout;print(result.stdout.strip(),flush=True)
 compile_one(('InspectSlot3Il','docs/gs-slot3-caller-core-20261013/reproduction',[],True),'build-il-inspector',P/'InspectSlot3Il.cs')
 baseline=P/'old-source-baseline'
 for row in json.loads((baseline/'MANIFEST.json').read_text())['files']:
  assert (baseline/row['path']).stat().st_size==row['bytes'] and sha(baseline/row['path'])==row['sha256']
 currentdll=bin/'GsFoundation.Slot3AttributeCaller.dll';newbytes=currentdll.read_bytes()
 compile_one(graph[2],'old-source-baseline-build',baseline/'Recovered_Slot3AttributeCaller.cs')
 baselinesha=sha(currentdll)
 oldil=command([sdk,bin/'InspectSlot3Il.dll',currentdll],'old-source-production-method-il');assert oldil.returncode==0,oldil.stdout
 currentdll.write_bytes(newbytes)
 newil=command([sdk,bin/'InspectSlot3Il.dll',currentdll],'new-production-method-il');assert newil.returncode==0,newil.stdout
 assert json.loads(oldil.stdout)==json.loads(newil.stdout),'production managed IL differs'
 write(logs/'production-il-identity.json',{'result':'PASS','baseline':'Fresh recompile of unchanged frozen old source under same current Roslyn/reference parameters; not historical MSBuild artifact','methods':[x['method'] for x in json.loads(newil.stdout)],'normalization':'Resolve metadata member/string tokens; retain opcodes, offsets, branch bytes, local types, max stack and init-locals. Does not execute original native GS.','old_source_baseline_assembly_sha256':baselinesha,'new_assembly_sha256':sha(currentdll),'normalized_old_il_sha256':hashlib.sha256(oldil.stdout.encode()).hexdigest(),'normalized_new_il_sha256':hashlib.sha256(newil.stdout.encode()).hexdigest()})
 assert sha(source)=='c7eeb54ac800582bf73860ee12d014774403faa318473fd84430249bcb7c45ab'
 write(logs/'compile-evidence.json',{'result':'PASS','method':'Pure local Roslyn with explicit installed net8 reference assemblies; standard csproj/restore not run for repack','reference_assemblies':len(refs),'nuget_or_restore':False,'assemblies':compile_rows})
 write(logs/'reproduction-result.json',{'result':'PASS','repository':str(repo),'positive_suites':positives,'compiled_mutations':0 if a.positive_only else 23,'static_il_only_mutations':0 if a.positive_only else 1,'negative_results':negatives,'actual_sha256':sha(logs/'actual-slot3-results.json'),'source_sha256':sha(source),'test_sha256':sha(repo/'tests/GsSlot3AttributeCaller/Program.cs'),'standard_csproj_build':'NOT_RUN_FOR_COMPRESSED_REPACK','fixture_discovery':'No SLOT3_FIXTURE or SLOT3_LINKED_FIXTURE for healthy/final positive runs; finds gzip in same repository ancestry.'})
 actual=logs/'actual-slot3-results.json';packed=logs/'actual-slot3-results.json.gz'
 with actual.open('rb') as src,packed.open('wb') as dst:
  with gzip.GzipFile(filename='',mode='wb',fileobj=dst,mtime=0,compresslevel=9) as gz:
   while chunk:=src.read(1048576):gz.write(chunk)
 write(logs/'actual-storage-identity.json',{'logical_path':actual.name,'stored_path':packed.name,'encoding':'gzip','gzip_mtime':0,'gzip_filename':'','decoded_bytes':actual.stat().st_size,'decoded_sha256':sha(actual),'compressed_bytes':packed.stat().st_size,'compressed_sha256':sha(packed)})
 if a.relocate:
  dest=a.relocate.resolve();assert not dest.exists();dest.mkdir(parents=True)
  for branch in ('docs','server','tests'):
   for p in (repo/branch).rglob('*'):
    if p.is_file() and '__pycache__' not in p.parts:
     q=dest/p.relative_to(repo);q.parent.mkdir(parents=True,exist_ok=True);os.link(p,q)
  child=dest/'docs/gs-slot3-caller-core-20261013/reproduction/run-portable.py'
  result=subprocess.run([sys.executable,str(child),'--repository',str(dest),'--sdk',str(sdk),'--lock-file',str(a.lock_file),'--inherited-lock-fd',str(fd),'--positive-only'],env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,pass_fds=(fd,))
  (logs/'same-repository-relocation.log').write_text(result.stdout);assert result.returncode==0,result.stdout;print('PASS same-repository relocated script and full three positive suites',flush=True)
 print('PASS compressed slot3 portable reproduction',flush=True)
if __name__=='__main__':main()
