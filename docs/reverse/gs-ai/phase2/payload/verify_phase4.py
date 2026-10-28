"""Verify local static recovery; no original program/Lua execution."""
import hashlib,json,re,struct,subprocess
import recover as r

base=json.loads(subprocess.check_output(['python3',str(r.ROOT/'verify_evidence.py')],text=True))
assert base['status']=='PASS'
inst={}
for p in (r.ROOT/'evidence').glob('*.asm'):
 for line in p.read_text().splitlines():
  t=line.split('\t')
  if len(t)>2 and re.match(r'^\s*[0-9a-f]+:$',t[0]):inst[int(t[0].strip()[:-1],16)]=t[2].strip()
def edge(pc,target):
 b=r.b[r.off(pc):r.off(pc)+5]
 assert b[0]==0xe8 and pc+5+struct.unpack_from('<i',b,1)[0]==target
 assert inst[pc].split()[:2]==['call',f'{target:x}']
 return {'call':hex(pc),'target':hex(target),'bytes':b.hex(),'instructionVerified':True}
pairs=[(0x7297f4,0x4d483a),(0x729845,0x60abe0),(0x7298a5,0x64844a),
 (0x72995f,0x5e0a46),(0x729979,0x58ba7e),(0x71f75c,0x60abe0),
 (0x727a80,0x60abe0),(0x5c3161,0x60abe0),(0x5c3252,0x5e0a46),
 (0x5b6034,0x5d6f4c),(0x5b6083,0x5c5d52),(0x5b6097,0x5d6f4c),
 (0x5b6115,0x5d6f4c),(0x5e1eee,0x4ca0a4),(0x4ca1d9,0x44b538),
 (0x4ca256,0x44b538),(0x60b004,0x7edc15)]
ep=[edge(*p)for p in pairs]
# Parse real dynamic symbols directly, not nearest-symbol objdump annotations.
sh=struct.unpack_from('<Q',r.b,40)[0];sz,n,_=struct.unpack_from('<HHH',r.b,58)
sections=[struct.unpack_from('<IIQQQQIIQQ',r.b,sh+i*sz)for i in range(n)]
dyn=next(s for s in sections if s[1]==11);ds=sections[dyn[6]];strings=r.b[ds[4]:ds[4]+ds[5]]
symbols={}
for off in range(dyn[4],dyn[4]+dyn[5],dyn[9]):
 name,info,other,idx,addr,size=struct.unpack_from('<IBBHQQ',r.b,off)
 if name:symbols[strings[name:strings.index(b'\0',name)].decode()]=(addr,size)
named=[]
for name,va,size in [('DamageLifeDirectly',0x7297b4,468),
 ('DamageLifePercentWhenDoSkill',0x71f6b2,185),('DamageLifePointWhenDoSkill',0x7279d6,185)]:
 mangled=f'_ZN17KSpecialAttribute{len(name)}{name}EiP4KNpci'
 assert symbols[mangled]==(va,size)
 b=r.b[r.off(va):r.off(va)+size]
 named.append({'mangled':mangled,'demangled':subprocess.check_output(['c++filt',mangled],text=True).strip(),
 'va':hex(va),'bytes':size,'sha256':hashlib.sha256(b).hexdigest()})
assert inst[0x71f754]=='mov    esi,0x7e'
assert inst[0x727a78]=='mov    esi,0x15a'
assert inst[0x72983d]=='mov    esi,0x2'
assert inst[0x60accd]=='mov    eax,DWORD PTR [rax+rdx*4]'
assert inst[0x60acdc]=='mov    DWORD PTR [rax+rdx*4],ecx'
assert inst[0x60ae7a]=='mov    DWORD PTR [rax+0x8],0x1'
assert inst[0x60aede]=='mov    DWORD PTR [rax+0x8],edx'
assert inst[0x7297dc]=='mov    DWORD PTR [rax+0x1248],edx'
assert inst[0x729860]=='mov    DWORD PTR [rbp-0x2b],eax'
literal=[]
for va,expected in [(0x139ca00,b'ddd\0'),(0x139ca04,b'OnHurt\0')]:
 raw=r.b[r.off(va):r.off(va)+len(expected)];assert raw==expected
 literal.append({'va':hex(va),'bytes':raw.hex(),'text':expected[:-1].decode()})
out={'status':'PASS','derivedSha256':hashlib.sha256(r.b).hexdigest(),'baseVerification':base,
 'phase4Edges':ep,'exactDynamicSymbols':named,'callbackLiterals':literal,
 'scope':'direct-life handler, bounded scalar/postwrite excerpts, and valid-pointer distance; not complete ordinary damage formula',
 'originalExecuted':False,'luaExecuted':False,'productionBound':False,'gs701ToUnity11971Established':False,
 'notUniversalOrdering':'missile candidate notification precedes receiver; DamageLifeDirectly records then notifies AFTER attr write request'}
(r.ROOT/'evidence/phase4-native-map.json').write_text(json.dumps(out,indent=2)+'\n')
print(json.dumps({'status':'PASS','functions':base['functions'],'asmBytesCompared':base['asmBytesCompared'],
 'phase4Edges':len(ep),'exactNamedFunctions':len(named),'originalExecuted':False}))
