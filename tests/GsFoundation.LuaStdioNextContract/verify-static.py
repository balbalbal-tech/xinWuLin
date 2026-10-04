#!/usr/bin/env python3
"""Read-only ELF/dependency/graph verification. No native loading, resources, or .NET."""
import argparse,copy,hashlib,itertools,json,struct
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];ev=repo/'docs/gs-foundation/lua-stdio-next-contract/evidence';foundation=Path(a.foundation).resolve();output=Path(a.output).resolve();checks=0
if output==foundation or foundation in output.parents:raise ValueError('Output must be outside the read-only foundation tree')
def check(ok,label):
 global checks
 checks+=1
 if not ok:raise AssertionError(label)
def sha(b):return hashlib.sha256(b).hexdigest()
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','ELF pin');check(b[:6]==b'\x7fELF\x02\x01','ELF64 little endian');ph=struct.unpack_from('<Q',b,32)[0];stride,n=struct.unpack_from('<HH',b,54);segs=[]
for i in range(n):
 t,f,o,v,pa,s,m,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*stride)
 if t==1:segs.append((v,o,s))
def read(at,n):
 for v,o,s in segs:
  if v<=at and at-v+n<=s:return b[o+at-v:o+at-v+n]
 raise ValueError('unmapped VA '+hex(at))
w=json.loads((ev/'elf-witness.json').read_text());ranges=[(0xf992f0,0xf993b4),(0xf97815,0xf9785c),(0xf85b60,0xf85c1c),(0xf8efb2,0xf8f065),(0xf8ecb9,0xf8ed61),(0xf8eb3a,0xf8ecb9),(0xf8f9bc,0xf8fb98),(0xf8f819,0xf8f9bc)]
check([(int(x['start'],16),int(x['endExclusive'],16))for x in w['ranges']]==ranges,'fixed source ranges')
for row,(start,end) in zip(w['ranges'],ranges):raw=read(start,end-start);check(raw.hex()==row['hex'] and sha(raw)==row['sha256'],'source bytes '+row['label'])
check(sum(end-start for start,end in ranges)==2080,'2080 source bytes')
calls=[(0xf9930f,0xf97815),(0xf99333,0xf97815),(0xf99357,0xf97815),(0xf9937b,0xf97815),(0xf97842,0xf85b60),(0xf97855,0xf86223),(0xf8f047,0xf8eece),(0xf8ed5a,0xf8eb3a),(0xf8ec6a,0xf8b008),(0xf8f8a7,0xf8f819),(0xf8f8e2,0xf8f587),(0xf99393,0xf85b35),(0xf993af,0xf9020f)]
check([(int(x['address'],16),int(x['target'],16))for x in w['calls']]==calls,'fixed13 relative calls')
for row,(at,target) in zip(w['calls'],calls):raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack('<i',raw[1:])[0]==target and raw.hex()==row['hex'],'actual call '+hex(at))
loads=[(0xf992f7,0x1e8b408),(0xf99314,0x1e8e008),(0xf99338,0x1e8b408),(0xf9935c,0x1e8b7c8)]
check([(int(x['instruction'],16),int(x['got'],16))for x in w['loads']]==loads,'four exact GOT reads')
for row,(at,got) in zip(w['loads'],loads):raw=read(at,7);check(raw[:3]==b'\x48\x8b\x05' and at+7+struct.unpack('<i',raw[3:])[0]==got and raw.hex()==row['hex'] and read(at+7,3)==b'\x48\x8b\x10' and row['dereferenceAt']==hex(at+7),'GOT then FILE-variable dereference')
names=[('_OUTPUT',0x1580787),('_STDIN',0x1580b78),('_STDOUT',0x1580b7f),('_STDERR',0x1580b87)]
check([(x['name'],int(x['address'],16))for x in w['names']]==names,'four literal identities')
for row,(name,at) in zip(w['names'],names):raw=name.encode()+b'\0';check(read(at,len(raw))==raw and raw.hex()==row['hex'],'actual name '+name)
check(read(0x1c1e068,8)==struct.pack('<Q',0x1580787) and w['outputNamePointer']=={'address':'0x1c1e068','target':'0x1580787','hex':'8707580100000000'},'actual OUTPUT name pointer')
deps=json.loads((ev/'reviewed-dependencies.json').read_text());check(deps['manifestSha256']=='9f4d2c6f8046a732ece861add022384a75c68a5cb66d4a9c3f0f87ca43fc93f7' and len(deps['files'])==11,'reviewed first-input revision2')
for row in deps['files']:raw=(foundation/row['path']).read_bytes();check(sha(raw)==row['sha256'] and len(raw)==row['bytes'],'dependency '+row['path'])
observed=json.loads((ev/'symbolic-bucket-cases.json').read_text())['cases'];expected=[]
for c,i,o in itertools.product(range(4),repeat=3):
 residue={'control':c,'input':i,'output':o};old=[[],[]]
 for name in ['input','control']:old[residue[name]&1].insert(0,name)
 old[o&1].insert(0,'output');new=[[],[],[],[]];order=[]
 for bucket in old:
  for name in bucket:order.append(name);new[residue[name]].insert(0,name)
 check(sorted(x for bucket in new for x in bucket)==['control','input','output'],'all three identities retained once')
 check(all(residue[name]==j for j,bucket in enumerate(new)for name in bucket),'correct low-two-bit buckets')
 aliases={}
 for wanted in ['input','output']:
  trace=[]
  for name in new[residue[wanted]]:
   trace.append([name,'payload'])
   if name==wanted:trace.append([name,'tag6-match']);break
  else:raise AssertionError('missing alias')
  aliases[wanted]=trace;check(trace[-1]==[wanted,'tag6-match'],'exact positive alias object')
 expected.append({'residues':residue,'oldBucketsAfterInsert':old,'moveOrder':order,'newBuckets':new,'positiveAliasLookup':aliases})
