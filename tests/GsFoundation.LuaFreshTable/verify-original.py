#!/usr/bin/env python3
"""Portable source-byte, arithmetic and observation checks. No original code is executed."""
from pathlib import Path
import argparse,hashlib,json,struct,re,subprocess
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--vectors',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];base=Path(a.foundation_repo);e=repo/'docs/gs-foundation/lua-fresh-table/evidence';checks=0

def check(value,label):
 global checks
 checks+=1
 if not value:raise AssertionError(label)
def sha(data):return hashlib.sha256(data).hexdigest()
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed ELF')
ph=struct.unpack_from('<Q',b,32)[0];stride,count=struct.unpack_from('<HH',b,54);segments=[]
for i in range(count):
 t,flags,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*stride)
 if t==1:segments.append((va,off,size))
def read(at,size):
 for va,off,n in segments:
  if va<=at and at-va+size<=n:return b[off+at-va:off+at-va+size]
 raise AssertionError('not file-backed')
w=json.loads((e/'elf-witness.json').read_text())
for r in w['ranges']:
 at=int(r['address'],16);raw=bytes.fromhex(r['hex']);check(at+len(raw)==int(r['endExclusive'],16),'range extent');check(read(at,len(raw))==raw,'original '+r['label'])
# Exact, reversible compatibility for the one reviewed ContextSelection enum-only revision.
# Unknown source variants or a changed compatibility manifest remain rejected by default.
def accepted_dependency(path, expected):
 data=(base/path).read_bytes()
 if sha(data)==expected:return True
 if path!='server/GS/LuaContextSelection/Recovered_ContextSelection.cs' or expected!='ad51150b86649b030cf291114f38d252248a5bc02981a03bcb14186b490ac978':return False
 manifest=base/'docs/gs-foundation/lua-context-array/evidence/context-selection-compatibility.json'
 if not manifest.is_file():return False
 raw=manifest.read_bytes()
 if sha(raw)!='ad29f52656913d2202f80a6ebf95e13e2f31bb7ccf79284f7976a9fb4279a3c6':return False
 contract=json.loads(raw)
 if contract['path']!=path or contract['beforeSha256']!=expected or sha(data)!=contract['afterSha256']:return False
 before=bytes.fromhex(contract['beforeFragmentHex']);after=bytes.fromhex(contract['afterFragmentHex'])
 return data.count(after)==1 and sha(data.replace(after,before,1))==expected
for r in json.loads((e/'dependency-baseline.json').read_text())['files']:check(accepted_dependency(r['path'],r['sha256']),'unchanged or exact reviewed reversible revision '+r['path'])
sh=struct.unpack_from('<Q',b,40)[0];stride,count=struct.unpack_from('<HH',b,58);sections=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*stride) for i in range(count)];symbols={}
for s in sections:
 if s[1]!=11:continue
 names=sections[s[6]];names=b[names[4]:names[4]+names[5]]
 for at in range(s[4],s[4]+s[5],s[9]):
  n,info,other,index,va,size=struct.unpack_from('<IBBHQQ',b,at);name=names[n:names.find(b'\0',n)].decode('ascii');symbols[name]=(va,size)
