#!/usr/bin/env python3
"""Compile deliberate errors only in disposable staging; restore canonical source.
No GS process, network, packages, or production observer. Logs stay local.
"""
import datetime,fcntl,hashlib,json,os,pathlib,subprocess,gzip
HERE=pathlib.Path(__file__).resolve().parent
if (HERE/'overlay').is_dir():
 C=HERE;ROOT=C.parent;V=C/'verification-tree';ORACLE=C/'overlay/docs/gs-slot6-caller-core-20261013/source/oracle'
 SDK=ROOT/'recovered-toolchain-20261012/dotnet-8.0.425/dotnet'
else:
 C=pathlib.Path(os.environ['GS_VERIFICATION_OUTPUT']).resolve();V=pathlib.Path(os.environ['GS_NEGATIVE_STAGING']).resolve()
 ROOT=pathlib.Path(os.environ.get('GS_SDK_LOCK_ROOT',str(C)));SDK=pathlib.Path(os.environ['DOTNET']).resolve();ORACLE=HERE/'source/oracle'
 assert V != HERE.parents[1], 'Negative tests require disposable staging, never the published source tree'
 assert (V/'.slot6-negative-staging').is_file(), 'Run prepare-negative-staging.py before mutations'
 assert (C/'logs').is_dir(), 'Run baseline reproduce-tests.sh against staging first'