check(observed==expected and len(expected)==64,'all64 recorded bucket cases match independently generated cases')
vectors=json.loads((foundation/'docs/gs-foundation/lua-stdio-input/evidence/input-vectors.json').read_text());v=vectors[0];nodes=[{'index':x['index'],'key':x['key'],'next':x['next'],'kind':5 if x['closure']else 3 if x['str']else 0 if x['userdata']else 1,'value':x['closure']or x['str']or('input'if x['userdata']else None)}for x in v['graph']];free=v['firstfree'];b0=v['b0'];strings=80;rows=[]
check(len(nodes)==64 and free==12 and b0==171195 and sum(x['kind']!=1 for x in nodes)==60,'actual accepted predecessor')
def hs(s):
 h=len(s)
 for c in s.encode():h=(h^(((h<<5)+(h>>2)+c)&((1<<64)-1)))&((1<<64)-1)
 return h
for name,value,resource,string in [('_OUTPUT','output',True,False),('_STDIN','input',False,True),('_STDOUT','output',False,True),('_STDERR','error',True,True)]:
 main=hs(name)&63;resident=nodes[main]['key'];dest=main;mode='nil';before=free
 if resident:
  home=hs(resident)&63;check(not(main>free and home!=main),'same-main chain branch; no relocation')
  mode='chain';nodes[free]['next']=nodes[main]['next'];nodes[main]['next']=free;dest=free
 nodes[dest]['key']=name
 while nodes[free]['key']is not None:
  if free==0:break
  free-=1
 grow=free==0 and nodes[free]['key']is not None
 if resource:b0+=37+(16 if name=='_OUTPUT'else 0)
 if string:strings+=1;b0+=len(name)+37
 if not grow:nodes[dest]['kind']=0;nodes[dest]['value']=value
 used=sum(x['kind']!=1 for x in nodes)
 rows.append({'name':name,'hash':hex(hs(name)),'main':main,'resident':resident,'destination':dest,'mode':mode,'firstfreeBefore':before,'firstfreeAfter':free,'rehashBeforeValue':grow,'nonNilValues':used,'newNodeCapacityRequired':128 if grow else None,'pendingValue':value if grow else None,'b0':b0,'strings':strings,'stackTop':2 if grow else 1,'nodes':copy.deepcopy(nodes)})
projection=json.loads((ev/'global-projection.json').read_text());check(projection['runtimeExecution']is False and len(projection['rows'])==4,'static global projection only')
for actual,expected in zip(projection['rows'],rows):
 for k in expected:
  if k=='nodes':
   for i,(x,y)in enumerate(zip(actual[k],expected[k])):check(x==y,'full node '+expected['name']+'/'+str(i))
  else:check(actual[k]==expected[k],'global result '+expected['name']+'/'+k)
check([(x['destination'],x['firstfreeAfter'],x['rehashBeforeValue'])for x in rows]==[(12,8,False),(8,7,False),(7,2,False),(2,0,True)],'exact three-call stop and next boundary')
check(rows[2]['b0']==171335 and rows[2]['strings']==82 and rows[3]['nonNilValues']==63 and rows[3]['nodes'][2]['kind']==1 and 63>=64-64//4,'pending stderr key/nil chooses128')
result={'status':'NEXT_STDIO_STATIC_VERIFY_PASS','checks':checks,'sourceRangeBytes':2080,'sourceRanges':8,'relativeCalls':13,'gotLoadDereferencePairs':4,'cStrings':4,'reviewedDependencies':11,'symbolicResidueCases':64,'globalRowsChecked':256,'runtimeImplementationWritten':False,'dotnetRun':False,'resourceOpened':False,'originalNativeExecution':False}
output.parent.mkdir(parents=True,exist_ok=True);output.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
