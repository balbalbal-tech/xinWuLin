#!/usr/bin/env python3
from pathlib import Path
import argparse,json,struct,re,subprocess
from compatibility import contract,validate_payload,validate_foundation,baseline_bytes,sha
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--vectors',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/lua-stack-table-push/evidence';checks=0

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
 raw=bytes.fromhex(r['hex']);check(read(int(r['address'],16),len(raw))==raw and sha(raw)==r['sha256'],'entire original range '+r['label']);check(int(r['address'],16)+len(raw)==int(r['endExclusive'],16),'range bound')
check(w['ranges'][0]['sha256']=='4f37ef111365dafeb5b38c02d54aaf357dcde94018aae97ce406e748534be6b5','116 byte complete push');check(w['ranges'][1]['sha256']=='cb16994b823a3e4695866fab7bd6941854760c54fb78d2e571b814b2a35107db','174 byte complete capacity helper');r=w['errorLiteral'];raw=read(int(r['address'],16),15);check(raw==b'stack overflow\0' and raw.hex()==r['hex'] and sha(raw)==r['sha256'],'actual error string')
ins=[(0xf861c0,'488b18'),(0xf861c7,'be00000000'),(0xf861d4,'48894308'),(0xf861dc,'488b00'),(0xf861df,'c70004000000'),(0xf861e9,'488b10'),(0xf861f0,'488b4010'),(0xf861f4,'4839c2'),(0xf861f7,'7511'),(0xf861fd,'be01000000'),(0xf8620e,'488b00'),(0xf86211,'488d5010'),(0xf86219,'488910'),(0xf88cee,'4829c1'),(0xf88cf4,'48c1f804'),(0xf88cfe,'4898'),(0xf88d00,'4839c2'),(0xf88d03,'7f71'),(0xf88d1b,'4829c1'),(0xf88d21,'48c1f804'),(0xf88d2c,'8b4018'),(0xf88d2f,'83e801'),(0xf88d32,'4898'),(0xf88d34,'4839c2'),(0xf88d37,'7e13'),(0xf88d3d,'be05000000'),(0xf88d54,'488d9080020000'),(0xf88d5f,'48895010'),(0xf88d67,'488d354e665f00')]
for at,h in ins:check(read(at,len(bytes.fromhex(h))).hex()==h,'instruction '+hex(at))
check(0xf861f7+2+struct.unpack('b',read(0xf861f8,1))[0]==0xf8620a,'JNE skips helper only on inequality');check(0xf88d03+2+struct.unpack('b',read(0xf88d04,1))[0]==0xf88d76,'signed JG room branch');check(0xf88d37+2+struct.unpack('b',read(0xf88d38,1))[0]==0xf88d4c,'signed JLE initial reserve branch')
calls=[(0xf861cf,0xf8f6e8),(0xf86205,0xf88cca),(0xf88d45,0xf89a75),(0xf88d71,0xf89a38),(0xf89a5d,0xf8997e),(0xf89a6e,0xf89a75),(0xf8e518,0xf88c20),(0xf8e524,0xf8e994),(0xf8e530,0xf9d5c4),(0xf8e53c,0xf8fe40),(0xf8e548,0xf861af),(0xf8e559,0xf86477)]
for at,dest in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack_from('<i',raw,1)[0]==dest,'call '+hex(at))
for start,end,expected in [(0xf861af,0xf86223,[0xf8f6e8,0xf88cca]),(0xf88cca,0xf88d78,[0xf89a75,0xf89a38]),(0xf89a38,0xf89a75,[0xf8997e,0xf89a75])]:
 asm=subprocess.check_output(['objdump','-d','-Mintel','--start-address='+hex(start),'--stop-address='+hex(end),a.elf],text=True);check([int(x,16)for x in re.findall(r'\bcall\s+([0-9a-f]+)\s+<',asm)]==expected and len(re.findall(r'\bcall\s+',asm))==len(expected),'complete call set '+hex(start))
