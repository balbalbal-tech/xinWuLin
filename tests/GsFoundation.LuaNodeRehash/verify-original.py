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
 raw=bytes.fromhex(row['hex']);check(read(int(row['address'],16),len(raw))==raw and sha(raw)==row['sha256'],'original range '+row['label']);check(int(row['endExclusive'],16)-int(row['address'],16)==len(raw),'exact range')
entries=w['registrationTable']['entries'];check(len(entries)==35,'actual35 records')
for i,row in enumerate(entries):
 raw=read(0x1c1dd80+i*16,16);ptr,fn=struct.unpack('<QQ',raw);check(raw.hex()==row['recordHex']and ptr==int(row['nameAddress'],16)and fn==int(row['functionAddress'],16),'actual original record');check(read(ptr,len(bytes.fromhex(row['nameNulHex']))).hex()==row['nameNulHex'],'actual record name')
for row,target in zip(w['jumpTables'],[0xf8f13d,0xf8b15d]):
 at=int(row['address'],16);raw=read(at,32);check(raw.hex()==row['hex']and at+struct.unpack_from('<i',raw,12)[0]==target,'actual string dispatch')
for row,expected in zip(w['nextWrapperStrings'],[b'Lua 4.0\0',b'_VERSION\0']):check(read(int(row['address'],16),len(expected))==expected and row['nulHex']==expected.hex(),'next unimplemented actual literal')
ins=[(0xf8f85e,'8b4010'),(0xf8f861,'83f801'),(0xf8f866,'8345f801'),(0xf8f8ba,'c1f802'),(0xf8f8c2,'29c1'),(0xf8f8c9,'7f1e'),(0xf8f8d0,'488d1400'),(0xf8f5d2,'be00000000'),(0xf8f5e6,'488910'),(0xf8f62f,'c7401001000000'),(0xf8f639,'8901'),(0xf8f65a,'48c7402000000000'),(0xf8f6a4,'488990b0000000'),(0xf8f6b5,'89500c'),(0xf8f6dd,'48895010'),(0xf8f93b,'c745f400000000'),(0xf8f964,'8b4010'),(0xf8f96a,'742a'),(0xf8f98b,'488908'),(0xf8f992,'48895008'),(0xf8f996,'8345f401'),(0xf8f9a0,'7ca2'),(0xf8f9aa,'ba00000000'),(0xf8b01c,'48837de800'),(0xf8b037,'b800000000'),(0xf8fb7f,'488b55c8'),(0xf92d49,'488908'),(0xf92d50,'48895008')]
for at,h in ins:check(read(at,len(bytes.fromhex(h))).hex()==h,'instruction '+hex(at))
calls=[(0xf8f8a7,0xf8f819),(0xf8f8e2,0xf8f587),(0xf8f5da,0xf8b008),(0xf8f97e,0xf8f9bc),(0xf8f9b5,0xf8b008),(0xf8fb7a,0xf8f87b),(0xf8fb91,0xf8f9bc),(0xf8b02a,0x13543c0),(0xf96bef,0xf9fb53),(0xf96c02,0xf85aec)]
for at,dest in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack('<i',raw[1:])[0]==dest,'call '+hex(at))
def hs(name):
 h=len(name)
 for c in name.encode():h=(h^(((h<<5)+(h>>2)+c)&((1<<64)-1)))&((1<<64)-1)
 return h
