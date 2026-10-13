#!/usr/bin/env python3
"""Compiled semantic mutations in an isolated verification tree, never original GS."""
import datetime, fcntl, hashlib, json, os, pathlib, subprocess
C=pathlib.Path(__file__).resolve().parent; ROOT=C.parent
SDK=ROOT/'recovered-toolchain-20261012/dotnet-8.0.425/dotnet'
V=C/'verification-tree'; S=V/'server/GS/Slot2AttributeCaller/Recovered_Slot2AttributeCaller.cs'
PROJ=V/'tests/GsSlot2AttributeCaller/GsSlot2AttributeCaller.csproj'
DLL=V/'runtime/gs-foundation/slot2-caller/bin/tests/Release/net8.0/GsSlot2AttributeCaller.dll'
LOG=C/'logs/negative-tests'; LOG.mkdir(exist_ok=True)
lock=(ROOT/'.sdk-owner.lock').open('w'); fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode==1,'existing dotnet process'
(ROOT/'.sdk-owner').write_text('gs-slot2-caller negative tests '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
env=os.environ.copy(); env.update(DOTNET_ROOT=str(SDK.parent),DOTNET_CLI_HOME=str(C/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBUILDDISABLENODEREUSE='1'); env.pop('SLOT2_ACTUAL_RESULTS',None)
original=S.read_text(); rows=[]
mutations=[
 ('drop-inner-flag','if ((npc.ReadRawFlags138() & 0x200u) == 0) return 0;','// mutation removes second flag read'),
 ('omit-unused-owner-resolver','_ = Recovered_ResolveOwner(npc, ownerMemory);','_ = ownerMemory;'),
 ('gate-on-owner-result','_ = Recovered_ResolveOwner(npc, ownerMemory);','if (Recovered_ResolveOwner(npc, ownerMemory) == 0) return;'),
 ('reject-owner-index-zero','if (index < 0) return 0;','if (index <= 0) return 0;'),
 ('unsigned-pool-count','if (index >= memory.ReadPoolCount8(poolAddress)) return 0;','if (unchecked((uint)index) >= unchecked((uint)memory.ReadPoolCount8(poolAddress))) return 0;'),
 ('negative-index-before-pool-loads','int index = npc.ReadOwnerIndex13c();','int index = npc.ReadOwnerIndex13c();\n        if (index < 0) return 0;'),
 ('drop-reread-stage1','uint value = npc.ReadAttribute32(0x01);','uint value = cached;'),
 ('recompare-second-value','uint value = npc.ReadAttribute32(0x01);','uint value = npc.ReadAttribute32(0x01);\n            if (value == cached) return;'),
 ('narrow-cache-word','BinaryPrimitives.ReadUInt32LittleEndian','BinaryPrimitives.ReadUInt16LittleEndian'),
 ('eager-capacity-return','New_ValidateStorage(cacheAtA8, pendingSlots, ref count);','New_ValidateStorage(cacheAtA8, pendingSlots, ref count);\n        if (count == 5) return;'),
 ('sorted-attribute-order','ReadAttribute32(0x1f)','ReadAttribute32(0x1e)'),
 ('cache-load-after-getter','uint cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0xc4 - CacheWindowBase)..]);\n        if (cached != npc.ReadAttribute32(0x01))','uint cached = 0;\n        if (npc.ReadAttribute32(0x01) != (cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0xc4 - CacheWindowBase)..])))'),
 ('omit-last-stage','        cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0xe0 - CacheWindowBase)..]);',None),
 ('omit-alias-guards','cache.Overlaps(pairBytes) || cache.Overlaps(countBytes) || pairBytes.Overlaps(countBytes)','cache.Length == -1'),
]
build=[str(SDK),'build',str(PROJ),'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1']
def run(args,name,override=None):
 p=subprocess.run(args,env=override or env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
 (LOG/(name+'.log')).write_text(p.stdout); return p
try:
 for name,before,after in mutations:
  assert before in original,name
  if after is None:
   start=original.index(before); end=original.index('\n    }\n\n    private static ulong',start)
   changed=original[:start]+'        // mutation omits eighth stage\n'+original[end:]
  else: changed=original.replace(before,after)
  S.write_text(changed)
  compiled=run(build,name+'-build'); assert compiled.returncode==0,(name,'did not compile',compiled.stdout)
  checked=run([str(SDK),str(DLL)],name+'-test'); assert checked.returncode!=0,(name,'survived')
  rows.append({'name':name,'kind':'compiled-semantic-mutation','build_exit':compiled.returncode,'test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0],'mutated_sha256':hashlib.sha256(changed.encode()).hexdigest()})
  print('REJECTED',name,flush=True)
 S.write_text(original)
 compiled=run(build,'restored-build'); assert compiled.returncode==0,compiled.stdout
 for filename in ['FROZEN_FIXTURES.json','LINKED_FIXTURES.json']:
  p=DLL.parent/filename; saved=p.read_bytes(); held=p.with_suffix('.held'); p.rename(held)
  try:
   checked=run([str(SDK),str(DLL)],'missing-'+filename); assert checked.returncode!=0 and 'FileNotFoundException' in checked.stdout
   rows.append({'name':'missing-'+filename,'kind':'missing-fixture','test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0]})
  finally: held.rename(p)
  j=json.loads(saved); j['scenarios']=[]; p.write_text(json.dumps(j))
  try:
   checked=run([str(SDK),str(DLL)],'empty-'+filename); assert checked.returncode!=0 and 'must not be empty' in checked.stdout
   rows.append({'name':'empty-'+filename,'kind':'empty-fixture','test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0]})
  finally: p.write_bytes(saved)
 finalenv=env.copy();finalenv['SLOT2_ACTUAL_RESULTS']=str(C/'logs/actual-slot2-results.json')
 checked=run([str(SDK),str(DLL)],'restored-final-test',finalenv); assert checked.returncode==0,checked.stdout
 print(checked.stdout.strip(),flush=True); assert S.read_text()==original
 (C/'logs/negative-test-results.json').write_text(json.dumps({'result':'PASS','semantic_mutations':len(mutations),'missing_fixtures':2,'empty_fixtures':2,'all_mutants_compiled':True,'source_restored_sha256':hashlib.sha256(S.read_bytes()).hexdigest(),'final_test':checked.stdout.strip(),'results':rows},indent=2)+'\n')
finally:
 S.write_text(original)
 (ROOT/'.sdk-owner').write_text('released by gs-slot2-caller negative tests at '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
