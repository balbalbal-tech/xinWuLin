#!/usr/bin/env python3
from pathlib import Path
import argparse,json,struct,re,subprocess
from compatibility import contract,validate_payload,validate_foundation,sha
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--vectors',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/lua-bucket-storage/evidence';checks=0

def check(v,m):
 global checks
 checks+=1
 if not v:raise AssertionError(m)
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed ELF')
ph=struct.unpack_from('<Q',b,32)[0];step,count=struct.unpack_from('<HH',b,54);segments=[]
for i in range(count):
 t,fl,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segments.append((va,off,size))
def read(at,n):
 for va,off,size in segments:
  if va<=at and at-va+n<=size:return b[off+at-va:off+at-va+n]
 raise AssertionError('non-file-backed original address')
w=json.loads((e/'elf-witness.json').read_text())
for row in w['ranges']:
 raw=bytes.fromhex(row['hex']);at=int(row['address'],16);check(at+len(raw)==int(row['endExclusive'],16),'range length');check(read(at,len(raw))==raw,row['label'])
c=contract(repo);validate_payload(repo,c);check(validate_foundation(a.foundation_repo,c),'reviewed new assembly present')
rows=json.loads((e/'dependency-baseline.json').read_text())['files']
for row in rows:check(sha((Path(a.foundation_repo)/row['path']).read_bytes())==row['sha256'],'unchanged '+row['path'])
calls=[(0xf8e9b1,0xf8b008),(0xf8e9d2,0xf8b008),(0xf8e518,0xf88c20),(0xf8e524,0xf8e994),(0xf8e530,0xf9d5c4),(0xf8e53c,0xf8fe40),(0xf9d5fb,0xf8f065),(0xf8f07c,0x44b3d8),(0xf8f092,0xf8ed61),(0xf8b02a,0x13543c0),(0xf8b053,0xf89a38),(0xf8b066,0x13554d0),(0xf8b089,0xf89a75),(0xf8eaa9,0xf8b008),(0xf8eac8,0xf8b008)]
for at,target in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack_from('<i',raw,1)[0]==target,'call '+hex(at))
ins=[(0xf8e9a4,'ba08000000'),(0xf8e9a9,'be00000000'),(0xf8e9bd,'48895068'),(0xf8e9c5,'ba08000000'),(0xf8e9ca,'be00000000'),(0xf8e9de,'48899080000000'),(0xf8e9e9,'488b80b0000000'),(0xf8e9f0,'488d5010'),(0xf8e9f8,'488990b0000000'),(0xf8ea03,'c7407001000000'),(0xf8ea0e,'8b5070'),(0xf8ea15,'895058'),(0xf8ea1c,'48c7407800000000'),(0xf8ea28,'488b5078'),(0xf8ea30,'48895060'),(0xf8ea38,'488b5068'),(0xf8ea40,'488b8080000000'),(0xf8ea47,'48c70000000000'),(0xf8ea4e,'488b00'),(0xf8ea51,'488902'),(0xf8e5d4,'c7407000000000'),(0xf8e5e6,'895058'),(0xf8e5ed,'48c7407800000000'),(0xf8e601,'48895060'),(0xf8e609,'48c7406800000000'),(0xf8e615,'48c7808000000000000000'),(0xf8e6a8,'48c780b0000000f0000000'),(0xf9d60a,'0fb6d0'),(0xf9d611,'895020'),(0xf9d618,'837df411'),(0xf9d61c,'7ebb')]
for at,h in ins:check(read(at,len(bytes.fromhex(h))).hex()==h,'instruction '+hex(at))
text=subprocess.check_output(['objdump','-d','-Mintel','--start-address=0xf8e994','--stop-address=0xf8ea56',a.elf],text=True)
check([int(x,16)for x in re.findall(r'\bcall\s+([0-9a-f]+)\s+<',text)]==[0xf8b008,0xf8b008]and len(re.findall(r'\bcall\s+',text))==2,'two allocations only')
check(not re.search(r'\b(?:j[a-z]+|loop)\s+',text),'no hidden branch/loop in finite normal helper')
check(0xf8e9b1<0xf8e9bd<0xf8e9d2<0xf8e9de<0xf8e9f8<0xf8ea03<0xf8ea15<0xf8ea1c<0xf8ea30<0xf8ea47<0xf8ea4e<0xf8ea51,'full write/read ordering')
# Exact payload after-source line proof complements the compiled-IL def/use check.
src=(repo/'server/GS/LuaFreshTable/Recovered_BucketStorage.cs').read_text()
check('ulong actual = second.Recovered_ReadAtF8ea4e();\n        _bucket68!.Recovered_CopyAtF8ea51(actual);'in src,'actual second-bucket data copied, not independently synthesized constant')
check('_size58 = new(_size70.Value, 0xf8ea15);'in src and '_count60 = new(_count78.Value, 0xf8ea30);'in src,'source read-back of numeric field stores')
sh=struct.unpack_from('<Q',b,40)[0];stride,nsec=struct.unpack_from('<HH',b,58);sections=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*stride)for i in range(nsec)];values=[]
for sec in sections:
 if sec[1] not in [2,11]:continue
 for at in range(sec[4],sec[4]+sec[5],sec[9]):values.append(struct.unpack_from('<IBBHQQ',b,at)[4])
check(0xf8e994 not in values,'no exact exported helper name')
keywords=['and','break','do','else','elseif','end','for','function','if','local','nil','not','or','repeat','return','then','until','while']
for i,word in enumerate(keywords):
 address=struct.unpack('<Q',read(0x1c1e480+i*8,8))[0];check(read(address,len(word)+1)==word.encode()+b'\0','first unresolved keyword '+word)
vectors=json.loads(Path(a.vectors).read_text())
for v in vectors:
 expected={'after':(v['before']+16)&((1<<64)-1),'unknownFirstBeforeFinish':True,'firstBytes':8,'secondBytes':8,'firstWord':0,'secondWord':0,'size58':1,'size70':1,'count60':0,'count78':0,'distinct':True,'writes':511}
 for key,value in expected.items():check(v[key]==value,'independent model '+key)
result={'status':'BUCKET_SOURCE_AND_MODEL_PASS','checks':checks,'originalRanges':len(w['ranges']),'originalBytes':sum(len(bytes.fromhex(r['hex']))for r in w['ranges']),'directCalls':len(calls),'instructions':len(ins),'unchangedDependencies':len(rows),'actualOwnedVectors':len(vectors),'nextKeywordsObservedNotInserted':18,'oldSourceEdits':0,'nativeOrLuaExecuted':False,'vmReady':False}
Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
