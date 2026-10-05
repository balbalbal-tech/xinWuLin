#!/usr/bin/env python3
"""Independent source, full64-node graph, actual-residue bucket and source-prefix model."""
import argparse,copy,hashlib,json,struct
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation',required=True);p.add_argument('--vectors',required=True);p.add_argument('--phases',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/lua-stdio-output-aliases/evidence';foundation=Path(a.foundation);checks=0

def ck(ok,label):
 global checks
 checks+=1
 if not ok:raise AssertionError(label)
def sha(b):return hashlib.sha256(b).hexdigest()
b=Path(a.elf).read_bytes();ck(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed ELF');ph=struct.unpack_from('<Q',b,32)[0];step,n=struct.unpack_from('<HH',b,54);segments=[]
for i in range(n):
 t,f,o,v,pa,s,m,z=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segments.append((v,o,s))
def read(at,n):
 for v,o,s in segments:
  if v<=at and at-v+n<=s:return b[o+at-v:o+at-v+n]
 raise ValueError('unmapped')
w=json.loads((e/'elf-witness.json').read_text())
for row in w['ranges']:raw=read(int(row['start'],16),int(row['endExclusive'],16)-int(row['start'],16));ck(raw.hex()==row['hex']and sha(raw)==row['sha256'],'range '+row['label'])
for row in w['calls']:at=int(row['address'],16);raw=read(at,5);ck(raw[0]==0xe8 and at+5+struct.unpack('<i',raw[1:])[0]==int(row['target'],16),'source call')
for row in json.loads((e/'baseline-sources.json').read_text())['files']:
 raw=(foundation/row['path']).read_bytes();ck(sha(raw)==row['sha256']and len(raw)==row['bytes']and hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==row['blob'],'pinned '+row['path'])
seed=json.loads((foundation/'docs/gs-foundation/lua-stdio-input/evidence/input-vectors.json').read_text())[0]
def hs(s):
 h=len(s)
 for c in s.encode():h=(h^(((h<<5)+(h>>2)+c)&((1<<64)-1)))&((1<<64)-1)
 return h
def buckets(residue):
 old=[[],[]]
 for name in ['input','control']:old[residue[name]&1].insert(0,name)
 old[residue['output']&1].insert(0,'output');new=[[],[],[],[]]
 for chain in old:
  for name in chain:new[residue[name]].insert(0,name)
 return old,new
vectors=json.loads(Path(a.vectors).read_text())
for v in vectors:
 res=v['residues'];ck(all(x in range(4)for x in res.values()),'real mapped residues');old,new=buckets(res)
 ck(v['count']==3 and v['size']==4 and v['top']==1 and v['b0']==171335 and v['strings']==82 and v['backing']-v['beforeBacking']==304,'normal source/backing totals')
 ck(v['bucket']=={'released':False,'heads':[{'known':True,'value':chain[0]if chain else None}for chain in new]},'real new bucket heads')
 for name in ['control','input','output']:
  chain=new[res[name]];at=chain.index(name);ck(v[name+'Next']=={'known':True,'value':chain[at+1]if at+1<len(chain)else None},'true saved-next/reversal link '+name)
 nodes=[{'key':x['key'],'closure':x['closure'],'str':x['str'],'userdata':'input'if x['userdata']else None,'next':x['next']}for x in seed['graph']];free=12
 for index,(key,value,counter,delta)in enumerate([('_OUTPUT','output',171248,130),('_STDIN','input',171291,216),('_STDOUT','output',171335,304)]):
  main=hs(key)&63;ck(nodes[main]['key']is not None and hs(nodes[main]['key'])&63==main,'actual chain branch');dest=free;nodes[dest]['next']=nodes[main]['next'];nodes[main]['next']=dest;nodes[dest].update(key=key,closure=None,str=None,userdata=value)
  while nodes[free]['key']is not None:free-=1
  expected={'Name':key,'CounterAfter':counter,'FirstFreeAfter':free,'BackingAfter':v['beforeBacking']+delta,'GlobalPopped':True,'hit':index!=0,'value':value,'destination':dest}
  ck(v['rows'][index]==expected,'actual wrapper row '+key)
 ck(free==2,'stop before stderr/free exhaustion')
 for i,(actual,expected)in enumerate(zip(v['graph'],nodes)):
  ck(actual['index']==i and all(actual[k]==expected[k]for k in expected),'complete node graph '+str(i))
  valueType=5 if expected['closure']else 3 if expected['str']else 0 if expected['userdata']else 1
  for j,x in enumerate(actual['bytes']):
   kind=0;value=None
   if j<4:kind=1;value=((3 if expected['key']else 1)>>(8*j))&255
   elif 8<=j<16 and expected['key']:kind=3
   elif 16<=j<20:kind=1;value=(valueType>>(8*(j-16)))&255
   elif 24<=j<32 and valueType!=1:kind=3
   elif j>=32:kind=3 if expected['next']is not None else 2;value=None if kind==3 else 0
   ck(x=={'value':value,'kind':kind},f'node bytes {i}/{j}')
 for x in v['outputHeader']:
  j=x['at'];kind=0;value=None
  if j<4:kind=1;value=6 if j==0 else 0
  elif 8<=j<16:kind=3
  elif 16<=j<24 or 32<=j<36:kind=1;value=0
  elif 24<=j<32:
   link=v['outputNext']['value'];kind=3 if link else 2;value=None if link else 0
  ck(x=={'at':j,'value':value,'kind':kind},'output header knownness')
# Step model follows the source's repeated old-bucket traversal; addresses/residues are actual test observations.
phases=json.loads(Path(a.phases).read_text());ck(bool(phases),'phase trace present');res=phases[0]['residues'];old,newfinal=buckets(res);initial=[[],[]]
for name in ['input','control']:initial[res[name]&1].insert(0,name)
heads=[c[0]if c else None for c in initial];links={'control':None,'input':None,'output':None}
for chain in initial:
 for i,name in enumerate(chain):links[name]=chain[i+1]if i+1<len(chain)else None
newheads=[None]*4;newknown=[False]*4;current=None;saved=None;dest=None;seen=set();moved=0;ownedDelta=0;last=None
for r in phases:
 phase=r['phase'];seen.add(phase);oldIndex=r['OldBucketIndex']
 if phase=='OwnersAllocated':ownedDelta=16
 if phase=='Allocated':ownedDelta=104
 if phase=='OwnerArrayPublished':ownedDelta=96
 if phase=='NextLinked':links['output']=heads[res['output']&1]
 if phase=='HeadPublished':heads[res['output']&1]='output'
 if phase=='NewBucketsAllocated':ownedDelta=164
 if phase in ['BucketsClearing','BucketsCleared']:
  for j in range(r['ClearedBuckets']):newknown[j]=True
 if phase=='MoveSelected':
  current=heads[oldIndex] if last=='OldBucketRead'else saved
 if phase=='MoveNextSaved':saved=links[current]
 if phase=='MoveHashRead':dest=res[current]
 if phase=='MoveNextWritten':links[current]=newheads[dest]
 if phase=='MoveHeadWritten':newheads[dest]=current;moved+=1
 if phase=='OldBucketReleased':ownedDelta=130
 expectedB0=171195+(37 if 'Charged'in seen else 0)+(16 if 'ResizeCharged'in seen else 0)
 ck(r['b0']==expectedB0 and r['count']==(3 if 'CountWritten'in seen else 2) and r['size']==(4 if 'SizeWritten'in seen else 2),'source charge/count/size order '+phase)
 ck(r['ownedDelta']==ownedDelta,'held raw/knownness/ref arrays '+phase)
 ck(r['top']==(2 if phase=='NormalReturn'else 1),'top only after producer return')
 expectedOld={'released':True,'heads':None} if 'OldBucketReleased'in seen else {'released':False,'heads':[{'known':True,'value':h}for h in heads]}
 ck(r['oldBucket']==expectedOld,'old bucket lifetime/prefix '+phase)
 expectedNew=None if 'NewBucketsAllocated'not in seen else {'released':False,'heads':[{'known':newknown[i],'value':newheads[i]}for i in range(4)]}
 ck(r['newBucket']==expectedNew,'actual four head clears and publications '+phase)
 for name in ['control','input']:
  ck(r[name+'Next']=={'known':True,'value':links[name]},'old object next prefix '+name+'/'+phase)
 expectedOutput=None if 'Allocated'not in seen else {'known':'NextInitialized'in seen,'value':links['output']}
 ck(r['outputNext']==expectedOutput,'new output next prefix '+phase)
 if r['body']is not None:
  for x in r['body']:
   j=x['at'];kind=0;value=None
   if j<4 and 'TagZeroWritten'in seen:kind=1;value=6 if 'TagWritten'in seen and j==0 else 0
   elif 8<=j<16 and 'PayloadWritten'in seen:kind=3
   elif 16<=j<24 and 'LengthWritten'in seen:kind=1;value=0
   elif 24<=j<32 and 'NextInitialized'in seen:kind=3 if links['output']else 2;value=None if links['output']else 0
   elif 32<=j<36 and 'MarkWritten'in seen:kind=1;value=0
   ck(x=={'at':j,'value':value,'kind':kind},'partial header '+phase+'/'+str(j))
 ck(r['bucketStore']==(0xf8ecae),'source field80 store remains same address but old/new identity differs')
 last=phase
ck(moved==3 and phases[-1]['phase']=='NormalReturn'and newheads==[x[0]if x else None for x in newfinal],'both old buckets exhausted and three objects moved')
result={'status':'STDIO_OUTPUT_ALIASES_MODEL_PASS','checks':checks,'vectors':len(vectors),'phases':len(phases),'sourcePins':len(json.loads((e/'baseline-sources.json').read_text())['files']),'originalNativeExecution':False,'realAddressBitsNotExported':True};out=Path(a.output);out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
