#!/usr/bin/env python3
from pathlib import Path
import argparse,json,struct,re,subprocess
from compatibility import contract,validate_payload,validate_foundation,baseline_bytes,sha
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--vectors',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/lua-keyword-initialization/evidence';checks=0

def check(v,m):
 global checks
 checks+=1
 if not v:raise AssertionError(m)
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed ELF');ph=struct.unpack_from('<Q',b,32)[0];step,count=struct.unpack_from('<HH',b,54);segments=[]
for i in range(count):
 t,fl,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segments.append((va,off,size))
def read(at,n):
 for va,off,size in segments:
  if va<=at and at-va+n<=size:return b[off+at-va:off+at-va+n]
 raise AssertionError('unmapped address')
w=json.loads((e/'elf-witness.json').read_text())
for r in w['ranges']:
 raw=bytes.fromhex(r['hex']);check(read(int(r['address'],16),len(raw))==raw and sha(raw)==r['sha256'],'exact machine bytes '+r['label']);check(int(r['address'],16)+len(raw)==int(r['endExclusive'],16),'range end')
check(w['ranges'][0]['sha256']=='8a4f6cb8251bfb8e9dc6d053a8a65754264212bac58160963454cb745c72de95','complete92B function')
t=w['pointerTable'];raw=read(int(t['address'],16),144);check(raw.hex()==t['hex'] and sha(raw)==t['sha256']=='7ac00ab8429e55a202f9ac83a9868be30b9683f05cfa94925d4c5bb043a70367','actual QWORD pointer table');words=[]
for i,r in enumerate(t['rows']):
 ptr=struct.unpack_from('<Q',raw,i*8)[0];data=bytes.fromhex(r['terminatedHex']);check(r['index']==i and int(r['entryAddress'],16)==0x1c1e480+8*i and int(r['pointerAddress'],16)==ptr,'actual indexed entry');check(data[-1]==0 and 0 not in data[:-1] and read(ptr,len(data))==data and sha(data)==r['sha256'],'actual original C-string including NUL');check(r['field20Dword']==((i+3)&255),'DWORD add then zero-extend AL');words.append(data[:-1].decode('ascii'))
check(len(words)==18,'source comparison admits exactly0..17')
ins=[(0xf9d5d0,'c745f400000000'),(0xf9d5d7,'eb3f'),(0xf9d5dc,'4898'),(0xf9d5de,'488d14c500000000'),(0xf9d5e6,'488d05930ec800'),(0xf9d5ed,'488b1402'),(0xf9d600,'488945f8'),(0xf9d607,'83c003'),(0xf9d60a,'0fb6d0'),(0xf9d60d,'488b45f8'),(0xf9d611,'895020'),(0xf9d614,'8345f401'),(0xf9d618,'837df411'),(0xf9d61c,'7ebb'),(0xf9d61e,'c9c3')]
for at,h in ins:check(read(at,len(bytes.fromhex(h))).hex()==h,'exact instruction '+hex(at))
check(0xf9d5d7+2+struct.unpack('b',read(0xf9d5d8,1))[0]==0xf9d618,'initial jump to compare');check(0xf9d61c+2+struct.unpack('b',read(0xf9d61d,1))[0]==0xf9d5d9,'signed JLE backedge')
calls=[(0xf9d5fb,0xf8f065),(0xf8f07c,0x44b3d8),(0xf8f092,0xf8ed61),(0xf8e518,0xf88c20),(0xf8e524,0xf8e994),(0xf8e530,0xf9d5c4),(0xf8e53c,0xf8fe40),(0xf8e548,0xf861af)]
for at,dest in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack_from('<i',raw,1)[0]==dest,'direct call '+hex(at))
for start,end,expected in [(0xf9d5c4,0xf9d620,[0xf8f065]),(0xf8f065,0xf8f099,[0x44b3d8,0xf8ed61])]:
 asm=subprocess.check_output(['objdump','-d','-Mintel','--start-address='+hex(start),'--stop-address='+hex(end),a.elf],text=True);check([int(x,16)for x in re.findall(r'\bcall\s+([0-9a-f]+)\s+<',asm)]==expected and len(re.findall(r'\bcall\s+',asm))==len(expected),'complete finite call set')
