"""Static ELF/asm verification only; never execute/map/emulate the original."""
import hashlib,json,re,struct,subprocess
import recover as r

base=json.loads(subprocess.check_output(['python3',str(r.ROOT/'verify_evidence.py')],text=True))
assert base['status']=='PASS'
inst={}
for p in (r.ROOT/'evidence').glob('*.asm'):
 for line in p.read_text().splitlines():
  parts=line.split('\t')
  if len(parts)>2 and re.match(r'^\s*[0-9a-f]+:$',parts[0]):
   inst[int(parts[0].strip()[:-1],16)]=parts[2].strip()

def edge(pc,target):
 b=r.b[r.off(pc):r.off(pc)+5]
 assert b[0]==0xe8 and pc+5+struct.unpack_from('<i',b,1)[0]==target
 assert inst[pc].split()[:2]==['call',f'{target:x}']
 return {'call':hex(pc),'target':hex(target),'bytes':b.hex(),'instructionVerified':True}

pairs=[(0xe23a9a,0xe2494c),(0xe24c5c,0xe250ba),(0xe24dc2,0xe250ba),
 (0xe24e69,0xe250ba),(0xe25194,0xe2525c),(0xe2523c,0xe26cbe),
 (0xe24ccd,0xe27224),(0xe24e26,0xe27224),(0xe24ecd,0xe27224),
 (0xe27274,0xe25d96),(0xe265b4,0x69e64c),(0xe2664c,0x58ba7e),
 (0xe267d4,0x5b4484),(0xe26882,0x5b4484),(0xe269b6,0x5b4484),(0xe26a59,0x5b4484),
 (0x5b535f,0x5b5dfc),(0x5b53b1,0x5b5dfc),
 (0xe09c94,0x5e1f5c),(0xe09d47,0x4b9eca),(0xe09d5d,0x4d48bc),
 (0x9de98b,0x5e1f5c),(0x5e17bb,0x5e1db8),(0xe2761e,0x6d85f4)]
edges=[edge(*x)for x in pairs]
slots=[]
for va,want in [(0x1c25ad8,0xe08d96),(0x1c25b18,0xe09c58)]:
 b=r.b[r.off(va):r.off(va)+8];assert struct.unpack('<Q',b)[0]==want
 slots.append({'va':hex(va),'target':hex(want),'bytes':b.hex()})
assert inst[0xdfceee]=='mov    QWORD PTR [rax+0x20],0x49'
assert inst[0xdfcefa]=='mov    QWORD PTR [rax+0x28],0x0'
assert inst[0x58bc98]=='call   rax' and inst[0xe08f5d]=='call   rax'

pairva=0x1e97a00;raw=r.b[r.off(pairva):r.off(pairva)+16]
stringva,wrapper=struct.unpack('<QQ',raw);assert (stringva,wrapper)==(0x1467656,0x9de8f2)
o=r.off(stringva);name=r.b[o:r.b.index(b'\0',o)+1]
assert name==b'GetWhoHitNpcMost\0'
binding={'pairVa':hex(pairva),'pairBytes':raw.hex(),'stringVa':hex(stringva),
 'stringBytes':name.hex(),'name':name[:-1].decode(),'wrapperVa':hex(wrapper),
 'scope':'original static name/function pair and wrapper call verified; registration execution not observed'}

critical={0xe2724b:'mov    DWORD PTR [rax+0x8c],0x2',
 0xe2763d:'mov    DWORD PTR [rax+0x8c],0x3',
 0x58bc31:'cmp    DWORD PTR [rbp-0x1c],0x8',
 0xe08ed1:'mov    DWORD PTR [rax+0xf20],edx',
 0xe09d50:'mov    DWORD PTR [rdx+0xefc],eax',
 0xe09d66:'mov    DWORD PTR [rdx+0xf00],eax',
 0x5e1fa0:'cwde',0x5e1fa6:'imul   ecx,eax',
 0x5e1fdf:'jle    5e1fed',0x5e1ff1:'cmp    DWORD PTR [rbp-0x8],0x2',
 0x5e15f9:'mov    DWORD PTR [rbp-0x44],eax',
 0x5e166a:'cwde',0x5e1671:'jge    5e1691',
 0x5e168c:'mov    WORD PTR [rax+rcx*2+0xc],dx',
 0x5e1eaa:'cmp    eax,0x10e'}
for pc,expected in critical.items():assert inst[pc]==expected,(hex(pc),inst[pc],expected)

result={'status':'PASS','inputDerivedSha256':hashlib.sha256(r.b).hexdigest(),
 'baseVerification':base,'phase3DirectEdges':edges,'activeAiSlots':slots,
 'eventMember':{'ctor':'0xdfcec0','tokenWrite':'0xdfceee','memberOffset':'0x20',
 'token':'0x49','adjustor':0,'resolvedVslot':'0x48','resolvedTarget':'0xe09c58'},
 'originalQueryName':binding,'criticalInstructions':[{ 'pc':hex(pc),'instruction':v}for pc,v in critical.items()],
 'originalExecuted':False,'nativeEmulated':False,'luaExecuted':False,
 'unityBuildOrIdJoinEstablished':False,'damageFormulaRecovered':False,
 'scope':'bounded control-flow and scalar translations; whole candidate traversal/effect execution not claimed'}
(r.ROOT/'evidence/phase3-native-map.json').write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps({'status':'PASS','functions':base['functions'],'asmBytesCompared':base['asmBytesCompared'],
 'phase3DirectEdges':len(edges),'queryName':binding['name'],'originalExecuted':False}))
