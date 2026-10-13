#!/usr/bin/env python3
"""Compiled semantic mutations in disposable staging; canonical overlay never modified."""
import datetime,fcntl,gzip,hashlib,json,os,pathlib,subprocess,sys
HERE=pathlib.Path(__file__).resolve().parent
if (HERE/'overlay').is_dir():
 C=HERE;ROOT=C.parent;V=C/'verification-tree';ORACLE=C/'overlay/docs/gs-slot0-caller-core-20261013/source';SDK=ROOT/'recovered-toolchain-20261012/dotnet-8.0.425/dotnet'
else:
 C=pathlib.Path(os.environ['GS_VERIFICATION_OUTPUT']).resolve();V=pathlib.Path(os.environ['GS_NEGATIVE_STAGING']).resolve()
 ROOT=pathlib.Path(os.environ.get('GS_SDK_LOCK_ROOT',str(C)));SDK=pathlib.Path(os.environ['DOTNET']).resolve();ORACLE=HERE/'source'
 assert V != HERE.parents[1] and (V/'.slot0-negative-staging').is_file(), 'Disposable negative staging required'
TRANSPORT=HERE if not (HERE/'overlay').is_dir() else HERE/'overlay/docs/gs-slot0-caller-core-20261013'
sys.path.insert(0,str(TRANSPORT))
from fixture_transport import materialize
FROZEN_SOURCE=ORACLE;ORACLE=C/'materialized-fixtures'
materialize(FROZEN_SOURCE,ORACLE)
S=V/'server/GS/Slot0AttributeCaller/Recovered_Slot0AttributeCaller.cs';H=V/'server/GS/IndexedAttributeHelpers/Recovered_IndexedAttributeHelpers.cs';R=V/'server/GS/CacheReset/Recovered_CheckerDataReset.cs'
PROJ=V/'tests/GsSlot0AttributeCaller/GsSlot0AttributeCaller.csproj';DLL=V/'runtime/gs-foundation/slot0-caller/bin/tests/Release/net8.0/GsSlot0AttributeCaller.dll'
LOG=C/'logs/negative-tests';LOG.mkdir(exist_ok=True)
lock=(ROOT/'.sdk-owner.lock').open('w');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode==1,'existing dotnet process'
(ROOT/'.sdk-owner').write_text('gs-slot0-caller negative tests '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
env=os.environ.copy();env.update(DOTNET_ROOT=str(SDK.parent),DOTNET_CLI_HOME=str(C/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBUILDDISABLENODEREUSE='1',SLOT0_ORACLE_DIRECTORY=str(ORACLE));env.pop('SLOT0_ACTUAL_RESULTS',None)
originals={p:p.read_text() for p in (S,H,R)};rows=[];mutants=[]
def change(name,before,after,target=S):
 t=originals[target];assert before in t,name;mutants.append((name,target,t.replace(before,after)))
def stagechange(name,index,before,after):
 t=originals[S];start=t.index(f'        // Index {index}:');end=t.find('        // Index ',start+1)
 if end<0:end=t.index('    private static ulong',start)
 block=t[start:end];assert before in block,name;mutants.append((name,S,t[:start]+block.replace(before,after)+t[end:]))
change('null-npc-missing-return','if (npcAddress == 0) return;','// Mutant omits native null return.')
change('null-owner-eager-return','// Deliberately no owner-null gate here: native may commit eight early stages.','if (owner == 0) return;')
change('null-owner-missing-new-guard','if (owner == 0) throw new InvalidOperationException("NEW: slot0 reached index7 with a null owner.");','// Mutant omits lazy guard.')
change('inner-flag-read-omitted','if ((memory.ReadUInt32(Add(npc, 0x138)) & 0x200u) == 0) return 0;','// Mutant omits second flag read.')
change('owner-from-checker-cache','ulong owner = 0;','ulong owner = BinaryPrimitives.ReadUInt64LittleEndian(checker[0x1a0..]);')
change('negative-owner-index-before-global-load','int index = unchecked((int)memory.ReadUInt32(Add(npc, 0x13c)));','int index = unchecked((int)memory.ReadUInt32(Add(npc, 0x13c)));\n        if (index < 0) return 0;')
change('lookup-rejects-zero','if (index < 0) return 0;','if (index <= 0) return 0;')
change('unsigned-manager-length','if (length <= index) return 0;','if (unchecked((uint)length) <= unchecked((uint)index)) return 0;')
change('eager-full-capacity-return','New_ValidateChecker(checker);','New_ValidateChecker(checker);\n        if (checker[0x1bc] == 5) return;')
change('erase-success-prefix-on-refusal','== 0) return;','== 0) { checker[0x1bc] = 0; return; }')
change('flags-snapshot13','uint result = 0;','uint snapshot = memory.ReadUInt32(Add(npc, 0x1448));\n        uint result = 0;')
name,target,changed=mutants.pop();changed=changed.replace('(memory.ReadUInt32(Add(npc, 0x1448)) &','(snapshot &');mutants.append((name,target,changed))
change('flag-byte-truthy','memory.ReadByte(Add(npc, 0xd1)) == 1','memory.ReadByte(Add(npc, 0xd1)) != 0')
change('flag-dword-positive-only','memory.ReadUInt32(Add(npc, 0x19d8)) != 0','unchecked((int)memory.ReadUInt32(Add(npc, 0x19d8))) > 0')
change('missing-flags-global-load','_ = memory.ReadUInt64(0x1e8c9e8);','// Mutant omits original GOT load.')
change('unsigned-byte-source','unchecked((uint)(int)(sbyte)value)','unchecked((uint)value)')
change('unsigned-cache-compare','BinaryPrimitives.ReadInt16LittleEndian','BinaryPrimitives.ReadUInt16LittleEndian')
change('truncate-all-full32-comparisons','if (cached != comparison)','if (unchecked((ushort)cached) != unchecked((ushort)comparison))')
change('vip-full32-comparison','if (cached != unchecked((ushort)comparison))','if (cached != comparison)')
change('pack-compress-shift8','((value & 0xf0000u) >> 4)','((value & 0xf0000u) >> 8)')
for idx in [0,1,3,2,4,5,6,8,7,9,10,11,12,13,14,15,16,17]:
 t=originals[S];start=t.index(f'        // Index {idx}:');end=t.find('        // Index ',start+1)
 if end<0:end=t.index('    private static ulong',start)
 block=t[start:end];lines=block.splitlines(keepends=True);a=next(j for j,l in enumerate(lines) if 'uint comparison =' in l);b=next(j for j,l in enumerate(lines) if 'uint cached =' in l);lines[a],lines[b]=lines[b],lines[a]
 mutants.append((f'reverse-source-cache-index{idx}',S,t[:start]+''.join(lines)+t[end:]))
for idx,expr in [(8,'unchecked((Attribute(memory, npcAddress, 0x9f) << 8) + Attribute(memory, npcAddress, 0xa0))'),(9,'Attribute(memory, npcAddress, 0x105)'),(10,'Attribute(memory, npcAddress, 0x106)'),(13,'Attribute(memory, npcAddress, 0x17c)')]:
 stagechange(f'omit-reread-index{idx}',idx,f'uint value = {expr};','uint value = comparison;')
 stagechange(f'recompare-reread-index{idx}',idx,f'uint value = {expr};',f'uint value = {expr};\n                if (value == cached) return;')
stagechange('extra-reread-index1',1,'uint value = comparison;','uint value = Attribute(memory, npcAddress, 0x2d);')
change('shift-add-to-or','(Attribute(memory, npcAddress, 0x9a) << 8) + Attribute(memory, npcAddress, 0x99)','(Attribute(memory, npcAddress, 0x9a) << 8) | Attribute(memory, npcAddress, 0x99)')
change('vip-pointer-snapshot','if (memory.ReadUInt64(vip) == 0) return 0;\n        ulong internalObject = memory.ReadUInt64(vip);','ulong internalObject = memory.ReadUInt64(vip);\n        if (internalObject == 0) return 0;')
change('vip-index-snapshot','if (unchecked((int)memory.ReadUInt32(Add(internalObject, 0x178))) <= 0) return 0;\n        int index = unchecked((int)memory.ReadUInt32(Add(internalObject, 0x178)));','int index = unchecked((int)memory.ReadUInt32(Add(internalObject, 0x178)));\n        if (index <= 0) return 0;')
change('vip-use-owner-as-npc','memory.ReadUInt32(Add(resolvedNpc, field))','memory.ReadUInt32(Add(owner, field))')
change('vip-index-second-positive-guard','ulong manager = memory.ReadUInt64(Add(global, 0x12a9e8));','ulong manager = memory.ReadUInt64(Add(global, 0x12a9e8));\n        if (index <= 0) return 0;')
change('vip-missing-new-null-guard','if (internalObject == 0)\n            throw new InvalidOperationException("NEW: VIP pointer became null before its native dereference.");','// Mutant omits null dereference protection.')
change('scalar-rejects-count4','if (count > 4) return 0;','if (count > 3) return 0;',H)
change('table-index2-3-swapped','[0x1e, 0x1f, 0x2c, 0x20,','[0x1e, 0x1f, 0x20, 0x2c,',H)
change('full-reset-broadcast-not-cleared','checker.Slice(0x17c, 36).Clear();','// Mutant skips broadcast reset.',R)
change('partial-reset-clears-all-broadcast','Write16(checker, 0x18c, 0); // 0x52fc5d','checker.Slice(0x17c, 36).Clear(); // Mutant resets all broadcast',R)
build=[str(SDK),'build',str(PROJ),'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1']
def run(args,name,override=None):
 p=subprocess.run(args,env=override or env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
 (LOG/(name+'.log')).write_text(p.stdout);return p
try:
 for name,target,changed in mutants:
  for p,source in originals.items():
   if p.read_text()!=source:p.write_text(source)
  target.write_text(changed);compiled=run(build,name+'-build');assert compiled.returncode==0,(name,'did not compile',compiled.stdout)
  checked=run([str(SDK),str(DLL)],name+'-test');assert checked.returncode!=0,(name,'survived')
  rows.append({'name':name,'kind':'compiled-semantic-mutation','target':str(target.relative_to(V)),'build_exit':0,'test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0],'mutated_sha256':hashlib.sha256(changed.encode()).hexdigest()});print('REJECTED',name,flush=True)
 for p,source in originals.items():
  if p.read_text()!=source:p.write_text(source)
 compiled=run(build,'restored-build');assert compiled.returncode==0,compiled.stdout
 names=['oracle-fixtures.json.gz','oracle-chains.json.gz']
 for filename in names:
  folder=LOG/('bad-'+filename);folder.mkdir(exist_ok=True)
  for name in names:
   if name!=filename and not (folder/name).is_symlink():(folder/name).symlink_to(ORACLE/name)
  override=env.copy();override['SLOT0_ORACLE_DIRECTORY']=str(folder)
  for mode,payload in [('missing',None),('empty',gzip.compress(b'{"cases":[]}\n',mtime=0)),('truncated',(ORACLE/filename).read_bytes()[:23])]:
   if payload is not None:(folder/filename).write_bytes(payload)
   checked=run([str(SDK),str(DLL)],mode+'-'+filename,override);assert checked.returncode!=0,(filename,mode,'survived')
   rows.append({'name':mode+'-'+filename,'kind':mode+'-fixture','test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0]})
   if payload is not None:(folder/filename).unlink()
 finalenv=env.copy();finalenv['SLOT0_ACTUAL_RESULTS']=str(C/'logs/actual-slot0-results.json')
 checked=run([str(SDK),str(DLL)],'restored-final-test',finalenv);assert checked.returncode==0,checked.stdout;print(checked.stdout.strip(),flush=True)
 (C/'logs/negative-test-results.json').write_text(json.dumps({'result':'PASS','semantic_mutations':len(mutants),'missing_fixtures':2,'empty_fixtures':2,'truncated_fixtures':2,'all_mutants_compiled':True,'restored_sha256':{str(p.relative_to(V)):hashlib.sha256(p.read_bytes()).hexdigest() for p in originals},'final_test':checked.stdout.strip(),'results':rows},indent=2)+'\n')
finally:
 for p,source in originals.items():
  if p.read_text()!=source:p.write_text(source)
 (ROOT/'.sdk-owner').write_text('released by gs-slot0-caller negative tests at '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
