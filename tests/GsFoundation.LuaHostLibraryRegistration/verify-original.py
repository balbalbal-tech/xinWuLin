#!/usr/bin/env python3
from pathlib import Path
import argparse,json,struct
from compatibility import contract,validate_payload,validate_foundation,sha,EVIDENCE
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--vectors',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];checks=0
def check(ok,label):
 global checks
 checks+=1
 if not ok:raise AssertionError(label)
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed ELF');ph=struct.unpack_from('<Q',b,32)[0];step,n=struct.unpack_from('<HH',b,54);segments=[]
for i in range(n):
 t,f,o,v,pa,s,m,z=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segments.append((v,o,s))
def read(at,n):
 for v,o,s in segments:
  if v<=at and at-v+n<=s:return b[o+at-v:o+at-v+n]
 raise ValueError('unmapped source')
w=json.loads((repo/EVIDENCE/'elf-witness.json').read_text())
for row in w['ranges']:
 raw=bytes.fromhex(row['hex']);check(read(int(row['address'],16),len(raw))==raw and sha(raw)==row['sha256'],'source range '+row['label'])
for row,expected in zip(w['nextWrapperStrings'],[b'Lua 4.0\0',b'_VERSION\0']):check(read(int(row['address'],16),len(expected))==expected and row['nulHex']==expected.hex(),'exact original C string')
for i,(row,expected) in enumerate(zip(w['compatibilityNames'],[b'foreachvar\0',b'nextvar\0',b'rawgetglobal\0',b'rawsetglobal\0'])):
 record=read(0x1c1dd40+16*i,16);ptr,unused=struct.unpack('<QQ',record);check(record.hex()==row['recordHex'] and read(ptr,len(expected))==expected and row['nulHex']==expected.hex(),'compatibility name and unused +8')
instructions=[(0xf993cb,'ba0b000000'),(0xf9fb84,'ba00000000'),(0xf9fb7c,'488b4808'),(0xf9fba1,'488b10'),(0xf9fbbd,'7cb0'),(0xf991c4,'be10000000'),(0xf89cf8,'4883c002'),(0xf89cfc,'48c1e004'),(0xf89d29,'48895008'),(0xf89d35,'48895048'),(0xf89d41,'48895010'),(0xf89d4e,'6689501a'),(0xf89d68,'488990b0000000'),(0xf85a83,'488b18'),(0xf85a9d,'48894308'),(0xf85aa8,'c70003000000'),(0xf85abd,'4839c2'),(0xf85ae2,'488910'),(0xf86237,'488b00'),(0xf8626f,'488910'),(0xf92cd4,'488908'),(0xf92cdb,'48895008'),(0xf92d49,'488908'),(0xf92d50,'48895008'),(0xf96b8a,'ba01000000'),(0xf96b8f,'488d3576ffffff'),(0xf96bcc,'7e92'),(0xf923ef,'488910'),(0xf9241e,'48891c02'),(0xf92426,'48894c0208'),(0xf924c8,'488910'),(0xf924cf,'66c740180100')]
for at,h in instructions:check(read(at,len(bytes.fromhex(h))).hex()==h,'instruction '+hex(at))
calls=[(0xf993da,0xf9fb53),(0xf993e6,0xf991b3),(0xf9fb8f,0xf85b35),(0xf9fbae,0xf86223),(0xf991cc,0xf869de),(0xf89d14,0xf8b008),(0xf67f8c,0xf993bb),(0xf96c02,0xf85aec),(0xf96c15,0xf86223),(0xf96c21,0xf96b4b),(0xf96b81,0xf85aec),(0xf96b99,0xf85b35),(0xf85b18,0x44b3d8),(0xf85b2e,0xf85a6a),(0xf85a98,0xf8ed61),(0xf85ace,0xf88cca),(0xf8624c,0xf8f065),(0xf8625e,0xf92c3d),(0xf92d36,0xf8f9bc),(0xf85b59,0xf92498),(0xf924b7,0xf923ae),(0xf923ca,0xf89ce4)]
for at,target in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack('<i',raw[1:])[0]==target,'call '+hex(at))
entries=w['registrationTable']['entries']
for i,row in enumerate(entries):
 raw=read(0x1c1dd80+i*16,16);ptr,fn=struct.unpack('<QQ',raw);check(raw.hex()==row['recordHex'] and read(ptr,len(bytes.fromhex(row['nameNulHex']))).hex()==row['nameNulHex'],'actual35 record')
def hs(s):
 h=len(s)
 for c in s.encode():h=(h^(((h<<5)+(h>>2)+c)&((1<<64)-1)))&((1<<64)-1)
 return h
