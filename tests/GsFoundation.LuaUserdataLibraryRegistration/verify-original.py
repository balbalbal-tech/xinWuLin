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
 raw=bytes.fromhex(row['hex']);check(read(int(row['address'],16),len(raw))==raw and sha(raw)==row['sha256'],'range '+row['label'])
instructions=[(0xf99208,'beffffffff'),(0xf99231,'ba01000000'),(0xf9926b,'837dec08'),(0xf9926f,'7693'),(0xf85379,'488b18'),(0xf84bdb,'781b'),(0xf84bfc,'488b00'),(0xf84c02,'4863d2'),(0xf84c05,'48c1e204'),(0xf85390,'488913'),(0xf85397,'48894308'),(0xf853cf,'488910'),(0xf89cf8,'4883c002'),(0xf89cfc,'48c1e004'),(0xf89d29,'48895008'),(0xf89d35,'48895048'),(0xf89d41,'48895010'),(0xf89d4e,'6689501a'),(0xf89d68,'488990b0000000'),(0xf923ef,'488910'),(0xf9241e,'48891c02'),(0xf92426,'48894c0208'),(0xf92445,'48895008'),(0xf92450,'c70005000000'),(0xf9248a,'488910'),(0xf924c8,'488910'),(0xf924cf,'66c740180100'),(0xf8626f,'488910'),(0xf92d49,'488908'),(0xf92d50,'48895008'),(0xf8faae,'48895020'),(0xf8fae4,'48c7402000000000')]
for at,h in instructions:check(read(at,len(bytes.fromhex(h))).hex()==h,'instruction '+hex(at))
calls=[(0xf99210,0xf85365),(0xf85388,0xf84bcc),(0xf853bb,0xf88cca),(0xf9923c,0xf85b35),(0xf85b59,0xf92498),(0xf924b7,0xf923ae),(0xf923ca,0xf89ce4),(0xf89d14,0xf8b008),(0xf99262,0xf86223),(0xf99282,0xf85aec),(0xf99293,0xf86477)]
for at,target in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack('<i',raw[1:])[0]==target,'call '+hex(at))
for addr,key in [(0x1c1dd80,'registrationTable'),(0x1c1e080,'hostRegistrationTable'),(0x1c1e140,'userdataRegistrationTable')]:
 rows=w[key]['entries']if key=='registrationTable'else w[key]
 for i,row in enumerate(rows):
  raw=read(addr+16*i,16);ptr,fn=struct.unpack('<QQ',raw);name=bytes.fromhex(row.get('nameNulHex',row.get('nulHex')))
  check(raw.hex()==row['recordHex']and fn==int(row['functionAddress'],16)and read(ptr,len(name))==name and name==row['name'].encode()+b'\0','actual table record '+hex(addr)+'/'+str(i))
new=w['userdataRegistrationTable'];check([(r['name'],int(r['functionAddress'],16))for r in new]==list(zip(['appendto','closefile','flush','openfile','read','readfrom','seek','write','writeto'],[0xf97c97,0xf97973,0xf9867e,0xf97a65,0xf98157,0xf97c4b,0xf9855b,0xf983fa,0xf97c71])),'nine actual functions')
check(read(0x1c1e060,8)==struct.pack('<Q',0x1580780)and read(0x1580780,7)==b'_INPUT\0'and w['inputName']['nulHex']=='5f494e50555400','actual INPUT pointer and bytes')
def hs(s):
 h=len(s)
 for c in s.encode():h=(h^(((h<<5)+(h>>2)+c)&((1<<64)-1)))&((1<<64)-1)
 return h
class Table:
 def __init__(self,size):self.size=size;self.key=[None]*size;self.value=[None]*size;self.kind=[1]*size;self.ids=[None]*size;self.next=[None]*size;self.free=size-1
 def place(self,key):
  main=hs(key)&(self.size-1);hit=main
  while hit is not None:
   if self.key[hit]==key:return hit,False,None,'existing'
   hit=self.next[hit]
  dest=main;move=None;kind='nil'
  if self.key[main] is not None:
   home=hs(self.key[main])&(self.size-1)
   if main>self.free and home!=main:
    pred=home
    while self.next[pred]!=main:pred=self.next[pred]
    move=(main,self.free,pred);kind='relocated';self.next[pred]=self.free
    for field in ['key','value','kind','next','ids']:getattr(self,field)[self.free]=getattr(self,field)[main]
    self.next[main]=None
   else:self.next[self.free]=self.next[main];self.next[main]=self.free;dest=self.free;kind='chain'
  self.key[dest]=key
  while self.key[self.free] is not None:
   if self.free==0:return dest,True,move,kind
   self.free-=1
  return dest,False,move,kind
 def value_at(self,d,kind,value,identity):self.kind[d]=kind;self.value[d]=value;self.ids[d]=identity
