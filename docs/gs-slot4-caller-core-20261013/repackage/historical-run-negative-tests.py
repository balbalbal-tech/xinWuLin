#!/usr/bin/env python3
"""Compile incorrect semantics in isolated staging only; never run original GS.
Canonical frozen oracle and original dependency sources are never edited.
"""
import datetime,fcntl,hashlib,json,os,pathlib,subprocess
C=pathlib.Path(__file__).resolve().parent; ROOT=C.parent
SDK=ROOT/'recovered-toolchain-20261012/dotnet-8.0.425/dotnet'
V=C/'verification-tree'; S=V/'server/GS/Slot4AttributeCaller/Recovered_Slot4AttributeCaller.cs'
R=V/'server/GS/CacheReset/Recovered_CheckerDataReset.cs'
PROJ=V/'tests/GsSlot4AttributeCaller/GsSlot4AttributeCaller.csproj'
DLL=V/'runtime/gs-foundation/slot4-caller/bin/tests/Release/net8.0/GsSlot4AttributeCaller.dll'
ORACLE=C/'overlay/docs/gs-slot4-caller-core-20261013/source/oracle'
LOG=C/'logs/negative-tests'; LOG.mkdir(exist_ok=True)
lock=(ROOT/'.sdk-owner.lock').open('w'); fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode==1,'existing dotnet process'
(ROOT/'.sdk-owner').write_text('gs-slot4-caller negative tests '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
env=os.environ.copy(); env.update(DOTNET_ROOT=str(SDK.parent),DOTNET_CLI_HOME=str(C/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBUILDDISABLENODEREUSE='1',SLOT4_ORACLE_DIRECTORY=str(ORACLE)); env.pop('SLOT4_ACTUAL_RESULTS',None)
original=S.read_text(); reset_original=R.read_text(); rows=[]
mutations=[
 ('drop-inner-flag','if ((npc.ReadRawFlags138() & 0x200u) == 0) return 0;','// mutation removes second flag read'),
 ('omit-unused-owner-resolver','_ = Recovered_ResolveOwner(npc, ownerMemory);','_ = ownerMemory;'),
 ('gate-on-owner-result','_ = Recovered_ResolveOwner(npc, ownerMemory);','if (Recovered_ResolveOwner(npc, ownerMemory) == 0) return;'),
 ('reject-owner-index-zero','if (index < 0) return 0;','if (index <= 0) return 0;'),
 ('unsigned-pool-count','if (index >= memory.ReadPoolCount8(poolAddress)) return 0;','if (unchecked((uint)index) >= unchecked((uint)memory.ReadPoolCount8(poolAddress))) return 0;'),
 ('negative-index-before-pool-loads','int index = npc.ReadOwnerIndex13c();','int index = npc.ReadOwnerIndex13c();\n        if (index < 0) return 0;'),
 ('drop-reread-stage1','uint value = npc.ReadAttribute32(0x12);','uint value = cached;'),
 ('recompare-second-value','uint value = npc.ReadAttribute32(0x12);','uint value = npc.ReadAttribute32(0x12);\n            if (value == cached) return;'),
 ('unsigned-word-cache','BinaryPrimitives.ReadInt16LittleEndian','BinaryPrimitives.ReadUInt16LittleEndian'),
 ('eager-capacity-return','New_ValidateStorage(cacheAtA8, pendingSlots, ref count);','New_ValidateStorage(cacheAtA8, pendingSlots, ref count);\n        if (count == 5) return;'),
 ('swap-composite-read-order','ReadAttribute32(0x9e)','ReadAttribute32(0x9d)'),
 ('add-to-or','shifted + npc.ReadAttribute32(0x9d)','shifted | npc.ReadAttribute32(0x9d)'),
 ('mask-composite-first-byte','npc.ReadAttribute32(0x9e) << 8','(npc.ReadAttribute32(0x9e) & 0xffu) << 8'),
 ('mask-composite-second-byte','shifted + npc.ReadAttribute32(0x9d)','shifted + (npc.ReadAttribute32(0x9d) & 0xffu)'),
 ('checked-composite-add','unchecked(shifted + npc.ReadAttribute32(0x9d))','checked(shifted + npc.ReadAttribute32(0x9d))'),
 ('reuse-comparison-composite','            shifted = unchecked(npc.ReadAttribute32(0x9e) << 8);\n            uint value = unchecked(shifted + npc.ReadAttribute32(0x9d));','            uint value = comparison;'),
 ('sorted-tail-order','ReadAttribute32(0x1b)','ReadAttribute32(0x1a)'),
 ('cache-load-after-getter','uint cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0xf4 - CacheWindowBase)..]));\n        if (cached != npc.ReadAttribute32(0x12))','uint cached = 0;\n        if (npc.ReadAttribute32(0x12) != (cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0xf4 - CacheWindowBase)..]))))'),
 ('erase-success-prefix-count','== 0) return;','== 0) { count = 0; return; }'),
 ('omit-last-stage','        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x104 - CacheWindowBase)..]));',None),
 ('null-npc-silent-return','ArgumentNullException.ThrowIfNull(npc);','if (npc is null) return;'),
 ('omit-alias-guards','cache.Overlaps(pairBytes) || cache.Overlaps(countBytes) || pairBytes.Overlaps(countBytes)','cache.Length == -1'),
]
build=[str(SDK),'build',str(PROJ),'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1']
def run(args,name,override=None):
 p=subprocess.run(args,env=override or env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
 (LOG/(name+'.log')).write_text(p.stdout); return p

def reject(name,changed,target=S):
 target.write_text(changed)
 compiled=run(build,name+'-build'); assert compiled.returncode==0,(name,'did not compile',compiled.stdout)
 checked=run([str(SDK),str(DLL)],name+'-test'); assert checked.returncode!=0,(name,'survived')
 rows.append({'name':name,'kind':'compiled-semantic-mutation','target':str(target.relative_to(C)),'build_exit':compiled.returncode,'test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0],'mutated_sha256':hashlib.sha256(changed.encode()).hexdigest()})
 print('REJECTED',name,flush=True)

try:
 for name,before,after in mutations:
  assert before in original,name
  if after is None:
   start=original.index(before); end=original.index('\n    }\n\n    private static ulong',start)
   changed=original[:start]+'        // mutation omits ninth stage\n'+original[end:]
  else: changed=original.replace(before,after)
  reject(name,changed)
 S.write_text(original)
 marker='        Write16(checker, 0x18c, 0); // 0x52fc5d'
 assert marker in reset_original
 reject('partial-reset-incorrectly-clears-104',reset_original.replace(marker,marker+'\n        Write16(checker, 0x104, 0); // incorrect mutation'),R)
 R.write_text(reset_original)
 compiled=run(build,'restored-build'); assert compiled.returncode==0,compiled.stdout
 names=['source_scenarios.json','linked_scenarios.json','chained_scenarios.json','reset_scenarios.json']
 for filename in names:
  folder=LOG/('missing-'+filename); folder.mkdir(exist_ok=True)
  for name in names:
   if name==filename: continue
   link=folder/name
   if not link.is_symlink(): link.symlink_to(ORACLE/name)
  override=env.copy(); override['SLOT4_ORACLE_DIRECTORY']=str(folder)
  checked=run([str(SDK),str(DLL)],'missing-'+filename,override)
  assert checked.returncode!=0 and 'FileNotFoundException' in checked.stdout
  rows.append({'name':'missing-'+filename,'kind':'missing-fixture','test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0]})
  (folder/filename).write_text('{"scenarios":[]}\n')
  checked=run([str(SDK),str(DLL)],'empty-'+filename,override)
  assert checked.returncode!=0 and 'frozen fixture identity' in checked.stdout
  rows.append({'name':'empty-'+filename,'kind':'empty-fixture','test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0]})
  (folder/filename).unlink()
 finalenv=env.copy();finalenv['SLOT4_ACTUAL_RESULTS']=str(C/'logs/actual-slot4-results.json')
 checked=run([str(SDK),str(DLL)],'restored-final-test',finalenv); assert checked.returncode==0,checked.stdout
 print(checked.stdout.strip(),flush=True); assert S.read_text()==original and R.read_text()==reset_original
 (C/'logs/negative-test-results.json').write_text(json.dumps({'result':'PASS','semantic_mutations':len(mutations)+1,'missing_fixtures':4,'empty_fixtures':4,'all_mutants_compiled':True,'source_restored_sha256':hashlib.sha256(S.read_bytes()).hexdigest(),'reset_restored_sha256':hashlib.sha256(R.read_bytes()).hexdigest(),'final_test':checked.stdout.strip(),'results':rows},indent=2)+'\n')
finally:
 S.write_text(original); R.write_text(reset_original)
 (ROOT/'.sdk-owner').write_text('released by gs-slot4-caller negative tests at '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