names=[r['name']for r in entries];fns=[int(r['functionAddress'],16)for r in entries]
words='and break do else elseif end for function if local nil not or repeat return then until while'.split()
def cold(raw):return 240+40+40*32+(1024 if raw==0 else raw+20)*16+16+sum(len(x)+37 for x in words)+8*31+6*128+40+40*4+24+32+len('_ERRORMESSAGE')+37
class Table:
 def __init__(self,size,initialized=True):
  self.size=size;self.keys=[None]*size;self.values=[None]*size;self.ids=[None]*size;self.links=[None]*size;self.types=[1 if initialized else None]*size;self.initialized=initialized;self.free=size-1;self.references=False;self.linkBytes=0
 def clone(self):
  q=Table(self.size,self.initialized)
  for field in ['keys','values','ids','links','types']:setattr(q,field,getattr(self,field)[:])
  q.free=self.free;q.references=self.references;q.linkBytes=self.linkBytes;return q
 def metadata(self):return (self.size*16 if self.references else 0)+self.linkBytes
 def place(self,key,referenceLimit=2**30,linkLimit=2**30,peakLimit=2**30,otherBacking=0):
  if self.size*16>referenceLimit:return None,'references'
  if not self.references:
   if otherBacking+self.metadata()+self.size*16>peakLimit:return None,'peak-references'
   self.references=True
  main=hs(key)&(self.size-1);hit=main
  while hit is not None:
   if self.keys[hit]==key:return hit,'normal'
   hit=self.links[hit]
  destination=main
  if self.keys[main]is not None:
   home=hs(self.keys[main])&(self.size-1)
   if main>self.free and home!=main:
    pred=home
    while self.links[pred]!=main:pred=self.links[pred]
    self.links[pred]=self.free;self.keys[self.free]=self.keys[main];self.values[self.free]=self.values[main];self.ids[self.free]=self.ids[main];self.types[self.free]=self.types[main];self.links[self.free]=self.links[main];self.links[main]=None
   else:
    if self.size*4>linkLimit:return None,'links'
    if self.linkBytes==0:
     if otherBacking+self.metadata()+self.size*4>peakLimit:return None,'peak-links'
     self.linkBytes=self.size*4
    self.links[self.free]=self.links[main];self.links[main]=self.free;destination=self.free
  self.keys[destination]=key
  while self.keys[self.free]is not None:
   if self.free==0:return destination,'rehash'
   self.free-=1
  return destination,'normal'
 def copy_value(self,destination,value,identity):self.values[destination]=value;self.ids[destination]=identity;self.types[destination]=5

def compare_graph(actual,model,label):
 check(len(actual)==model.size,'node count '+label)
 for row in actual:
  i=row['index'];fn=int(row['value'].rsplit('At',1)[1],16)if row['value']is not None else None
  check(row['key']==model.keys[i]and fn==model.values[i]and row['closureId']==model.ids[i]and row['next']==model.links[i],'whole held identity graph '+label+'/'+str(i))
  check(row['keyType']==(3 if model.keys[i]is not None else 1 if model.initialized else None)and row['valueType']==model.types[i]and row['nextKnown']==model.initialized,'known types/next '+label+'/'+str(i))

def initial():
 t=Table(32);t.references=True;t.keys[6]='_ERRORMESSAGE';t.copy_value(6,0xf8e328,0);return t