words='and break do else elseif end for function if local nil not or repeat return then until while'.split()
def initial(raw):
 strings=words+['_ERRORMESSAGE'];logical=1024 if raw==0 else raw+20
 counter=240+40+40*32+logical*16+16+sum(len(x)+37 for x in words)+8*31+6*128+40+40*4+24+32+len('_ERRORMESSAGE')+37
 table=Table(32);table.key[6]='_ERRORMESSAGE';table.value_at(6,5,0xf8e328,0);cid=1;bucket=32
 def intern(name):
  nonlocal counter,bucket
  if name in strings:return
  strings.append(name);counter+=len(name)+37
  if len(strings)>bucket:counter+=bucket*8;bucket*=2
 for row in w['registrationTable']['entries']:
  key=row['name'];counter+=32;intern(key);d,grow,move,kind=table.place(key)
  if grow:
   old=table;table=Table(64);counter+=1280
   for i in range(32):
    if old.kind[i]==1:continue
    dest,g,_,_=table.place(old.key[i]);check(not g,'old normal reinsert');table.value_at(dest,old.kind[i],old.value[i],old.ids[i])
   d,grow,_,_=table.place(key);check(not grow,'actual pending tinsert')
  table.value_at(d,5,int(row['functionAddress'],16),cid);cid+=1
 for name in ['Lua 4.0','_VERSION','foreachvar']:intern(name)
 d,_,_,_=table.place('_VERSION');table.value_at(d,3,'Lua 4.0',None)
 for name in ['foreachvar','nextvar','rawgetglobal','rawsetglobal']:
  intern(name);counter+=48;d,g,_,_=table.place(name);check(not g,'normal compatibility');table.value_at(d,5,0xf96b0c,cid);cid+=1
 for row in w['hostRegistrationTable']:
  name=row['name'];counter+=32;intern(name);d,g,_,_=table.place(name);check(not g,'normal host');table.value_at(d,5,int(row['functionAddress'],16),cid);cid+=1
 counter+=53+256
 check(cid==51 and len(strings)==69 and table.free==34 and bucket==128,'actual userdata predecessor')
 return table,strings,counter
vectors=json.loads(Path(a.vectors).read_text());destinations=[43,31,29,28,5,25,53,13,21]
for v in vectors:
 label=v['name'];raw=int(label.split('-')[-1])if label.startswith('normal-')else 10000;t,strings,counter=initial(raw)
 cap=int(label.split('-')[-1])if label.startswith('closures-')else 4096;bytecap=int(label.split('-')[-1])if label.startswith('backing-')else 1024*1024;strcap=int(label.split('-')[-1])if label.startswith('strings-')else 16384
 closures=51;backing=3424;top=1;completed=0;phase='PendingStringReferenceAtF99293';rows=[];cell1=None;cell1kind=None
 for i,entry in enumerate(new):
  row=dict(copy='NormalReturn',closurePhase='Stopped',key=None,function=None,closureId=None,intern=None,tag=None,write=None,destination=None,**{'from':None,'to':None,'pred':None,'Popped':False});top=2;cell1='userdata';cell1kind=0
  if closures>=cap or backing+104>bytecap:phase='ClosureStopped';rows.append(row);break
  name=entry['name'];fn=int(entry['functionAddress'],16);cid=closures;closures+=1;backing+=104;counter+=48;cell1=cid;cell1kind=5;row.update(closurePhase='NormalReturn',function=fn,closureId=cid)
  if len(strings)>=strcap:phase='KeyInternStopped';row['intern']='CountBudgetRejected';rows.append(row);break
  check(name not in strings,'normal new key');strings.append(name);counter+=len(name)+37;row.update(key=name,intern='NewObjectReturned',tag=1)
  if label in ['metadata-1023-256-80480','metadata-1024-255-80480']:
   phase='NodeStopped';row['write']='MetadataBudgetRejected'if '1023'in label else'NewLinkMetadataBudgetRejected';row['destination']=None if '1023'in label else 43;rows.append(row);break
  d,g,move,kind=t.place(name);check(not g and d==destinations[i],'normal new placement '+name);t.value_at(d,5,fn,cid);row.update(destination=d,write={'nil':'NormalNilMainValueCopied','chain':'NormalChainValueCopied','relocated':'NormalRelocatedValueCopied'}[kind],Popped=True)
  if move:row.update(zip(['from','to','pred'],move))
  rows.append(row);completed+=1;top=1
 if completed==9:
  if label=='metadata-1024-256-80479' or len(strings)>=strcap:phase='InputPushStopped'
  else:strings.append('_INPUT');counter+=43;top=2;cell1='_INPUT';cell1kind=3
 while len(rows)<9:rows.append(dict(copy=None,closurePhase=None,key=None,function=None,closureId=None,intern=None,tag=None,write=None,destination=None,**{'from':None,'to':None,'pred':None,'Popped':False}))
 for field,want in [('phase',phase),('CompletedEntries',completed),('CurrentEntry',completed),('strings',len(strings)),('closures',closures),('top',top),('b0',counter),('firstfree',t.free),('bucketSize',128),('closureBacking',backing)]:check(v[field]==want,label+' '+field)
 for i,row in enumerate(v['entries']):
  actual=row.copy();actual['function']=int(actual['function'].rsplit('At',1)[1],16)if actual['function']else None
  for field,want in rows[i].items():check(actual[field]==want,label+' entry'+str(i)+' '+field)
 for row in v['graph']:
  i=row['index'];fn=int(row['closure'].rsplit('At',1)[1],16)if row['closure']else None
  for field,want in [('key',t.key[i]),('type',t.kind[i]),('next',t.next[i]),('closureId',t.ids[i]),('str',t.value[i]if t.kind[i]==3 else None),('upvalue',t.key[i]if t.value[i]==0xf96b0c else None),('userdata',t.ids[i]is not None and t.ids[i]>=51)]:check(row[field]==want,label+' node'+str(i)+' '+field)
  check(fn==(t.value[i]if t.kind[i]==5 else None),label+' function '+str(i))
 check(v['cells'][0]['type']==0 and v['cells'][0]['userdata'],'original control userdata remains')
 check(v['cells'][1]['type']==cell1kind and v['cells'][1]['userdata']==(cell1=='userdata')and v['cells'][1]['closure']==(cell1 if isinstance(cell1,int)else None)and v['cells'][1]['str']==(cell1 if cell1=='_INPUT'else None),'reached actual cell1 '+label)
 check(sum(x['Address']==0xf8626f for x in v['trace'])==completed,'each actual global pop '+label)
 if phase=='PendingStringReferenceAtF99293':check(v['stop']==0xf99293,'precise next gap')
