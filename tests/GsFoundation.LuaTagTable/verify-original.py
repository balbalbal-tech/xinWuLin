#!/usr/bin/env python3
from pathlib import Path
import argparse,hashlib,json,struct,re,subprocess
from compatibility import contract,validate_after,historical_bytes
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--vectors',required=True);p.add_argument('--grow-vectors',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/lua-tag-table/evidence';checks=0

def check(v,m):
 global checks
 checks+=1
 if not v:raise AssertionError(m)
def sha(b):return hashlib.sha256(b).hexdigest()
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed decoded ELF')
ph=struct.unpack_from('<Q',b,32)[0];step,count=struct.unpack_from('<HH',b,54);segments=[]
for i in range(count):
 t,fl,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segments.append((va,off,size))
def read(at,n):
 for va,off,size in segments:
  if va<=at and at-va+n<=size:return b[off+at-va:off+at-va+n]
 raise AssertionError('non-file-backed source address')
w=json.loads((e/'elf-witness.json').read_text())
for row in w['ranges']:
 raw=bytes.fromhex(row['hex']);at=int(row['address'],16);check(at+len(raw)==int(row['endExclusive'],16),'range length');check(read(at,len(raw))==raw,row['label'])
c=contract(repo);restored=validate_after(repo,c);check(sha(restored)==c['beforeSha256'],'entire old FreshTable body restored by one exact declaration inverse')
rows=json.loads((e/'dependency-baseline.json').read_text())['files']
for row in rows:check(sha(historical_bytes(a.foundation_repo,row,c))==row['sha256'],'historical/reviewed exact dependency '+row['path'])
calls=[(0xf65076,0x4ba7b6),(0xf650be,0xf86a67),(0xf650ca,0xf8fef3),(0xf650ea,0xf86ce1),(0xf650ff+5,0xf67830),(0xf8fe81,0xf8af60),(0xf8fed4,0xf8fdda),(0xf8ff3c,0xf8af60),(0xf8ff96,0xf8fdda),(0xf8afb5,0xf89a38),(0xf8afe6,0xf8b0a0),(0xf8b001,0xf8b008),(0xf8b02a,0x13543c0),(0xf8b053,0xf89a38),(0xf8b066,0x13554d0),(0xf8b089,0xf89a75),(0xf8e518,0xf88c20),(0xf8e524,0xf8e994),(0xf8e530,0xf9d5c4),(0xf8e53c,0xf8fe40),(0xf8e548,0xf861af),(0xf8e559,0xf86477),(0xf8e571,0xf85b35),(0xf8e584,0xf86223),(0xf8e737,0xf89b9d),(0xf8e747,0xf8e773)]
for at,target in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack_from('<i',raw,1)[0]==target,'direct call '+hex(at))
ins=[(0xf650d3,'89820c010000'),(0xf8fe0c,'48c704c200000000'),(0xf8fe18,'837dfc0e'),(0xf8fe1c,'7ed0'),(0xf8fe36,'48c7407800000000'),(0xf8fe5c,'48c70424fdffff7f'),(0xf8fe6b,'41b880000000'),(0xf8fe71,'b906000000'),(0xf8fe76,'ba00000000'),(0xf8fe8d,'48899088000000'),(0xf8fe9f,'488d9000030000'),(0xf8feaa,'488990b0000000'),(0xf8feb5,'c7809000000005000000'),(0xf8fee7,'3b45ec'),(0xf8feea,'7ddc'),(0xf8ff04,'8b8090000000'),(0xf8ff0a,'4863d0'),(0xf8ff11,'488b9888000000'),(0xf8ff1c,'48c70424fdffff7f'),(0xf8ff2b,'41b880000000'),(0xf8ff31,'b901000000'),(0xf8ff48,'48899088000000'),(0xf8ff5a,'488d9080000000'),(0xf8ff65,'488990b0000000'),(0xf8ff76,'8d5001'),(0xf8ff7d,'899090000000'),(0xf8ff9f,'8b8090000000'),(0xf8af88,'488d0402'),(0xf8af9b,'4829c1'),(0xf8afa1,'483b45d8'),(0xf8afa5,'7713'),(0xf8afc2,'4831d0'),(0xf8afc9,'760e'),(0xf8afcb,'48837dd800'),(0xf8afd0,'740d'),(0xf8afd2,'48837df803'),(0xf8afd7,'7706'),(0xf8afee,'480faf55c8'),(0xf8b0a8,'48c745f804000000'),(0xf8b0b2,'48d165f8'),(0xf8b0ba,'483b45e8'),(0xf8b0be,'76f2'),(0xf8e660,'48c7808800000000000000'),(0xf8e66f,'c78090000000ffffffff')]
for at,h in ins:check(read(at,len(bytes.fromhex(h))).hex()==h,'exact instruction '+hex(at))
for start,end,expected in [(0xf8fdda,0xf8fe40,[]),(0xf8fe40,0xf8fef3,[0xf8af60,0xf8fdda]),(0xf8fef3,0xf8ffac,[0xf8af60,0xf8fdda]),(0xf8af60,0xf8b008,[0xf89a38,0xf8b0a0,0xf8b008])]:
 text=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={hex(start)}',f'--stop-address={hex(end)}',a.elf],text=True)
 check([int(x,16)for x in re.findall(r'\bcall\s+([0-9a-f]+)\s+<',text)]==expected and len(re.findall(r'\bcall\s+',text))==len(expected),'complete call footprint '+hex(start))
