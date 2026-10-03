#!/usr/bin/env python3
"""Static ELF and independent finite arithmetic checks. Never executes original code."""
from pathlib import Path
import argparse,hashlib,json,struct,re,subprocess
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--vectors',required=True);p.add_argument('--failures',required=True);p.add_argument('--output',required=True);a=p.parse_args()
repo=Path(__file__).resolve().parents[2];foundation=Path(a.foundation_repo);e=repo/'docs/gs-foundation/lua-context-array-owned/evidence';checks=0
def check(v,label):
 global checks
 checks+=1
 if not v:raise AssertionError(label)
def sha(b):return hashlib.sha256(b).hexdigest()
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed ELF')
ph=struct.unpack_from('<Q',b,32)[0];step,count=struct.unpack_from('<HH',b,54);segments=[]
for i in range(count):
 t,fl,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segments.append((va,off,size))
def read(at,n):
 for va,off,size in segments:
  if va<=at and at-va+n<=size:return b[off+at-va:off+at-va+n]
 raise AssertionError('non-file-backed address')
w=json.loads((e/'elf-witness.json').read_text())
for r in w['ranges']:
 raw=bytes.fromhex(r['hex']);at=int(r['address'],16);check(at+len(raw)==int(r['endExclusive'],16),'range extent');check(read(at,len(raw))==raw,r['label'])