check(hs('_VERSION')==0xbee8470f2cb and hs('Lua 4.0')==0x4ec9b90bb5,'source QWORD string hashes')
class Table:
 def __init__(self,size):self.size=size;self.key=[None]*size;self.value=[None]*size;self.kind=[1]*size;self.ids=[None]*size;self.next=[None]*size;self.free=size-1
 def place(self,key):
  main=hs(key)&(self.size-1);hit=main
  while hit is not None:
   if self.key[hit]==key:return hit,False
   hit=self.next[hit]
  dest=main
  if self.key[main] is not None:
   home=hs(self.key[main])&(self.size-1)
   if main>self.free and home!=main:
    pred=home
    while self.next[pred]!=main:pred=self.next[pred]
    self.next[pred]=self.free
    for field in ['key','value','kind','next','ids']:getattr(self,field)[self.free]=getattr(self,field)[main]
    self.next[main]=None
   else:self.next[self.free]=self.next[main];self.next[main]=self.free;dest=self.free
  self.key[dest]=key
  while self.key[self.free] is not None:
   if self.free==0:return dest,True
   self.free-=1
  return dest,False
def initial(raw):
 words='and break do else elseif end for function if local nil not or repeat return then until while'.split()
 strings=words+['_ERRORMESSAGE'];logical=1024 if raw==0 else raw+20
 count=240+40+40*32+logical*16+16+sum(len(x)+37 for x in words)+8*31+6*128+40+40*4+24+32+len('_ERRORMESSAGE')+37
 table=Table(32);table.key[6]='_ERRORMESSAGE';table.value[6]=0xf8e328;table.kind[6]=5;table.ids[6]=0
 for row in entries:
  key=row['name'];fn=int(row['functionAddress'],16);count+=32
  if key not in strings:
   strings.append(key);count+=len(key)+37
   if len(strings)==33:count+=8*32
  dest,rehash=table.place(key)
  if rehash:
   old=table;table=Table(64);count+=1280
   for i in range(32):
    if old.kind[i]==1:continue
    d,grow=table.place(old.key[i]);check(not grow,'normal base reinsert');table.kind[d]=old.kind[i];table.value[d]=old.value[i];table.ids[d]=old.ids[i]
   dest,grow=table.place(key);check(not grow,'pending tinsert retry')
  table.kind[dest]=5;table.value[dest]=fn;table.ids[dest]=row['index']+1
 return table,strings,count,logical+40
host=w['hostRegistrationTable'];check(len(host)==11,'actual eleven-entry host table')
for i,row in enumerate(host):
 record=read(0x1c1e080+i*16,16);ptr,fn=struct.unpack('<QQ',record)
 check(record.hex()==row['recordHex']and ptr==int(row['nameAddress'],16)and fn==int(row['functionAddress'],16),'actual host record')
 check(read(ptr,len(bytes.fromhex(row['nulHex']))).hex()==row['nulHex']and bytes.fromhex(row['nulHex'])==row['name'].encode()+b'\0','actual name bytes')
