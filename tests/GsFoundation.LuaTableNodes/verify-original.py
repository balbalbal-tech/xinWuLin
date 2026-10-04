from pathlib import Path
import argparse,json,struct
from compatibility import contract,validate_payload,validate_foundation,baseline_bytes,sha
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--vectors',required=True);p.add_argument('--guard-vectors',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/lua-table-nodes/evidence';checks=0

def check(v,m):
 global checks
 checks+=1
 if not v:raise AssertionError(m)
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed original ELF');ph=struct.unpack_from('<Q',b,32)[0];step,count=struct.unpack_from('<HH',b,54);seg=[]
for i in range(count):
 t,fl,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:seg.append((va,off,size))
def read(at,n):
 for va,off,size in seg:
  if va<=at and at-va+n<=size:return b[off+at-va:off+at-va+n]
 raise ValueError('unmapped address')
w=json.loads((e/'elf-witness.json').read_text())
for row in w['ranges']:
 raw=bytes.fromhex(row['hex']);check(read(int(row['address'],16),len(raw))==raw and sha(raw)==row['sha256'],'whole original function '+row['label']);check(int(row['address'],16)+len(raw)==int(row['endExclusive'],16),'exact bounds')
for row in w['data']:check(read(int(row['address'],16),len(bytes.fromhex(row['hex']))).hex()==row['hex'],'original constant '+row['label'])
check(0x157f7f8+struct.unpack('<i',read(0x157f7f8+3*4,4))[0]==0xf8f13d,'actual string3 main-position case')
check(0x157f4bc+struct.unpack('<i',read(0x157f4bc+3*4,4))[0]==0xf8b15d,'actual string3 equality case')
ins=[(0xf8b0de,'39c2'),(0xf8b0e0,'740a'),(0xf8b0e2,'b800000000'),(0xf8b16d,'4839c2'),(0xf8f2e7,'83e801'),(0xf8f2ea,'4898'),(0xf8f2ec,'4821c2'),(0xf8f30b,'83f803'),(0xf8f318,'483b45e0'),(0xf8f31e,'488b45f8'),(0xf8f322,'4883c010'),(0xf8f32c,'488b4020'),(0xf8fa46,'83f801'),(0xf8fa49,'0f84c3000000'),(0xf8fb1d,'488908'),(0xf8fb24,'48895008'),(0xf8fb2c,'488b4010'),(0xf8fb30,'8b00'),(0xf8fb32,'83f801'),(0xf8fb35,'750a'),(0xf8fb3b,'4883c010'),(0xf8fb3f,'eb55'),(0xf8fb53,'7416'),(0xf8fb5d,'488d50d8'),(0xf8fb65,'48895010'),(0xf92d15,'c745c003000000'),(0xf92d20,'488945c8'),(0xf92d3b,'488b55b8'),(0xf92d3f,'488b12'),(0xf92d42,'4883ea10'),(0xf92d49,'488908'),(0xf92d50,'48895008')]
for at,h in ins:check(read(at,len(bytes.fromhex(h))).hex()==h,'exact instruction '+hex(at))
for at,dest in [(0xf8f9de,0xf8f0dc),(0xf8fa17,0xf8b0c6),(0xf8fb7a,0xf8f87b),(0xf8fb91,0xf8f9bc),(0xf92d36,0xf8f9bc)]:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack('<i',raw[1:])[0]==dest,'source callee '+hex(at))
check(0xf8fb1d<0xf8fb24<0xf8fb2c<0xf8fb35<0xf8fb65,'key writes precede firstfree read and potential later movement');check(0xf8fb3f+2+0x55==0xf8fb96,'nil firstfree return bypasses movement/rehash');check(0xf8fa49+6+0xc3==0xf8fb12,'nil main slot jumps straight to actual key stores')
c=contract(repo);validate_payload(repo,c);check(validate_foundation(a.foundation_repo,c),'reviewed actual variant');rows=json.loads((e/'dependency-baseline.json').read_text())['files']
for row in rows:check(sha(baseline_bytes(a.foundation_repo,row['path'],c,True))==row['sha256'],'strict prior full-file reconstruction '+row['path'])
check(len(c['changes'])==1 and len(c['changes'][0]['delta'])==3 and len(c['requiredNewSources'])==1,'one actual production file, exact three changes and required partial')
v=json.loads(Path(a.vectors).read_text());check(len(v)==8,'eight independent prefix vectors')
for row in v:
 label=row['label'];normal=label in ['normal','overwrite'];old=label=='collision';value=normal or old
 check(row['keyKnown'] and row['valueKnown']==value,'actual typed prefix '+label)
 check(row['KeyFirstWordWritten']==row['KeyReferenceWritten']==(label not in ['overwrite','collision']),'two ordered source key writes '+label)
 check(row['ValueFirstWordWritten']==row['ValueReferenceWritten']==normal,'both source value writes only after normal branch '+label)
 check(row['incomplete']==(not normal),'terminal incomplete state '+label)
 expected=['Unknown']*40
 for i in range(4):expected[i]='SourceScalar';expected[16+i]='SourceScalar'
 for i in range(8,16):expected[i]='ManagedReference'
 for i in range(32,40):expected[i]='SourceNullPointer'
 if value:
  for i in range(24,32):expected[i]='ManagedReference'
 for i in range(40):check(row['byteKinds'][i]==expected[i],'independent per-byte evidence '+label+' '+str(i))
 check(row['slot']==(31 if label=='firstfree' else 6),'actual original hash main slot '+label)
 expected_free={'unknown':None,'foreign':2,'zero-nonnil':0}.get(label,31);check(row['firstfree']==expected_free,'firstfree remains original actual position '+label)
 expected_stop={'normal':None,'overwrite':None,'firstfree':0xf8fb41,'collision':0xf8fa4f,'unknown':0xf8fb28,'foreign':0xf8fb28,'last-nonnil':0xf8fb41,'zero-nonnil':0xf8fb7a}[label]
 check(row['stop']==expected_stop,'exact stop program point '+label)
