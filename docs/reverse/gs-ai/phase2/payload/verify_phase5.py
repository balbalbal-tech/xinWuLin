"""Verify bounded slices by decoding from their known FDE start in memory.
No whole-function dump retained, original execution or native emulation.
"""
import hashlib,json,re,struct,subprocess
import recover as r

base=json.loads(subprocess.check_output(['python3',str(r.ROOT/'verify_evidence.py')],text=True))
assert base['status']=='PASS'
pins=[]
for name in ['phase5-slice-pins.json','phase5-parameter-slice-pins.json','phase5-dispatch-slice-pins.json']:
 pins+=json.loads((r.ROOT/'evidence'/name).read_text())
decoded={};inst={};checked=0
for pin in pins:
 a,z=map(lambda x:int(x,16),pin['sourceFde'])
 assert (a,z)in r.ranges and z-a==pin['sourceFdeBytes']and z-a<=65536
 whole=r.b[r.off(a):r.off(a)+z-a];assert hashlib.sha256(whole).hexdigest()==pin['sourceFdeSha256']
 if a not in decoded:
  asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(r.ELF)],text=True)
  asm=re.sub(r' <[^>]+>','',asm)
  decoded[a]=[line for line in asm.splitlines()if re.match(r'^\s*[0-9a-f]+:\t',line)]
 start,end=int(pin['start'],16),int(pin['endExclusive'],16)
 assert a<=start<end<=z and end-start<=4096
 fresh=[l for l in decoded[a]if start<=int(l.split(':')[0],16)<end]
 stored=(r.ROOT/'evidence'/pin['file']).read_text().splitlines()[1:]
 assert fresh==stored
 cursor=start
 for line in stored:
  p=line.split('\t');pc=int(p[0].strip()[:-1],16);b=bytes.fromhex(p[1].strip())
  assert pc==cursor and r.b[r.off(pc):r.off(pc)+len(b)]==b;cursor+=len(b)
  if len(p)>2 and p[2].strip():inst[pc]=p[2].strip()
 assert cursor==end and pin['bytes']==end-start
 assert int(pin['focusPc'],16)in inst
 raw=r.b[r.off(start):r.off(start)+end-start];assert hashlib.sha256(raw).hexdigest()==pin['sha256']
 checked+=len(raw)
for p in (r.ROOT/'evidence').glob('*.asm'):
 for l in p.read_text().splitlines():
  t=l.split('\t')
  if len(t)>2 and re.match(r'^\s*[0-9a-f]+:$',t[0]):inst[int(t[0].strip()[:-1],16)]=t[2].strip()
def edge(pc,target):
 b=r.b[r.off(pc):r.off(pc)+5]
 assert b[0]==0xe8 and pc+5+struct.unpack_from('<i',b,1)[0]==target
 assert inst[pc].split()[:2]==['call',f'{target:x}']
 return {'pc':hex(pc),'target':hex(target),'bytes':b.hex(),'decodedInstruction':True}
edges=[edge(*x)for x in [(0x5aaaf4,0x5afb1a),(0x5b0ff1,0x5e1db8),
 (0x5c5e0e,0x4d48bc),(0x5cca06,0x60abe0),(0x5ccbd3,0x5e0a46),
 (0x5ccc79,0x64844a),(0x5ccf1d,0x60abe0),(0x5ccf4a,0x5e0a46)]]
va=0x13879a4;raw=r.b[r.off(va):r.off(va)+38*4]
targets=[va+x[0]for x in struct.iter_unpack('<i',raw)]
assert targets[30]==0x5cc5a5
assert inst[0x5c6688].endswith('# 13879a4') and inst[0x5c66a0]=='jmp    rax'
assert inst[0x5c6083]=='mov    DWORD PTR [rbp-0x430],0x2'
assert inst[0x5c608d]=='mov    DWORD PTR [rbp-0x42c],0xf'
assert inst[0x5c6097]=='mov    DWORD PTR [rbp-0x428],0x11'
assert inst[0x5c605b]=='mov    DWORD PTR [rbp-0x2ec],0x0'
assert inst[0x5cc5ab]=='mov    DWORD PTR [rbp-0x2ec],eax'
assert inst[0x5ccc85]=='cmp    DWORD PTR [rbp-0x9c],0x2'
result={'status':'PASS','derivedSha256':hashlib.sha256(r.b).hexdigest(),'baseVerification':base,
 'slices':pins,'sliceBytesIncludingOverlap':checked,'directEdges':edges,
 'effectTypeTable':{'va':hex(va),'bytes':raw.hex(),'case30':'0x5cc5a5','count':38,'enumNameUnknown':True},
 'fullFunctionDisassemblyRetained':False,'originalExecuted':False,'luaExecuted':False,
 'ordinaryDamageFormulaRecovered':False,'unityIdJoinEstablished':False}
(r.ROOT/'evidence/phase5-native-map.json').write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps({'status':'PASS','priorBoundedFunctions':base['functions'],'priorAsmBytes':base['asmBytesCompared'],
 'slices':len(pins),'sliceBytesIncludingOverlap':checked,'newDirectEdges':len(edges),'originalExecuted':False}))
