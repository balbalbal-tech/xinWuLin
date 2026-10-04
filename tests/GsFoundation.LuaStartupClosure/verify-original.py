#!/usr/bin/env python3
from pathlib import Path
import argparse,json,struct,re,subprocess
from compatibility import contract,validate_payload,validate_foundation,baseline_bytes,sha
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--vectors',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/lua-startup-closure/evidence';checks=0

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
 raw=bytes.fromhex(r['hex']);check(read(int(r['address'],16),len(raw))==raw and sha(raw)==r['sha256'],'exact complete range '+r['label']);check(int(r['address'],16)+len(raw)==int(r['endExclusive'],16),'range bounds')
for i,h in enumerate(['39307ef67f7b80f2fcd9245de4b9532af683475288f1da4c233e02b585653710','5977f9884d52e5888a5f56939664170c5c65e6be3d157a83d5d4025b5b16fbe1','630a76029c48d61631a6f496d996b4b3168b75066a7441f414621ae191ec2436','fd2f17627d1526bed541a7d2195c7ff733f020fc332646728c252e90181b519c']):check(w['ranges'][i]['sha256']==h,'fixed whole source function'+str(i))
for r,text in zip(w['literals'],[b'(no message)\0',b'error: %s\n\0',b'_ERRORMESSAGE\0']):check(read(int(r['address'],16),len(text))==bytes.fromhex(r['hex'])==text and sha(text)==r['sha256'],'exact source literal')
ins=[(0xf8e648,'48c7404800000000'),(0xf89cf6,'4898'),(0xf89cf8,'4883c002'),(0xf89cfc,'48c1e004'),(0xf89d21,'488b5048'),(0xf89d29,'48895008'),(0xf89d35,'48895048'),(0xf89d41,'48895010'),(0xf89d4e,'6689501a'),(0xf89d56,'488b80b0000000'),(0xf89d60,'480355f0'),(0xf89d68,'488990b0000000'),(0xf923d7,'488b00'),(0xf923dd,'4863d2'),(0xf923e0,'48c1e204'),(0xf923e4,'48f7da'),(0xf923ef,'488910'),(0xf9242b,'837dd400'),(0xf9242f,'0f95c0'),(0xf92432,'836dd401'),(0xf92436,'84c0'),(0xf92438,'75ba'),(0xf9243e,'488b00'),(0xf92445,'48895008'),(0xf9244d,'488b00'),(0xf92450,'c70005000000'),(0xf9245a,'488b10'),(0xf92461,'488b4010'),(0xf92465,'4839c2'),(0xf92468,'7511'),(0xf9246e,'be01000000'),(0xf9247f,'488b00'),(0xf92482,'488d5010'),(0xf9248a,'488910'),(0xf924c8,'488910'),(0xf924cf,'66c740180100'),(0xf8e562,'ba00000000'),(0xf8e567,'488d35bafdffff'),(0xf89c15,'48895028'),(0xf89c79,'ffd0')]
for at,h in ins:check(read(at,len(bytes.fromhex(h))).hex()==h,'instruction '+hex(at))
calls=[(0xf85b59,0xf92498),(0xf924b7,0xf923ae),(0xf923ca,0xf89ce4),(0xf89d14,0xf8b008),(0xf92476,0xf88cca),(0xf8e571,0xf85b35),(0xf8e584,0xf86223),(0xf8e737,0xf89b9d),(0xf8e340,0xf856fa),(0xf89c55,0x44afe8)]
for at,dest in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack_from('<i',raw,1)[0]==dest,'exact direct call '+hex(at))
for start,end,expected in [(0xf85b35,0xf85b60,[0xf92498]),(0xf92498,0xf924d7,[0xf923ae]),(0xf923ae,0xf92498,[0xf89ce4,0xf88cca]),(0xf89ce4,0xf89d75,[0xf8b008])]:
 asm=subprocess.check_output(['objdump','-d','-Mintel','--start-address='+hex(start),'--stop-address='+hex(end),a.elf],text=True);check([int(x,16)for x in re.findall(r'\bcall\s+([0-9a-f]+)\s+<',asm)]==expected and len(re.findall(r'\bcall\s+',asm))==len(expected),'complete call set/no executed callback or GC '+hex(start))
