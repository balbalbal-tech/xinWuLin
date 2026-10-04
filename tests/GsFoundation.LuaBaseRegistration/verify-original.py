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
 t,fl,o,v,p,s,m,z=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segs.append((v,o,s))
def read(at,n):
 for v,o,s in segs:
  if v<=at and at-v+n<=s:return b[o+at-v:o+at-v+n]
 raise ValueError('unmapped original bytes')
w=json.loads((repo/EVIDENCE/'elf-witness.json').read_text())
for row in w['ranges']:
 raw=bytes.fromhex(row['hex']);check(read(int(row['address'],16),len(raw))==raw and sha(raw)==row['sha256'],'whole range '+row['label']);check(int(row['endExclusive'],16)-int(row['address'],16)==len(raw),'exact bounds')
entries=w['registrationTable']['entries'];check(len(entries)==35,'original35 not generic33')
for i,row in enumerate(entries):
 raw=read(0x1c1dd80+i*16,16);ptr,fn=struct.unpack('<QQ',raw)
 check(raw.hex()==row['recordHex']and ptr==int(row['nameAddress'],16)and fn==int(row['functionAddress'],16),'original record'+str(i))
 check(read(ptr,len(bytes.fromhex(row['nameNulHex']))).hex()==row['nameNulHex'],'original raw name'+str(i))
check(entries[33]['name']=='usepack'and entries[34]['name']=='curpack','actual GS additions')
ins=[(0xf96be0,'ba23000000'),(0xf9fb66,'c745fc00000000'),(0xf9fb84,'ba00000000'),(0xf9fbb3,'8345fc01'),(0xf9fbbd,'7cb0'),(0xf929fd,'0f8e89000000'),(0xf92c91,'488b4020'),(0xf92cc0,'7523'),(0xf92cd4,'488908'),(0xf92cdb,'48895008'),(0xf8fa49,'0f84c3000000'),(0xf8fa4f,'488b45d0'),(0xf8626f,'488910')]
for at,h in ins:check(read(at,len(bytes.fromhex(h))).hex()==h,'instruction '+hex(at))
calls=[(0xf67f5b,0xf8e590),(0xf67f7d,0xf96bd0),(0xf67f8c,0xf993bb),(0xf67f9b,0xf9bd8f),(0xf67faa,0xf99c36),(0xf67fb9,0xf651e4),(0xf96bef,0xf9fb53),(0xf9fb8f,0xf85b35),(0xf9fbae,0xf86223),(0xf8624c,0xf8f065),(0xf8625e,0xf92c3d),(0xf92c67,0xf929ba),(0xf92c82,0xf900d8),(0xf92d36,0xf8f9bc)]
for at,dest in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack('<i',raw[1:])[0]==dest,'call '+hex(at))
def hash_s(data):
 h=len(data);remaining=len(data);step=(len(data)>>5)|1;i=0
 while remaining>=step:h=(h^(((h<<5)+(h>>2)+data[i])&((1<<64)-1)))&((1<<64)-1);remaining-=step;i+=1
 return h
names=[row['name']for row in entries[:9]];hashes=[hash_s(s.encode())for s in names];slots=[x&31 for x in hashes]
check(slots==[15,6,19,22,13,20,16,24,22],'actual first collision in ninth entry');check(hash_s(b'_ERRORMESSAGE')&31==6,'initial same key slot')
# Independent finite source accounting/loop model. No original machine code is executed.
words='and break do else elseif end for function if local nil not or repeat return then until while'.split()
def cold(raw):
 size=1024 if raw==0 else raw+20
 return 240+40+40*32+size*16+16+sum(len(x)+37 for x in words)+8*31+6*128+40+40*4+24+32+len('_ERRORMESSAGE')+37
vectors=json.loads(Path(a.vectors).read_text())
for v in vectors:
 name=v['name'];raw=int(name.split('-')[-1])if name.startswith('normal-')else 1 if name=='full-stack'else 10000
 b0=cold(raw);count=19;closures=1;top=0;completed=0;expected=[];seen={'_ERRORMESSAGE'}
 if name=='resize-limit':
  count+=14;closures+=1;top=1;b0+=sum(len('existing-extra-'+str(i))+37 for i in range(13))+32+len('_ALERT')+37
  check(v['phase']=='InternStopped' and v['CompletedEntries']==0 and v['entries'][0]['intern']=='ResizeCapacityBudgetRejected' and v['entries'][0]['write'] is None,'real inserted key before rejected grow')
 elif name=='full-stack':
  closures+=20+1;b0+=21*32;top=20
  check(v['phase']=='ClosureStopped','full stack stops before name intern')
 else:
  cap=int(name.split('-')[-1])+1 if name.startswith('closure-limit-')else 999
  maxstrings=int(name.split('-')[-1])if name.startswith('string-limit-')else 999
  for i,key in enumerate(names):
   if closures>=cap:break
   closures+=1;b0+=32;top=1
   if key not in seen:
    if count==maxstrings:break
    seen.add(key);count+=1;b0+=len(key)+37
   if name=='node-budget'or i==8:break
   top=0;completed+=1
  check(v['CompletedEntries']==completed,'independent loop count '+name)
 check(v['counter']==b0 and v['closures']==closures and v['strings']==count and v['top']==top,'independent accounting/real allocation prefix '+name)
 check(v['e8']==-1,'library never changes actual restored auxiliary '+name)
 for i,row in enumerate(v['entries']):
  if row['identity'] is not None:check(int(row['identity'].rsplit('At',1)[1],16)==int(entries[i]['functionAddress'],16),'actual original function record identity '+name+'/'+str(i))
  if row['hash'] is not None:check(row['hash']==hashes[i],'actual original record name hash '+name+'/'+str(i))
 for i in range(completed):
  row=v['entries'][i];check(row['hash']==hashes[i]and row['ActualTag']==(5 if i==1 else 1)and row['Popped'],'actual row model')
  trace=[x['Address']for x in v['trace']if x['Entry']==i];order=[0xf9fb8f,0xf86237,0xf8624c,0xf92c91,0xf92cc2 if i==1 else 0xf92d36,0xf8626f,0xf9fbb3]
  check([trace.index(x)for x in order]==sorted(trace.index(x)for x in order),'temporal source call order')
 if name.startswith('normal-'):
  check(v['CurrentEntry']==8 and v['UnreachedSourceAddress']==0xf8fa4f and v['entries'][8]['write']=='CollisionBranchUnimplemented'and not v['entries'][8]['Popped'],'concrete ninth collision prefix')
c=contract(repo);validate_payload(repo,c);check(validate_foundation(a.foundation_repo,c),'reviewed after assembly')
source=(repo/'server/GS/LuaContextArrayOwned/Recovered_BaseRegistration.cs').read_text()
for forbidden in ['NewCreateCold(','NewRunFixedInitializer(','ObservedEmpty','DllImport','Marshal.GetDelegate','AuxiliaryAtE8 =','RootAt50','OriginalLoopReturnedNormally => true']:
 check(forbidden not in source,'no receiver replacement/shortcut '+forbidden)
check('OriginalLoopReturnedNormally => false'in source and 'CurrentEntry < 35'in source,'real original loop count and truthful partial result')
result={'status':'BASE_REGISTRATION_SOURCE_MODEL_PASS','checks':checks,'ranges':len(w['ranges']),'bytes':sum(len(bytes.fromhex(r['hex']))for r in w['ranges']),'registrationEntries':35,'instructions':len(ins),'calls':len(calls),'vectors':len(vectors),'nativeExecution':False};Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
