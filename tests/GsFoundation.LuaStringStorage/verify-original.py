#!/usr/bin/env python3
from pathlib import Path
import argparse,base64,json,struct,re,subprocess
from compatibility import contract,validate_payload,validate_foundation,baseline_bytes,sha
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--trace',required=True);p.add_argument('--failures',required=True);p.add_argument('--arithmetic',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/lua-string-storage/evidence';checks=0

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
 raise AssertionError('unmapped original address')
w=json.loads((e/'elf-witness.json').read_text())
for row in w['ranges']:
 raw=bytes.fromhex(row['hex']);at=int(row['address'],16);check(at+len(raw)==int(row['endExclusive'],16),'range size');check(read(at,len(raw))==raw and sha(raw)==row['sha256'],row['label'])
c=contract(repo);validate_payload(repo,c);after=validate_foundation(a.foundation_repo,c);check(after,'exact integrated variant')
rows=json.loads((e/'dependency-baseline.json').read_text())['files']
for row in rows:check(sha(baseline_bytes(a.foundation_repo,row['path'],c,after))==row['sha256'],'entire baseline preserved '+row['path'])
calls=[(0xf8ed84,0xf8eacf),(0xf8ede4,0x44c098),(0xf8ee1d,0xf8b008),(0xf8ee75,0x44bfc8),(0xf8eebe,0xf8ecb9),(0xf8ed5a,0xf8eb3a),(0xf8eb67,0xf8b008),(0xf8ec6a,0xf8b008),(0xf8f07c,0x44b3d8),(0xf8f092,0xf8ed61),(0xf9d5fb,0xf8f065),(0xf8b02a,0x13543c0),(0xf8b053,0xf89a38),(0xf8b066,0x13554d0),(0xf8b089,0xf89a75)]
for at,dest in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack_from('<i',raw,1)[0]==dest,'call '+hex(at))
ins=[(0xf8ed91,'89c2'),(0xf8ed97,'8b4058'),(0xf8ed9a,'83e801'),(0xf8ed9d,'21d0'),(0xf8edc4,'488b4010'),(0xf8edc8,'483b45b8'),(0xf8edcc,'7528'),(0xf8edd2,'488d4824'),(0xf8ede9,'85c0'),(0xf8edfa,'488b4018'),(0xf8ee0d,'488d5025'),(0xf8ee2a,'c7402000000000'),(0xf8ee35,'48c7401800000000'),(0xf8ee45,'48895010'),(0xf8ee51,'488910'),(0xf8ee58,'c7400800000000'),(0xf8ee82,'c644022400'),(0xf8ee9e,'488990b0000000'),(0xf8eea9,'488d5858'),(0xf8ecec,'48895018'),(0xf8ed0a,'488902'),(0xf8ed15,'488d5001'),(0xf8ed1d,'48895008'),(0xf8ed2f,'4898'),(0xf8ed31,'4839c2'),(0xf8ed34,'7629'),(0xf8ed3c,'3dfdffff3f'),(0xf8ed41,'7f1c'),(0xf8ed49,'8d1400'),(0xf8eb51,'4898'),(0xf8eb53,'488d14c500000000'),(0xf8eb86,'48c70000000000'),(0xf8ebc7,'488b4018'),(0xf8ebd3,'4883c058'),(0xf8ebd7,'483b45b0'),(0xf8ebdb,'7509'),(0xf8ebe1,'488b00'),(0xf8ec00,'21d0'),(0xf8ec19,'48895018'),(0xf8ec2e,'488910'),(0xf8ec85,'29c3'),(0xf8ec89,'4898'),(0xf8ec8b,'48c1e003'),(0xf8ec96,'488990b0000000'),(0xf8eca4,'8910'),(0xf8ecae,'48895010')]
for at,h in ins:check(read(at,len(bytes.fromhex(h))).hex()==h,'instruction '+hex(at))
for start,end,expected in [(0xf8ed61,0xf8eece,[0xf8eacf,0x44c098,0xf8b008,0x44bfc8,0xf8ecb9]),(0xf8ecb9,0xf8ed61,[0xf8eb3a]),(0xf8eb3a,0xf8ecb9,[0xf8b008,0xf8b008])]:
 asm=subprocess.check_output(['objdump','-d','-Mintel','--start-address='+hex(start),'--stop-address='+hex(end),a.elf],text=True)
 check([int(x,16)for x in re.findall(r'\bcall\s+([0-9a-f]+)\s+<',asm)]==expected and len(re.findall(r'\bcall\s+',asm))==len(expected),'complete finite normal call set '+hex(start))
