#!/usr/bin/env python3
from pathlib import Path
import argparse,json,struct
from compatibility import contract,validate_payload,validate_foundation,sha,EVIDENCE
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--vectors',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];checks=0
def check(v,m):
 global checks
 checks+=1
 if not v:raise AssertionError(m)
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed ELF');ph=struct.unpack_from('<Q',b,32)[0];step,n=struct.unpack_from('<HH',b,54);segs=[]
for i in range(n):
 t,f,o,v,p,s,m,z=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segs.append((v,o,s))
def read(at,n):
 for v,o,s in segs:
  if v<=at and at-v+n<=s:return b[o+at-v:o+at-v+n]
 raise ValueError('unmapped original bytes')
w=json.loads((repo/EVIDENCE/'elf-witness.json').read_text())
for row in w['ranges']:
 raw=bytes.fromhex(row['hex']);check(read(int(row['address'],16),len(raw))==raw and sha(raw)==row['sha256'],'whole original range '+row['label'])
 check(int(row['endExclusive'],16)-int(row['address'],16)==len(raw),'exact bounds')
entries=w['registrationTable']['entries'];check(len(entries)==35,'source loop35')
for i,row in enumerate(entries):
 raw=read(0x1c1dd80+i*16,16);ptr,fn=struct.unpack('<QQ',raw);check(raw.hex()==row['recordHex']and ptr==int(row['nameAddress'],16)and fn==int(row['functionAddress'],16),'original record')
 check(read(ptr,len(bytes.fromhex(row['nameNulHex']))).hex()==row['nameNulHex'],'original name')
for row,target in zip(w['jumpTables'],[0xf8f13d,0xf8b15d]):
 at=int(row['address'],16);raw=read(at,32);check(raw.hex()==row['hex']and at+struct.unpack_from('<i',raw,12)[0]==target,'actual string type3 dispatch')
instructions=[(0xf8fa5f,'483b45f0'),(0xf8fa63,'0f8685000000'),(0xf8fa88,'7464'),(0xf8fa8a,'eb0c'),(0xf8fafa,'48895020'),(0xf8fb06,'48895020'),(0xf8fb1d,'488908'),(0xf8fb24,'48895008'),(0xf8fb30,'8b00'),(0xf8fb53,'7416'),(0xf8fb5d,'488d50d8'),(0xf8fb65,'48895010'),(0xf8fb69,'ebbd'),(0xf92d49,'488908'),(0xf92d50,'48895008'),(0xf929fd,'0f8e89000000')]
for at,h in instructions:check(read(at,len(bytes.fromhex(h))).hex()==h,'instruction '+hex(at))
calls=[(0xf8f9de,0xf8f0dc),(0xf8fa17,0xf8b0c6),(0xf8fa77,0xf8f0dc),(0xf8fb7a,0xf8f87b),(0xf92d36,0xf8f9bc),(0xf9fb8f,0xf85b35),(0xf9fbae,0xf86223)]
for at,dest in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack('<i',raw[1:])[0]==dest,'actual call')
def hash_s(s):
 h=len(s)
 for x in s.encode():h=(h^(((h<<5)+(h>>2)+x)&((1<<64)-1)))&((1<<64)-1)
 return h