check(0xf861c0<0xf861cf<0xf861d4<0xf861dc<0xf861df<0xf861f4<0xf86205<0xf8620e<0xf86219,'capture/table/payload/reread/type/equality/helper/reread/increment');check(0xf88d5f<0xf88d71,'source limit store precedes unresolved error call')
sh=struct.unpack_from('<Q',b,40)[0];stride,nsec=struct.unpack_from('<HH',b,58);secs=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*stride)for i in range(nsec)];syms=[]
for sec in secs:
 if sec[1]not in[2,11]:continue
 for at in range(sec[4],sec[4]+sec[5],sec[9]):syms.append(struct.unpack_from('<IBBHQQ',b,at)[4])
for at in [0xf861af,0xf88cca,0xf89a38]:check(at not in syms,'no exact exported function name '+hex(at))
c=contract(repo);validate_payload(repo,c);after=validate_foundation(a.foundation_repo,c);check(after,'exact reviewed integrated source');rows=json.loads((e/'dependency-baseline.json').read_text())['files']
for r in rows:check(sha(baseline_bytes(a.foundation_repo,r['path'],c,after))==r['sha256'],'entire historical dependency '+r['path'])
# Compare the old initializer's entire source text, not just successful output behavior.
original=(repo/c['changes'][0]['beforeSnapshot']).read_text();updated=(repo/c['changes'][0]['path']).read_text();start='    public New_StackInitializationResult Recovered_InitializeAtF88c20';end='    private New_StackInitializationResult Stop';check(original[original.index(start):original.index(end)]==updated[updated.index(start):updated.index(end)],'original initialization function body byte-identical')
vectors=json.loads(Path(a.vectors).read_text());check(len(vectors)==69,'69 actual owned-state fixtures');pointer=struct.calcsize('P')
for r in vectors:
 size=r['size'];step=r['step'];mode=r['mode'];full=mode=='sequence' and step==size-1;private=mode=='private-observed-second-boundary';failure=mode in ['held-budget','header-budget','node-budget'];nodefail=mode=='node-budget';created=step+1 if not failure else 1;count=created+int(nodefail);b0=(240 if mode=='normal'else 0)+size*16+created*200+(40 if nodefail else 0)
 expected={'outcome':'PendingOriginalErrorAtF89a75'if private else 'FreshTableCreationStopped'if nodefail else 'FreshTableAdmissionStopped'if failure else'PendingOriginalErrorAtF89a38'if full else'NormalPushEffectsCompleted','top':2 if private else step if full or failure else step+1,'limit':2 if private else size+39 if full else size-1,'topSource':None if private else 0xf88cb6 if full and step==0 else 0xf86219,'limitSource':None if private else 0xf88d5f if full else 0xf88c9c,'base20':0,'counter':b0,'tables':count,'tableBacking':created*400+(80 if nodefail else 0),'referenceBacking':(size+40)*(pointer+1),'payload':not failure,'type':not failure,'limitWritten':full,'topWritten':not(full or failure or private),'freshAdmission':'HeaderPublished'if not failure or nodefail else'HeldTableBudgetRejected'if mode=='held-budget'else'HeaderBackingBudgetRejected','freshPhase':'NodeBackingBudgetUnavailable'if nodefail else None if failure else'ManagedNormalCompletion','roundedNodes':None if failure and not nodefail else 4,'produced':not failure,'originalReturn':None,'rootIsProduced':not failure}
 for key,value in expected.items():check(r[key]==value,'independent finite source model '+mode+'/'+str(size)+'/'+str(step)+' '+key)
result={'status':'STACK_TABLE_PUSH_SOURCE_AND_MODEL_PASS','checks':checks,'originalCodeRanges':len(w['ranges']),'originalCodeBytes':772,'originalLiteralBytes':15,'directCalls':len(calls),'instructions':len(ins),'exactHistoricalDependencies':len(rows),'wholeFileReverseDeltas':1,'initializerBodyUnchanged':True,'modelVectors':len(vectors),'firstFullBoundaries':6,'separatePrivateObservedBoundaryFixtures':1,'nativeOrLuaExecuted':False,'vmReady':False}
Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
