#!/usr/bin/env python3
"""Independent source-mathematical oracle. Never imports candidate code or executes GS.
Source: frozen original-ELF helper contract and exact static machine-store evidence.
"""
import gzip, hashlib, json, pathlib, struct, re
ROOT=pathlib.Path(__file__).resolve().parent
W=ROOT.parent
SOURCE=W/'gs-attribute-helper-closure-20261013/helpers'
ELF=W/'gs-sync-static-20261013/SO2GameSvrD.unpacked.elf'
THREE=W/'gs-attribute-core-candidate-20261013/overlay/docs/gs-attribute-packet-core-20261013/evidence/53326c.asm'
contract=json.loads((SOURCE/'CONTRACT.json').read_text())
# Deliberately transcribed source rows: selector/cache byte offset/width/special high type.
ROWS={
 '531ff6':[(0x0f,0xa8,8,0x0e),(0x13,0xb0,4,0x12),(0x17,0xb4,4,0x16),(0x1a,0xb8,4,None),(0x1b,0xbc,0,None),(0x40,0xbe,2,None),(0x41,0xc0,2,None)],
 '532334':[(0x11,0xc4,4,0x10),(0x15,0xc8,4,0x14),(0x18,0xcc,4,None),(0x19,0xd0,4,None),(0x25,0xd4,4,0x24),(0x27,0xd8,4,0x26),(0x29,0xdc,4,0x28),(0x2b,0xe0,4,0x2a)],
 '53284a':[(s,0xe4+2*i,2,None) for i,s in enumerate([0x2f,0x30,0x31,0x32,0x33,0x39,0x3a,0x3b])],
 '5329b2':[(s,0xf4+2*i,2,None) for i,s in enumerate([0x34,0x35,0x36,0x37,0x38,0x3d,0x3e,0x3f,0x4f])],
 '532b2e':[(0x42,0x106,2,None),(0x43,0x108,2,None),(0x44,0x10c,4,None),(0x47,0x114,4,0x46),(0x48,0x110,2,None),(0x4a,0x118,2,None),(0x4b,0x11a,2,None),(0x4d,0x11c,2,None),(0x4e,0x11e,2,None),(0x82,0x120,2,None),(0x83,0x122,2,None),(0x84,0x124,2,None),(0x85,0x126,2,None),(0x86,0x12c,2,None),(0x87,0x12e,2,None),(0x88,0x130,2,None),(0x89,0x128,2,None),(0x8a,0x12a,2,None)],
 '532e00':[(0x1c,0x134,4,0x1d),(0x59,0x138,2,None),(0x5a,0x13a,2,None),(0x5b,0x13c,2,None),(0x5c,0x13e,2,None),(0x60,0x140,4,0x5f),(0x61,0x144,2,None),(0x69,0x146,2,None),(0x70,0x148,4,None)],
}
MAP={h:{r[0]:r for r in rs} for h,rs in ROWS.items()}
assert sum(map(len,ROWS.values()))==59
# Reconcile the independently transcribed compact rows with the older frozen source proof.
for h in contract['switch_helpers']:
 key=h['function'][2:]
 assert set(MAP[key])=={int(c['selector'],16) for c in h['cases']}
 for c in h['cases']:
  sel,off,width,high=MAP[key][int(c['selector'],16)]
  cw=c['cache_writes']; assert int(cw[0]['offset'],16)==off
  assert ([int(x['width_bits'])//8 for x in cw]==([1,1] if width==0 else [width]))
  assert [int(p['type'],16) for p in c['pairs']]==([sel] if high is None else [high,sel])
  assert c['accept_normal_counts']==(list(range(5)) if high is None else [0,1,2])

def hsh(b): return hashlib.sha256(b).hexdigest()
# Verify all source machine bytes directly against pinned original ELF; no CPU execution.
b=ELF.read_bytes(); assert hsh(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
ph=struct.unpack_from('<Q',b,32)[0]; es,nn=struct.unpack_from('<HH',b,54)
segments=[struct.unpack_from('<IIQQQQQQ',b,ph+i*es) for i in range(nn)]
def read(v,n):
 for typ,fl,off,va,pa,sz,ms,al in segments:
  if typ==1 and va<=v and v+n<=va+sz: return b[off+v-va:off+v-va+n]
 raise ValueError(hex(v))
inputs=[SOURCE/'CONTRACT.json',SOURCE/'EVIDENCE.json']+[SOURCE/'asm'/f'{h}.asm' for h in ROWS]+[THREE,W/'gs-checker-composition-readiness-20261013/REPORT.md']
verified=[]
for p in inputs:
 if p.suffix!='.asm': continue
 chunks=[]
 for line in p.read_text().splitlines():
  m=re.match(r'\s*([0-9a-f]+):\s*\t([0-9a-f ]+)\s*(?:\t.*)?$',line)
  if not m: continue
  va=int(m[1],16); raw=bytes.fromhex(m[2]); assert raw and read(va,len(raw))==raw,(p,hex(va))
  chunks.append((va,raw))
 assert chunks
 for (va,x),(nv,y) in zip(chunks,chunks[1:]): assert va+len(x)==nv,(p,hex(va),hex(nv))
 verified.append({'path':str(p.relative_to(W)),'lines':len(chunks),'bytes':sum(len(v) for _,v in chunks),'start':hex(chunks[0][0]),'endExclusive':hex(chunks[-1][0]+len(chunks[-1][1]))})
# Original source 53326c witnesses, including strict capacity, cache then three BYTE stores.
three=THREE.read_text()
for address,instruction in [('5332b9','cmp    eax,0x3'),('5332bc','jle'),('5332ca','mov    QWORD PTR [rax+0xa8],rdx'),('5332f0','0xa'),('533346','mov    BYTE PTR [rax+0x1bc],dl'),('53336b','0xe'),('5333b9','mov    BYTE PTR [rax+0x1bc],dl'),('53342f','mov    BYTE PTR [rax+0x1bc],dl')]:
 assert any(address+':' in line and instruction in line for line in three.splitlines()),(address,instruction)

COUNTOFF=0x1bc; PAIRBASE=0x1a8
# Each expected store is one source logical BYTE/WORD/DWORD/QWORD commit. These are
# specifications, never claimed to be observed production traces.
def step(state, helper, selector, value):
 c=state[COUNTOFF]; assert c in range(6)
 stores=[]
 def wr(off,n,v):
  bb=(v&((1<<(8*n))-1)).to_bytes(n,'little'); state[off:off+n]=bb
  stores.append({'offset':off,'width':n,'hex':bb.hex()})
 def pair(typ,v):
  c=state[COUNTOFF]
  wr(PAIRBASE+4*c,2,typ); wr(PAIRBASE+4*c+2,2,v); wr(COUNTOFF,1,c+1)
 accepted=False
 if helper=='53326c':
  if selector==0x0f and c<=1:
   accepted=True; wr(0xa8,8,value)
   for t,shift in [(0x0a,32),(0x0e,16),(0x0f,0)]: pair(t,value>>shift)
 elif selector in MAP[helper]:
  sel,off,width,high=MAP[helper][selector]; value&=0xffffffff
  if c<5 and (high is None or 5-c>2):
   accepted=True
   if high is not None: pair(high,value>>16)
   if width==0: wr(off,1,value>>8); wr(off+1,1,value)
   elif width==8: wr(off,8,value if value<0x80000000 else value-(1<<32))
   else: wr(off,width,value)
   pair(sel,value)
 return {'returned':int(accepted),'afterHex':state.hex(),'stores':stores}

def sentinel(seed,count):
 # Every ordinary byte nonzero; two distinct full-view patterns. Count is exact.
 a=bytearray(((i*73+(i//7)*19+seed*101)%255)+1 for i in range(448)); a[COUNTOFF]=count
 assert all(a[i]!=0 for i in range(448) if i!=COUNTOFF)
 return a

def call(h,s,v): return {'helper':h,'selector':s,'valueHex':f'{v:016x}'}
values=[0,1,0xff,0x100,0x7fff,0x8000,0xffff,0x10000,0x7fffffff,0x80000000,0x89abcdef,0xffffffff]
values64=values+[0x0001000000000000,0x0123456789abcdef,0x8000000000000000,0xffff000000000000,0xffffffffffffffff]
rows=[]
def add(id,initial,calls,kind):
 a=bytearray(initial); expected=[step(a,c['helper'],c['selector'],int(c['valueHex'],16)) for c in calls]
 rows.append({'id':id,'kind':kind,'initialHex':initial.hex(),'calls':calls,'expected':expected})
for h,rs in ROWS.items():
 for sel,_,_,_ in rs:
  for count in range(6):
   for vi,v in enumerate(values):
    for seed in [1,2]: add(f'valid-{h}-{sel:x}-{count}-{vi}-{seed}',sentinel(seed,count),[call(h,sel,v)],'all_valid_selectors')
 for sel in [s for s in range(256) if s not in MAP[h]]+[-2147483648,-1,2147483647]+[0x10000+s for s in MAP[h]]:
  for count in range(6): add(f'unknown-{h}-{sel}-{count}',sentinel(3,count),[call(h,sel,0x89abcdef)],'unknown_full32_selector')
for count in range(6):
 for vi,v in enumerate(values64):
  for seed in [1,2]: add(f'three-valid-{count}-{vi}-{seed}',sentinel(seed,count),[call('53326c',15,v)],'three_pair')
 for sel in [s for s in range(256) if s!=15]+[-2147483648,-1,2147483647,0x1000f]: add(f'three-unknown-{sel}-{count}',sentinel(3,count),[call('53326c',sel,0x0123456789abcdef)],'unknown_full32_selector')
# Repeating identical values must still append. All calls reuse one backing array.
for h,rs in ROWS.items():
 for sel,_,_,_ in rs:
  for count in range(6): add(f'repeat-{h}-{sel:x}-{count}',sentinel(4,count),[call(h,sel,0x89abcdef)]*7,'no_dedup_and_saturation')
for count in range(6): add(f'repeat-three-{count}',sentinel(4,count),[call('53326c',15,0x0123456789abcdef)]*3,'no_dedup_and_saturation')
# Mixed helper classes and explicit cache alias initial values preserve stale pair tails.
for count in range(6):
 for seq, calls in enumerate([
  [call('531ff6',0x1b,0x89abcdef),call('532e00',0x1c,0xffffffff),call('532b2e',0x47,0x12345678),call('532334',0x19,0x80000000)],
  [call('53326c',0xf,0x0123456789abcdef),call('531ff6',0x0f,0x80000000),call('53284a',0x3b,0xabcd),call('5329b2',0x4f,0x1111)],
  [call('531ff6',0xf,0x80000000),call('53326c',0xf,0xffff000000000000),call('531ff6',0xf,0x7fffffff)],
 ]): add(f'mixed-{seq}-{count}',sentinel(5,count),calls,'mixed_same_backing')
# Exercise every original write-set with an initially equal cache and equal target pair:
# same-value stores may be invisible in final bytes; order proof is separate static IL.
for h,rs in ROWS.items():
 for sel,_,_,_ in rs:
  a=sentinel(6,0); expected=step(a,h,sel,0x89abcdef); a[COUNTOFF]=0
  add(f'equal-cache-and-pair-{h}-{sel:x}',a,[call(h,sel,0x89abcdef)],'same_value_stores')
a=sentinel(6,0); step(a,'53326c',15,0x0123456789abcdef); a[COUNTOFF]=0
add('equal-cache-and-pair-three',a,[call('53326c',15,0x0123456789abcdef)],'same_value_stores')
raw=b''.join((json.dumps(r,separators=(',',':'))+'\n').encode() for r in rows)
z=gzip.compress(raw,compresslevel=9,mtime=0)
(ROOT/'oracle.jsonl.gz').write_bytes(z)
source={'scope':'Frozen source-derived mathematical oracle. No GS execution/emulation or candidate production was read before this freeze. Expected stores are static source contract, not observed actual trace.', 'mapping':ROWS,'three':{'selector':15,'cacheOffset':168,'cacheWidth':8,'pairTypes':[10,14,15],'pairShifts':[32,16,0],'acceptedCounts':[0,1]},'writeOrders':{'single':['cache','type','value','count_BYTE'],'double':['high_type','high_value','count_BYTE','cache','low_type','low_value','count_BYTE'],'three':['cache_QWORD','type_0a','value_bits32_47','count_BYTE','type_0e','value_bits16_31','count_BYTE','type_0f','value_bits0_15','count_BYTE']},'normalDomain':'exactly 448-byte borrowed view, count 0..5, serialized stable backing, no alias mutation/reentrancy; invalid count/length are NEW guards outside original safety equivalence', 'inputs':[{'path':str(p.relative_to(W)),'size':p.stat().st_size,'sha256':hsh(p.read_bytes())} for p in inputs],'elfSha256':hsh(b),'verifiedMachineBytes':verified}
(ROOT/'SOURCE_CONTRACT.json').write_text(json.dumps(source,indent=2)+'\n')
stats={'cases':len(rows),'calls':sum(len(r['calls']) for r in rows),'acceptedCalls':sum(e['returned'] for r in rows for e in r['expected']),'helperCounts':{h:sum(sum(c['helper']==h for c in r['calls']) for r in rows) for h in list(ROWS)+['53326c']},'scalarSelectors':59,'normalCounts':list(range(6)),'kinds':{k:sum(r['kind']==k for r in rows) for k in sorted({r['kind'] for r in rows})},'rawBytes':len(raw),'gzipBytes':len(z),'sha256Raw':hsh(raw),'sha256Gzip':hsh(z),'gzipMtime':0}
(ROOT/'ORACLE_STATS.json').write_text(json.dumps(stats,indent=2)+'\n')
print(json.dumps(stats,indent=2))
