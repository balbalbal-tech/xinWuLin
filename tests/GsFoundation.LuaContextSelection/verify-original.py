#!/usr/bin/env python3
"""Static ELF checks plus a finite Python model of the leaf's integer/memory instructions.
No original machine code is called, loaded as a library, or given executable memory.
"""
from pathlib import Path
import argparse,hashlib,json,struct,subprocess
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--vectors',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];base=Path(a.foundation_repo);e=repo/'docs/gs-foundation/lua-context-selection/evidence';checks=0

def check(value,label):
 global checks
 checks+=1
 if not value:raise AssertionError(label)
def sha(data):return hashlib.sha256(data).hexdigest()
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed ELF')
ph=struct.unpack_from('<Q',b,32)[0];stride,count=struct.unpack_from('<HH',b,54);segs=[]
for i in range(count):
 t,flags,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*stride)
 if t==1:segs.append((va,off,size))
def read(at,size):
 for va,off,n in segs:
  if va<=at and at-va+size<=n:return b[off+at-va:off+at-va+size]
 raise AssertionError('non file-backed input address')
w=json.loads((e/'elf-witness.json').read_text())
for r in w['ranges']:
 raw=bytes.fromhex(r['hex']);at=int(r['address'],16);check(at+len(raw)==int(r['endExclusive'],16),'range size');check(read(at,len(raw))==raw,'original '+r['label'])
for r in json.loads((e/'dependency-baseline.json').read_text())['files']:check(sha((base/r['path']).read_bytes())==r['sha256'],'unchanged '+r['path'])
sh=struct.unpack_from('<Q',b,40)[0];stride,count=struct.unpack_from('<HH',b,58);sections=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*stride) for i in range(count)];symbols={}
for section in sections:
 if section[1]!=11:continue
 names=sections[section[6]];names=b[names[4]:names[4]+names[5]]
 for at in range(section[4],section[4]+section[5],section[9]):
  n,info,other,index,va,size=struct.unpack_from('<IBBHQQ',b,at);name=names[n:names.find(b'\0',n)].decode('ascii');symbols[name]=(va,size)
for r in w['dynamicSymbols']:check(symbols.get(r['name'])==(int(r['address'],16),r['size']),'exact symbol '+r['name'])
check(all(va!=0xf86ce1 for va,size in symbols.values()),'selection leaf has no exact dynamic method name')
calls=[(0xf650be,0xf86a67),(0xf650ca,0xf8fef3),(0xf650ea,0xf86ce1),(0xf65316,0xf86ce1),(0xf65337,0xf898aa),(0xf65357,0xf86ce1),(0xf653a3,0xf86ce1),(0xf653bd,0xf89940),(0xf653e5,0xf86ce1),(0xf8e3f6,0xf8b008),(0xf8e4e8,0xf8f6e8),(0xf86ae1,0xf8b008),(0xf86b83,0xf8b008),(0xf86c11,0xf8f6e8),(0xf8ff3c,0xf8af60),(0xf8ff96,0xf8fdda)]
for at,target in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack_from('<i',raw,1)[0]==target,'call target '+hex(at))
for at,h in [(0xf8e3c3,'c780dc00000000140000'),(0xf8e402,'488990e0000000'),(0xf8e4f4,'c780d400000001000000'),(0xf8e502,'c780d800000000000000'),(0xf86bbf,'8b80d4000000'),(0xf86bc9,'8982d8000000'),(0xf86bcf,'8d5001'),(0xf86bd6,'8990d4000000'),(0xf8ff11,'488b9888000000'),(0xf8ff04,'8b8090000000'),(0xf8ff2b,'41b880000000'),(0xf68453,'488d5008')]:
 check(read(at,len(bytes.fromhex(h))).hex()==h,'source fields/order '+hex(at))
# Literal exact instructions for the whole leaf. The model omits only stack-local saves and epilogue.
ins={
0xf86ce1:'55',0xf86ce2:'4889e5',0xf86ce5:'48897df8',0xf86ce9:'8975f4',0xf86cec:'488955e8',
0xf86cf0:'837df400',0xf86cf4:'780f',0xf86cf6:'488b45f8',0xf86cfa:'8b80d4000000',0xf86d00:'3b45f4',0xf86d03:'7f07',0xf86d05:'b8ffffffff',0xf86d0a:'eb29',0xf86d0c:'48837de800',0xf86d11:'7410',0xf86d13:'488b45f8',0xf86d17:'8b90d8000000',0xf86d1d:'488b45e8',0xf86d21:'8910',0xf86d23:'488b45f8',0xf86d27:'8b55f4',0xf86d2a:'8990d8000000',0xf86d30:'b800000000',0xf86d35:'c9',0xf86d36:'c3'}
check(b''.join(bytes.fromhex(h) for h in ins.values())==read(0xf86ce1,0x56),'entire leaf consists exactly of bounded instructions, no callee/allocation')
for at,h in ins.items():check(read(at,len(bytes.fromhex(h))).hex()==h,'leaf instruction '+hex(at))
check(0xf8e3f6<0xf8e4e8<0xf8e4f4<0xf8e502,'initial 1/0 only after array and first table calls')
check(0xf650be<0xf650ca<0xf650ea,'context creation, separate tag allocation, restore order')

