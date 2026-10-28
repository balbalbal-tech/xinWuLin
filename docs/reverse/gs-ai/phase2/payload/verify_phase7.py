"""Verify native Lua-output binding and same-commit configuration interface.
Original program, interpreter, and RNG are NEVER executed.
"""
import hashlib,json,re,struct,subprocess
import recover as r
base=json.loads(subprocess.check_output(['python3',str(r.ROOT/'verify_evidence.py')],text=True))
assert base['status']=='PASS'
inst={}
for p in (r.ROOT/'evidence').glob('*.asm'):
 for line in p.read_text().splitlines():
  t=line.split('\t')
  if len(t)>2 and re.match(r'^\s*[0-9a-f]+:$',t[0]):inst[int(t[0].strip()[:-1],16)]=t[2].strip()
pins=[]
for name in ['phase7-calc-caller-slice-pins.json','phase7-effect-slice-pins.json']:
 pins+=json.loads((r.ROOT/'evidence'/name).read_text())
decoded={}
for p in pins:
 a,z=[int(x,16)for x in p['sourceFde']];assert(a,z)in r.ranges and z-a<=65536
 assert hashlib.sha256(r.b[r.off(a):r.off(a)+z-a]).hexdigest()==p['sourceFdeSha256']
 if a not in decoded:
  asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(r.ELF)],text=True)
  decoded[a]=[re.sub(r' <[^>]+>','',l)for l in asm.splitlines()if re.match(r'^\s*[0-9a-f]+:\t',l)]
 start,end=int(p['start'],16),int(p['endExclusive'],16);assert a<=start<end<=z and end-start<=4096
 stored=(r.ROOT/'evidence'/p['file']).read_text().splitlines()[1:]
 assert stored==[l for l in decoded[a]if start<=int(l.split(':')[0],16)<end]
 cursor=start
 for line in stored:
  t=line.split('\t');pc=int(t[0].strip()[:-1],16);b=bytes.fromhex(t[1].strip())
  assert pc==cursor and r.b[r.off(pc):r.off(pc)+len(b)]==b;cursor+=len(b)
  if len(t)>2 and t[2].strip():inst[pc]=t[2].strip()
 assert cursor==end and p['bytes']==end-start
 assert hashlib.sha256(r.b[r.off(start):r.off(start)+end-start]).hexdigest()==p['sha256']
def edge(pc,target):
 b=r.b[r.off(pc):r.off(pc)+5]
 assert b[0]==0xe8 and pc+5+struct.unpack_from('<i',b,1)[0]==target
 assert inst[pc].split()[:2]==['call',f'{target:x}']
 return {'pc':hex(pc),'target':hex(target),'bytes':b.hex(),'decodedInstruction':True}
ep=[edge(*p)for p in [(0x6a6f5d,0x6a7396),(0x6a73c2,0x44b208),
 (0x6a747c,0x44bc18),(0x6a76cd,0x44b298),(0x6a7730,0x44b298),
 (0x5c5f3f,0x5d6fac),(0x5c5fd4,0x5b5670),(0x5b5ac5,0xcc214e),
 (0x5b5b2f,0xcc214e),(0x5b5b78,0x5d816b),(0x68ed82,0xf5a0d4),
 (0x68eed1,0x4f3770),(0x69ba4a,0x4f3770),(0xcc217a,0xcc2040)]]
def literal(va,s):
 b=s.encode()+b'\0';assert r.b[r.off(va):r.off(va)+len(b)]==b
 return {'va':hex(va),'text':s,'bytes':b.hex()}
lits=[literal(0x13b5da0,'damage_life'),literal(0x13b6020,'damage_add_enmity_p'),
 literal(0x13b49e0,'SKILL_MAGIC_DAMAGE_ATTRIB'),literal(0x13b43fe,'GetSkillLevelData'),
 literal(0x13b43fa,'sdd'),literal(0x13b43cc,','),literal(0x13b0f00,'\\settings\\skill\\missles.txt'),
 literal(0x13b0f47,'ID'),literal(0x13b0f50,'Type')]
for pc,target in [(0x6a7464,0x13b5c60),(0x6a6d26,0x13b4980),(0x6a6d56,0x13b43fe),
 (0x68ed7b,0x13b0f00),(0x68ee78,0x13b0f47),(0x68ef6f,0x13b0f50)]:
 b=r.b[r.off(pc):r.off(pc)+7];assert pc+7+struct.unpack_from('<i',b,3)[0]==target