S=V/'server/GS/Slot6AttributeCaller/Recovered_Slot6AttributeCaller.cs'
H=V/'server/GS/ScalarPairAttributeHelpers/Recovered_ScalarPairAttributeHelpers.cs'
R=V/'server/GS/CacheReset/Recovered_CheckerDataReset.cs'
PROJ=V/'tests/GsSlot6AttributeCaller/GsSlot6AttributeCaller.csproj'
DLL=V/'runtime/gs-foundation/slot6-caller/bin/tests/Release/net8.0/GsSlot6AttributeCaller.dll'
LOG=C/'logs/negative-tests'; LOG.mkdir(exist_ok=True)
lock=(ROOT/'.sdk-owner.lock').open('w'); fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode==1,'existing dotnet process'
(ROOT/'.sdk-owner').write_text('gs-slot6-caller negative tests '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
env=os.environ.copy(); env.update(DOTNET_ROOT=str(SDK.parent),DOTNET_CLI_HOME=str(C/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBUILDDISABLENODEREUSE='1',SLOT6_ORACLE_DIRECTORY=str(ORACLE));env.pop('SLOT6_ACTUAL_RESULTS',None)
originals={p:p.read_text() for p in (S,H,R)}; rows=[]; mutants=[]
def change(name,before,after,target=S):
 text=originals[target]; assert before in text,name
 mutants.append((name,target,text.replace(before,after)))
change('omit-inner-flag-read','if ((npc.ReadRawFlags138() & 0x200u) == 0) return 0;','// Mutant omits independent inner flag load.')
change('omit-owner-null-gate','if (owner == 0) return;','// Mutant omits owner-null gate.')
change('reject-index-zero','if (index < 0) return 0;','if (index <= 0) return 0;')
change('unsigned-pool-count','if (index >= memory.ReadPoolCount8(poolAddress)) return 0;','if (unchecked((uint)index) >= unchecked((uint)memory.ReadPoolCount8(poolAddress))) return 0;')
change('negative-index-before-global-pool-loads','int index = npc.ReadOwnerIndex13c();','int index = npc.ReadOwnerIndex13c();\n        if (index < 0) return 0;')
change('invent-owner-identity','ReadOwnerDword(owner,','ReadOwnerDword(owner + 8,')
change('eager-capacity-return','New_ValidateStorage(cacheAtA8, pendingSlots, ref count);','New_ValidateStorage(cacheAtA8, pendingSlots, ref count);\n        if (count == 5) return;')
change('erase-success-prefix','== 0) return;','== 0) { count = 0; return; }')
change('no-reread-stage1','uint value = ownerMemory!.ReadOwnerDword(owner, 0x6820);','uint value = comparison;')
change('recompare-second-stage1','uint value = ownerMemory!.ReadOwnerDword(owner, 0x6820);','uint value = ownerMemory!.ReadOwnerDword(owner, 0x6820);\n                if (value == cached) return;')
change('signed-unsigned16-caches','ReadUInt16LittleEndian','ReadInt16LittleEndian')
# The preceding cast-less signed mutant would not compile. Preserve uint conversion explicitly.
name,target,text=mutants.pop();text=text.replace('uint cached = BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[','uint cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[')
for off in ['138','13a','13c','13e']:text=text.replace(f'0x{off} - CacheWindowBase)..]);',f'0x{off} - CacheWindowBase)..]));')
mutants.append((name,target,text))
change('unsigned-signed16-caches','ReadInt16LittleEndian','ReadUInt16LittleEndian')
change('negative-floor-division','unchecked((int)ownerMemory!.ReadOwnerDword(owner, 0x87198)) / 60','(int)Math.Floor(unchecked((int)ownerMemory!.ReadOwnerDword(owner, 0x87198)) / 60.0)')
change('unsigned-division','unchecked((int)ownerMemory!.ReadOwnerDword(owner, 0x87198)) / 60','checked((int)(ownerMemory!.ReadOwnerDword(owner, 0x87198) / 60))')
change('lower-clamp-negative-to-zero','Math.Min(unchecked((int)ownerMemory!.ReadOwnerDword(owner, 0x87198)) / 60, 32000)','Math.Clamp(unchecked((int)ownerMemory!.ReadOwnerDword(owner, 0x87198)) / 60, 0, 32000)')
change('omit-upper-clamp','Math.Min(unchecked((int)ownerMemory!.ReadOwnerDword(owner, 0x87198)) / 60, 32000)','(unchecked((int)ownerMemory!.ReadOwnerDword(owner, 0x87198)) / 60)')
# Every source/cache ordering distinction is separately compiled and rejected.
text=originals[S]
for i in range(1,10):
 start=text.index(f'        // Stage {i},');end=text.find('        // Stage ',start+1)
 if end<0:end=text.index('    private static ulong',start)
 block=text[start:end];lines=block.splitlines(keepends=True)
 a=next(j for j,l in enumerate(lines) if 'uint comparison =' in l);b=next(j for j,l in enumerate(lines) if 'uint cached =' in l)
 lines[a],lines[b]=lines[b],lines[a]
 mutants.append((f'reverse-source-cache-order-stage{i}',S,text[:start]+''.join(lines)+text[end:]))
# No comparer/source snapshot may be shared by low/high halves or singleton source stages.
for off in ['6828','682c']:
 first=f'uint comparison = (ownerMemory!.ReadOwnerDword(owner, 0x{off}) & 0xffffu);'
 changed=text.replace('        // Stage 1,',f'        uint packed{off} = 0;\n        // Stage 1,',1)
 changed=changed.replace(first,f'uint comparison = ((packed{off} = ownerMemory!.ReadOwnerDword(owner, 0x{off})) & 0xffffu);')
 changed=changed.replace(f'(ownerMemory!.ReadOwnerDword(owner, 0x{off}) >> 16)',f'(packed{off} >> 16)')
 mutants.append((f'snapshot-low-high-{off}',S,changed))
for i,newexpr in [(7,'unchecked((uint)Math.Min(unchecked((int)ownerMemory!.ReadOwnerDword(owner, 0x87198)) / 60, 32000))'),(9,'npc.ReadAttribute32(0x18a)')]:
 start=text.index(f'        // Stage {i},'); end=text.find('        // Stage ',start+1)
 if end<0:end=text.index('    private static ulong',start)
 block=text[start:end].replace('uint value = comparison;',f'uint value = {newexpr};')
 mutants.append((f'extra-reread-stage{i}',S,text[:start]+block+text[end:]))
change('strict-dual-capacity-weakened','if (5 - count <= 2) return 0;','if (5 - count < 2) return 0;',H)
change('type70-cache-word','0x70 => new(0x148, CacheKind.Dword)','0x70 => new(0x148, CacheKind.Word)',H)
change('type1c-high-pair-order','0x1c => new(0x134, CacheKind.Dword, 0x1d)','0x1c => new(0x134, CacheKind.Dword, 0x1c)',H)
change('type60-high-pair-order','0x60 => new(0x140, CacheKind.Dword, 0x5f)','0x60 => new(0x140, CacheKind.Dword, 0x60)',H)
change('full-reset-146-zero','Write16(checker, 0x146, 2);','Write16(checker, 0x146, 0);',R)
change('partial-reset-clears-slot6','Write16(checker, 0x18c, 0); // 0x52fc5d','Write16(checker, 0x18c, 0); // 0x52fc5d\n        Write16(checker, 0x146, 0);',R)
change('null-npc-silent-return','ArgumentNullException.ThrowIfNull(npc);','if (npc is null) return;')
change('omit-alias-guards','cache.Overlaps(pairBytes) || cache.Overlaps(countBytes) || pairBytes.Overlaps(countBytes)','cache.Length == -1')
build=[str(SDK),'build',str(PROJ),'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1']
def run(args,name,override=None):
 p=subprocess.run(args,env=override or env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
 (LOG/(name+'.log')).write_text(p.stdout); return p
try:
 for name,target,changed in mutants:
  for p,source in originals.items():
   if p.read_text() != source:p.write_text(source)
  target.write_text(changed)
  compiled=run(build,name+'-build');assert compiled.returncode==0,(name,'did not compile',compiled.stdout)
  checked=run([str(SDK),str(DLL)],name+'-test');assert checked.returncode!=0,(name,'survived')
  rows.append({'name':name,'kind':'compiled-semantic-mutation','target':str(target.relative_to(V)),'build_exit':compiled.returncode,'test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0],'mutated_sha256':hashlib.sha256(changed.encode()).hexdigest()})
  print('REJECTED',name,flush=True)
 for p,source in originals.items():
  if p.read_text() != source:p.write_text(source)
 compiled=run(build,'restored-build');assert compiled.returncode==0,compiled.stdout
 names=['source_scenarios.json.gz','linked_scenarios.json.gz','chained_scenarios.json.gz','reset_scenarios.json.gz']
 for filename in names:
  folder=LOG/('bad-'+filename);folder.mkdir(exist_ok=True)
  for name in names:
   if name!=filename and not (folder/name).is_symlink():(folder/name).symlink_to(ORACLE/name)
  override=env.copy();override['SLOT6_ORACLE_DIRECTORY']=str(folder)
  for mode,payload in [('missing',None),('empty',gzip.compress(b'{"scenarios":[]}\n',mtime=0)),('truncated',(ORACLE/filename).read_bytes()[:23])]:
   if payload is not None:(folder/filename).write_bytes(payload)
   checked=run([str(SDK),str(DLL)],mode+'-'+filename,override)
   assert checked.returncode!=0,(filename,mode,'survived')
   rows.append({'name':mode+'-'+filename,'kind':mode+'-fixture','test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0]})
   if payload is not None:(folder/filename).unlink()
 finalenv=env.copy();finalenv['SLOT6_ACTUAL_RESULTS']=str(C/'logs/actual-slot6-results.json')
 checked=run([str(SDK),str(DLL)],'restored-final-test',finalenv);assert checked.returncode==0,checked.stdout
 print(checked.stdout.strip(),flush=True)
 (C/'logs/negative-test-results.json').write_text(json.dumps({'result':'PASS','semantic_mutations':len(mutants),'missing_fixtures':4,'empty_fixtures':4,'truncated_fixtures':4,'all_mutants_compiled':True,'restored_sha256':{str(p.relative_to(V)):hashlib.sha256(p.read_bytes()).hexdigest() for p in originals},'final_test':checked.stdout.strip(),'results':rows},indent=2)+'\n')
finally:
 for p,source in originals.items():
  if p.read_text() != source:p.write_text(source)
 (ROOT/'.sdk-owner').write_text('released by gs-slot6-caller negative tests at '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