vectors=json.loads(Path(a.vectors).read_text());destinations=[6,50,49,48,46,60,51,15,4,26,49];moves={5:(60,44,22),6:(51,43,9),10:(49,37,11)}
for v in vectors:
 label=v['name'];raw=int(label.split('-')[-1])if label.startswith('normal-')else 10000
 t,strings,counter,capacity=initial(raw)
 for text in ['Lua 4.0','_VERSION','foreachvar']:strings.append(text);counter+=len(text)+37
 d,grow=t.place('_VERSION');t.kind[d]=3;t.value[d]='Lua 4.0';t.ids[d]=None
 for i,name in enumerate(['foreachvar','nextvar','rawgetglobal','rawsetglobal']):
  if i:strings.append(name);counter+=len(name)+37
  counter+=48;d,grow=t.place(name);t.kind[d]=5;t.value[d]=0xf96b0c;t.ids[d]=36+i
 cap=int(label.split('-')[-1])if label.startswith('closures-')else 4096
 byteCap=int(label.split('-')[-1])if label.startswith('backing-')else 1024*1024
 stringCap=int(label.split('-')[-1])if label.startswith('strings-')else 16384
 bucketCap=64 if label=='resize-64'else 65536
 peakCap=int(label.split('-')[-1])if label.startswith('stringpeak-')else 64*1024*1024
 stringByteCap=int(label.split('-')[-1])if label.startswith('stringbytes-')else 32*1024*1024
 closures=40;backing=2720;top=0;completed=0;bucketSize=64;phase='PendingUserdataAtF991cc';rows=[]
 for i,entry in enumerate(host):
  name=entry['name'];fn=int(entry['functionAddress'],16)
  row={'key':None,'function':None,'closureId':None,'intern':None,'tag':None,'write':None,'destination':None,'from':None,'to':None,'pred':None,'Popped':False}
  if closures>=cap or backing+64>byteCap:phase='ClosureStopped';rows.append(row);break
  row['function']=fn;row['closureId']=closures;closures+=1;backing+=64;counter+=32;top=1
  if name in strings:row['intern']='ExistingObjectReturned';row['key']=name
  else:
   if len(strings)>=stringCap:phase='KeyInternStopped';row['intern']='CountBudgetRejected';rows.append(row);break
   if sum(2*(len(s)+37)for s in strings)+2*(len(name)+37)+17*bucketSize+8>stringByteCap:phase='KeyInternStopped';row['intern']='NodeBackingBudgetRejected';rows.append(row);break
   strings.append(name);counter+=len(name)+37;row['key']=name
   if len(strings)>bucketSize:
    if bucketSize*2>bucketCap:phase='KeyInternStopped';row['intern']='ResizeCapacityBudgetRejected';rows.append(row);break
    stringBacking=sum(2*(len(s)+37)for s in strings)
    if stringBacking+34*bucketSize+8>stringByteCap:phase='KeyInternStopped';row['intern']='ResizeBackingBudgetRejected';rows.append(row);break
    if stringBacking+51*bucketSize+8>peakCap:phase='KeyInternStopped';row['intern']='ResizePeakBudgetRejected';rows.append(row);break
    counter+=bucketSize*8;bucketSize*=2
   row['intern']='NewObjectReturned'
  row['tag']=5 if i==0 else 1
  if i==1 and label in ['links-255','references-1023']:
   phase='NodeStopped';row['write']='NewLinkMetadataBudgetRejected'if label=='links-255'else'MetadataBudgetRejected';row['destination']=56 if label=='links-255'else None;rows.append(row);break
  d,grow=t.place(name);check(d==destinations[i]and not grow,'actual host normal placement '+name)
  t.value[d]=fn;t.kind[d]=5;t.ids[d]=row['closureId'];row['destination']=d;row['write']='NormalExistingValueCopied'if i==0 else'NormalRelocatedValueCopied'if i in moves else'NormalNilMainValueCopied'if i in [7,8,9]else'NormalChainValueCopied';row['Popped']=True
  if i in moves:row.update(zip(['from','to','pred'],moves[i]))
  rows.append(row);completed+=1;top=0
 while len(rows)<11:rows.append({'key':None,'function':None,'closureId':None,'intern':None,'tag':None,'write':None,'destination':None,'from':None,'to':None,'pred':None,'Popped':False})
 for field,want in [('phase',phase),('CompletedEntries',completed),('CurrentEntry',completed),('strings',len(strings)),('closures',closures),('top',top),('b0',counter),('firstfree',t.free),('bucketSize',bucketSize),('closureBacking',backing)]:check(v[field]==want,label+' '+field)
 for i,row in enumerate(v['entries']):
  actual=row.copy();actual['function']=int(actual['function'].rsplit('At',1)[1],16)if actual['function']else None
  for field,want in rows[i].items():check(actual[field]==want,label+' row'+str(i)+' '+field)
 check(len(v['graph'])==64,'all64 slots')
 for row in v['graph']:
  i=row['index'];fn=int(row['closure'].rsplit('At',1)[1],16)if row['closure']else None
  for field,want in [('key',t.key[i]),('type',t.kind[i]),('next',t.next[i]),('closureId',t.ids[i]),('str',t.value[i]if t.kind[i]==3 else None),('upvalue',t.key[i]if t.value[i]==0xf96b0c else None)]:check(row[field]==want,label+' node'+str(i)+' '+field)
  check(fn==(t.value[i]if t.kind[i]==5 else None),label+' closure node'+str(i))
 check(sum(x['Address']==0xf8626f for x in v['trace'])==completed,label+' actual pop count')
 if completed==11:check(v['stop']==0xf991cc and v['trace'][-1]['Address']==0xf993e6,label+' next userdata boundary')
c=contract(repo);validate_payload(repo,c);validate_foundation(a.foundation_repo,c)
result={'status':'HOST_LIBRARY_SOURCE_MODEL_PASS','checks':checks,'vectors':len(vectors),'ranges':len(w['ranges']),'sourceBytes':sum(len(bytes.fromhex(r['hex']))for r in w['ranges']),'instructions':len(instructions),'calls':len(calls),'hostEntries':11,'wholeGraphSlots':64,'heldClosureIdentityOrdinalsChecked':True,'growthEntry':6,'nextStop':'0xf991cc','nativeExecution':False};Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
