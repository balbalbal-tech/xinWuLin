#!/usr/bin/env python3
"""Read-only ELF and local-disassembly verification; derived pure-Python branch tests.
Does not load/execute GS or send network traffic.
"""
import argparse,hashlib,json,pathlib,re,struct
ROOT=pathlib.Path(__file__).resolve().parent
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('--elf',type=pathlib.Path,required=True,help='Path to the original, matching unpacked ELF; read only, never executed.')
parser.add_argument('--write-evidence',action='store_true',help='Explicitly rewrite EVIDENCE.json beside this verifier after all checks pass.')
args=parser.parse_args()
ELF=args.elf
SHA='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
b=ELF.read_bytes()
assert hashlib.sha256(b).hexdigest()==SHA
assert b[:6]==b'\x7fELF\x02\x01'
phoff=struct.unpack_from('<Q',b,32)[0]; ents,num=struct.unpack_from('<HH',b,54)
segs=[]
for i in range(num):
 typ,flags,off,va,pa,fsz,msz,al=struct.unpack_from('<IIQQQQQQ',b,phoff+ents*i)
 if typ==1:segs.append((va,va+fsz,off))
def read(va,n):
 for lo,hi,off in segs:
  if lo<=va and va+n<=hi:return b[off+va-lo:off+va-lo+n]
 raise ValueError(f'VA not file-backed: {va:#x}+{n}')