phases=json.loads((Path(a.vectors).parent/'phase-vectors.json').read_text());copy=['Admitted','DestinationCaptured','SourceLocated','WordCopied','ReferenceCopied','NormalReturn'];closure=['Admitted','Published','MarkWritten','CountWritten','Charged','TopReduced','WordCopied','ReferenceCopied','StackPayloadWritten','StackTypeWritten','TopAdvanced','FunctionWritten','NormalReturn'];check(len(phases)==19,'all normal stages')
for v in phases:
 domain=v['domain'];i=(copy if domain=='copy'else closure).index(v['phase']);counter=initial(10000)[2];top=1 if domain=='copy'and i<5 else 2 if domain=='copy'else 1 if 5<=i<10 else 2
 check(v['top']==top and v['counter']==counter+(48 if domain=='closure'and i>=4 else 0),domain+' phase source state '+str(i))
 if domain=='closure':
  check(v['closures']==51+(i>=1)and v['backing']==3424+(104 if i>=1 else 0),'phase true closure ownership')
  values=[None]*48;kinds=[0]*48
  if i>=1:kinds[8:16]=[3]*8
  if i>=2:kinds[16:24]=[3]*8
  if i>=3:values[26:28]=[1,0];kinds[26:28]=[1,1]
  if i>=6:values[32:36]=[0]*4;kinds[32:36]=[1]*4
  if i>=7:kinds[40:48]=[3]*8
  if i>=11:kinds[0:8]=[4]*8
  if i>=12:values[24:26]=[1,0];kinds[24:26]=[1,1]
  expected=[]if i==0 else[{'at':j,'value':values[j],'kind':kinds[j]}for j in range(48)]
  check(v['bytes']==expected,'phase all48 raw knownness '+str(i))
  expectedtype=5 if i>=9 else 0;expecteduserdata=i<8;expectedclosure=51 if i>=8 else None
 else:expectedtype=0 if i>=3 else None;expecteduserdata=i>=4;expectedclosure=None
 cell=v['cells'][1];check(cell['type']==expectedtype and cell['userdata']==expecteduserdata and cell['closure']==expectedclosure,'phase stack stores '+domain+str(i))
 for cell in v['cells']:
  ci=cell['index'];tag=0 if ci==0 else expectedtype if ci==1 else None;pointer=ci==0 or ci==1 and (expecteduserdata or expectedclosure is not None)
  for byte in cell['bytes']:
   at=byte['at'];kind=1 if at<4 and tag is not None else 2 if at>=8 and pointer else 0;value=(tag if at==0 else 0)if at<4 and tag is not None else None
   check(byte=={'at':at,'value':value,'kind':kind},domain+' phase'+str(i)+' cell'+str(ci)+' byte'+str(at))
c=contract(repo);validate_payload(repo,c);validate_foundation(a.foundation_repo,c)
result={'status':'USERDATA_LIBRARY_SOURCE_MODEL_PASS','checks':checks,'vectors':len(vectors),'phaseVectors':len(phases),'ranges':len(w['ranges']),'sourceBytes':sum(len(bytes.fromhex(r['hex']))for r in w['ranges']),'instructions':len(instructions),'calls':len(calls),'wholeGraphSlots':64,'sourceChargeDelta':866,'trackedBackingDelta':1804,'nextStop':'0xf99293','nativeExecution':False};Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