check(0xf8e567+7+struct.unpack_from('<i',read(0xf8e56a,4))[0]==0xf8e328,'fixed startup function identity');check(0xf8e72d+7+struct.unpack_from('<i',read(0xf8e730,4))[0]==0xf8e38b,'different actual protected initializer function');check(0xf92468+2+struct.unpack('b',read(0xf92469,1))[0]==0xf9247b,'nonfull skips error helper');check(0xf92438+2+struct.unpack('b',read(0xf92439,1))[0]==0xf923f4,'copy loop descends after postdecrement, zero input skips all copies')
check(0xf89d29<0xf89d35<0xf89d41<0xf89d4e<0xf89d68,'actual object publication and charge sequence');check(0xf923ef<0xf92445<0xf92450<0xf92465<0xf92476<0xf9248a,'actual zero-pop/copy/type/compare/error/top sequence');check(0xf924b7<0xf924c8<0xf924cf,'function and kind follow completed stack callee')
# Original symbols only; nearby objdump captions are not names for these functions.
sh=struct.unpack_from('<Q',b,40)[0];stride,nsec=struct.unpack_from('<HH',b,58);secs=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*stride)for i in range(nsec)];syms=[]
for sec in secs:
 if sec[1]not in[2,11]:continue
 for at in range(sec[4],sec[4]+sec[5],sec[9]):syms.append(struct.unpack_from('<IBBHQQ',b,at)[4])
for at in [0xf85b35,0xf92498,0xf923ae,0xf89ce4,0xf8e328,0xf89b9d]:check(at not in syms,'no exact function symbol '+hex(at))
c=contract(repo);validate_payload(repo,c);check(validate_foundation(a.foundation_repo,c),'only exact integrated variant');rows=json.loads((e/'dependency-baseline.json').read_text())['files']
for r in rows:check(sha(baseline_bytes(a.foundation_repo,r['path'],c,True))==r['sha256'],'historical dependency exact after reverse '+r['path'])
check(len(c['changes'])==1 and len(c['changes'][0]['delta'])==3,'exact one-file three-fragment shared delta');check(c['changes'][0]['beforeSha256']=='7a393bfddbcf1a791cc603e8df740e7aa72597d366a5806cec883ff86dc6fc54','frozen previous StackTablePush whole bytes')
# Independent finite source model. Input only logical stack size/initial accounting and event index.
vectors=json.loads(Path(a.vectors).read_text());check(len(vectors)==180,'actual bounded trace180 events');seen=set()
for row in vectors:
 size,initial,index=row['size'],row['initial'],row['index'];full=index==size-1;key=(size,initial,index);check(key not in seen,'unique input event');seen.add(key)
 expected={'full':full,'counter':(initial+size*16+(index+1)*32)&((1<<64)-1),'top':index if full else index+1,'limit':size-1+(40 if full else 0),'count':index+1,'backing':(index+1)*64,'nextIsPrevious':True,'selfMark':True,'functionKnown':not full,'kind':None if full else 1,'upvalues':0,'topMinusZero':True,'topAdvanced':not full}
 for key,value in expected.items():check(row[key]==value,'independent source state '+str((size,initial,index))+' '+key)
check(len(seen)==sum([1,2,3,7,16,31])*3,'complete normal and full endpoints per initial counter')
result={'status':'STARTUP_CLOSURE_SOURCE_AND_MODEL_PASS','checks':checks,'originalRanges':len(w['ranges']),'originalCodeBytes':sum(len(bytes.fromhex(r['hex']))for r in w['ranges']),'literalBytes':sum(len(bytes.fromhex(r['hex']))for r in w['literals']),'instructions':len(ins),'directCalls':len(calls),'exactHistoricalDependencies':len(rows),'existingProductionFilesChanged':1,'exactSharedDeltaParts':3,'traceEvents':len(vectors),'normalEvents':sum(not r['full']for r in vectors),'fullErrorPrefixes':sum(r['full']for r in vectors),'nativeOrLuaExecuted':False,'vmReady':False};Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
