#!/usr/bin/env python3
from pathlib import Path
import argparse,base64,hashlib,json,struct,re,subprocess
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--vectors',required=True);p.add_argument('--probes',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/lua-string-hash/evidence';checks=0

def check(v,m):
 global checks
 checks+=1
 if not v:raise AssertionError(m)
def sha(b):return hashlib.sha256(b).hexdigest()
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed original ELF')
ph=struct.unpack_from('<Q',b,32)[0];step,count=struct.unpack_from('<HH',b,54);segments=[]
for i in range(count):
 t,fl,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segments.append((va,off,size))
def read(at,n):
 for va,off,size in segments:
  if va<=at and at-va+n<=size:return b[off+at-va:off+at-va+n]
 raise AssertionError('non-file-backed original address')
w=json.loads((e/'elf-witness.json').read_text())
for row in w['ranges']:
 raw=bytes.fromhex(row['hex']);at=int(row['address'],16);check(at+len(raw)==int(row['endExclusive'],16),'range length');check(read(at,len(raw))==raw and sha(raw)==row['sha256'],row['label'])
check(w['ranges'][0]['sha256']=='c65f2da89d51953f41ae930a083c0e539fe3cf701fd20ec2544ca8ae147196b6'and len(bytes.fromhex(w['ranges'][0]['hex']))==107,'complete fixed 107-byte hash')
ins=[(0xf8eadb,'488b45e0'),(0xf8eadf,'488945f0'),(0xf8eae7,'48c1e805'),(0xf8eaeb,'4883c801'),(0xf8eafc,'48c1e205'),(0xf8eb04,'48c1e802'),(0xf8eb08,'4801c2'),(0xf8eb0f,'0fb600'),(0xf8eb12,'0fb6c0'),(0xf8eb15,'488d0402'),(0xf8eb19,'483145f0'),(0xf8eb1d,'488345e801'),(0xf8eb26,'482945e0'),(0xf8eb2e,'483b45f8'),(0xf8eb32,'73c1'),(0xf8eb34,'488b45f0')]
for at,h in ins:check(read(at,len(bytes.fromhex(h))).hex()==h,'exact hash instruction '+hex(at))
for at,dest in [(0xf8ed84,0xf8eacf),(0xf8f07c,0x44b3d8),(0xf8f092,0xf8ed61)]:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack_from('<i',raw,1)[0]==dest,'actual caller '+hex(at))
asm=subprocess.check_output(['objdump','-d','-Mintel','--start-address=0xf8eacf','--stop-address=0xf8eb3a',a.elf],text=True)
check(not re.search(r'\bcall\s+',asm),'hash has no callees')
check(int.from_bytes(read(0xf8eb33,1),'little',signed=True)+0xf8eb34==0xf8eaf5,'unsigned JAE backedge')
sh=struct.unpack_from('<Q',b,40)[0];stride,nsec=struct.unpack_from('<HH',b,58);sections=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*stride)for i in range(nsec)];symbols=[]
for sec in sections:
 if sec[1] not in [2,11]:continue
 for at in range(sec[4],sec[4]+sec[5],sec[9]):symbols.append(struct.unpack_from('<IBBHQQ',b,at)[4])
check(0xf8eacf not in symbols,'no exact exported original name')
mask=(1<<64)-1
def model(data):
 n=len(data);step=(n>>5)|1;h=n;indices=[];wraps=0
 # Original pointer is a sequential index, NOT the remaining-length variable or the decrement.
 for index in range(n//step):
  indices.append(index);wide=(h<<5)+(h>>2)+data[index];wraps+=wide>mask;h=(h^wide)&mask
 return h,indices,wraps
vectors=json.loads(Path(a.vectors).read_text());lengths=set();high=False;wrapped=False;stride_witness=False
for row in vectors:
 data=base64.b64decode(row['bytesBase64'],validate=True);check(len(data)==row['length'],'actual bytes and declared recorded length agree');h,indices,wraps=model(data)
 check(row['actual']==h,'independent unbounded-integer model');check(row['oracleIndices']==indices,'actual ordered input index model');check(row['oracleOverflowRounds']==wraps,'64-bit ring evidence')
 lengths.add(len(data));high|=any(c>=128 for c in data);wrapped|=wraps>0
 if len(data)==64:
  step=(len(data)>>5)|1;wrong=len(data)
  for index in range(0,len(data)-step+1,step):wrong=(wrong^((wrong<<5)+(wrong>>2)+data[index]))&mask
  stride_witness|=wrong!=h
check({31,32,33,63,64,65}<=lengths,'required length boundaries');check(high and wrapped and stride_witness,'high bytes, real ring overflow, wrong-stride distinguisher')
probes=json.loads(Path(a.probes).read_text())
for row in probes:
 n=row['length'];original=bytes((i*17+1)&255 for i in range(n));changed=bytearray(original);changed[row['index']]^=255
 expected=model(changed)[0];check(row['actual']==expected and row['expected']==expected,'observed actual mutation result');check(row['baseline']==model(original)[0],'actual baseline');check(row['changed']==(row['index']<n//((n>>5)|1))and (row['actual']!=row['baseline'])==row['changed'],'prefix/suffix observable distinction')
result={'status':'STRING_HASH_SOURCE_AND_MODEL_PASS','checks':checks,'ranges':len(w['ranges']),'originalBytes':sum(len(bytes.fromhex(r['hex']))for r in w['ranges']),'completeHashBytes':107,'instructions':len(ins),'callerCalls':3,'vectors':len(vectors),'actualInputIndexPerturbations':len(probes),'nativeOrLuaExecuted':False,'sharedSourceEdits':0,'stringInterningImplemented':False}
Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
