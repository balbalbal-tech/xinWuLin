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
instructions=[(0xf85a83,'488b18'),(0xf85a9d,'48894308'),(0xf85aa8,'c70003000000'),(0xf85abd,'4839c2'),(0xf85ae2,'488910'),(0xf86237,'488b00'),(0xf8626f,'488910'),(0xf92cd4,'488908'),(0xf92cdb,'48895008'),(0xf92d49,'488908'),(0xf92d50,'48895008'),(0xf96b8a,'ba01000000'),(0xf96b8f,'488d3576ffffff'),(0xf96bcc,'7e92'),(0xf923ef,'488910'),(0xf9241e,'48891c02'),(0xf92426,'48894c0208'),(0xf924c8,'488910'),(0xf924cf,'66c740180100')]
for at,h in instructions:check(read(at,len(bytes.fromhex(h))).hex()==h,'instruction '+hex(at))
calls=[(0xf96c02,0xf85aec),(0xf96c15,0xf86223),(0xf96c21,0xf96b4b),(0xf96b81,0xf85aec),(0xf96b99,0xf85b35),(0xf85b18,0x44b3d8),(0xf85b2e,0xf85a6a),(0xf85a98,0xf8ed61),(0xf85ace,0xf88cca),(0xf8624c,0xf8f065),(0xf8625e,0xf92c3d),(0xf92d36,0xf8f9bc),(0xf85b59,0xf92498),(0xf924b7,0xf923ae),(0xf923ca,0xf89ce4)]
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
 def __init__(self,size):self.size=size;self.key=[None]*size;self.value=[None]*size;self.kind=[1]*size;self.next=[None]*size;self.free=size-1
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
    for field in ['key','value','kind','next']:getattr(self,field)[self.free]=getattr(self,field)[main]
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
 table=Table(32);table.key[6]='_ERRORMESSAGE';table.value[6]=0xf8e328;table.kind[6]=5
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
    d,grow=table.place(old.key[i]);check(not grow,'normal base reinsert');table.kind[d]=old.kind[i];table.value[d]=old.value[i]
   dest,grow=table.place(key);check(not grow,'pending tinsert retry')
  table.kind[dest]=5;table.value[dest]=fn
 return table,strings,count,logical+40
vectors=json.loads(Path(a.vectors).read_text())
for v in vectors:
 name=v['name'];raw=int(name.split('-')[-1]) if name.startswith('normal-') else 10000
 t,strings,counter,capacity=initial(raw);top=0;nodeBytes=0;stackBytes=0;popped=False;phase='VersionPushStopped';keyName=None;valueName=None;compat=None;bucketSize=64
 cap=int(name.split('-')[-1]) if name.startswith('strings-') else 100000
 extra=int(name.split('-')[-1]) if name.startswith('resize-') and name!='resize-normal' else 11 if name=='resize-normal' else 0
 maxBuckets=64 if name.startswith('resize-') and name!='resize-normal' else 65536
 for i in range(extra):s='padding-'+str(i);strings.append(s);counter+=len(s)+37
 def intern(s):
  global counter,bucketSize
  if s in strings:return True,True
  if len(strings)>=cap:return False,False
  strings.append(s);counter+=len(s)+37
  if len(strings)>bucketSize:
   if bucketSize*2>maxBuckets:return False,True
   counter+=bucketSize*8;bucketSize*=2
  return True,True
 if name!='stack-80479':
  stackBytes=capacity*8;ok,created=intern('Lua 4.0');valueName='Lua 4.0' if created else None
  if ok:
   top=1;phase='KeyInternStopped';ok,created=intern('_VERSION');keyName='_VERSION' if created else None
   if ok:
    phase='NodeStopped'
    if name!='node-511':
     nodeBytes=512
     if name not in ['links-255','references-1023']:
      dest,grow=t.place('_VERSION');check(dest==57 and not grow and t.next[11]==57 and t.free==56,'actual _VERSION branch')
      t.kind[dest]=3;t.value[dest]='Lua 4.0';top=0;popped=True;phase='CompatibilityNamePushStopped';ok,created=intern('foreachvar');compat='foreachvar' if created else None
      if ok:top=1;phase='PendingOneUpvalueClosureAtF96b99'
 check(v['phase']==phase,'phase '+name)
 for field,expected in [('strings',len(strings)),('closures',36),('top',top),('b0',counter),('firstfree',t.free),('e8',-1),('VersionPopped',popped),('key',keyName),('value',valueName),('compat',compat),('nodeStringBytes',nodeBytes),('stackStringBytes',stackBytes)]:check(v[field]==expected,name+' '+field)
 check(len(v['graph'])==64,'whole64 graph')
 for row in v['graph']:
  i=row['index'];closure=int(row['closure'].rsplit('At',1)[1],16) if row['closure'] else None
  check(row['key']==t.key[i],name+' key '+str(i));check(row['next']==t.next[i],name+' link '+str(i));check(row['keyType']==(3 if t.key[i] is not None else 1),name+' key type');check(row['valueType']==t.kind[i],name+' value type')
  check(closure==(t.value[i] if t.kind[i]==5 else None),name+' closure '+str(i));check(row['str']==(t.value[i] if t.kind[i]==3 else None),name+' string '+str(i))
 if popped:check(v['trace'].count(0xf8626f)==1,'exact one tail pop')
 else:check(0xf8626f not in v['trace'],'no pop on incomplete assignment')
c=contract(repo);validate_payload(repo,c);validate_foundation(a.foundation_repo,c)
result={'status':'BASE_OPEN_TAIL_SOURCE_MODEL_PASS','checks':checks,'vectors':len(vectors),'ranges':len(w['ranges']),'sourceBytes':sum(len(bytes.fromhex(r['hex']))for r in w['ranges']),'instructions':len(instructions),'calls':len(calls),'wholeGraphSlots':64,'baseEntries':35,'nextStop':'0xf96b99','nativeExecution':False};Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