names=[e['name']for e in entries[:23]];fns=[int(e['functionAddress'],16)for e in entries[:23]]
words='and break do else elseif end for function if local nil not or repeat return then until while'.split()
def cold(raw):return 240+40+40*32+(1024 if raw==0 else raw+20)*16+16+sum(len(x)+37 for x in words)+8*31+6*128+40+40*4+24+32+len('_ERRORMESSAGE')+37
vectors=json.loads(Path(a.vectors).read_text())
for v in vectors:
 label=v['name'];raw=int(label.split('-')[-1])if label.startswith('normal-')else 1 if label=='full-stack'else 10000
 keys=[None]*32;values=[None]*32;links=[None]*32;keys[6]='_ERRORMESSAGE';values[6]=0xf8e328;free=31;backing=0
 b0=cold(raw);strings=19;closures=1;top=0;buckets=32;completed=0;rows=[];seen={'_ERRORMESSAGE'}
 if label=='resize-limit':
  strings+=13;b0+=sum(len('existing-extra-'+str(i))+37 for i in range(13))
 if label=='full-stack':closures+=21;b0+=21*32;top=20
 else:
  cap=int(label.split('-')[-1])+1 if label.startswith('closure-limit-')else 999
  stringCap=int(label.split('-')[-1])if label.startswith('string-limit-')else 999
  for i,name in enumerate(names):
   if closures>=cap:break
   closures+=1;b0+=32;top=1
   if name not in seen:
    if strings>=stringCap:break
    seen.add(name);strings+=1;b0+=len(name)+37
    if strings>buckets:
     if label in ['resize-limit','newtag-resize-budget']:break
     b0+=8*buckets;buckets*=2
   mp=hash_s(name)&31;hit=mp
   while hit is not None and keys[hit]!=name:hit=links[hit]
   if hit is not None:destination=hit;kind='NormalExistingValueCopied';moved=0
   else:
    if label=='node-budget':break
    destination=mp;kind='NormalNilMainValueCopied'
    if keys[mp]is not None:
     if mp>free and hash_s(keys[mp])&31!=mp:
      check(i==22 and name=='settag'and mp==27 and free==25 and keys[mp]=='rawsettable','first actual relocation frontier');break
     if label=='link-budget':break
     backing=128;links[free]=links[mp];links[mp]=free;destination=free;kind='NormalChainValueCopied'
    keys[destination]=name;moved=0
    while keys[free]is not None:
     check(free>0,'no node rehash before fixed frontier');free-=1;moved+=1
   values[destination]=fns[i];rows.append((i,destination,kind,moved));top=0;completed+=1
 check(v['CompletedEntries']==completed and v['counter']==b0 and v['strings']==strings and v['closures']==closures and v['top']==top and v['e8']==-1 and v['bucketSize']==buckets and v['firstfree']==free and v['linkBacking']==backing,'independent source count/accounting/firstfree '+label)
 for row in v['nodes']:
  i=row['index'];actual=int(row['value'].rsplit('At',1)[1],16)if row['value']is not None else None
  check(row['key']==keys[i]and actual==values[i]and row['next']==links[i],'actual whole graph '+label+'/'+str(i))
 for i,destination,kind,moved in rows:
  e=v['entries'][i];check(e['destination']==destination and e['write']==kind and e['freeMoves']==moved and e['Popped'],'actual source destination and scan '+label+'/'+str(i))
  check(bool(e['linkHead'])==bool(e['linkTail'])==(kind=='NormalChainValueCopied'),'actual source link flags')
  trace=[x['Address']for x in v['trace']if x['Entry']==i];order=[0xf9fb8f,0xf86237,0xf8624c,0xf92c91,0xf92cc2 if i==1 else 0xf92d36,0xf8626f,0xf9fbb3];check([trace.index(x)for x in order]==sorted(trace.index(x)for x in order),'per-entry outer source order')
 for i,e in enumerate(v['entries']):
  if e['identity']is not None:check(int(e['identity'].rsplit('At',1)[1],16)==fns[i],'fixed original function identity')
  if e['hash']is not None:check(e['hash']==hash_s(names[i]),'original record name hash')
 if label.startswith('normal-'):check(v['CurrentEntry']==22 and v['UnreachedSourceAddress']==0xf8fa8a and v['phase']=='PendingRelocationAtF8fa8a'and not v['entries'][22]['Popped']and v['entries'][22]['write']=='RelocationBranchUnimplemented','terminal real23rd prefix')
c=contract(repo);validate_payload(repo,c);check(validate_foundation(a.foundation_repo,c),'exact reviewed after graph')
source=(repo/'server/GS/LuaFreshTable/Recovered_NodeChains.cs').read_text()
for bad in ['DllImport','Marshal.','unsafe','IntPtr(','RootAt50 =','_b0 =']:check(bad not in source,'no substitute source mechanism '+bad)
result={'status':'NODE_CHAINS_SOURCE_MODEL_PASS','checks':checks,'ranges':len(w['ranges']),'bytes':sum(len(bytes.fromhex(r['hex']))for r in w['ranges']),'registrationRecords':35,'jumpTables':2,'instructions':len(instructions),'calls':len(calls),'vectors':len(vectors),'nativeExecution':False};Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
