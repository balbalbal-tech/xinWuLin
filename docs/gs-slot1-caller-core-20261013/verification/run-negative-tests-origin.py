#!/usr/bin/env python3
"""Only mutate the isolated verification tree; never the original GS or published helpers."""
import datetime, fcntl, hashlib, json, os, pathlib, subprocess
C=pathlib.Path(__file__).resolve().parent; ROOT=C.parent
SDK=ROOT/'recovered-toolchain-20261012/dotnet-8.0.425/dotnet'
V=C/'verification-tree'; S=V/'server/GS/Slot1AttributeCaller/Recovered_Slot1AttributeCaller.cs'
PROJ=V/'tests/GsSlot1AttributeCaller/GsSlot1AttributeCaller.csproj'
DLL=V/'runtime/gs-foundation/slot1-caller/bin/tests/Release/net8.0/GsSlot1AttributeCaller.dll'
LOG=C/'logs/negative-tests'; LOG.mkdir(exist_ok=True)
lock=(ROOT/'.sdk-owner.lock').open('w'); fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode==1,'existing dotnet process'
(ROOT/'.sdk-owner').write_text('gs-slot1-caller negative tests '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
env=os.environ.copy(); env.update(DOTNET_ROOT=str(SDK.parent),DOTNET_CLI_HOME=str(C/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBUILDDISABLENODEREUSE='1'); env.pop('SLOT1_ACTUAL_RESULTS',None)
original=S.read_text(); rows=[]
mutations=[
 ('drop-qword-reread','ulong value = npc.ReadRawQword1800();','ulong value = cache64;'),
 ('drop-inner-flag','if ((npc.ReadRawFlags138() & 0x200u) == 0) return null;','// mutation removes second player flag read'),
 ('reject-owner-index-zero','if (index < 0) return null;','if (index <= 0) return null;'),
 ('widen-before-wrap','=> unchecked((int)(rawValue + 11999u)) / 12000;','=> (int)(((long)unchecked((int)rawValue) + 11999L) / 12000L);'),
 ('replace-add-by-or','((q4 << 8) + q3)','((q4 << 8) | (q3 & 0xff))'),
 ('unsigned-word-cache','BinaryPrimitives.ReadInt16LittleEndian','BinaryPrimitives.ReadUInt16LittleEndian'),
 ('eager-capacity-return','New_ValidateStorage(cacheAtA8, pendingSlots, ref count);','New_ValidateStorage(cacheAtA8, pendingSlots, ref count);\n        if (count == 5) return;'),
 ('old-selector0f-doublepair','Recovered_ThreePairAttributeHelper.Recovered_Append(0x0f, value,\n                    ref rawCache, pendingSlots, ref count)','Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6(0x0f, unchecked((uint)value),\n                    cacheAtA8, pendingSlots, ref count)'),
 ('omit-final-word41','        cacheSigned32 = BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0xc0 - CacheWindowBase)..]);',None),
]
build=[str(SDK),'build',str(PROJ),'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1']
def run(args,name,override=None):
 p=subprocess.run(args,env=override or env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
 (LOG/(name+'.log')).write_text(p.stdout); return p
try:
 for name,before,after in mutations:
  assert before in original,name
  if after is None:
   start=original.index(before); end=original.index('\n    }\n\n    /// <summary>',start)
   changed=original[:start]+'        // mutation omits the seventh check\n'+original[end:]
  else: changed=original.replace(before,after)
  S.write_text(changed)
  compiled=run(build,name+'-build'); assert compiled.returncode==0,(name,'did not compile',compiled.stdout)
  checked=run([str(SDK),str(DLL)],name+'-test'); assert checked.returncode!=0,(name,'survived')
  rows.append({'name':name,'kind':'compiled-semantic-mutation','build_exit':compiled.returncode,'test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0],'mutated_sha256':hashlib.sha256(changed.encode()).hexdigest()})
  print('REJECTED',name,flush=True)
 S.write_text(original)
 compiled=run(build,'restored-build'); assert compiled.returncode==0,compiled.stdout
 # Missing required fixtures cannot silently skip any validation group.
 for name in ['source_scenarios.json','ARITHMETIC_GOLDENS.json','NEW_BOUNDARIES.json']:
  p=DLL.parent/name; saved=p.read_bytes(); p.rename(p.with_suffix(p.suffix+'.held'))
  try:
   checked=run([str(SDK),str(DLL)],'missing-'+name)
   assert checked.returncode!=0 and 'Required frozen fixture missing: '+name in checked.stdout,checked.stdout
   rows.append({'name':'missing-'+name,'kind':'missing-fixture','test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0]})
  finally:
   p.with_suffix(p.suffix+'.held').rename(p); assert p.read_bytes()==saved
 p=DLL.parent/'source_scenarios.json'; saved=p.read_bytes(); j=json.loads(saved); j['scenarios']=[]; p.write_text(json.dumps(j))
 try:
  checked=run([str(SDK),str(DLL)],'empty-source-fixtures'); assert checked.returncode!=0 and 'required frozen scenario count' in checked.stdout
  rows.append({'name':'empty-source-fixtures','kind':'empty-fixture','test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0]})
 finally: p.write_bytes(saved)
 finalenv=env.copy();finalenv['SLOT1_ACTUAL_RESULTS']=str(C/'logs/actual-slot1-results.json')
 checked=run([str(SDK),str(DLL)],'restored-final-test',finalenv); assert checked.returncode==0,checked.stdout
 print(checked.stdout.strip(),flush=True)
 assert S.read_text()==original
 (C/'logs/negative-test-results.json').write_text(json.dumps({'status':'PASS','semantic_mutations':9,'missing_fixtures':3,'empty_fixtures':1,'all_mutants_compiled':True,'source_restored_sha256':hashlib.sha256(S.read_bytes()).hexdigest(),'final_test':checked.stdout.strip(),'results':rows},indent=2)+'\n')
finally:
 S.write_text(original)
 (ROOT/'.sdk-owner').write_text('released by gs-slot1-caller negative tests at '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