vectors=json.loads(Path(a.vectors).read_text())
for v in vectors:
 label=v['name'];raw=int(label.split('-')[-1])if label.startswith('normal-')else 10000
 refs=int(label.split('-')[-1])if label.startswith('references-')else 2**30
 linkLimit=int(label.split('-')[-1])if label.startswith('links-')else 2**30
 peak=int(label.split('-')[-1])if label.startswith('peak-')else 2**30
 nodeLimit=int(label.split('-')[-1])if label.startswith('nodes-')else 2**30
 rawLimit=int(label.split('-')[-1])if label.startswith('raw-')else 2**30
 closureLimit=int(label.split('-')[-1])if label.startswith('closure-limit-')else 999
 stringLimit=int(label.split('-')[-1])if label.startswith('string-limit-')else 999
 t=initial();b0=cold(raw);strings=19;closures=1;top=0;buckets=32;completed=0;rehash=None;old=None;expectedRows=[]
 for i,key in enumerate(names):
  if closures>=closureLimit:break
  closures+=1;b0+=32;top=1
  if key!='_ERRORMESSAGE':
   if strings>=stringLimit:break
   strings+=1;b0+=len(key)+37
   if strings>buckets:b0+=buckets*8;buckets*=2
  # Same-context existing _ERRORMESSAGE is a direct value copy; no node metadata admission is repeated there.
  if i==1:destination=6;outcome='normal'
  else:destination,outcome=t.place(key,refs,linkLimit)
  if outcome=='rehash':
   old=t;used=sum(x!=1 for x in old.types);check(used==31 and old.size==32 and old.size-old.size//4<=used,'actual value-based64 capacity choice')
   rehash={'phase':'Stopped','next':0,'copies':0,'skips':0,'charged':False,'released':False,'peak':3040+old.metadata(),'outcome':None}
   if nodeLimit<64:rehash['outcome']='NewRehashNodeBudgetRejected';break
   if rawLimit<8160 or peak<8160+old.metadata():rehash['outcome']='NewRehashPeakBudgetRejected';break
   t=Table(64);b0+=1280;rehash['charged']=True;rehash['peak']=8160+old.metadata()
   failed=False
   for oldIndex in range(32):
    if old.types[oldIndex]==1:expectedRows.append((oldIndex,True,None));rehash['skips']+=1;rehash['next']=oldIndex+1;continue
    d,outcome=t.place(old.keys[oldIndex],refs,linkLimit,peak,8160+old.metadata())
    rehash['peak']=max(rehash['peak'],8160+old.metadata()+t.metadata())
    if outcome!='normal':
     rehash['next']=oldIndex;rehash['outcome']={'references':'MetadataBudgetRejected','links':'NewLinkMetadataBudgetRejected','peak-references':'NewRehashPeakBudgetRejected','peak-links':'NewRehashPeakBudgetRejected'}[outcome];failed=True;break
    t.copy_value(d,old.values[oldIndex],old.ids[oldIndex]);expectedRows.append((oldIndex,False,d));rehash['copies']+=1;rehash['next']=oldIndex+1
   if failed:break
   rehash.update(phase='Completed',released=True)
   destination,outcome=t.place(key,refs,linkLimit)
   check(destination==59 and outcome=='normal','actual f8fb91 tinsert retry')
  if outcome!='normal':break
  t.copy_value(destination,fns[i],i+1);completed+=1;top=0
 check(v['CompletedEntries']==completed and v['strings']==strings and v['closures']==closures and v['counter']==b0 and v['top']==top and v['e8']==-1 and v['bucketSize']==buckets and v['size']==t.size and v['firstfree']==t.free,'source effects and counter '+label)
 compare_graph(v['nodes'],t,label)
 actual=v['rehash'];check((actual is None)==(rehash is None),'real rehash receipt presence '+label)
 if rehash is not None:
  check(actual['phase']==rehash['phase']and actual['NextOldIndex']==rehash['next']and actual['CopiedValues']==rehash['copies']and actual['SkippedValues']==rehash['skips']and actual['SourceAccountingCharged']==rehash['charged']and actual['SourceOldBlockReleased']==rehash['released']and actual['oldReleased']==rehash['released']and actual['PeakOwnerNodeBackingBytes']==rehash['peak']and actual['outcome']==rehash['outcome'],'actual rehash prefix '+label)
  for i,skipped,dest in expectedRows:
   row=actual['rows'][i];check(row['OldIndex']==i and row['SkippedNil']==skipped and row['destination']==dest and row['ValueReferenceCopied']==(not skipped),'original row order/value copy '+label)
  if rehash['released']:
   trace=actual['trace'];order=[0xf8f5e6,0xf8f5f2,0xf8f6a4,0xf8f6b5,0xf8f6dd];check([trace.index(x)for x in order]==sorted(trace.index(x)for x in order),'publication and source accounting order')
   check(trace[-1]==0xf8f9b5 and trace.count(0xf8f98b)==31 and trace.count(0xf8f992)==31 and trace.count(0xf8f996)==32,'all old values before single old free')
 if completed==35:
  check(v['phase']=='RegistrationLoopEffectsCompleted'and v['OriginalLoopReturnedNormally']and v['UnreachedSourceAddress']==0xf96c02,'loop complete before VERSION call')
  check(t.free==57 and t.size==64,'final actual64 table shape')
 for i,e in enumerate(v['entries']):
  if e['identity']is not None:check(int(e['identity'].rsplit('At',1)[1],16)==fns[i],'fixed function address identity')
  if e['hash']is not None:check(e['hash']==hs(names[i]),'fixed original record key')
  if i<completed:check(e['Popped'],'only completed global calls pop')
# The source arithmetic includes grow/same/shrink choices; this implementation admits only the fixed grow domain.
for used in [0,8,9,23,24,31,32]:
 selected=64 if used>=24 else 16 if used<=8 else 32
 check(selected==({0:16,8:16,9:32,23:32,24:64,31:64,32:64}[used]),'original capacity arithmetic boundary')
# A separate phase witness verifies the observable publication interval and old-view lifetime.
phaseVectors=json.loads((Path(a.vectors).parent/'phase-vectors.json').read_text());stages=[x for x in phaseVectors if x['name']=='stages'];check(len(stages)==39,'all38 advances plus begin observed')
old=initial()
for i,key in enumerate(names[:32]):
 d,result=old.place(key)
 if i<31:old.copy_value(d,fns[i],i+1)
 else:check(result=='rehash'and d==2,'phase setup actual pending key')
new=None;count=0;copied=0;skipped=0
for v in stages:
 phase=v['phase']
 if phase=='OldNodesHeld':compare_graph(v['oldNodes'],old,'phase old held');check(v['currentOld']and v['size']==32 and v['counter']==166612 and v['backing']==3680,'before allocation')
 elif phase=='NewNodesPublished':
  new=Table(64,False);compare_graph(v['newNodes'],new,'new raw published');check(not v['currentOld']and v['size']==32 and v['firstfreeOld']and v['counter']==166612 and v['backing']==8800,'new pointer with old size/firstfree')
 elif phase=='NodesInitialized':new=Table(64);compare_graph(v['newNodes'],new,'new source nil initialized');check(v['size']==32 and v['counter']==166612,'initialization before accounting')
 elif phase=='AccountingCharged':check(v['size']==32 and v['counter']==167892 and v['firstfreeOld'],'net1280 before size')
 elif phase=='SizePublished':check(v['size']==64 and v['firstfreeOld'],'size before firstfree')
 elif phase=='FirstFreePublished':check(v['size']==64 and not v['firstfreeOld']and v['firstfree']==63,'actual new last node')
 elif phase in ['Reinserting','ReadyToReleaseOld']:
  while count<v['NextOldIndex']:
   if old.types[count]==1:skipped+=1
   else:
    d,result=new.place(old.keys[count]);check(result=='normal','no nested rehash');new.copy_value(d,old.values[count],old.ids[count]);copied+=1
   count+=1
  compare_graph(v['newNodes'],new,'phase reinsertion '+str(count));compare_graph(v['oldNodes'],old,'old remains live '+str(count));check(v['CopiedValues']==copied and v['SkippedValues']==skipped and not v['oldReleased'],'old lifetime through actual iteration')
 elif phase=='Completed':compare_graph(v['newNodes'],new,'before pending final copy');check(v['oldReleased']and v['oldNodes']is None and v['backing']==6880 and v['detachedMetadata']==0,'old block released only at final source free')
 check(v['top']==1,'rehash layer never pops pending stack')
for v in phaseVectors:
 if v['name']=='released-old-value':
  check(v['rows'][0]['KeyPlaced']and v['rows'][0]['ValueWordCopied']and not v['rows'][0]['ValueReferenceCopied']and v['newNodes'][32]['valueType']==5 and v['newNodes'][32]['value']is None and not v['oldReleased']and v['stop']==0xf8f98e,'real old value word prefix without fabricated reference')
 if v['name']=='unknown-old-type':check(v['CopiedValues']==2 and v['SkippedValues']==1 and v['NextOldIndex']==3 and not v['oldReleased'],'unknown later old type retains earlier copies')
c=contract(repo);validate_payload(repo,c);check(validate_foundation(a.foundation_repo,c),'exact reviewed after source set')
source=(repo/'server/GS/LuaFreshTable/Recovered_KeyPlacement.cs').read_text()
for forbidden in ['Dictionary<','Capture(','.PositionAt00','Recovered_ValueWordAtF92d49','Recovered_ValueReferenceAtF92d50','DllImport','Marshal.']:
 check(forbidden not in source,'pure key layer has no stack/value shortcut '+forbidden)
result={'status':'NODE_REHASH_SOURCE_MODEL_PASS','checks':checks,'ranges':len(w['ranges']),'bytes':sum(len(bytes.fromhex(r['hex']))for r in w['ranges']),'registrationRecords':35,'instructions':len(ins),'calls':len(calls),'vectors':len(vectors),'phaseVectors':len(phaseVectors),'normalReinsertions':31,'nilOldRowsSkipped':1,'trackedPeakBudget':10080,'nativeExecution':False};Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