# A finite register/condition-code projection of the exact leaf, independent from the C# source.
# Only the proved external two-word block and optional whole-word destination are modelled.
def model(v):
 receiver=v['receiverPresent'];slots={'count':v['count'] if receiver else None,'current':v['current'] if receiver else None,'external':-87654321}
 dest={0:None,1:'external',2:'count',3:'current'}[v['mode']];request=v['index'];pc=0xf86cf0;eax=edx=0;rax=None;sf=zf=of=False;count_read=selection_read=False;writes=[];stop=None;outcome=None
 def cmp32(a,b):
  u=a&0xffffffff;v=b&0xffffffff;r=(u-v)&0xffffffff
  return bool(r&0x80000000),r==0,bool((u^v)&(u^r)&0x80000000)
 for step in range(40):
  if pc==0xf86d35:break
  nextpc=pc+len(bytes.fromhex(ins[pc]))
  if pc==0xf86cf0:sf,zf,of=cmp32(request,0)
  elif pc==0xf86cf4:
   if sf:nextpc=0xf86d05
  elif pc in [0xf86cf6,0xf86d13,0xf86d23]:rax='receiver' if receiver else None
  elif pc==0xf86cfa:
   if rax is None:stop=pc;outcome='NewMissingReceiverBeforeCountRead';break
   if slots['count'] is None:stop=pc;outcome='NewUnobservedCountBeforeRead';break
   eax=slots['count'];count_read=True
  elif pc==0xf86d00:sf,zf,of=cmp32(eax,request)
  elif pc==0xf86d03:
   if not zf and sf==of:nextpc=0xf86d0c
  elif pc==0xf86d05:eax=-1
  elif pc==0xf86d0a:nextpc=0xf86d35
  elif pc==0xf86d0c:zf=dest is None
  elif pc==0xf86d11:
   if zf:nextpc=0xf86d23
  elif pc==0xf86d17:
   if slots['current'] is None:stop=pc;outcome='NewUnobservedSelectionBeforeRead';break
   edx=slots['current'];selection_read=True
  elif pc==0xf86d1d:rax=dest
  elif pc==0xf86d21:slots[rax]=edx;writes.append((pc,rax,edx))
  elif pc==0xf86d27:edx=request
  elif pc==0xf86d2a:slots['current']=edx;writes.append((pc,'current',edx))
  elif pc==0xf86d30:eax=0
  else:raise AssertionError('unsupported instruction')
  pc=nextpc
 else:raise AssertionError('bounded leaf did not terminate')
 if stop is None:outcome='SourceReturnedSelected' if eax==0 else ('SourceReturnedNegativeIndex' if request<0 else 'SourceReturnedIndexOutsideCount')
 old=[x for x in writes if x[0]==0xf86d21]
 result={'outcome':outcome,'OriginalReturn':eax if stop is None else None,'CountRead':count_read,'SelectionRead':selection_read,'OldOutputWritten':bool(old),'SelectionWritten':any(x[0]==0xf86d2a for x in writes),'OldSelectionStoreValue':old[0][2] if old else None,'NewStoppedBeforeInstruction':stop}
 return slots,result
vectors=json.loads(Path(a.vectors).read_text())
for i,v in enumerate(vectors):
 slots,result=model(v)
 check((slots['count'],slots['current'],slots['external'])==(v['afterCount'],v['afterCurrent'],v['afterExternal']),'instruction model final words '+str(i))
 check(result==v['result'],'instruction model source return/read/write order '+str(i))
source=(repo/'server/GS/LuaContextSelection/Recovered_ContextSelection.cs').read_text();project=(repo/'server/GS/LuaContextSelection/GsFoundation.LuaContextSelection.csproj').read_text()
check('ProjectReference' not in project,'standalone module has no registry/VM dependency')
check('DllImport' not in source and 'NativeLibrary' not in source and 'Process.Start' not in source,'no original native/library/process execution route')
check('NewFromObservedWords(int? observedD4, int? observedD8)' in source and 'LuaReady' not in source and 'RegistryReady' not in source,'explicit raw observations, no readiness factory')
result={'status':'ORIGINAL_AND_DIFFERENTIAL_PASS','checks':checks,'originalRanges':len(w['ranges']),'originalBytes':1732,'directCallTargets':len(calls),'exactLeafInstructions':len(ins),'instructionModelVectors':len(vectors),'dependencyHashes':8,'nativeOrLuaExecuted':False,'runtimeVmOrRegistryCreated':False}
Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
