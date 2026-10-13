#!/usr/bin/env python3
"""Compiled semantic mutations in an isolated verification tree, never original GS."""
import datetime, fcntl, hashlib, json, os, pathlib, subprocess
C=pathlib.Path(__file__).resolve().parent
while not (C/"overlay/server/GS/Slot3AttributeCaller").is_dir() and C!=C.parent:C=C.parent
assert (C/"overlay/server/GS/Slot3AttributeCaller").is_dir(),"Place this script in the local candidate tree"
ROOT=C.parent
SDK=ROOT/'recovered-toolchain-20261012/dotnet-8.0.425/dotnet'
V=C/'verification-tree'; S=V/'server/GS/Slot3AttributeCaller/Recovered_Slot3AttributeCaller.cs'
PROJ=V/'tests/GsSlot3AttributeCaller/GsSlot3AttributeCaller.csproj'
DLL=V/'runtime/gs-foundation/slot3-caller/bin/tests/Release/net8.0/GsSlot3AttributeCaller.dll'
LOG=C/'logs/negative-tests'; LOG.mkdir(exist_ok=True)
lock=(ROOT/'.sdk-owner.lock').open('w'); fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode==1,'existing dotnet process'
(ROOT/'.sdk-owner').write_text('gs-slot3-caller negative tests '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
env=os.environ.copy(); env.update(DOTNET_ROOT=str(SDK.parent),DOTNET_CLI_HOME=str(C/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBUILDDISABLENODEREUSE='1'); env.pop('SLOT3_ACTUAL_RESULTS',None); env['SLOT3_FIXTURE']=str(C/'overlay/docs/gs-slot3-caller-core-20261013/source/oracle/source_scenarios.json'); env['SLOT3_LINKED_FIXTURE']=str(C/'overlay/docs/gs-slot3-caller-core-20261013/source/oracle/linked_scenarios.json')
original=S.read_text(); rows=[]
mutations=[
 ('drop-inner-flag','if ((npc.ReadRawFlags138() & 0x200u) == 0) return 0;','// mutation removes second flag read'),
 ('omit-unused-owner-resolver','_ = Recovered_ResolveOwner(npc, ownerMemory);','_ = ownerMemory;'),
 ('gate-on-owner-result','_ = Recovered_ResolveOwner(npc, ownerMemory);','if (Recovered_ResolveOwner(npc, ownerMemory) == 0) return;'),
 ('reject-owner-index-zero','if (index < 0) return 0;','if (index <= 0) return 0;'),
 ('unsigned-pool-count','if (index >= memory.ReadPoolCount8(poolAddress)) return 0;','if (unchecked((uint)index) >= unchecked((uint)memory.ReadPoolCount8(poolAddress))) return 0;'),
 ('negative-index-before-pool-loads','int index = npc.ReadOwnerIndex13c();','int index = npc.ReadOwnerIndex13c();\n        if (index < 0) return 0;'),
 ('drop-direct-reread','uint value = npc.ReadNpcDirect32(0x1814);','uint value = cached;'),
 ('drop-getter-reread','uint value = npc.ReadAttribute32(0x2a);','uint value = cached;'),
 ('recompare-second-value','uint value = npc.ReadNpcDirect32(0x1814);','uint value = npc.ReadNpcDirect32(0x1814);\n            if (value == cached) return;'),
 ('truncate-dword-comparison','if (cached != npc.ReadNpcDirect32(0x1814))','if (cached != unchecked((ushort)npc.ReadNpcDirect32(0x1814)))'),
 ('zeroextend-dword-cache','unchecked((uint)(int)(short)BinaryPrimitives.ReadUInt16LittleEndian','unchecked((uint)BinaryPrimitives.ReadUInt16LittleEndian'),
 ('signed-cache-vs-raw-word','cached = BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0xe6 - CacheWindowBase)..]);','cached = unchecked((uint)(int)(short)BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0xe6 - CacheWindowBase)..]));'),
 ('zeroextend-word-helper-argument','unchecked((uint)(int)(short)npc.ReadNpcDirect16','unchecked((uint)npc.ReadNpcDirect16'),
 ('widen-word-source-load','npc.ReadNpcDirect16(0x1818)','npc.ReadNpcDirect32(0x1818)'),
 ('eager-capacity-return','New_ValidateStorage(cacheAtA8, pendingSlots, ref count);','New_ValidateStorage(cacheAtA8, pendingSlots, ref count);\n        if (count == 5) return;'),
 ('capacity-before-dirty-reread','uint value = npc.ReadNpcDirect32(0x1814);','if (count == 5) return;\n            uint value = npc.ReadNpcDirect32(0x1814);'),
 ('continue-after-helper-failure','== 0) return;','== 0) { }'),
 ('rollback-accepted-prefix','New_ValidateStorage(cacheAtA8, pendingSlots, ref count);','New_ValidateStorage(cacheAtA8, pendingSlots, ref count);\n        byte[] backupCache = cacheAtA8.ToArray(); var backupPairs = pendingSlots.ToArray(); int backupCount = count;'),
 ('auto-drain-on-helper-failure','== 0) return;','== 0) { count = 0; return; }'),
 ('wrong-getter-order','ReadAttribute32(0x2a)','ReadAttribute32(0x30)'),
 ('cache-load-after-source','uint cached = unchecked((uint)(int)(short)BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0xe4 - CacheWindowBase)..]));\n        if (cached != npc.ReadNpcDirect32(0x1814))','uint cached = 0;\n        if (npc.ReadNpcDirect32(0x1814) != (cached = unchecked((uint)(int)(short)BinaryPrimitives.ReadUInt16LittleEndian(cacheAtA8[(0xe4 - CacheWindowBase)..]))))'),
 ('omit-last-stage','        // Stage 8:',None),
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
  if name=='rollback-accepted-prefix': changed=changed.replace('== 0) return;', '== 0) { backupCache.AsSpan().CopyTo(cacheAtA8); backupPairs.AsSpan().CopyTo(pendingSlots); count = backupCount; return; }')
  S.write_text(changed)
  compiled=run(build,name+'-build'); assert compiled.returncode==0,(name,'did not compile',compiled.stdout)
  checked=run([str(SDK),str(DLL)],name+'-test'); assert checked.returncode!=0,(name,'survived')
  rows.append({'name':name,'kind':('compiled-static-il-mutation' if name=='zeroextend-word-helper-argument' else 'compiled-mutation'),'build_exit':compiled.returncode,'test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0],'mutated_sha256':hashlib.sha256(changed.encode()).hexdigest()})
  print('REJECTED',name,flush=True)
 S.write_text(original)
 compiled=run(build,'restored-build'); assert compiled.returncode==0,compiled.stdout
 for variable,filename in [('SLOT3_FIXTURE','source_scenarios.json'),('SLOT3_LINKED_FIXTURE','linked_scenarios.json')]:
  failure_env=env.copy(); failure_env[variable]=str(LOG/('missing-'+filename))
  checked=run([str(SDK),str(DLL)],'missing-'+filename,failure_env); assert checked.returncode!=0 and 'FileNotFoundException' in checked.stdout
  rows.append({'name':'missing-'+filename,'kind':'missing-fixture','test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0]})
  p=LOG/('empty-'+filename);p.write_text('{"scenarios":[]}\n');failure_env[variable]=str(p)
  checked=run([str(SDK),str(DLL)],'empty-'+filename,failure_env); assert checked.returncode!=0 and 'must not be empty' in checked.stdout
  rows.append({'name':'empty-'+filename,'kind':'empty-fixture','test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0]})
 finalenv=env.copy();finalenv['SLOT3_ACTUAL_RESULTS']=str(C/'logs/actual-slot3-results.json')
 checked=run([str(SDK),str(DLL)],'restored-final-test',finalenv); assert checked.returncode==0,checked.stdout
 print(checked.stdout.strip(),flush=True); assert S.read_text()==original
 (C/'logs/negative-test-results.json').write_text(json.dumps({'result':'PASS','compiled_mutations':len(mutations),'static_il_only_mutations':1,'missing_fixtures':2,'empty_fixtures':2,'all_mutants_compiled':True,'source_restored_sha256':hashlib.sha256(S.read_bytes()).hexdigest(),'final_test':checked.stdout.strip(),'results':rows},indent=2)+'\n')
finally:
 S.write_text(original)
 (ROOT/'.sdk-owner').write_text('released by gs-slot3-caller negative tests at '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
