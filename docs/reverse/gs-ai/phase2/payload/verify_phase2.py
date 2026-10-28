"""Static evidence verification only. Does not execute/map/emulate native code."""
from pathlib import Path
import hashlib,json,re,struct,subprocess
import recover as r

root=r.ROOT
# Re-verifies original provenance, fresh FDEs, and every expanded .asm byte.
base=json.loads(subprocess.check_output(['python3',str(root/'verify_evidence.py')],text=True))
assert base['status']=='PASS'
inst={}
for p in (root/'evidence').glob('*.asm'):
 for line in p.read_text().splitlines():
  parts=line.split('\t')
  if len(parts)>2 and re.match(r'^\s*[0-9a-f]+:$',parts[0]):
   inst[int(parts[0].strip()[:-1],16)]=parts[2].strip()

def pin_edge(pc,target):
 data=r.b[r.off(pc):r.off(pc)+5]
 assert data[0]==0xe8 and pc+5+struct.unpack_from('<i',data,1)[0]==target
 assert inst[pc].split()[:2]==['call',f'{target:x}']
 return {'call':hex(pc),'target':hex(target),'bytes':data.hex(),'instructionVerified':True}

edges=[(0x5acc2b,0x5daa0c),(0x5acbe2,0x5dab2a),(0x5accb2,0x5cdf62),
 (0x5aaa6a,0x5af3cc),(0x5af3e6,0x5daa8e),(0x5af404,0x5ae9ee),
 (0x5af456,0x5daacc),(0x5af494,0x5ae43e),(0x5ae4d3,0x5b63e0),
 (0x5ae51b,0x5b880c),(0x5b88c4,0x5bfcb6),(0x5b9f55,0x5aaec6),
 (0x5b698e,0x5e9ea4),(0x5b69cc,0x5aaec6),(0x5bef40,0x69c818),
 (0x5bcdaf,0x5bbd96),(0x5bcdf7,0x5bbd96),(0x5bbe6f,0x5ffd94),
 (0x5bbf77,0x5ffd94),(0x5ffe9d,0x5e9ea4),
 (0x5afa98,0x64935a),(0x5afb01,0x64935a),(0x6494a0,0x64844a),
 (0x649724,0x4d48ce),(0x5ad47f,0x5f816a),
 (0x5aefeb,0x5ce32c),(0x5aeffd,0x5daacc),(0x5af04e,0x64935a),
 (0x5af157,0x5ce32c),(0x5af177,0x5daacc),(0x5af1c8,0x64935a),
 (0x5ce45e,0x6b421e),(0x69da56,0x6a2804),(0x6a2e0a,0x6a3714),
 (0x6a3c2f,0x6a40fa),(0x6a421e,0x6a4a92),(0x6a4b71,0x6b1606),
 (0x6b1644,0x6954a6),(0x6b168d,0x6954a6),(0x695710,0x6cf16c),
 (0x6cf212,0x4d4810),(0x6ced46,0x64ae3e),(0x6ced7c,0xe236ae),
 (0xe23a8c,0xe23b3e),(0xe23cbd,0xe23cf4),(0xe23ccd,0xe24486),
 (0x6a5482,0xe23b26),(0x6a54aa,0x64ae3e),
 (0x4b0b82,0x4c77e8),(0x4c7815,0x5f6eec),(0x5f70cd,0x4b306a),
 (0x4b3147,0xf64d1c),(0x5f7ce4,0x5fe23c),(0x5f7d16,0x5fe38a),
 (0x5fe3a8,0x5fe658),(0x5f8193,0x5d7e3c),(0x5d7e5a,0x5d8830),
 (0x6aa7b3,0x6a59b6),(0x6aa7fb,0x6a6200),(0x6c048b,0x5d7476),
 (0x6c05a7,0x69c01c)]
ep=[pin_edge(*x)for x in edges]
tables=[]
for va,n,expected in [(0x1387714,31,{2:0x5ae4cc,3:0x5ae4e0,18:0x5ae4cc,24:0x5ae4cc,25:0x5ae4e0}),
 (0x1387790,22,{2:0x5aed1a,7:0x5aedd1,8:0x5aedc7,21:0x5aed44}),
 (0x13b4078,51,{0:0x6a2de5,1:0x6a2de5,5:0x6a2de5,10:0x6a2de5,19:0x6a2e17,50:0x6a2de5}),
 (0x13b4144,5,{0:0x6a3b9e,1:0x6a3bf1,2:0x6a3c39,3:0x6a3c81,4:0x6a3cd1})]:
 data=r.b[r.off(va):r.off(va)+n*4]
 dest=[va+x[0]for x in struct.iter_unpack('<i',data)]
 for i,v in expected.items():assert dest[i]==v
 tables.append({'va':hex(va),'bytes':data.hex(),'targets':[hex(x)for x in dest]})
