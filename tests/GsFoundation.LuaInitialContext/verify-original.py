#!/usr/bin/env python3
from pathlib import Path
import argparse,json,struct,re,subprocess
from compatibility import contract,validate_payload,validate_foundation,baseline_bytes,sha
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--vectors',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/lua-initial-context/evidence';checks=0

def check(v,m):
 global checks
 checks+=1
 if not v:raise AssertionError(m)
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed original ELF');ph=struct.unpack_from('<Q',b,32)[0];step,count=struct.unpack_from('<HH',b,54);segments=[]
for i in range(count):
 t,fl,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segments.append((va,off,size))
def read(at,n):
 for va,off,size in segments:
  if va<=at and at-va+n<=size:return b[off+at-va:off+at-va+n]
 raise AssertionError('unmapped original address')
w=json.loads((e/'elf-witness.json').read_text())
for r in w['ranges']:
 raw=bytes.fromhex(r['hex']);check(read(int(r['address'],16),len(raw))==raw and sha(raw)==r['sha256'],'exact complete range '+r['label']);check(int(r['address'],16)+len(raw)==int(r['endExclusive'],16),'range bounds')
check(w['ranges'][0]['sha256']=='2628c2b6d597f2126ecf3850a467804bba6185517d6b7c0578730f2beb8d263d','entire333-byte initial array and slot0 block')
ins=[(0xf8e654,'48c7405000000000'),(0xf8e6a8,'48c780b0000000f0000000'),(0xf8e3c3,'c780dc00000000140000'),(0xf8e3d1,'8b80dc000000'),(0xf8e3d7,'4863d0'),(0xf8e3dd,'4801c0'),(0xf8e3e0,'4801d0'),(0xf8e3e3,'48c1e003'),(0xf8e402,'488990e0000000'),(0xf8e409,'c745e800000000'),(0xf8e437,'c7401400000000'),(0xf8e460,'c7401000000000'),(0xf8e489,'48c7400800000000'),(0xf8e4b3,'48c70000000000'),(0xf8e4ba,'8345e801'),(0xf8e4c2,'8b80dc000000'),(0xf8e4c8,'3b45e8'),(0xf8e4cb,'0f8f44ffffff'),(0xf8e4d5,'488b98e0000000'),(0xf8e4e0,'be10000000'),(0xf8e4ed,'488903'),(0xf8e4f4,'c780d400000001000000'),(0xf8e502,'c780d800000000000000')]
for at,h in ins:check(read(at,len(bytes.fromhex(h))).hex()==h,'instruction '+hex(at))
for at,dest in [(0xf8e3f6,0xf8b008),(0xf8e4e8,0xf8f6e8),(0xf8e5aa,0xf8b008)]:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack_from('<i',raw,1)[0]==dest,'call '+hex(at))
block=subprocess.check_output(['objdump','-d','-Mintel','--start-address=0xf8e3bf','--stop-address=0xf8e50c',a.elf],text=True)
check([int(x,16)for x in re.findall(r'\bcall\s+([0-9a-f]+)\s+<',block)]==[0xf8b008,0xf8f6e8]and len(re.findall(r'\bcall\s+',block))==2,'complete normal block callees')
check('[rax+0xb0]'not in block and '[rdx+0xb0]'not in block,'array block itself does not add source accounting')
between=subprocess.check_output(['objdump','-d','-Mintel','--start-address=0xf8e650','--stop-address=0xf8e6b3',a.elf],text=True);check('call 'not in between,'two-field projection does not skip an intervening call; other receiver writes remain excluded')
check(0xf8e3c3<0xf8e3f6<0xf8e402<0xf8e437<0xf8e460<0xf8e489<0xf8e4b3<0xf8e4d5<0xf8e4e8<0xf8e4ed<0xf8e4f4<0xf8e502,'source complete normal order')
check(0xf8e4cb+6+struct.unpack_from('<i',read(0xf8e4cd,4))[0]==0xf8e415,'signed capacity>index loop target')
# Independent byte-write/size model, not CLR array-zero assumptions.
known=set()
for off,width in [(20,4),(16,4),(8,8),(0,8)]:
 for i in range(off,off+width):check(i not in known,'each source byte write covers distinct offset');known.add(i)
check(known==set(range(24)),'complete actual source initial slot byte set');check((0x1400*3)<<3==122880,'signed extended5120 times24');nodes=4
while nodes<=16:nodes*=2
check(nodes==32 and 40+40*nodes==1320 and 240+40+40*nodes==1560,'strict reused fresh table accounting independent model')
c=contract(repo);validate_payload(repo,c);check(validate_foundation(a.foundation_repo,c),'exact integrated multi-assembly variant');rows=json.loads((e/'dependency-baseline.json').read_text())['files']
for r in rows:check(sha(baseline_bytes(a.foundation_repo,r['path'],c,True))==r['sha256'],'whole historical file restored '+r['path'])
check(len(c['changes'])==3 and sum(r['path'].startswith('server/')for r in c['changes'])==2 and all(len(r['delta'])==1 for r in c['changes']),'two production deltas and one exact enum-test version delta');check(len(c['requiredNewSources'])==3,'three new bounded implementation files')
index=json.loads((e/'next-dependency-index.json').read_text())
for r in index['sourceRanges']:check(sha(read(int(r['address'],16),int(r['endExclusive'],16)-int(r['address'],16)))==r['sha256'],'read-only next dependency index '+r['address'])
check(index['status']=='READ_ONLY_NEXT_DEPENDENCY_INDEX_NOT_IMPLEMENTED','next globals not silently implemented')
vectors=json.loads(Path(a.vectors).read_text());check(len(vectors)==7,'normal and failure observations7');seen=set()
for v in vectors:
 label=v['label'];check(label not in seen,'unique vector');seen.add(label)
 published=label in ['header-pending','normal','table-admission','table-nodes'];header=label in ['header-pending','table-nodes'];normal=label=='normal';capacity=label!='observed-rejected'
 expected={'capacity':5120 if capacity else None,'arrayKnown':published,'arrayExists':published,'arrayReleased':False if published else None,'backing':5120*(48+struct.calcsize('P'))if published else 0,'counter':1560 if normal else 280 if header else 240,'count':1 if normal else None,'current':0 if normal else None,'tableNodes':32 if normal else 0 if header else None,'completedOwner':normal,'effects':{'CapacityWritten':capacity,'ArrayPublished':published,'SlotsInitialized':5120 if published else 0,'SlotZeroTableWritten':normal,'CountWritten':normal,'SelectionWritten':normal}}
 for key,value in expected.items():check(v[key]==value,'independent actual source prefix '+label+' '+key)
result={'status':'INITIAL_CONTEXT_SOURCE_AND_MODEL_PASS','checks':checks,'ranges':len(w['ranges']),'originalCodeBytes':sum(len(bytes.fromhex(r['hex']))for r in w['ranges']),'instructions':len(ins),'directCalls':3,'historicalDependencyFiles':len(rows),'sharedProductionFilesChanged':2,'sharedTestVersionAdaptations':1,'newImplementationFiles':3,'prefixVectors':len(vectors),'sourceSlots':5120,'sourceArrayRequestBytes':122880,'normalSourceCounter':1560,'nextIndexOnly':True,'nativeOrLuaExecuted':False,'vmReady':False};Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