check(0xf8ee75<0xf8ee82<0xf8ee9e<0xf8eebe,'body/copy/charge then insertion call')
check(0xf8ecec<0xf8ed0a<0xf8ed1d<0xf8ed5a,'actual link/head/count before later resize')
check(0xf8eb67<0xf8eb86<0xf8ebc7<0xf8ec19<0xf8ec2e<0xf8ec6a<0xf8ec96<0xf8eca4<0xf8ecae,'allocate/clear/save-next/rewire/free/charge/size/pointer')
sh=struct.unpack_from('<Q',b,40)[0];stride,nsec=struct.unpack_from('<HH',b,58);sections=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*stride)for i in range(nsec)];syms=[]
for sec in sections:
 if sec[1]not in[2,11]:continue
 for at in range(sec[4],sec[4]+sec[5],sec[9]):syms.append(struct.unpack_from('<IBBHQQ',b,at)[4])
for addr in[0xf8ed61,0xf8ecb9,0xf8eb3a]:check(addr not in syms,'no exact exported name '+hex(addr))
mask=(1<<64)-1
def hash_bytes(data):
 h=len(data);step=(h>>5)|1
 for v in data[:len(data)//step]:h=(h^((h<<5)+(h>>2)+v))&mask
 return h
def signed32(n):n&=0xffffffff;return n-(1<<32)if n&(1<<31)else n
# Independent immutable-ID model, never fed production chains as input.
entries=[];chains=[[]];count=0;counter=16;pointer=struct.calcsize('P');trace=json.loads(Path(a.trace).read_text());resizes=0;duplicates=0
for row in trace:
 data=base64.b64decode(row['bytesBase64'],validate=True);h=hash_bytes(data);slot=h&(len(chains)-1);found=next((i for i in chains[slot]if entries[i]==data),None);resized=False
 if found is None:
  found=len(entries);entries.append(data);counter=(counter+len(data)+37)&mask;chains[slot].insert(0,found);count+=1
  if count>len(chains)and len(chains)<=0x3ffffffd:
   old=chains;chains=[[]for _ in range(len(old)*2)]
   for chain in old:
    for identity in chain:chains[hash_bytes(entries[identity])&(len(chains)-1)].insert(0,identity)
   counter=(counter+8*(len(chains)-len(old)))&mask;resized=True;resizes+=1
  outcome='NewObjectReturned'
 else:outcome='ExistingObjectReturned';duplicates+=1
 expected={'nodeId':found,'hash':h,'sourceSize':len(chains),'sourceCount':count,'counter':counter,'resized':resized,'outcome':outcome,'chains':chains,'ownedStrings':len(entries),'domainBacking':8+len(chains)*(8+pointer+1)+sum(2*(len(v)+37)for v in entries)}
 for key,value in expected.items():check(row[key]==value,'independent actual chain model '+key+' event'+str(row['step']))
failures=json.loads(Path(a.failures).read_text())
for row in failures:
 expected={'count':2,'size':1,'counter':92,'backing':16+pointer+1+152,'nodes':2,'sourceWrites':31,'normalReturn':False,'oldArrayReleased':False}
 for key,value in expected.items():check(row[key]==value,'failure prefix '+row['mode']+' '+key)
arithmetic=json.loads(Path(a.arithmetic).read_text())
for row in arithmetic:
 if 'required'in row:check(row['required']==(row['count']>(row['size']&mask)and row['size']<=0x3ffffffd),'unsigned count/signed size guard')
 else:check(row['charge']==(signed32(row['newSize']-row['oldSize'])*8)&mask,'DWORD subtraction then sign extension and QWORD scale')
result={'status':'STRING_STORAGE_SOURCE_AND_MODEL_PASS','checks':checks,'originalRanges':len(w['ranges']),'originalBytes':sum(len(bytes.fromhex(r['hex']))for r in w['ranges']),'directCalls':len(calls),'instructions':len(ins),'exactHistoricalDependencies':len(rows),'modifiedSharedFiles':2,'wholeFileReverseDeltasVerified':2,'traceEvents':len(trace),'independentResizeEvents':resizes,'independentDuplicateHits':duplicates,'actualOwnedNodes':len(entries),'failurePrefixes':len(failures),'arithmeticVectors':len(arithmetic),'nativeOrLuaExecuted':False,'keywordInitializationImplemented':False,'vmReady':False}
Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