members=[]
for i,func in [(1,0x5bcb1e),(7,0x5bea98)]:
 va=0x1c225c0+i*16;data=r.b[r.off(va):r.off(va)+16]
 token,adjustor=struct.unpack('<QQ',data);assert (token,adjustor)==(func,0)
 members.append({'action':i,'entryVa':hex(va),'bytes':data.hex(),'token':hex(token),'adjustor':adjustor})

# Directly parse section table. .eh_frame is unwind metadata, NOT DWARF types.
shoff=struct.unpack_from('<Q',r.b,40)[0];entsize,count,strings=struct.unpack_from('<HHH',r.b,58)
sections=[struct.unpack_from('<IIQQQQIIQQ',r.b,shoff+i*entsize)for i in range(count)]
st=sections[strings];names=r.b[st[4]:st[4]+st[5]]
def cstr(b,o):return b[o:b.index(b'\0',o)].decode('utf-8')
sec=[dict(name=cstr(names,x[0]),type=x[1],address=hex(x[3]),offset=hex(x[4]),size=x[5])for x in sections]
debug=[x for x in sec if any(k in x['name']for k in ['.debug','.zdebug','.stab','.gdb_index','.gnu_debug'])]
assert not debug and not any(x['name']=='.symtab'for x in sec)
assert any(x['name']=='.eh_frame'for x in sec)

dyn=next(x for x in sections if x[1]==11);strsec=sections[dyn[6]];ds=r.b[strsec[4]:strsec[4]+strsec[5]]
symbols={}
for off in range(dyn[4],dyn[4]+dyn[5],dyn[9]):
 name,info,other,idx,addr,size=struct.unpack_from('<IBBHQQ',r.b,off)
 if name:symbols[cstr(ds,name)]=(addr,size,idx)
converts=[]
for i in range(4):
 for prefix,start,attr in [('From',0x726aa0,0x145),('To',0x726adc,0x149)]:
  method=f'SkillConvert{prefix}{i+1}'
  mangled=f'_ZN17KSpecialAttribute{len(method)}{method}EiP4KNpci'
  addr,size,idx=symbols[mangled];assert addr==start+i*120 and size==60
  data=r.b[r.off(addr):r.off(addr)+size]
  assert b'\x41\xb8'+struct.pack('<I',attr+i) in data
  converts.append({'symbol':mangled,'demangled':subprocess.check_output(['c++filt',mangled],text=True).strip(),
   'va':hex(addr),'bytes':size,'attribute':hex(attr+i),'sha256':hashlib.sha256(data).hexdigest()})

assert symbols['_ZTV6KSkill'][:2]==(0x1c228a0,72)
skillSlots=[]
for offset,target in [(0x10,0x6b13e4),(0x18,0x6b1400),(0x20,0x6ab57e),(0x28,0x6aa77e)]:
 va=0x1c228b0+offset;data=r.b[r.off(va):r.off(va)+8]
 assert struct.unpack('<Q',data)[0]==target
 skillSlots.append({'slot':hex(offset),'target':hex(target),'va':hex(va),'bytes':data.hex()})
rel=subprocess.check_output(['readelf','-rW',str(r.ELF)],text=True)
missleRel=[]
for va,name in [(0x1e89600,'g_MissleManager'),(0x1e8e000,'g_MissleSet'),(0x1e8dfc8,'_ZTV6KSkill'),(0x1e8cfb0,'g_NpcTemplate')]:
 line=next(x for x in rel.splitlines()if f'{va:016x} 'in x);assert name in line;missleRel.append(line)
floats=r.b[r.off(0x13c01e0):r.off(0x13c01e0)+8];assert struct.unpack('<ff',floats)==(1.0,100.0)
assert inst[0xe23b32]=='mov    DWORD PTR [rax+0x8c],0x0'
assert inst[0xe24933]=='mov    DWORD PTR [rax+0x8c],0x1'
assert inst[0x64ae9f]=='cmp    eax,0x1' and inst[0x64aeae]=='cmp    eax,0x2' and inst[0x64aebd]=='cmp    eax,0x3'