sh=struct.unpack_from('<Q',b,40)[0];stride,nsec=struct.unpack_from('<HH',b,58);sections=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*stride)for i in range(nsec)];syms=[]
for sec in sections:
 if sec[1]not in[2,11]:continue
 for at in range(sec[4],sec[4]+sec[5],sec[9]):syms.append(struct.unpack_from('<IBBHQQ',b,at)[4])
for at in [0xf9d5c4,0xf8f065]:check(at not in syms,'no exact original symbol at '+hex(at))
c=contract(repo);validate_payload(repo,c);after=validate_foundation(a.foundation_repo,c);check(after,'exact integrated source set');rows=json.loads((e/'dependency-baseline.json').read_text())['files']
for r in rows:check(sha(baseline_bytes(a.foundation_repo,r['path'],c,after))==r['sha256'],'whole historical dependency '+r['path'])
source=(repo/'server/GS/LuaFreshTable/Recovered_KeywordInitialization.cs').read_text();literals=re.findall(r'(\d+) => "([a-z]+)\\0"u8',source);check(literals==[(str(i),word)for i,word in enumerate(words)],'production literals exactly match original data table')
check('while (index <= 0x11)'in source and 'Write32(32, unchecked((byte)(sourceIndex + 3)))'in source,'literal loop bound and actual marker writer')
mask=(1<<64)-1
def native_hash(data):
 h=len(data);step=(h>>5)|1
 for v in data[:len(data)//step]:h=(h^((h<<5)+(h>>2)+v))&mask
 return h
vectors=json.loads(Path(a.vectors).read_text());check(len(vectors)==40,'all normal/preexisting and36 independent failure fixtures')
for row in vectors:
 entries={};size=1;counter=256 if row['mode']=='normal' else 16;last_writes=0
 # Independent byte-key model supplies only inputs; never imports production node IDs, markers or count as state.
 def add(value):
  if value in entries:return False,0,0
  entries[value]=0
  return True,len(value.encode('ascii'))+37,31
 initial=[]
 if row['mode']=='preexisting':initial=list(reversed(words))
 elif row['mode']=='mixed':initial=words[::2]+['ordinary-user-string']
 elif row['mode']=='repeat':initial=words
 elif row['mode']=='after-insert':initial=[f'filler-{i:02d}'for i in range(32-row['stop'])]
 for value in initial:
  new,charge,last_writes=add(value);counter+=charge
  if new and len(entries)>size:counter+=size*8;size*=2
 if row['mode']=='repeat':
  for i,value in enumerate(words):entries[value]=i+3
 stop=row['stop'];last_out='ExistingObjectReturned'
 for i,value in enumerate(words):
  if row['mode']=='before-node'and i==stop:last_writes=0;last_out='CountBudgetRejected';break
  new,charge,last_writes=add(value);counter+=charge
  if row['mode']=='after-insert'and i==stop:last_out='ResizeCapacityBudgetRejected';break
  if new and len(entries)>size:counter+=size*8;size*=2;last_writes=2047
  entries[value]=i+3;last_out='NewObjectReturned'if new else'ExistingObjectReturned'
 expected_nodes=[{'value':v,'marker':m,'hash':native_hash(v.encode('ascii')),'length':len(v)}for v,m in sorted(entries.items())]
 expected={'completed':stop,'index':stop,'outcome':'StoppedBeforeCurrentMarker'if stop<18 else'NormalLoopEffectsCompleted','intern':last_out,'count':len(entries),'size':size,'counter':counter&mask,'sourceWrites':last_writes,'pending':row['mode']=='after-insert','nodes':expected_nodes}
 for key,value in expected.items():check(row[key]==value,'independent prefix model '+row['mode']+'/'+str(stop)+' '+key)
result={'status':'KEYWORD_SOURCE_AND_MODEL_PASS','checks':checks,'originalCodeRanges':len(w['ranges']),'originalCodeBytes':197,'pointerTableBytes':144,'originalTerminatedStringBytes':93,'directCalls':len(calls),'instructions':len(ins),'exactHistoricalDependencies':len(rows),'wholeFileReverseDeltas':1,'modelVectors':len(vectors),'beforeNodeFailures':18,'afterInsertFailures':18,'keywordLoopImplemented':True,'nativeOrLuaExecuted':False,'vmReady':False}
Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
