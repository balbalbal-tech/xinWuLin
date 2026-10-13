#!/usr/bin/env python3
"""Local mutation validation. Each mutant is restored in finally; never edits the overlay,
upstream reused core, or canonical independent fixtures. Logs remain local-only."""
from pathlib import Path
import fcntl,hashlib,json,os,subprocess,sys,datetime,argparse,shutil
D=Path(__file__).resolve().parent
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('--repo',required=True,type=Path,help='integrated repository with the slot5 overlay and unchanged old cores')
parser.add_argument('--sdk',required=True,type=Path,help='installed SDK8.0.425 dotnet executable')
parser.add_argument('--work',required=True,type=Path,help='new isolated scratch directory; never mutate the repository')
parser.add_argument('--lock',required=True,type=Path,help='shared SDK flock path')
args=parser.parse_args();C=args.work.resolve();R=C.parent;SDK=args.sdk.resolve()
C.mkdir(parents=True,exist_ok=True);(C/'logs').mkdir(exist_ok=True)
assert not (C/'verification-tree').exists(),'use a fresh work directory'
for sub in ['server/GS/'+x for x in ['AttributePackets','ScalarPairAttributeHelpers','CacheReset','Slot5AttributeCaller']]+['tests/GsSlot5AttributeCaller']:
 shutil.copytree(args.repo.resolve()/sub,C/'verification-tree'/sub)
(C/'offline.NuGet.Config').write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
T=C/'verification-tree';P=T/'server/GS/Slot5AttributeCaller/Recovered_Slot5AttributeCaller.cs'
H=T/'server/GS/ScalarPairAttributeHelpers/Recovered_ScalarPairAttributeHelpers.cs'
RESET=T/'server/GS/CacheReset/Recovered_CheckerDataReset.cs'
PROJECT=T/'tests/GsSlot5AttributeCaller/GsSlot5AttributeCaller.csproj'
DLL=T/'runtime/gs-foundation/slot5-caller/bin/tests/Release/net8.0/GsSlot5AttributeCaller.dll'
F=D/'source/oracle'
LOG=C/'logs/negative-tests';LOG.mkdir(exist_ok=True)
original={p:p.read_text() for p in (P,H,RESET)}
def replacement(path,old,new):
 def apply():
  src=original[path];assert old in src,(path,old);return path,src.replace(old,new,1)
 return apply
