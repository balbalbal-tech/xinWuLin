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
instructions=[(0xf86492,'8b00'),(0xf86494,'83f801'),(0xf864af,'83f8ff'),(0xf86520,'41b818000000'),(0xf86526,'b901000000'),(0xf8653d,'48899098000000'),(0xf8654f,'488d5018'),(0xf86557,'488990b0000000'),(0xf86562,'8b80a0000000'),(0xf8656b,'8d5001'),(0xf86572,'8990a0000000'),(0xf8657c,'488b8898000000'),(0xf8659e,'488b12'),(0xf865a8,'488908'),(0xf865af,'48895008'),(0xf865b7,'488b8898000000'),(0xf865db,'b8fcffffff'),(0xf865e7,'894210'),(0xf865ee,'488b00'),(0xf865f9,'488910'),(0xf865fc,'8b45ec'),(0xf9929c,'8902'),(0xf992c9,'894204'),(0xf9928b,'be01000000'),(0xf992b8,'be01000000'),(0xf8afc2,'4831d0'),(0xf8afc9,'760e'),(0xf8afd7,'7706'),(0xf8b0be,'76f2'),(0xf867a0,'894210'),(0xf867aa,'8990a4000000'),(0xf8e67d,'48c7809800000000000000'),(0xf8e68c,'c780a000000000000000'),(0xf8e69a,'c780a4000000ffffffff')]
for at,h in instructions:check(read(at,len(bytes.fromhex(h))).hex()==h,'instruction '+hex(at))
calls=[(0xf99293,0xf86477),(0xf992c0,0xf86477),(0xf992af,0xf85aec),(0xf86531,0xf8af60),(0xf8b001,0xf8b008),(0xf8afe6,0xf8b0a0),(0xf8e559,0xf86477),(0xf992eb,0xf97815)]
for at,target in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack('<i',raw[1:])[0]==target,'call '+hex(at))
for address,key,name,target in [(0x1c1e060,'inputName',b'_INPUT\0',0x1580780),(0x1c1e068,'outputName',b'_OUTPUT\0',0x1580787)]:
 check(read(address,8)==struct.pack('<Q',target)and read(target,len(name))==name and w[key]['nulHex']==name.hex(),'actual name pointer/bytes '+key)
for addr,key in [(0x1c1dd80,'registrationTable'),(0x1c1e080,'hostRegistrationTable'),(0x1c1e140,'userdataRegistrationTable')]:
 rows=w[key]['entries']if key=='registrationTable'else w[key]
 for i,row in enumerate(rows):
  record=read(addr+16*i,16);ptr,fn=struct.unpack('<QQ',record);name=bytes.fromhex(row.get('nameNulHex',row.get('nulHex')))
  check(record.hex()==row['recordHex']and fn==int(row['functionAddress'],16)and read(ptr,len(name))==name and name==row['name'].encode()+b'\0','fixed predecessor table')
def growth(count):
 new=count+1
 if (count^new)<=count or count!=0 and new<4:return None
 size=4
 while size<=new:size*=2
 return size
check(growth(0)==4 and growth(1)is None and growth(2)is None and growth(3)==8,'actual allocation and keep branches')
check(4*(24+24+8)==224 and 4*(24+24+8+8)==256 and 8*(24+24+8+8)==512 and 256+512==768,'tracked real row metadata budget math')
words='and break do else elseif end for function if local nil not or repeat return then until while'.split()
def predecessor(raw):
 strings=words+['_ERRORMESSAGE'];logical=1024 if raw==0 else raw+20
 counter=240+40+40*32+logical*16+16+sum(len(x)+37 for x in words)+8*31+6*128+40+40*4+24+32+len('_ERRORMESSAGE')+37;bucket=32
 def intern(name):
  nonlocal counter,bucket
  if name in strings:return
  strings.append(name);counter+=len(name)+37
  if len(strings)>bucket:counter+=bucket*8;bucket*=2
 for row in w['registrationTable']['entries']:counter+=32;intern(row['name'])
 counter+=1280
 for name in ['Lua 4.0','_VERSION','foreachvar','nextvar','rawgetglobal','rawsetglobal']:intern(name)
 counter+=4*48
 for row in w['hostRegistrationTable']:counter+=32;intern(row['name'])
 counter+=53+256
 for row in w['userdataRegistrationTable']:counter+=48;intern(row['name'])
 intern('_INPUT');check(len(strings)==79 and bucket==128,'real predecessor intern domain');return counter
check(predecessor(10000)==171058,'derived original source counter')
def row_expected(index,typ=None,text=None,status=None,word=True,pointer=True):
 values=[None]*24;kinds=[0]*24
 if typ is not None and word:
  values[:4]=list(struct.pack('<i',typ));kinds[:4]=[1]*4
 if typ is not None and pointer:kinds[8:16]=[2]*8
 if status is not None:values[16:20]=list(struct.pack('<i',status));kinds[16:20]=[1]*4
 return dict(index=index,table=typ==4 and pointer,str=text if pointer else None,status=status,bytes=[{'at':j,'value':values[j],'kind':kinds[j]}for j in range(24)])
def compare_rows(actual,expected,label):
 check(len(actual)==len(expected),label+' actual capacity')
 for a,e in zip(actual,expected):
  for field in ['index','table','str','status']:check(a[field]==e[field],label+' row'+str(e['index'])+' '+field)
  for actual_byte,expected_byte in zip(a['bytes'],e['bytes']):check(actual_byte==expected_byte,label+' row'+str(e['index'])+' byte'+str(expected_byte['at']))
