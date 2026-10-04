#!/usr/bin/env python3
from pathlib import Path
import argparse,json,struct,re,subprocess
from compatibility import contract,validate_payload,validate_foundation,sha
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--trace',required=True);p.add_argument('--failures',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/lua-reference-records/evidence';checks=0

def check(v,m):
 global checks
 checks+=1
 if not v:raise AssertionError(m)
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed original ELF');ph=struct.unpack_from('<Q',b,32)[0];step,count=struct.unpack_from('<HH',b,54);segments=[]
for i in range(count):
 t,fl,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segments.append((va,off,size))
def read(at,n):
 for va,off,size in segments:
  if va<=at and at-va+n<=size:return b[off+at-va:off+at-va+n]
 raise AssertionError('unmapped original address')
w=json.loads((e/'elf-witness.json').read_text())
for r in w['ranges']:
 raw=bytes.fromhex(r['hex']);check(read(int(r['address'],16),len(raw))==raw and sha(raw)==r['sha256'],'exact complete original range '+r['label']);check(int(r['address'],16)+len(raw)==int(r['endExclusive'],16),'range bounds')
check(w['ranges'][0]['sha256']=='011bce9de188bd0286505f497540cfb8ca2c0313660c8b426aaada456e32ed09','399-byte save');check(w['ranges'][1]['sha256']=='304f30a495b335777bd4c9b85c4dd7aff44dde81a619d299d7a22fea6e59d6ba','79-byte release');r=w['errorLiteral'];check(read(int(r['address'],16),25)==bytes.fromhex(r['hex'])==b'reference table overflow\0' and sha(bytes.fromhex(r['hex']))==r['sha256'],'actual error literal')
ins=[(0xf8648e,'4883e810'),(0xf86492,'8b00'),(0xf86494,'83f801'),(0xf86497,'750c'),(0xf86499,'c745ecffffffff'),(0xf864a0,'e945010000'),(0xf864a9,'8b80a4000000'),(0xf864af,'83f8ff'),(0xf864cf,'4863d0'),(0xf864db,'48c1e003'),(0xf864e3,'8b5010'),(0xf864ea,'8990a4000000'),(0xf864ff,'4863d0'),(0xf86511,'48c70424fdffff7f'),(0xf86520,'41b818000000'),(0xf86526,'b901000000'),(0xf8653d,'48899098000000'),(0xf8654f,'488d5018'),(0xf86557,'488990b0000000'),(0xf86562,'8b80a0000000'),(0xf8656b,'8d5001'),(0xf86572,'8990a0000000'),(0xf8659e,'488b12'),(0xf865a1,'4883ea10'),(0xf865a5,'488b0a'),(0xf865a8,'488908'),(0xf865ab,'488b5208'),(0xf865af,'48895008'),(0xf865d5,'837dd400'),(0xf865db,'b8fcffffff'),(0xf865e2,'b8feffffff'),(0xf865e7,'894210'),(0xf865ee,'488b00'),(0xf865f1,'488d50f0'),(0xf865f9,'488910'),(0xf865fc,'8b45ec'),(0xf8676e,'837df400'),(0xf86772,'783c'),(0xf86782,'4863d0'),(0xf8678e,'48c1e003'),(0xf867a0,'894210'),(0xf867aa,'8990a4000000'),(0xf8e67d,'48c7809800000000000000'),(0xf8e68c,'c780a000000000000000'),(0xf8e69a,'c780a4000000ffffffff')]
for at,h in ins:check(read(at,len(bytes.fromhex(h))).hex()==h,'instruction '+hex(at))
check(0xf864a0+5+struct.unpack_from('<i',read(0xf864a1,4))[0]==0xf865ea,'known type1 bypasses all array fields to pop');check(0xf86772+2+struct.unpack('b',read(0xf86773,1))[0]==0xf867b0,'negative release bypasses receiver dereference')
calls=[(0xf86531,0xf8af60),(0xf8afb5,0xf89a38),(0xf8afe6,0xf8b0a0),(0xf8b001,0xf8b008),(0xf8e548,0xf861af),(0xf8e559,0xf86477)]
for at,dest in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack_from('<i',raw,1)[0]==dest,'call '+hex(at))
for start,end,expected in[(0xf86477,0xf86606,[0xf8af60]),(0xf86763,0xf867b2,[]),(0xf8af60,0xf8b008,[0xf89a38,0xf8b0a0,0xf8b008])]:
 asm=subprocess.check_output(['objdump','-d','-Mintel','--start-address='+hex(start),'--stop-address='+hex(end),a.elf],text=True);check([int(x,16)for x in re.findall(r'\bcall\s+([0-9a-f]+)\s+<',asm)]==expected and len(re.findall(r'\bcall\s+',asm))==len(expected),'complete callee set '+hex(start))