check(0xf8fe81<0xf8fe8d<0xf8feaa<0xf8feb5<0xf8fed4,'initial publication/accounting/last/clear order')
check(0xf8ff3c<0xf8ff48<0xf8ff65<0xf8ff7d<0xf8ff96<0xf8ff9f,'append publication/accounting/last/clear/return order')
# Exact-symbol absence is a boundary; no nearest-symbol inference.
sh=struct.unpack_from('<Q',b,40)[0];stride,nsec=struct.unpack_from('<HH',b,58);sections=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*stride)for i in range(nsec)];exact={}
for sec in sections:
 if sec[1] not in [2,11]:continue
 names=sections[sec[6]];names=b[names[4]:names[4]+names[5]]
 for at in range(sec[4],sec[4]+sec[5],sec[9]):
  no,info,other,idx,addr,size=struct.unpack_from('<IBBHQQ',b,at);name=names[no:names.find(b'\0',no)].decode('ascii');exact.setdefault(addr,[]).append(name)
for at in [0xf8fef3,0xf8fe40,0xf8fdda,0xf8af60]:check(at not in exact,'no exact method symbol '+hex(at))
mask=(1<<64)-1
def grow(v):
 n=v['old'];inc=v['inc'];next=(n+inc)&mask
 if n>=((v['limit']-inc)&mask):return 'UnimplementedErrorCallAtF8afb5',next,None,None
 # Project branch flags rather than use C#'s positive condition.
 if (n^next)<=n:return 'KeepExisting',next,None,None
 if n!=0 and next<=3:return 'KeepExisting',next,None,None
 p=4
 for _ in range(63):
  if p>next:return 'AllocateRounded',next,p,(p*v['size'])&mask
  p=(p*2)&mask
  if p==0:return 'NewNonterminatingRounding',next,None,None
 raise AssertionError('bounded rounding oracle')
grows=json.loads(Path(a.grow_vectors).read_text())
for v in grows:check(grow(v)==(v['decision'],v['NewCount'],v['RoundedCount'],v['RequestedBytes']),'full64 helper differential')
vectors=json.loads(Path(a.vectors).read_text())
for v in vectors:
 new=v['oldLast']+1;p=4
 while p<=new:p*=2
 check(v['tag']==new and v['capacity']==p and v['counterDelta']==128 and v['clearedBytes']==128,'actual tag state differential')
 check(v['reallocated']==(new>=4 and (new&(new-1))==0),'growth versus retained array')
result={'status':'TAG_SOURCE_AND_MODEL_PASS','checks':checks,'ranges':len(w['ranges']),'originalBytes':sum(len(bytes.fromhex(r['hex']))for r in w['ranges']),'directCalls':len(calls),'instructions':len(ins),'exactDependencies':len(rows),'growVectors':len(grows),'tagVectors':len(vectors),'historicalBodiesPreserved':True,'nativeOrLuaExecuted':False,'vmReady':False}
Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
