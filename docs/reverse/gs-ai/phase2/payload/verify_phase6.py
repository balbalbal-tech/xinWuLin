"""Static receiver/source-range proof. Does not execute original code or RNG."""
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
 return {'pc':hex(pc),'target':hex(target),'bytes':b.hex(),'decodedInstruction':True}
ep=[edge(*p)for p in [(0x5b5e83,0x4b9edc),(0x5b5f23,0x60abe0),
 (0x5b5f5a,0x60e794),(0x5b5fd3,0x5c372a),(0x5b6101,0x5c4904),
 (0x5b617f,0x5c4008),(0x5b61a2,0x6c2ae6),(0x5b6202,0xb17e64),
 (0x5b6262,0xb17e64),(0x5c383c,0x44bee8),(0x5c3894,0x4d4a00),
 (0x5c38d1,0x4d4a00),(0x5c3941,0x5ffb94),(0x5c3967,0x76997c),
 (0x5c398f,0x4f3e80),(0x5c3a05,0x44bee8),(0x4d4a10,0xf628c6),
 (0x6c2f97,0x710f22),(0x6c3049,0x70f3a4),(0x6c30bc,0x60b5cc)]]
checks={0x5b5ead:'cmp    DWORD PTR [rbp-0x60],0x16e',
 0x5b5ff3:'and    eax,0x50aff',0x5b6267:'mov    eax,0x1',
 0x5b5f5f:'mov    eax,0x0',0x5b5ee9:'cmp    DWORD PTR [rbp-0x14],0x9',
 0x5b5eef:'cmp    DWORD PTR [rbp-0x14],0xb',
 0x5b5ef5:'cmp    DWORD PTR [rbp-0x14],0xd',
 0x5b5efb:'cmp    DWORD PTR [rbp-0x14],0x10',
 0x5b5f01:'cmp    DWORD PTR [rbp-0x14],0x12',
 0x5c384e:'idiv   ecx',0x5c3a17:'idiv   ecx',
 0x5c39be:'sar    eax,0x10',0x5c39cb:'and    eax,0xffff',
 0x4b9ee8:'mov    eax,DWORD PTR [rax+0xc]',
 0x4b9f00:'and    eax,0x200',0x4d4a18:'setl   al',
 0xf628d9:'imul   eax,eax,0xf25',0xf628df:'add    eax,0x7385',
 0xf628f5:'div    DWORD PTR [rbp-0x4]',0xf628d1:'je     f628fc'}
for pc,want in checks.items():assert inst[pc]==want,(hex(pc),inst[pc],want)
# Prove the state-address RIP operands, not just guessed labels.
for pc,length,dispOff in [(0xf628d3,6,2),(0xf628e4,6,2),(0xf628ea,6,2)]:
 b=r.b[r.off(pc):r.off(pc)+length]
 assert pc+length+struct.unpack_from('<i',b,dispOff)[0]==0x1e9cda0
fields=json.loads((r.ROOT/'evidence/phase2-loader-fields.json').read_text())['fields']
selected=[]
for label,offset in [('Style1',0x20),('DamageType',0x28)]:
 f=next(x for x in fields if x['label']==label)
 assert int(f['destinationOffset'],16)==offset
 va=int(f['stringVa'],16);raw=bytes.fromhex(f['stringBytes'])
 assert raw==label.encode()+b'\0' and r.b[r.off(va):r.off(va)+len(raw)]==raw
 pc=int(f['leaPc'],16);raw=bytes.fromhex(f['leaBytes'])
 assert r.b[r.off(pc):r.off(pc)+len(raw)]==raw
 assert pc+len(raw)+struct.unpack_from('<i',raw,3)[0]==va
 assert inst[int(f['offsetInstructionPc'],16)]==f['offsetInstruction']
 selected.append(f)
new=[]
for va in [0x4b9edc,0x4b9eee,0x4d4a00,0x5c372a,0x6c2ae6,0xf628c6]:
 a,z=next((a,z)for a,z in r.ranges if a==va);raw=r.b[r.off(a):r.off(a)+z-a]
 new.append({'start':hex(a),'endExclusive':hex(z),'bytes':z-a,'sha256':hashlib.sha256(raw).hexdigest(),
             'fileOffset':hex(r.off(a)),'localPseudoComplete':va!=0x6c2ae6})
out={'status':'PASS','derivedSha256':hashlib.sha256(r.b).hexdigest(),'baseVerification':base,
 'newFdePins':new,'newDirectEdges':ep,'scalarInstructions':{hex(k):v for k,v in checks.items()},
 'originalColumnLinks':selected,'lcgStateVa':'0x1e9cda0','liveSeedUnknown':True,
 'effectDispatchPseudo':'complete local 5b5dfc control flow; native callee bodies remain explicit',
 'ordinaryDamageFormulaRecovered':False,'gs701RuntimeLevelDataKnown':False,
 'originalExecuted':False,'originalRngExecuted':False,'luaExecuted':False,'unityIdJoinEstablished':False}
(r.ROOT/'evidence/phase6-native-map.json').write_text(json.dumps(out,indent=2)+'\n')
print(json.dumps({'status':'PASS','functions':base['functions'],'asmBytesCompared':base['asmBytesCompared'],
 'newFdePins':len(new),'newDirectEdges':len(ep),'originalExecuted':False,'originalRngExecuted':False}))