loaderFields=[]
for f in ['6a59b6','6a6200']:
 lines=(root/'evidence'/f'{f}.asm').read_text().splitlines()
 for i,line in enumerate(lines):
  m=re.search(r'lea\s+rdx,\[rip.*# ([0-9a-f]+)',line)
  if not m:continue
  va=int(m[1],16);o=r.off(va);raw=r.b[o:r.b.index(b'\0',o)]
  if not raw or len(raw)>40:continue
  try:name=raw.decode('ascii')
  except UnicodeDecodeError:continue
  if f=='6a6200'and name not in ['ValidObject','UseRange','BurstTime','BurstSpeed','AnkyloseTime','AnkyloseSpeed','NextSkillWaitTime','MissleNum','MissleGenerateData','MissleWaitTime']:continue
  pc=int(line.split(':')[0].strip(),16);data=r.b[r.off(pc):r.off(pc)+7]
  assert data[:3]==b'\x48\x8d\x15' and pc+7+struct.unpack_from('<i',data,3)[0]==va
  prev=lines[max(0,i-22):i]
  if f=='6a59b6':
   offsetLines=[l for l in prev if re.search(r'(add|sub)\s+rdx,0x',l)]
   assert offsetLines,(name,hex(pc));dest=offsetLines[-1]
   amount=int(re.search(r'rdx,0x([0-9a-f]+)',dest)[1],16)
   off=amount if 'add 'in dest else (-amount)&0xffffffffffffffff
   formula=f'skill+{off:#x}'
  else:
   offsetLines=[l for l in prev if re.search(r'add\s+rax,0x',l)]
   dest=offsetLines[-1];off=int(re.search(r'rax,0x([0-9a-f]+)',dest)[1],16)+8
   formula=f'skill+{off:#x}+signedLevel*0x160'
  destpc=int(dest.split(':')[0].strip(),16)
  callline=next(l for l in lines[i+1:i+8]if '\tcall 'in l)
  callpc=int(callline.split(':')[0].strip(),16)
  assert inst[callpc]in ['call   rax','call   rbx']
  loaderFields.append({'label':name,'stringVa':hex(va),'stringBytes':(raw+b'\0').hex(),'leaPc':hex(pc),'leaBytes':data.hex(),'destinationOffset':hex(off),'destinationFormula':formula,'offsetInstructionPc':hex(destpc),'offsetInstruction':inst[destpc],'tableVirtualCallPc':hex(callpc),'tableVslot':'0x48','sourceFunction':hex(int(f,16)),'scope':'original table-column label and output-pointer expression; not a DWARF member declaration'})
assert len(loaderFields)==45,len(loaderFields)
(root/'evidence/phase2-loader-fields.json').write_text(json.dumps({'status':'STATIC_POINTER_AND_ORIGINAL_COLUMN_LABELS_VERIFIED','fields':loaderFields,'typePostprocess':'6a5af7..6a5b5a: -1 becomes0, quotient/100 stored+1c, remainder stored+18','valuesLoadedOrRuntimeObserved':False},indent=2)+'\n')

pin={
 'status':'PASS','sourceSha256':hashlib.sha256(r.b).hexdigest(),
 'baseVerification':base,'newDirectEdges':ep,'jumpTables':tables,'actorActionMembers':members,
 'debugAudit':{'sectionCount':count,'sections':sec,'dwarfTypeOrDebugSections':debug,'symtabPresent':False,
  'dynsymPresent':True,'unwindIsNotTypeDebug':True,'externalDebugFileAvailableInThisInput':False,
  'conclusion':'No original field/enumeration layouts recovered; do not infer from filename D'},
 'exactNamedAttributeFunctions':converts,
 'loaderSchemaFieldCount':len(loaderFields),'templateKeyDerivation':{'loader':'0x5f6eec','nameHash':'0x4b306a','normalization':'0xf64d1c ASCII lower','pairKey':'name hash','pairValueFirstDword':'physical table row','comparator':'unsigned32 SETB at0x45d3c6','unityJoinEstablished':False},
 'skillClass':{'dynamicVtableSymbol':'_ZTV6KSkill','addressPoint':'0x1c228b0','slots':skillSlots},
 'missleGlobalsRelocations':missleRel,'floatConstants':{'va':'0x13c01e0','bytes':floats.hex(),'values':[1.0,100.0]},
 'nativePacketIdBridge':{'commandEncoder':'0x64935a','commandOpcode':'0x26',
  'skillPackingRegion':['0x5af4fa','0x5af538'],
  'rawQueuedParameterResend':'0x5af04e bypasses normal actual-ID normalization',
  'misslePacket':{'encoder':'0x64ae3e','opcode':'0x2b','bytes':21,'skillId':'low16 of referenced skill virtual10(0)','level':'object+0x38','stateGate':[1,2,3],'immediatePostSpawnCallNoOp':'0xe23b26 just wrote state0; later activation writes1'},'actualIdField':'actor+0x1388 (WORD)',
  'npcFullEncoder':'0x6495a0','npcOpcode':'0x24','templateKeyWrite':'0x5ad46a',
  'templateKeyGetter':'0x4d48ce','templateKeyPacketWrite':'0x649729','packetOffset':'0x13',
  'unity11971Or2006To2009ConversionEstablished':False,'externalGatewayExcluded':False},
 'originalExecuted':False,'productionModified':False,'unknownCalleesRemainOpaque':True}
(root/'evidence/phase2-native-map.json').write_text(json.dumps(pin,indent=2)+'\n')
print(json.dumps({'status':'PASS','functions':base['functions'],'asmBytesCompared':base['asmBytesCompared'],
 'phase2Edges':len(ep),'actionMembers':len(members),'exactNamedAttributeFunctions':len(converts),
 'debugSections':len(debug),'originalExecuted':False}))