def u32(a,n=1):return list(struct.unpack('<'+'I'*n,read(a,4*n)))
def u64(a,n=1):return list(struct.unpack('<'+'Q'*n,read(a,8*n)))
rows={}; manifest=[]
for p in sorted((ROOT/'evidence').glob('*.asm')):
 chunks=[]
 for line in p.read_text().splitlines():
  f=line.split('\t')
  if len(f)<2 or not re.fullmatch(r'\s*[0-9a-f]+:',f[0]):continue
  raw=f[1].strip()
  if not re.fullmatch(r'(?:[0-9a-f]{2}\s*)+',raw):continue
  va=int(f[0].strip()[:-1],16);data=bytes.fromhex(raw)
  assert read(va,len(data))==data,(p.name,hex(va))
  chunks.append((va,data));rows[va]=line
 assert chunks,p
 payload=b''.join(x[1] for x in chunks)
 manifest.append({'file':str(p.relative_to(ROOT)),'first_va':hex(chunks[0][0]),'last_byte_exclusive':hex(chunks[-1][0]+len(chunks[-1][1])),'verified_bytes':len(payload),'source_bytes_sha256':hashlib.sha256(payload).hexdigest(),'asm_sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
slot_got=[0x1e8e0e0,0x1e8db90,0x1e89d50,0x1e8b0a8,0x1e8dc50,0x1e8c458,0x1e8e058,0x1e89770,0x1e895d0,0x1e8dc98]
slots=[0x5318ce,0x52fc68,0x52ff94,0x5302f8,0x5305e0,0x530a04,0x530fb6,0x53159a,0x5317c6,0x5317d4]
# Imported/exported local GOT slots are resolved by ELF dynamic relocations.
shoff=struct.unpack_from('<Q',b,40)[0]; shents,shnum,shstr=struct.unpack_from('<HHH',b,58)
sections=[struct.unpack_from('<IIQQQQIIQQ',b,shoff+i*shents) for i in range(shnum)]
reloc={}
for sec in sections:
 if sec[1]!=4:continue # SHT_RELA
 symtab=sections[sec[6]]
 for off in range(sec[4],sec[4]+sec[5],sec[9]):
  target,info,addend=struct.unpack_from('<QQq',b,off);kind=info&0xffffffff;idx=info>>32
  if kind in (1,6,7):
   symbol=struct.unpack_from('<IBBHQQ',b,symtab[4]+idx*symtab[9]);reloc[target]=symbol[4]+(addend if kind==1 else 0)
  elif kind==8:reloc[target]=addend
assert [reloc.get(a,u64(a)[0]) for a in slot_got]==slots
broadcast=[30,31,44,32,33,34,35,80,60,84,85,69,82,100,102,103,128,129]
assert u32(0x1e95560,18)==broadcast
assert u32(0x1e955b4,3)==[0x191,0x72,10]
assert u64(0x1c225c0+5*16,4)==[0x5bf086,0,0x5bf1e6,0]
cmds=[0x1387714+x for x in struct.unpack('<31i',read(0x1387714,31*4))]
assert cmds[8:10]==[0x5ae673,0x5ae705]
# These predicates are instruction-byte verified above; test branch operands too.
witnesses={0x52f76e:'js',0x52f880:'call',0x52f8a3:'0x9',0x52f8de:'0x1',0x52f91d:'64c262',0x52f952:'0x1bc',0x5332b9:'0x3',0x5332bc:'jle',0x5332ca:'QWORD PTR',0x53330e:'0xffff00000000',0x533389:'0xffff0000',0x5333bf:'0xffff',0x5bf877:'648bae',0x5bf8a9:'64f77a',0x5bf938:'64844a',0x5bfbd9:'6401f0',0x5bfc86:'64844a',0x453e2b:'48643c',0x67b826:'0x1c'}
for va,s in witnesses.items():assert s in rows[va],(hex(va),s,rows.get(va))
# Normal pending count domain 0..5, faithful stricter guards from the helpers.
def accept(n,width):return n<=4 and (width==1 or 5-n>width)
assert [[n for n in range(6) if accept(n,w)] for w in (1,2,3)]==[[0,1,2,3,4],[0,1,2],[0,1]]
def emit(v,types):
 if len(types)==3:return [(types[0],(v&0x0000ffff00000000)>>32),(types[1],(v&0xffff0000)>>16),(types[2],v&0xffff)]
 if len(types)==2:return [(types[0],(v&0xffff0000)>>16),(types[1],v&0xffff)]
 return [(types[0],v&0xffff)]
def check(cache,values,types):
 queue=[];new=cache.copy()
 for k in values:
  if values[k]!=new[k]:
   if not accept(len(queue),len(types[k])):break
   new[k]=values[k];queue+=emit(values[k],types[k])
 return new,queue
cache={'q':0,'hp':100};types={'q':[0xa,0xe,0xf],'hp':[0x12,0x13]}
cache,q=check(cache,{'q':1,'hp':90},types)
assert len(q)==3 and cache=={'q':1,'hp':100}
cache,q=check(cache,{'q':1,'hp':80},types)
assert q==[(0x12,0),(0x13,80)] and cache['hp']==80 # intermediate90 coalesced
_,q=check(cache,{'q':1,'hp':80},types);assert not q
v=0xabcd123456789abc
assert emit(v,[0xa,0xe,0xf])==[(0xa,0x1234),(0xe,0x5678),(0xf,0x9abc)]
assert emit(v,[0xa,0xe,0xf])==emit(v^0xffff000000000000,[0xa,0xe,0xf])
cache,q=check({'q':0x123456789abc},{'q':v},{'q':[0xa,0xe,0xf]});assert cache['q']==v and len(q)==3
for n in list(range(1,6))+[18]:
 packet=bytes([0x34])+struct.pack('<II',8+4*n,0x11223344)+b''.join(struct.pack('<HH',i,0x8000+i) for i in range(n))
 assert len(packet)==9+4*n and struct.unpack_from('<I',packet,1)[0]==len(packet)-1
assert [(s+1)%10==1 for s in range(10)]==[True]+[False]*9
# Simulated guard: missing link/NPC does not advance; no send-outcome rollback exists in recovered branch.
def advance(s,link,npc):return s if link<0 or not npc else (s+1)%10
assert advance(9,-1,True)==9 and advance(9,0,False)==9 and advance(9,0,True)==0
summary={'source_sha256':SHA,'asm_files_verified':len(manifest),'asm_bytes_verified':sum(x['verified_bytes'] for x in manifest),'slot_functions':[hex(x) for x in slots],'broadcast_types_hex':[hex(x) for x in broadcast],'command_8_9_targets':[hex(x) for x in cmds[8:10]],'state_5_6_targets':['0x5bf086','0x5bf1e6'],'branch_witnesses_verified':len(witnesses),'derived_model_tests':'PASS; not GS execution','ranges':manifest}
if args.write_evidence:
 (ROOT/'EVIDENCE.json').write_text(json.dumps(summary,indent=2)+'\n')
else:
 assert json.loads((ROOT/'EVIDENCE.json').read_text())==summary,'EVIDENCE.json does not match verified inputs'
print(json.dumps({k:v for k,v in summary.items() if k!='ranges'},indent=2))
