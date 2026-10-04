#!/usr/bin/env python3
"""Independent ELF/table/phase model. Reads bytes only; never loads native code or resources."""
import argparse,hashlib,json,re,struct
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation',required=True);p.add_argument('--vectors',required=True);p.add_argument('--phases',required=True);p.add_argument('--output',required=True);a=p.parse_args();checks=0
repo=Path(__file__).resolve().parents[2];foundation=Path(a.foundation);ev=repo/'docs/gs-foundation/lua-stdio-input/evidence'
def check(ok,why):
 global checks
 checks+=1
 if not ok:raise AssertionError(why)
def sha(x):return hashlib.sha256(x).hexdigest()
data=Path(a.elf).read_bytes();check(sha(data)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','ELF pin')
segments=[];ph=struct.unpack_from('<Q',data,32)[0];step,n=struct.unpack_from('<HH',data,54)
for i in range(n):
 t,f,o,v,pa,s,m,z=struct.unpack_from('<IIQQQQQQ',data,ph+i*step)
 if t==1:segments.append((v,o,s))
def read(at,n):
 for v,o,s in segments:
  if v<=at and at-v+n<=s:return data[o+at-v:o+at-v+n]
 raise ValueError('unmapped '+hex(at))
def cstr(at):
 b=bytearray()
 while (v:=read(at+len(b),1))!=b'\0':b+=v
 return b.decode('ascii')
contract=json.loads((foundation/'docs/gs-foundation/lua-stdio-input-contract/contract.json').read_text())
check(contract['fixedCommit']=='10949494120078b8002107fa65d36751e01cf623' and contract['stopBefore']=='0xf992f0','fixed source contract')
for row in contract['instructions']:check(read(int(row['address'],16),len(bytes.fromhex(row['hex']))).hex()==row['hex'],'source '+row['address'])
for row in contract['calls']:
 at=int(row['address'],16);b=read(at,5);check(b[0]==0xe8 and at+5+struct.unpack('<i',b[1:])[0]==int(row['target'],16),'call '+row['address'])
for row in json.loads((ev/'baseline-sources.json').read_text())['files']:
 b=(foundation/row['path']).read_bytes();check(sha(b)==row['sha256'] and len(b)==row['bytes'] and hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==row['blob'],'source pin '+row['path'])
def table(at,count):return [(cstr(struct.unpack('<Q',read(at+16*i,8))[0]),struct.unpack('<Q',read(at+16*i+8,8))[0]) for i in range(count)]
base=table(0x1c1dd80,35);host=table(0x1c1e080,11);users=table(0x1c1e140,9)
def hs(s):
 h=len(s)
 for c in s.encode():h=(h^(((h<<5)+(h>>2)+c)&((1<<64)-1)))&((1<<64)-1)
 return h
class Graph:
 def __init__(self,n):self.n=n;self.key=[None]*n;self.value=[None]*n;self.kind=[1]*n;self.next=[None]*n;self.free=n-1
 def place(self,key):
  main=hs(key)&(self.n-1);hit=main
  while hit is not None:
   if self.key[hit]==key:return hit,False
   hit=self.next[hit]
  dest=main
  if self.key[main] is not None:
   home=hs(self.key[main])&(self.n-1)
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
 def store(self,key,kind,value):
  d,g=self.place(key);check(not g,'no unexpected growth '+key);self.kind[d]=kind;self.value[d]=value
words='and break do else elseif end for function if local nil not or repeat return then until while'.split()
def predecessor():
 strings=words+['_ERRORMESSAGE'];bucket=32;counter=240+40+40*32+10020*16+16+sum(len(x)+37 for x in words)+8*31+6*128+40+40*4+24+32+len('_ERRORMESSAGE')+37
 g=Graph(32);g.key[6]='_ERRORMESSAGE';g.kind[6]=5;g.value[6]=0xf8e328
 def intern(name):
  nonlocal counter,bucket
  if name in strings:return
  strings.append(name);counter+=len(name)+37
  if len(strings)>bucket:counter+=bucket*8;bucket*=2
 for name,fn in base:
  counter+=32;intern(name);d,grow=g.place(name)
  if grow:
   old=g;g=Graph(64);counter+=1280
   for i in range(32):
    if old.kind[i]!=1:g.store(old.key[i],old.kind[i],old.value[i])
   d,grow=g.place(name);check(not grow,'pending tinsert returned')
  g.kind[d]=5;g.value[d]=fn
 for name in ['Lua 4.0','_VERSION','foreachvar']:intern(name)
 g.store('_VERSION',3,'Lua 4.0')
 for name in ['foreachvar','nextvar','rawgetglobal','rawsetglobal']:intern(name);counter+=48;g.store(name,5,0xf96b0c)
 for name,fn in host:counter+=32;intern(name);g.store(name,5,fn)
 counter+=53+256
 for name,fn in users:counter+=48;intern(name);g.store(name,5,fn)
 intern('_INPUT');counter+=24;intern('_OUTPUT');counter+=24
 check(counter==171150 and len(strings)==80 and g.free==18,'actual predecessor graph/counter')
 return g,counter
for v in json.loads(Path(a.vectors).read_text()):
 g,counter=predecessor();g.store('_INPUT',0,'external');check(v['b0']==counter+37+8 and v['ownedDelta']==96+17+512 and v['top']==1 and v['firstfree']==g.free==12,'normal totals')
 check(g.key[44]=='_INPUT' and g.key[18]=='foreach' and g.next[22]==18,'actual relocation')
 for i,row in enumerate(v['graph']):
  check(row['index']==i and row['key']==g.key[i] and row['next']==g.next[i],'node graph '+str(i))
  if g.kind[i]==5:check(int(row['closure'].rsplit('At',1)[1],16)==g.value[i] and not row['userdata'] and row['str'] is None,'closure identity '+str(i))
  elif g.kind[i]==3:check(row['str']==g.value[i] and row['closure'] is None and not row['userdata'],'string identity '+str(i))
  elif g.kind[i]==0:check(row['userdata'] and row['closure'] is None and row['str'] is None,'userdata identity '+str(i))
  for j,b in enumerate(row['bytes']):
   if j<4:kind=1;value=((1 if g.key[i] is None else 3)>>(8*j))&255
   elif j<8:kind=0;value=None
   elif j<16:kind=0 if g.key[i] is None else 3;value=None
   elif j<20:kind=1;value=(g.kind[i]>>(8*(j-16)))&255
   elif j<24:kind=0;value=None
   elif j<32:kind=0 if g.kind[i]==1 else 3;value=None
   else:kind=2 if g.next[i] is None else 3;value=0 if kind==2 else None
   check(b=={'value':value,'kind':kind},f'node byte {i}/{j}')
 for b in v['header']:
  i=b['at'];kind=0;value=None
  if i<4:kind=1;value=6 if i==0 else 0
  elif 8<=i<16:kind=3
  elif 16<=i<24 or 32<=i<36:kind=1;value=0
  elif 24<=i<32:kind=2;value=0
  check(b=={'at':i,'value':value,'kind':kind},'external header byte '+str(i))
 check(v['controlBit'] in [0,1] and v['externalBit'] in [0,1],'actual mapped address residues')
phases=json.loads(Path(a.phases).read_text());seen=set();moves=0
order=['Admitted','DestinationCaptured','LookupMiss','Allocated','MarkWritten','NextInitialized','LengthWritten','TagZeroWritten','PayloadWritten','Charged','NextLinked','HeadPublished','CountWritten','NewBucketsAllocated','FirstBucketCleared','BucketsCleared']
order+=['MoveSelected','MoveNextSaved','MoveHashRead','MoveNextWritten','MoveHeadWritten']*2
order+=['MovesCompleted','OldBucketReleased','ResizeCharged','SizeWritten','NewBucketPublished','TagWritten','StackPayloadWritten','StackTypeWritten','NormalReturn']
check([r['phase'] for r in phases]==order,'exact repeated traversal phase order')
for i,r in enumerate(phases):
 seen.add(r['phase']);check(r['step']==i,'phase step')
 expected=171150+(37 if 'Charged' in seen else 0)+(8 if 'ResizeCharged' in seen else 0)
 check(r['b0']==expected and r['size']==(2 if 'SizeWritten' in seen else 1) and r['count']==(2 if 'CountWritten' in seen else 1),'phase source fields '+r['phase'])
 check(r['oldReleased']==('OldBucketReleased'in seen) and r['newAllocated']==('NewBucketsAllocated'in seen) and r['top']==(2 if r['phase']=='NormalReturn'else 1),'phase lifetimes/top '+r['phase'])
 if r['header'] is not None:
  h=r['header'];check(h[0]['value']==(6 if 'TagWritten'in seen else 0 if 'TagZeroWritten'in seen else None),'tag only after bucket migration')
  for b in h:
   j=b['at'];kind=0;value=None
   if j<4 and 'TagZeroWritten'in seen:kind=1;value=(6 if j==0 else 0) if 'TagWritten'in seen else 0
   elif 8<=j<16 and 'PayloadWritten'in seen:kind=3
   elif 16<=j<24 and 'LengthWritten'in seen:kind=1;value=0
   elif 24<=j<32 and 'NextInitialized'in seen:
    if 'NextLinked'in seen and 'MoveNextWritten'not in seen:kind=3
    else:kind=2;value=0
   elif 32<=j<36 and 'MarkWritten'in seen:kind=1;value=0
   check(b=={'at':j,'value':value,'kind':kind},f'phase header byte {r["phase"]}/{j}')
 check(r['bucketStore']==(0xf8ecae if 'NewBucketPublished'in seen else 0xf8e9de),'source pointer publish order')
 c=r['controlBit'];e=r['externalBit'];check(c in [0,1] and e in [0,1],'phase live mapped residues')
 expected_old={'released':True,'heads':None} if i>=27 else {'released':False,'heads':[{'known':True,'value':'external' if i>=11 else 'control'}]}
 check(r['oldBucket']==expected_old,'actual old bucket publication/lifetime '+str(i))
 expected_new=None
 if i>=13:
  heads=[{'known':i>=14,'value':None},{'known':i>=15,'value':None}]
  if i>=20:heads[e]={'known':True,'value':'external'}
  if i>=25:heads[c]={'known':True,'value':'control'}
  expected_new={'released':False,'heads':heads}
 check(r['newBucket']==expected_new,'actual new bucket clear/insert order '+str(i))
 check(r['controlNext']=={'known':True,'value':'external' if i>=24 and c==e else None},'control next rewrite '+str(i))
 expected_external=None if i<3 else {'known':i>=5,'value':'control' if 10<=i<19 else None}
 check(r['externalNext']==expected_external,'external next initialization/link/rewrite '+str(i))
 check(r['owned']==1153+(96 if i>=3 else 0)+(34 if i>=13 else 0)-(17 if i>=27 else 0),'actual dual bucket backing held '+str(i))
 check(r['stackString']==('_OUTPUT' if i<32 else None) and r['stackUserdata']==(None if i<32 else 'external'),'actual stack payload changes before type '+str(i))
 for j,b in enumerate(r['stack1']):
  kind=1 if j<4 else 0 if j<8 else 2;value=(3 if i<33 and j==0 else 0) if j<4 else None
  check(b=={'value':value,'kind':kind},f'stack word/reference prefix {i}/{j}')
# Source audit checks a deliberately small capability boundary: only the NEW owner can create/close its resource.
newpaths=['server/GS/LuaFreshTable/New_TemporaryInputOwner.cs','server/GS/LuaFreshTable/Recovered_StdioUserdata.cs','server/GS/LuaFreshTable/Recovered_UserdataValue.cs','server/GS/LuaContextArrayOwned/Recovered_StdioInputInitialization.cs']
for path in newpaths:
 text=(repo/path).read_text();check(not any(x in text for x in ['DllImport','LibraryImport','Marshal.Read','Console.OpenStandard','Stream.Null','fclose(']),'no native/resource substitution '+path)
 if 'TemporaryInputOwner' not in path:check(not any(x in text for x in ['new FileStream','File.Open','ReadAsync','WriteAsync','.Read(','WriteAll','ReadAll']),'initializer no resource content API '+path)
text=(repo/newpaths[0]).read_text();check('FileMode.CreateNew' in text and 'FileOptions.DeleteOnClose' in text and 'GCHandleType.Pinned'in text and 'Interlocked.Exchange'in text,'real owned test resource and idempotent lease cleanup')
result={'status':'STDIO_INPUT_SOURCE_MODEL_PASS','checks':checks,'sourcePins':58,'normalVectors':len(json.loads(Path(a.vectors).read_text())),'phases':len(phases),'originalNativeExecution':False,'originalFilePointerObserved':False,'mappedTopologyOnly':True}
out=Path(a.output);out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