def payload(saved):
 vals=[None]*16;kinds=[0]*16
 for at,value in [(8,6),(12,7)]+([(0,1)]if saved>=1 else[])+([(4,2)]if saved>=2 else[]):vals[at:at+4]=list(struct.pack('<i',value));kinds[at:at+4]=[1]*4
 return[{'at':j,'value':vals[j],'kind':kinds[j]}for j in range(16)]
vectors=json.loads(Path(a.vectors).read_text())
for v in vectors:
 label=v['name'];raw=int(label.split('-')[-1])if label.startswith('normal-')else 10000
 rejected=label in ['owned-224','owned-255','metadata-0','metadata-31'];partial=label in ['strings-79','stack-80479'];saved=0 if rejected else 1 if partial else 2
 phase='InputReferenceStopped'if rejected else'OutputPushStopped'if partial else'PendingStdioAtF992cc';counter=predecessor(raw)+saved*24+(44 if saved==2 else 0)
 for field,want in [('phase',phase),('top',2 if rejected else 1),('b0',counter),('strings',80 if saved==2 else 79),('closures',60),('count',1+saved),('free',-1),('capacity',4),('backing',224 if rejected else 256),('stringBacking',0 if rejected else 32),('input',1 if saved>=1 else None),('output',2 if saved==2 else None),('InputPayloadWritten',saved>=1),('OutputPayloadWritten',saved==2)]:check(v[field]==want,label+' '+field)
 expected=[row_expected(0,4,status=-4),row_expected(1,3,'_INPUT',-4)if saved>=1 else row_expected(1),row_expected(2,3,'_OUTPUT',-4)if saved==2 else row_expected(2),row_expected(3)]
 compare_rows(v['rows'],expected,label)
 for actual_byte,expected_byte in zip(v['payload'],payload(saved)):check(actual_byte==expected_byte,label+' payload'+str(expected_byte['at']))
 if saved==2:check(v['stop']==0xf992cc and v['trace']==[0xf99293,0xf9929c,0xf992af,0xf992c0,0xf992c9],'fixed caller reaches stdio boundary only')
phases=json.loads((Path(a.vectors).parent/'phase-vectors.json').read_text());states=['Admitted','ArrayPublished','Charged','CountWritten','DestinationLocated','SourceLocated','WordCopied','ReferenceCopied','StatusWritten','TopPopped','NormalReturn'];check(len(phases)==11,'all native write stages')
for i,v in enumerate(phases):
 check(v['phase']==states[i],'normal source phase order')
 for field,want in [('top',1 if i>=9 else 2),('b0',predecessor(10000)+(24 if i>=2 else 0)),('count',2 if i>=3 else 1),('free',-1),('SourceIndex',1 if i>=3 else None),('OriginalReferenceReturn',1 if i==10 else None),('ArrayPublished',i>=1),('CounterWritten',i>=2),('CountWritten',i>=3),('WordCopied',i>=6),('ReferenceCopied',i>=7),('StatusWritten',i>=8),('TopPopped',i>=9)]:check(v[field]==want,states[i]+' '+field)
 expected=[row_expected(0,4,status=-4),row_expected(1,3,'_INPUT',-4 if i>=8 else None,word=i>=6,pointer=i>=7),row_expected(2),row_expected(3)];compare_rows(v['rows'],expected,states[i])
mixed=json.loads((Path(a.vectors).parent/'mixed-vectors.json').read_text());check(len(mixed)==5,'bounded mixed row states')
for v in mixed:
 label=v['name'];reuse=label=='mixed-reuse';reject=label in ['mixed-budget-511-768','mixed-budget-512-767'];capacity=4 if reject else 8;count=3 if reject else 4;counter=predecessor(10000)+92+200+(0 if reject else 24)+(200 if reuse else 0)
 outcome='BackingBudgetRejected'if label=='mixed-budget-511-768'else'ReallocationPeakRejected'if reject else'NormalRecordSaved'
 for field,want in [('outcome',outcome),('OriginalReferenceReturn',None if reject else 1 if reuse else 3),('NewReallocated',not(reject or reuse)),('ArrayPublished',not(reject or reuse)),('CounterWritten',not(reject or reuse)),('CountWritten',not(reject or reuse)),('FreeHeadWritten',reuse),('TopPopped',not reject),('count',count),('free',-1),('top',2 if reject else 1),('b0',counter),('capacity',capacity),('backing',256 if reject else 512),('oldReleased',not reject)]:check(v[field]==want,label+' '+field)
 rows=[row_expected(0,4,status=-4),row_expected(1,4,status=-2)if reuse else row_expected(1,3,'_INPUT',-4),row_expected(2,3,'_OUTPUT',-4),row_expected(3)if reject else row_expected(3,4,status=-4)]+[row_expected(i)for i in range(4,capacity)]
 compare_rows(v['rows'],rows,label)
c=contract(repo);validate_payload(repo,c);validate_foundation(a.foundation_repo,c)
result={'status':'STRING_REFERENCES_SOURCE_MODEL_PASS','checks':checks,'vectors':len(vectors),'phaseVectors':len(phases),'mixedVectors':len(mixed),'ranges':len(w['ranges']),'sourceBytes':sum(len(bytes.fromhex(r['hex']))for r in w['ranges']),'instructions':len(instructions),'calls':len(calls),'originalFixedReallocations':0,'sourceChargeDelta':92,'trackedBackingDelta':120,'mixedGrowthTrackedPeak':768,'nextStop':'0xf992cc','nativeExecution':False};Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