check(0xf8653d<0xf86557<0xf86562<0xf86572<0xf8659e<0xf865a8<0xf865af<0xf865e7<0xf865ee<0xf865f9,'exact publication/charge/re-read/count/copy/status/pop order');check(0xf86772<0xf86778<0xf867a0<0xf867aa,'negative guard before receiver; old head copy before new head store')
sh=struct.unpack_from('<Q',b,40)[0];stride,nsec=struct.unpack_from('<HH',b,58);secs=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*stride)for i in range(nsec)];syms=[]
for sec in secs:
 if sec[1]not in[2,11]:continue
 for at in range(sec[4],sec[4]+sec[5],sec[9]):syms.append(struct.unpack_from('<IBBHQQ',b,at)[4])
for at in[0xf86477,0xf86763]:check(at not in syms,'no exact function symbol '+hex(at))
c=contract(repo);validate_payload(repo,c);check(validate_foundation(a.foundation_repo,c),'exact integrated variant');rows=json.loads((e/'dependency-baseline.json').read_text())['files']
for r in rows:check(sha((Path(a.foundation_repo)/r['path']).read_bytes())==r['sha256'],'entire historical dependency unchanged '+r['path'])
check(c['changes']==[],'no shared-source edits or reverse patch')
# Independent state model consumes only action inputs and fresh-table input identities.
records=[];head=-1;capacity=0;counter=128;table_id=0;growths=0;reuses=0;trace=json.loads(Path(a.trace).read_text());check(len(trace)==120,'120 actual owned-state events')
for r in trace:
 resized=False
 if r['action']=='release':
  index=r['index'];check(0<=index<len(records)and records[index]['status']in[-4,-2],'valid independent release input');records[index]['status']=head;head=index
 else:
  check(r['pushedTableId']==table_id,'actual new table input sequence');counter+=200
  if head!=-1:index=head;head=records[index]['status'];reuses+=1
  else:
   index=len(records);next_count=index+1
   if ((index^next_count)>index)and(index==0 or next_count>=4):
    capacity=4
    while capacity<=next_count:capacity*=2
    resized=True;growths+=1
   records.append({});counter+=24
  records[index]={'tableId':table_id,'status':-2 if r['mode']==0 else-4};table_id+=1
 expected={'index':index,'count':len(records),'head':head,'capacity':capacity,'counter':counter,'top':0,'backing':capacity*(48+struct.calcsize('P')),'reallocated':resized,'records':records}
 for key,v in expected.items():check(r[key]==v,'independent free-list/copy model '+str(r['step'])+' '+key)
failures=json.loads(Path(a.failures).read_text());check(len(failures)==3,'three actual growth failures')
for r in failures:
 expected={'count':3,'head':-1,'capacity':4,'counter':1000,'top':1,'originalReturn':None,'oldReleased':False,'backing':4*(48+struct.calcsize('P'))}
 for key,v in expected.items():check(r[key]==v,'preserved growth failure '+r['mode']+' '+key)
result={'status':'REFERENCE_RECORDS_SOURCE_AND_MODEL_PASS','checks':checks,'originalCodeRanges':len(w['ranges']),'originalCodeBytes':976,'literalBytes':25,'instructions':len(ins),'directCalls':len(calls),'exactHistoricalDependencies':len(rows),'existingProductionFilesChanged':0,'traceEvents':len(trace),'modelFreshTables':table_id,'modelReferenceCount':len(records),'modelGrowthEvents':growths,'modelReuseEvents':reuses,'growthFailureFixtures':len(failures),'nativeOrLuaExecuted':False,'vmReady':False};Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