assert (0x13b5da0-0x13b5c60)//32==10 and(0x13b6020-0x13b5c60)//32==30
checks={0x6a748c:'mov    DWORD PTR [rax+0x3c],edx',
 0x6a76e6:'mov    DWORD PTR [rax+rcx*4+0x4],edx',
 0x6a76df:'lea    rcx,[rdx+0x4]',0x6a76ee:'cmp    DWORD PTR [rbp-0x10],0x9',
 0x6a7745:'mov    DWORD PTR [rax+rdx*4],ecx',
 0x5b584f:'mov    eax,DWORD PTR [rax+0x30]',0x5b5854:'imul   ecx,DWORD PTR [rbp-0x68]',
 0x5b5858:'mov    edx,0x51eb851f',0x5b5861:'sar    edx,0x5',
 0x5b586b:'sub    ecx,eax',0x5b5a41:'cvttsd2si eax,xmm0',
 0x5b5a45:'mov    DWORD PTR [rbx+0x44],eax',0x5b5aca:'mov    DWORD PTR [rbx+0x44],eax',
 0x68eedd:'mov    DWORD PTR [rax],edx',0x68ef53:'lea    rcx,[rdx+0x20]',
 0x69ba53:'imul   rax,rax,0x5c',0xcc219e:'add    eax,0x64',
 0xcc21a3:'imul   ecx,DWORD PTR [rbp-0x38]',0xcc21be:'lea    eax,[rbx+rax*1]',
 0x5d8185:'jge    5d818d'}
for pc,want in checks.items():assert inst[pc]==want,(hex(pc),inst[pc])
relocs=subprocess.check_output(['readelf','-rW',str(r.ELF)],text=True)
imports=[]
for pc,name in [(0x44b208,'strtok'),(0x44bc18,'strcmp'),(0x44b298,'atoi')]:
 b=r.b[r.off(pc):r.off(pc)+6];assert b[:2]==b'\xff\x25';got=pc+6+struct.unpack_from('<i',b,2)[0]
 rel=next(l for l in relocs.splitlines()if f'{got:016x} 'in l);assert name+'@GLIBC' in rel
 imports.append({'plt':hex(pc),'name':name,'relocation':rel,'bytes':b.hex()})
table=0x13879a4
cases={str(i):hex(table+struct.unpack_from('<i',r.b,r.off(table)+4*i)[0])for i in [10,30]}
assert cases=={'10':'0x5c6b1d','30':'0x5cc5a5'}
constants=[]
for va,value in [(0x13939b8,1.0),(0x13939c0,100.0)]:
 b=r.b[r.off(va):r.off(va)+8];assert struct.unpack('<d',b)[0]==value
 constants.append({'va':hex(va),'double':value,'bytes':b.hex()})
out={'status':'PASS','derivedSha256':hashlib.sha256(r.b).hexdigest(),'baseVerification':base,
 'newDirectEdges':ep,'slices':pins,'sliceBytesIncludingOverlap':sum(p['bytes']for p in pins),
 'literals':lits,'imports':imports,'effectTypeCases':cases,'doubleConstants':constants,
 'instructions':{hex(k):v for k,v in checks.items()},
 'factorXParsedOffset':'0x30','factorXScalarPrefix':'wrap32(X*sampledFirst)/100',
 'nextNativeAdjustment':'cc214e arithmetic and cc2040 local flow recovered; native container implementations/data unknown',
 'sameCommitConfigEvidence':'phase7-config-map.json',
 'originalExecuted':False,'luaExecuted':False,'liveLoadObserved':False,
 'final701DamageKnown':False,'unityIdJoinEstablished':False}
(r.ROOT/'evidence/phase7-native-map.json').write_text(json.dumps(out,indent=2)+'\n')
print(json.dumps({'status':'PASS','functions':base['functions'],'asmBytesCompared':base['asmBytesCompared'],
 'additionalSlices':len(pins),'additionalSliceBytesIncludingOverlap':out['sliceBytesIncludingOverlap'],
 'newDirectEdges':len(ep),'originalExecuted':False,'luaExecuted':False}))
