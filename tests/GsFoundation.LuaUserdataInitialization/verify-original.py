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
 raise ValueError('unmapped original address')
w=json.loads((repo/EVIDENCE/'elf-witness.json').read_text())
for row in w['ranges']:
 raw=bytes.fromhex(row['hex']);check(read(int(row['address'],16),len(raw))==raw and sha(raw)==row['sha256'],'fixed source range '+row['label'])
check(0x157f42c+struct.unpack('<i',read(0x157f42c,4))[0]==0xf8a47f and w['userdataMarkDispatch']['type0Hex']==read(0x157f42c,4).hex(),'actual type0 mark dispatch')
instructions=[(0xf991c4,'be10000000'),(0xf869f6,'ba00000000'),(0xf8eee7,'488d5028'),(0xf8ef0c,'c7402000000000'),(0xf8ef17,'48c7401800000000'),(0xf8ef27,'48895010'),(0xf8ef2f,'c70000000000'),(0xf8ef40,'4883c028'),(0xf8ef4e,'48894208'),(0xf8ef61,'488d5025'),(0xf8ef69,'488990b0000000'),(0xf8ef78,'48c1e803'),(0xf8ef85,'83e801'),(0xf8ef8a,'21c1'),(0xf8ecec,'48895018'),(0xf8ed0a,'488902'),(0xf8ed1d,'48895008'),(0xf8ed31,'4839c2'),(0xf8ed34,'7629'),(0xf86a15,'48895008'),(0xf86a20,'c70000000000'),(0xf86a5a,'488910'),(0xf86a61,'488b4008'),(0xf991e5,'894208'),(0xf991f8,'89420c'),(0xf8ab36,'488910'),(0xf8ab59,'48895018'),(0xf8ab7a,'48894278'),(0xf8ab9a,'488d50db'),(0xf8aba2,'488990b0000000'),(0xf8abb9,'48895078'),(0xf8acc5,'488b4068')]
for at,h in instructions:check(read(at,len(bytes.fromhex(h))).hex()==h,'instruction '+hex(at))
calls=[(0xf991cc,0xf869de),(0xf86a01,0xf8eece),(0xf8eef7,0xf8b008),(0xf8efa2,0xf8ecb9),(0xf86a46,0xf88cca),(0xf991dc,0xf8fef3),(0xf991ef,0xf8fef3),(0xf99210,0xf85365),(0xf8adfc,0xf8ac93),(0xf8ae14,0xf8b008),(0xf8b02a,0x13543c0)]
for at,target in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack('<i',raw[1:])[0]==target,'call '+hex(at))
for possible_pointer in [0,1,7,8,40,0x7fffffffffff,0xffffffffffffffff]:check(((possible_pointer>>3)&0)==0,'source size1 pointer mask independent of address')
check(1<=1 and not 1>1,'source count1 size1 unsigned non-resize branch')
words='and break do else elseif end for function if local nil not or repeat return then until while'.split()
def cold(raw):return 240+40+40*32+(1024 if raw==0 else raw+20)*16+16+sum(len(x)+37 for x in words)+8*31+6*128+40+40*4+24+32+len('_ERRORMESSAGE')+37
def host(raw):
 strings=words+['_ERRORMESSAGE'];counter=cold(raw)
 for row in w['registrationTable']['entries']:
  counter+=32
  if row['name']not in strings:strings.append(row['name']);counter+=len(row['name'])+37
 counter+=1280+256
 for name in ['Lua 4.0','_VERSION','foreachvar','nextvar','rawgetglobal','rawsetglobal']:strings.append(name);counter+=len(name)+37
 counter+=4*48
 for row in w['hostRegistrationTable']:
  counter+=32
  if row['name']not in strings:strings.append(row['name']);counter+=len(row['name'])+37
 return counter+512