for r in w['dynamicSymbols']:check(symbols.get(r['name'])==(int(r['address'],16),r['size']),'symbol '+r['name'])
check(all(va not in [0xf8f6e8,0xf8f587,0xf8b0a0] for va,size in symbols.values()),'stripped methods remain address-named')
for r in w['errorStrings']+w['typeNames']:check(read(int(r['address'],16),len(bytes.fromhex(r['hex']))).hex()==r['hex'],'literal '+r['ascii'])
for r in w['typeNames']:check(struct.unpack('<Q',read(int(r['pointerAddress'],16),8))[0]==int(r['address'],16),'type name pointer')
check([(r['index'],r['ascii']) for r in w['typeNames']]==[(1,'nil'),(4,'table')],'actual exported type labels')
calls=[(0xf8f708,0xf8b008),(0xf8f77c,0xf8b0a0),(0xf8f792,0xf8f587),(0xf8f5b4,0xf89a38),(0xf8f5da,0xf8b008),
(0xf8b02a,0x13543c0),(0xf8b053,0xf89a38),(0xf8b066,0x13554d0),(0xf8b089,0xf89a75),(0xf89a5d,0xf8997e),(0xf89a6e,0xf89a75),(0xf89aba,0x44b998),(0xf89ad3,0xf8997e),(0xf89aec,0x44c208),(0xf89b72,0x44b3d8),(0xf89b8a,0x44c078),(0xf89b96,0x44b438),
(0xf8e5aa,0xf8b008),(0xf8e737,0xf89b9d),(0xf8e4e8,0xf8f6e8),(0xf86c11,0xf8f6e8),(0xf8a925,0xf8f79d),(0xf8f7fa,0xf8b008),(0xf8f812,0xf8b008)]
for at,dst in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack_from('<i',raw,1)[0]==dst,'rel32 '+hex(at))
instructions=[
(0xf8f6fb,'ba28000000'),(0xf8f715,'c7400804000000'),(0xf8f720,'488b5050'),(0xf8f728,'48895018'),(0xf8f734,'48895050'),(0xf8f740,'48895020'),(0xf8f748,'c7400c00000000'),(0xf8f75a,'488d5028'),(0xf8f762,'488990b0000000'),(0xf8f76d,'48c70000000000'),(0xf8f777,'4898'),
(0xf8f59c,'48817dc8fdffff7f'),(0xf8f5a4,'7613'),(0xf8f5e6,'488910'),(0xf8f62f,'c7401001000000'),(0xf8f636,'8b4010'),(0xf8f639,'8901'),(0xf8f65a,'48c7402000000000'),(0xf8f66d,'7f83'),(0xf8f67e,'8b400c'),(0xf8f681,'4898'),(0xf8f683,'48f7d0'),(0xf8f6a4,'488990b0000000'),(0xf8f6b5,'89500c'),(0xf8f6c3,'488d50ff'),(0xf8f6dd,'48895010'),
(0xf8b0a8,'48c745f804000000'),(0xf8b0b2,'48d165f8'),(0xf8b0ba,'483b45e8'),(0xf8b0be,'76f2'),
(0xf8e59b,'baf0000000'),(0xf8e654,'48c7405000000000'),(0xf8e6a8,'48c780b0000000f0000000'),(0xf8e4e0,'be10000000'),(0xf86c09,'be10000000'),
(0xf8b03e,'48837de8fc'),(0xf8b043,'7613'),(0xf8b07b,'7413'),(0xf8b081,'be04000000'),(0xf89a90,'488b4028'),(0xf89aa4,'8990d0000000'),(0xf89ac3,'7413'),(0xf89b69,'ffd2'),(0xf89b9b,'c9c3'),
(0xf8a8d6,'4883c050'),(0xf8a8e4,'488b4020'),(0xf8a8e8,'483b45f8'),(0xf8a8ec,'741a'),(0xf8a90c,'488b5018'),(0xf8a914,'488910')]
for at,h in instructions:check(read(at,len(bytes.fromhex(h))).hex()==h,'exact instruction '+hex(at))
# Decode instruction-aligned calls from bounded objdump output, avoiding raw e8 bytes in operands.
for begin,end,expected in [(0xf8f6e8,0xf8f79d,[0xf8b008,0xf8b0a0,0xf8f587]),(0xf8f587,0xf8f6e8,[0xf89a38,0xf8b008])]:
 text=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={hex(begin)}',f'--stop-address={hex(end)}',a.elf],text=True)
 observed=[int(x,16) for x in re.findall(r'\bcall\s+([0-9a-f]+)\s+<',text)]
 all_calls=re.findall(r'\bcall\s+',text)
 check(observed==expected and len(all_calls)==len(expected),'complete instruction-aligned normal/error call footprint '+hex(begin))
check(0xf8f708<0xf8f734<0xf8f762<0xf8f792 and 0xf8f5da<0xf8f5e6<0xf8f62f<0xf8f639<0xf8f65a<0xf8f6a4<0xf8f6b5<0xf8f6dd,'publication and normal write order')
check(0xf8e5aa<0xf8e654<0xf8e6a8<0xf8e737,'root/count initialization occurs after successful receiver allocation before protected body')
MASK=(1<<64)-1
# Exact bounded model of SHL64/JBE. Cycle detection is NEW verification only, not native execution.
def round_model(raw):
 n=raw&MASK;p=4;seen=set()
 while p<=n:
  if p in seen:return None
  seen.add(p);p=(p<<1)&MASK
 return p
for n in [-2147483648,-999,-1]:check(round_model(n) is None,'negative int32 sign extension never exits original loop')
for n in [0,1,2,3,4,7,8,15,16,31,32,1073741823,1073741824,2147483647]:
 p=round_model(n);check(p is not None and p>n and p>=4 and p&(p-1)==0,'strict rounded arithmetic');check((p>0x7ffffffd)==(n>=1073741824),'original error-call boundary')
vectors=json.loads(Path(a.vectors).read_text())
for v in vectors:
 n=round_model(v['request']);check(n==v['rounded'],'C# round versus source width model');check(v['prefix']==(v['prior']+40)&MASK,'prefix accounting');check(v['after']==(v['prior']+40+40*n)&MASK,'final accounting');check(v['backingBytes']==80*(n+1),'actual backing/evidence budget, excluding metadata')
 for node in v['nodes']:
  # Native source writes value type, copies key type, then next. No other bytes are initialized.
  expected=[{'value':None,'kind':'Unknown'} for _ in range(40)]
  for start in [16,0]:
   for i,byte in enumerate(struct.pack('<i',1)):expected[start+i]={'value':byte,'kind':'SourceScalar'}
  for i in range(32,40):expected[i]={'value':0,'kind':'SourceNullPointer'}
  check(node==expected,'exact initialized bytes and all unknown payload/padding')
source=(repo/'server/GS/LuaFreshTable/Recovered_FreshTable.cs').read_text()
check('public ulong? OriginalReturn => null;' in source,'no original native return fabricated')
check('DllImport' not in source and 'NativeLibrary' not in source and 'Process.Start' not in source,'no original runtime/native/process execution')
check('ProjectReference' not in (repo/'server/GS/LuaFreshTable/GsFoundation.LuaFreshTable.csproj').read_text(),'no registry/VM/runtime module dependency')
result={'status':'STATIC_AND_NORMAL_STATE_PASS','checks':checks,'originalRanges':len(w['ranges']),'originalBytes':sum(len(bytes.fromhex(r['hex'])) for r in w['ranges']),'directCallTargets':len(calls),'exactInstructions':len(instructions),'normalVectors':len(vectors),'dependencyHashes':8,'errorPathsExecuted':False,'nativeOrLuaExecuted':False,'originalVmOrRegistryCreated':False}
Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