mutants=[
 ('attribute-reread-on-dirty',replacement(P,'0x42, value, cacheAtA8','0x42, npc.ReadAttribute32(0x92), cacheAtA8')),
 ('attribute-cache-first',replacement(P,'value = npc.ReadAttribute32(0x92); // Read once, retain the complete raw32.\n        cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x106 - CacheWindowBase)..]));','cached = unchecked((uint)(int)BinaryPrimitives.ReadInt16LittleEndian(cacheAtA8[(0x106 - CacheWindowBase)..]));\n        value = npc.ReadAttribute32(0x92);')),
 ('unsigned-word-cache',replacement(P,'ReadInt16LittleEndian(cacheAtA8[(0x106','ReadUInt16LittleEndian(cacheAtA8[(0x106')),
 ('truncate-attribute-before-compare',replacement(P,'value = npc.ReadAttribute32(0x92);','value = unchecked((ushort)npc.ReadAttribute32(0x92));')),
 ('owner-reuse-first-read',replacement(P,'if (cached != New_ReadOwnerDword(ownerMemory, owner))\n        {\n            value = New_ReadOwnerDword(ownerMemory, owner);','value = New_ReadOwnerDword(ownerMemory, owner);\n        if (cached != value)\n        {')),
 ('owner-recompare-second',replacement(P,'value = New_ReadOwnerDword(ownerMemory, owner); // Required dirty reread; no recompare.','value = New_ReadOwnerDword(ownerMemory, owner); // MUTANT\n            if (cached == value) return;')),
 ('owner-read-before-cache',replacement(P,'cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0x114 - CacheWindowBase)..]);\n        if (cached != New_ReadOwnerDword(ownerMemory, owner))','value = New_ReadOwnerDword(ownerMemory, owner);\n        cached = BinaryPrimitives.ReadUInt32LittleEndian(cacheAtA8[(0x114 - CacheWindowBase)..]);\n        if (cached != value)')),
 ('eager-null-owner-return',replacement(P,'uint value, cached;','if (owner == 0) return;\n        uint value, cached;')),
 ('eager-null-owner-throw',replacement(P,'uint value, cached;','if (owner == 0) throw new InvalidOperationException("MUTANT");\n        uint value, cached;')),
 ('silent-null-npc-return',replacement(P,'ulong owner = 0;','if (npc is null) return;\n        ulong owner = 0;')),
 ('capacity-before-any-sources',replacement(P,'ulong owner = 0;','if (count == 5) return;\n        ulong owner = 0;')),
 ('omit-owner-inner-flag',replacement(P,'if ((npc.ReadRawFlags138() & 0x200u) == 0) return 0;','// MUTANT: missing inner flag')),
 ('negative-index-before-pool',replacement(P,'int index = npc.ReadOwnerIndex13c();','int index = npc.ReadOwnerIndex13c();\n        if (index < 0) return 0;')),
 ('reject-index-zero',replacement(P,'if (index < 0) return 0;','if (index <= 0) return 0;')),
 ('unsigned-pool-count',replacement(P,'if (index >= memory.ReadPoolCount8(poolAddress)) return 0;','if (unchecked((uint)index) >= unchecked((uint)memory.ReadPoolCount8(poolAddress))) return 0;')),
 ('wrong-owner-identity',replacement(P,'return memory.ReadOwnerDword92a90(owner);','return memory.ReadOwnerDword92a90(owner + 1);')),
 ('swap-tail-read-order',replacement(P,'value = npc.ReadAttribute32(0x1db);','value = npc.ReadAttribute32(0x1dc);')),
 ('omit-last-stage-read',replacement(P,'value = npc.ReadAttribute32(0x1dc);','return;\n#pragma warning disable CS0162\n        value = npc.ReadAttribute32(0x1dc);')),
 ('erase-count-on-return',replacement(P,'0x42, value, cacheAtA8, pendingSlots, ref count) == 0) return;','0x42, value, cacheAtA8, pendingSlots, ref count) == 0) { count = 0; return; }')),
 ('omit-storage-alias-guards',replacement(P,'if (cache.Overlaps(pairBytes) || cache.Overlaps(countBytes) || pairBytes.Overlaps(countBytes))','if (cache.Length < 0)')),
 ('selector44-narrow-cache',replacement(H,'0x44 => new(0x10c, CacheKind.Dword),','0x44 => new(0x10c, CacheKind.Word),')),
 ('owner-allow-count3',replacement(H,'if (5 - count <= 2) return 0;','if (5 - count < 2) return 0;')),
 ('owner-drop-high-pair',replacement(H,'0x47 => new(0x114, CacheKind.Dword, 0x46),','0x47 => new(0x114, CacheKind.Dword),')),
 ('partial-reset-clears-slot5',replacement(RESET,'Write32(checker, 0xc4, 0); // 0x52fabe','Write16(checker, 0x106, 0);\n        Write32(checker, 0xc4, 0); // 0x52fabe')),
 ('full-reset-keeps-slot5',replacement(RESET,'Write16(checker, 0x106, 0); // 0x52f596','// MUTANT removed slot5 cache clear')),
]
env=os.environ.copy();env.update(DOTNET_ROOT=str(SDK.parent),DOTNET_CLI_HOME=str(C/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBUILDDISABLENODEREUSE='1',SLOT5_ORACLE_DIRECTORY=str(F),SLOT5_ACTUAL_RESULTS=str(C/'logs/actual-slot5-results.json'))
rows=[]
def run(name,args,extra=None):
 log=LOG/(name+'.log');e=env.copy();e.update(extra or {})
 with log.open('w') as f:p=subprocess.run(args,stdout=f,stderr=subprocess.STDOUT,env=e)
 return p.returncode,{'path':str(log.relative_to(C)),'bytes':log.stat().st_size,'sha256':hashlib.sha256(log.read_bytes()).hexdigest()}
def build(name):return run(name,[str(SDK),'build',str(PROJECT),'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'])
with args.lock.open('w') as lock:
 fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
 if subprocess.run(['pgrep','-x','dotnet'],stdout=subprocess.DEVNULL).returncode==0:raise SystemExit('Existing dotnet process; stop')
 (C/'.sdk-owner').write_text('gs-slot5-caller negative tests '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
 try:
  assert subprocess.check_output([str(SDK),'--version'],env=env,text=True).strip()=='8.0.425'
  code,restorelog=run('offline-restore',[str(SDK),'restore',str(PROJECT),'--configfile',str(C/'offline.NuGet.Config'),'--disable-parallel','-p:NuGetAudit=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'])
  assert code==0,restorelog
  for name,mutation in mutants:
   for path,src in original.items():path.write_text(src)
   path,src=mutation();path.write_text(src)
   code,blog=build(name+'-build');assert code==0,(name,'mutant did not compile; not a killed test',blog)
   code,tlog=run(name+'-test',[str(SDK),str(DLL)])
   assert code!=0,(name,'SURVIVED')
   rows.append({'mutation':name,'result':'KILLED','build_exit':0,'test_exit':code,'logs':[blog,tlog]})
   print('KILLED',name,flush=True)
  for path,src in original.items():path.write_text(src)
  code,blog=build('restored-build');assert code==0
  code,tlog=run('restored-final-test',[str(SDK),str(DLL)]);assert code==0
  for filename in ['fixtures.jsonl','linked_fixtures.jsonl']:
   for operation in ['missing','empty']:
    tmp=C/'negative-fixture-view';tmp.mkdir(exist_ok=True)
    for child in tmp.iterdir():child.unlink()
    for other in ['fixtures.jsonl','linked_fixtures.jsonl']:
     if other!=filename:(tmp/other).symlink_to(F/other)
    if operation=='empty':(tmp/filename).write_text('')
    code,log=run(operation+'-'+filename,[str(SDK),str(DLL)],{'SLOT5_ORACLE_DIRECTORY':str(tmp)})
    assert code!=0,(filename,operation,'empty/missing fixture incorrectly passed')
    rows.append({'mutation':operation+'-'+filename,'result':'KILLED','test_exit':code,'logs':[log]})
  (C/'logs/negative-test-results.json').write_text(json.dumps({'result':'PASS','production_mutations':len(mutants),'fixture_integrity_negative_cases':4,'mutations':rows,'restored_logs':[blog,tlog]},indent=2)+'\n')
 finally:
  for path,src in original.items():path.write_text(src)
  (C/'.sdk-owner').write_text('released by gs-slot5 negative tests '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