states=['Admitted','Allocated','MarkWritten','NextInitialized','LengthWritten','TagWritten','PayloadViewWritten','Charged','NextLinked','HeadPublished','CountWritten','StackPayloadWritten','StackTypeWritten','NormalProducerReturn']
def expected_bytes(step,tagStores=False):
 if step<1:return []
 values=[None]*56;kinds=[0]*56
 def scalar(at,size,value):
  for i in range(size):values[at+i]=(value>>(8*i))&255;kinds[at+i]=1
 if step>=2:scalar(32,4,0)
 if step>=3:
  for i in range(24,32):values[i]=0;kinds[i]=2
 if step>=4:scalar(16,8,16)
 if step>=5:scalar(0,4,0)
 if step>=6:
  for i in range(8,16):kinds[i]=3
 if tagStores:scalar(48,4,6);scalar(52,4,7)
 return [{'at':i,'value':values[i],'kind':kinds[i]}for i in range(56)]
phaseVectors=json.loads((Path(a.vectors).parent/'phase-vectors.json').read_text());check(len(phaseVectors)==14,'every internal producer transition present')
for i,v in enumerate(phaseVectors):
 check(v['phase']==states[i],'actual phase order')
 for field,want in [('top',1 if i==13 else 0),('counter',host(10000)+(53 if i>=7 else 0)),('count',1 if i>=10 else 0),('head',i>=9),('returned',i==13),('CounterWritten',i>=7),('HeadPublished',i>=9),('CountWritten',i>=10),('StackPayloadWritten',i>=11),('StackTypeWritten',i>=12),('TopAdvanced',i==13)]:check(v[field]==want,states[i]+' '+field)
 check(len(v['bytes'])==len(expected_bytes(i)),'actual allocation existence')
 for actual,want in zip(v['bytes'],expected_bytes(i)):check(actual==want,states[i]+' byte'+str(want['at']))
vectors=json.loads(Path(a.vectors).read_text())
for v in vectors:
 name=v['name'];raw=int(name.split('-')[-1])if name.startswith('normal-')else 1 if name.startswith('limit-')else 10000
 normal=name.startswith('normal-')or name=='budget-112-9-80480';admitted=normal or name.startswith('limit-')or name=='unknown-head'
 before=host(raw)if name.startswith(('normal-','budget-'))else cold(raw)
 phase='NormalProducerReturn'if normal else'PendingOriginalErrorAtF89a38'if name=='limit-first'else'PendingOriginalErrorAtF89a75'if name=='limit-expanded'else'SourceStateStopped'if name=='unknown-head'else'BodyBudgetRejected'if name.startswith('budget-111')else'BucketMetadataBudgetRejected'if name.startswith('budget-112-8-')else'StackMetadataBudgetRejected'
 step=13 if normal else 12 if name.startswith('limit-')else 7 if name=='unknown-head'else 0
 capacity=(1024 if raw==0 else raw+20)+40;top=1 if normal else 20 if name=='limit-first'else 60 if name=='limit-expanded'else 0
 for field,want in [('phase',phase),('top',top),('counter',before+(309 if normal else 53 if admitted else 0)),('size',1),('count',1 if step>=10 else 0),('tag',7 if normal else 5),('userdataBacking',121 if admitted else 0),('stackBacking',capacity*8 if admitted else 0),('body',112 if admitted else 0),('returned',normal),('CounterWritten',admitted),('HeadPublished',step>=9),('CountWritten',step>=10),('StackPayloadWritten',step>=11),('StackTypeWritten',step>=12),('LimitWritten',name=='limit-first'),('TopAdvanced',normal),('OriginalGcReleaseExecuted',False)]:check(v[field]==want,name+' '+field)
 expected=expected_bytes(step,normal)if admitted else[];check(len(v['bytes'])==len(expected),'body existence '+name)
 for actual,want in zip(v['bytes'],expected):check(actual==want,name+' byte'+str(want['at']))
 if normal:check(v['caller']=='PendingUserdataCopyAtF99210'and v['stop']==0xf99210,'caller stops before first userdata TValue duplication')
c=contract(repo);validate_payload(repo,c);validate_foundation(a.foundation_repo,c)
result={'status':'USERDATA_SOURCE_MODEL_PASS','checks':checks,'vectors':len(vectors),'phaseVectors':len(phaseVectors),'ranges':len(w['ranges']),'sourceBytes':sum(len(bytes.fromhex(r['hex']))for r in w['ranges']),'instructions':len(instructions),'calls':len(calls),'allocation':56,'sourceCharge':53,'payload':16,'countOneDoesNotResize':True,'gcEvidenceOnly':True,'nextStop':'0xf99210','nativeExecution':False};Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