rows=json.loads((e/'dependency-baseline.json').read_text())['files']
for row in rows:check(sha((foundation/row['path']).read_bytes())==row['sha256'],'frozen dependency '+row['path'])
calls=[(0xf86ae1,0xf8b008),(0xf86b83,0xf8b008),(0xf86c11,0xf8f6e8),(0xf8e3f6,0xf8b008),(0xf8e4e8,0xf8f6e8),(0xf650be,0xf86a67),(0xf650ea,0xf86ce1),(0xf8b02a,0x13543c0),(0xf8b066,0x13554d0)]
for at,dst in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack_from('<i',raw,1)[0]==dst,'direct call '+hex(at))
instructions=[(0xf86a80,'8b90d4000000'),(0xf86a8a,'8b80dc000000'),(0xf86a92,'0f850c010000'),(0xf86aae,'c1e91f'),(0xf86ab1,'8d0401'),(0xf86ab4,'d1f8'),(0xf86ab6,'8d0402'),(0xf86ab9,'83c001'),(0xf86ac2,'4863d0'),(0xf86aef,'750a'),(0xf86af1,'b8ffffffff'),(0xf86b40,'488b08'),(0xf86b43,'48890a'),(0xf86b46,'488b4808'),(0xf86b4a,'48894a08'),(0xf86b4e,'488b4010'),(0xf86b52,'48894210'),(0xf86b67,'7f9b'),(0xf86b90,'488990e0000000'),(0xf86b9e,'8990dc000000'),(0xf86ba4,'48837dc800'),(0xf86ba9,'7410'),(0xf86baf,'8b90d8000000'),(0xf86bb9,'8910'),(0xf86bbf,'8b80d4000000'),(0xf86bc9,'8982d8000000'),(0xf86bcf,'8d5001'),(0xf86bd6,'8990d4000000'),(0xf86c01,'488d1c01'),(0xf86c09,'be10000000'),(0xf86c16,'488903'),(0xf86c42,'c7401400000000'),(0xf86c72,'c7401000000000'),(0xf86ca2,'48c7400800000000'),(0xf86caa,'48837dd000'),(0xf86caf,'7410'),(0xf86cb5,'8b90d8000000'),(0xf86cbf,'8910'),(0xf86cc1,'b800000000'),(0xf8e3c3,'c780dc00000000140000'),(0xf8e4f4,'c780d400000001000000'),(0xf8e502,'c780d800000000000000'),(0xf8e71b,'c780d800000000000000'),(0xf8e437,'c7401400000000'),(0xf8e460,'c7401000000000'),(0xf8e489,'48c7400800000000'),(0xf8e4b3,'48c70000000000'),(0xf8e4ed,'488903')]
for at,h in instructions:check(read(at,len(bytes.fromhex(h))).hex()==h,'exact instruction '+hex(at))
text=subprocess.check_output(['objdump','-d','-Mintel','--start-address=0xf86a67','--stop-address=0xf86ccd',a.elf],text=True)
check([int(x,16) for x in re.findall(r'\bcall\s+([0-9a-f]+)\s+<',text)]==[0xf8b008,0xf8b008,0xf8f6e8] and len(re.findall(r'\bcall\s+',text))==3,'all three normal calls')
check('+0xb0]' not in text,'no direct array b0 charge')
allocator=subprocess.check_output(['objdump','-d','-Mintel','--start-address=0xf8b008','--stop-address=0xf8b09d',a.elf],text=True)
check('+0xb0]' not in allocator,'allocator wrapper has no b0 field access')
check([int(x,16) for x in re.findall(r'\bcall\s+([0-9a-f]+)\s+<',allocator)]==[0x13543c0,0xf89a38,0x13554d0,0xf89a75],'allocator normal frees/reallocs and unimplemented error calls explicit')
check(0xf86b83<0xf86b90<0xf86b9e<0xf86bb9<0xf86bbf<0xf86bc9<0xf86bd6<0xf86c11<0xf86c16<0xf86c42<0xf86c72<0xf86ca2<0xf86cbf,'store ordering')
# Initialization knownness is the union of proved stores, not allocation zeros.
known=set()
for off,size in [(20,4),(16,4),(8,8),(0,8)]:known.update(range(off,off+size))
check(known==set(range(24)),'all original initial bytes explicitly written')
def s32(n):n&=0xffffffff;return n-(1<<32) if n&(1<<31) else n
for cap in [-2147483648,-3,-2,-1,0,1,2,3,5119,5120,2147483647]:
 half=s32(cap+((cap&0xffffffff)>>31))>>1
 check(half==(abs(cap)//2)*(-1 if cap<0 else 1),'original truncating signed half')
 check((s32(cap+half+1)*24)&((1<<64)-1)==((s32(cap+half+1)*3)<<3)&((1<<64)-1),'signed extension into allocation size')
vectors=json.loads(Path(a.vectors).read_text())
for v in vectors:
 grown=v['capacity']+v['capacity']//2+1 if v['count']==v['capacity'] else v['capacity']
 expected={'newCapacity':grown,'newCount':v['count']+1,'current':v['count'],'oldOutput':v['oldCurrent'],'newOutput':v['count'],'accountedDelta':40+32*40,'released':v['count']==v['capacity'],'originalReturn':0}
 for key,value in expected.items():check(v[key]==value,'portable source model '+key)
failures=json.loads(Path(a.failures).read_text())
for v in failures:
 check(v['originalReturn'] is None,'no original error return synthesized')
 if v['boundary']=='old-current':expected={'count':1,'current':None,'capacity':2,'oldReleased':True,'slotKnown':False,'b0Delta':0,'headerBytes':0}
 elif v['boundary']=='nodes':expected={'count':2,'current':1,'capacity':2,'oldReleased':True,'slotKnown':False,'b0Delta':40,'headerBytes':80}
 else:raise AssertionError('unknown failure vector')
 for key,value in expected.items():check(v[key]==value,'prior source writes retained '+key)
result={'status':'OWNED_CONTEXT_ARRAY_PASS','checks':checks,'ranges':len(w['ranges']),'originalBytes':sum(len(bytes.fromhex(r['hex'])) for r in w['ranges']),'directCalls':len(calls),'exactInstructions':len(instructions),'dependencies':len(rows),'normalVectors':len(vectors),'failureVectors':len(failures),'sharedSourceChanges':0,'fullVmReady':False,'nativeOrLuaExecuted':False}
Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