guards=json.loads(Path(a.guard_vectors).read_text());check(len(guards)==5,'five actual string-producer guard phases');check({r['phase']for r in guards}=={'awaiting','failed','abandoned-after-failure','abandoned-awaiting','completed'},'guard phase coverage')
for row in guards:
 complete=row['phase']=='completed'
 for key,expected in {'pending':not complete,'insertedWritable':complete,'oldWritable':complete,'normalInternReturn':complete,'sourceBytesChanged':complete,'metadataChanged':False,'counterChanged':False}.items():check(row[key]==expected,'independent owner-wide composition guard '+row['phase']+' '+key)
source=(repo/'server/GS/LuaFreshTable/Recovered_TableNodeStrings.cs').read_text();check('internal bool NewHasPendingStringResizeForNodeWrite => _pendingStringResize is not null;'in source,'actual readonly pending-field property')
check(source.count('if (key.Owner.NewHasPendingStringResizeForNodeWrite)')==1,'write-only guard, no diagnostic lookup claim')
check(source.index('if (key.Owner.NewHasPendingStringResizeForNodeWrite)')<source.index('nodes.NewAllocateStringValueReferences()'),'NEW guard before actual metadata allocation')
result={'status':'TABLE_NODES_ORIGINAL_AND_MODEL_PASS','checks':checks,'originalFunctionRanges':len(w['ranges']),'originalBytes':sum(len(bytes.fromhex(x['hex']))for x in w['ranges']),'instructions':len(ins),'directCalls':5,'historicalFullFiles':len(rows),'prefixVectors':len(v),'stringGuardVectors':len(guards),'nativeOrLuaExecuted':False,'globalOrProtectedInitializationImplemented':False};Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
