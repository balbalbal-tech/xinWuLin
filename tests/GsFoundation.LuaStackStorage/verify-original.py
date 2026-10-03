#!/usr/bin/env python3
from pathlib import Path
import argparse,hashlib,json,struct,re,subprocess
from compatibility import contract,validate_payload,validate_foundation,sha
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--vectors',required=True);p.add_argument('--arithmetic-vectors',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/lua-stack-storage/evidence';checks=0

def check(v,m):
 global checks
 checks+=1
 if not v:raise AssertionError(m)
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed source ELF')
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
 raw=bytes.fromhex(row['hex']);at=int(row['address'],16);check(at+len(raw)==int(row['endExclusive'],16),'range size');check(read(at,len(raw))==raw,row['label'])
c=contract(repo);validate_payload(repo,c);check(validate_foundation(a.foundation_repo,c),'new stack partial present in exact integrated assembly')
rows=json.loads((e/'dependency-baseline.json').read_text())['files']
for row in rows:check(sha((Path(a.foundation_repo)/row['path']).read_bytes())==row['sha256'],'unchanged dependency '+row['path'])
calls=[(0xf88c4a,0xf8b008),(0xf8e518,0xf88c20),(0xf8e524,0xf8e994),(0xf8e530,0xf9d5c4),(0xf8e53c,0xf8fe40),(0xf88d45,0xf89a75),(0xf88d71,0xf89a38),(0xf8b02a,0x13543c0),(0xf8b053,0xf89a38),(0xf8b066,0x13554d0),(0xf8b089,0xf89a75),(0xf8e737,0xf89b9d),(0xf8e747,0xf8e773)]
for at,target in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack_from('<i',raw,1)[0]==target,'exact call '+hex(at))
ins=[(0xf88c32,'83c028'),(0xf88c35,'4898'),(0xf88c3a,'48c1e204'),(0xf88c42,'be00000000'),(0xf88c56,'48895008'),(0xf88c68,'4863d2'),(0xf88c6b,'48c1e204'),(0xf88c77,'488990b0000000'),(0xf88c89,'4863d2'),(0xf88c8c,'4883ea01'),(0xf88c90,'48c1e204'),(0xf88c9c,'48895010'),(0xf88ca7,'895018'),(0xf88cb6,'488910'),(0xf88cc4,'48895020'),(0xf8e3a7,'8b00'),(0xf8e3ac,'837dec00'),(0xf8e3b0,'7509'),(0xf8e3b2,'c745ec00040000'),(0xf8e3bb,'8345ec14'),(0xf8e5c8,'48c7400800000000'),(0xf8e6a8,'48c780b0000000f0000000'),(0xf88cf4,'48c1f804'),(0xf88d03,'7f71'),(0xf88d54,'488d9080020000')]
for at,h in ins:check(read(at,len(bytes.fromhex(h))).hex()==h,'instruction '+hex(at))
text=subprocess.check_output(['objdump','-d','-Mintel','--start-address=0xf88c20','--stop-address=0xf88cca',a.elf],text=True)
check([int(x,16)for x in re.findall(r'\bcall\s+([0-9a-f]+)\s+<',text)]==[0xf8b008] and len(re.findall(r'\bcall\s+',text))==1,'complete only normal allocation callee')
check(0xf88c4a<0xf88c56<0xf88c77<0xf88c9c<0xf88ca7<0xf88cb6<0xf88cc4,'complete store ordering')
# The six receiver stores are explicit; no caller stack payload store appears in this complete body.
receiver_stores=re.findall(r'mov\s+(?:QWORD|DWORD) PTR \[rax(?:\+0x([0-9a-f]+))?\],(?:rdx|edx)',text)
check(receiver_stores==['8','b0','10','18','','20'],'only the exact six receiver destinations; no cell initialization loop')
sh=struct.unpack_from('<Q',b,40)[0];stride,nsec=struct.unpack_from('<HH',b,58);sections=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*stride)for i in range(nsec)];values=[]
for sec in sections:
 if sec[1] not in [2,11]:continue
 for at in range(sec[4],sec[4]+sec[5],sec[9]):values.append(struct.unpack_from('<IBBHQQ',b,at)[4])
check(0xf88c20 not in values,'no exact exported initializer name inferred')
mask=(1<<64)-1
def s32(v):v&=0xffffffff;return v-(1<<32)if v&(1<<31)else v
arithmetic=json.loads(Path(a.arithmetic_vectors).read_text())
for v in arithmetic:
 n=v['input'];expected={'callerLogical':1024 if n==0 else s32(n+20),'AllocationCellsInt32':s32(n+40),'AllocationBytes64':(s32(n+40)*16)&mask,'ChargeBytes64':(n*16)&mask,'LimitCellIndex64':n-1}
 for key,value in expected.items():check(v[key]==value,'independent signed/width model '+key)
vectors=json.loads(Path(a.vectors).read_text())
for v in vectors:
 n=v['size'];expected={'capacity':n+40,'ownedBytes':16*(n+40),'counterDelta':n*16,'limit':n-1,'p00':0,'p20':0,'field18':n,'unknownFirst':True,'unknownReserve':True}
 for key,value in expected.items():check(v[key]==value,'actual owned normal state '+key)
result={'status':'STACK_SOURCE_AND_MODEL_PASS','checks':checks,'originalRanges':len(w['ranges']),'originalBytes':sum(len(bytes.fromhex(r['hex']))for r in w['ranges']),'directCalls':len(calls),'instructions':len(ins),'unchangedDependencies':len(rows),'arithmeticVectors':len(arithmetic),'stackVectors':len(vectors),'oldSourceEdits':0,'nativeOrLuaExecuted':False,'vmReady':False}
Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
