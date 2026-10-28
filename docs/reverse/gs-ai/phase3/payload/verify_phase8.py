"""Byte/static metadata checks only; no original code execution or emulation.
Constructor records below are read from decoded literal stores and base ctor links,
not machine-state execution. Unknown virtual semantics are not inferred from names.
"""
import hashlib,json,re,struct,subprocess
import recover as r
sha=lambda b:hashlib.sha256(b).hexdigest()
base=json.loads(subprocess.check_output(['python3',str(r.ROOT/'verify_evidence.py')],text=True));assert base['status']=='PASS'
inst={};raw={}
for p in (r.ROOT/'evidence').glob('*.asm'):
 for line in p.read_text().splitlines():
  t=line.split('\t')
  if len(t)>2 and re.match(r'^\s*[0-9a-f]+:$',t[0]):
   pc=int(t[0].strip()[:-1],16);inst[pc]=t[2].strip();raw[pc]=t[1].strip()
rels=subprocess.check_output(['readelf','-rW',str(r.ELF)],text=True).splitlines()
syms=subprocess.check_output(['readelf','-Ws',str(r.ELF)],text=True).splitlines()
rows=json.loads((r.ROOT/'evidence/phase8-registry-initial.json').read_text())
expected=['KDialogAI','KActiveAttackAI','KClientAI','KActiveAttack2AI','KPickCorpseAI','KPassivityAttackAI','KGroupAttackAI','KHostility','KFollowerPassivitAI','KEscapeAI','KAreaActiveAttackAI','KAIClientAutoFightEmei','KClientNpcAI','KDeludeAI','KCorpseRevivalPassiveAI','KCorpseRevivalBerserkAI',None,'KSMAiAttack','KSMAiMove','KSMAiPatrol','KSMAiProtect','KPetAttackAI','KPathPatrolAI','KSMAiAttackTarget']
def edge(pc,target):
 b=r.b[r.off(pc):r.off(pc)+5];assert b[0]==0xe8 and pc+5+struct.unpack_from('<i',b,1)[0]==target
 assert inst[pc].split()[:2]==['call',f'{target:x}']
 return {'pc':hex(pc),'target':hex(target),'hex':b.hex()}
# Confirm imported memset rather than naming its PLT slot by guess.
p=0x44b268;b=r.b[r.off(p):r.off(p)+6];assert b[:2]==b'\xff\x25';got=p+6+struct.unpack_from('<i',b,2)[0]
memsetrel=next(l for l in rels if l.startswith(f'{got:016x} '));assert 'memset@GLIBC' in memsetrel
assert inst[0x554688]=='mov    edx,0xc0' and inst[0x55468d]=='mov    esi,0x0'
assert inst[0xe08baa]=='mov    edx,0xc0' and inst[0xe08ba6]=='add    rax,0x10'
parents={0xe08b78:0x55adc6,0x566b3e:0xe08b78,0x5a1d0c:0xe08b78}
for x in rows:
 ctor=int(x['constructor'],16);a,z=next((a,z)for a,z in r.ranges if a==ctor)
 calls=[(pc,int(v.split()[1],16))for pc,v in sorted(inst.items())if a<=pc<z and re.fullmatch(r'call   [0-9a-f]+',v)]
 parents[ctor]=calls[0][1]
 assert parents[ctor]in[0x55adc6,0xe08b78,0x566b3e,0x566e06,0x5a1d0c]
def stores(ctor):
 a,z=next((a,z)for a,z in r.ranges if a==ctor);out=[]
 for pc,v in sorted(inst.items()):
  if not a<=pc<z:continue
  m=re.fullmatch(r'mov    QWORD PTR \[rax\+0x([0-9a-f]+)\],0x([0-9a-f]+)',v)
  if m:out.append({'pc':hex(pc),'offset':hex(int(m[1],16)),'literal':hex(int(m[2],16))})
 return out
def constants(ctor):
 if ctor==0x55adc6:return {}
 if ctor==0xe08b78:return {i:0 for i in range(0x10,0xd0,8)}
 d=constants(parents[ctor]);d.update({int(s['offset'],16):int(s['literal'],16)for s in stores(ctor)})
 return d
result=[];eps=[]
factoryText=(r.ROOT/'evidence/554718.asm').read_text()
allocations=[(int(pc,16),int(n,16))for pc,n in re.findall(r'^\s*([0-9a-f]+):.*mov    edi,0x([0-9a-f]+)$',factoryText,re.M)]
assert len(allocations)==23
for x in rows:
 i=x['slot'];ctor=int(x['constructor'],16);vp=int(x['addressPoint'],16);vt=vp-16
 symbol='_ZTV'+str(len(expected[i]))+expected[i];assert x['vtableSymbol']==symbol
 rel=next(l for l in rels if l.startswith(f"{int(x['vtableGot'],16):016x} "));assert rel==x['relocation']
 sym=next(l.split()for l in syms if l.split()[-1:]==[symbol]);assert int(sym[1],16)==vt
 size=int(sym[2]);body=r.b[r.off(vt):r.off(vt)+size]
 eps.append(edge(int(x['factoryCall'],16),ctor))
 assert inst[int(x['slotWrite'],16)]==('mov    QWORD PTR [rax],rdx'if i==0 else f'mov    QWORD PTR [rax+0x{i*8:x}],rdx')
 # Constructor uses a relocated vtable pointer, adds16, and stores to *this.
 a,z=next((a,z)for a,z in r.ranges if a==ctor)
 vload=next(pc for pc,v in inst.items()if a<=pc<z and 'mov    rdx,QWORD PTR [rip+'in v)
 bb=r.b[r.off(vload):r.off(vload)+7];assert vload+7+struct.unpack_from('<i',bb,3)[0]==int(x['vtableGot'],16)
 assert inst[vload+7]=='lea    rdx,[rdx+0x10]' and inst[vload+11]=='mov    QWORD PTR [rax],rdx'
 slots=[{'offset':hex(k),'target':hex(struct.unpack_from('<Q',body,16+k)[0])}for k in range(0,size-16,8)]
 c=constants(ctor);tokens=[]
 for k in range(0x10,0xd0,16):
  if k not in c:continue
  token=c[k];adjust=c[k+8];target=None
  if token:
   assert token&1 and adjust==0 and token-1<size-16
   target=hex(struct.unpack_from('<Q',body,16+token-1)[0])
  tokens.append({'memberOffset':hex(k),'token':hex(token),'adjustor':adjust,'virtualSlot':hex(token-1)if token else None,'target':target})
 result.append({**x,'className':expected[i],'vtableBytes':size,'vtableSha256':sha(body),'vtableHex':body.hex(),'virtualSlots':slots,
  'allocatedBytes':max((pc,n)for pc,n in allocations if pc<int(x['factoryCall'],16))[1],
  'baseConstructor':hex(parents[ctor]),'ownConstantStoresInOrder':stores(ctor),'constructorMemberPairs':tokens,
  'interpretation':'static constant-store/base-link deduction, not native execution; runtime mutation unknown'})
assert sorted(x['slot']for x in rows)==[i for i in range(24)if i!=16]
# Decode the whole bounded factory; exactly23 object stores, not a guessed gap.
f=(r.ROOT/'evidence/554718.asm').read_text();writes=re.findall(r'mov    QWORD PTR \[rax(?:\+0x([0-9a-f]+))?\],rdx',f)
assert sorted(int(x or '0',16)//8 for x in writes)==[i for i in range(24)if i!=16]
table=0x13876f0;targets=[table+struct.unpack_from('<i',r.b,r.off(table)+4*i)[0]for i in range(9)]
assert targets==[0x5adfca,0x5addbe,0x5addf6,0x5ade2e,0x5ade66,0x5ade9e,0x5aded6,0x5adf19,0x5adf51]
for pc,i in [(0x5addbe,1),(0x5addf6,5),(0x5ade2e,6),(0x5ade66,4),(0x5ade9e,3),(0x5aded6,7),(0x5adf19,10),(0x5adf95,22)]:assert inst[pc]==f'mov    esi,0x{i:x}'
# Slices of the large actor postprocess, decoded from FDE start before comparison.
slices=json.loads((r.ROOT/'evidence/phase8-disengage-slice-pins.json').read_text())+json.loads((r.ROOT/'evidence/phase8-registry-init-slice-pins.json').read_text())
for p in slices:
 a,z=map(lambda s:int(s,16),p['sourceFde']);assert(a,z)in r.ranges and z-a<=65536
 assert sha(r.b[r.off(a):r.off(a)+z-a])==p['sourceFdeSha256']
 asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(r.ELF)],text=True)
 asm=[re.sub(r' <[^>]+>','',l)for l in asm.splitlines()if re.match(r'^\s*[0-9a-f]+:\t',l)]
 lo,hi=int(p['start'],16),int(p['endExclusive'],16)
 assert hi-lo<=4096 and sha(r.b[r.off(lo):r.off(lo)+hi-lo])==p['sha256']
 saved=(r.ROOT/'evidence'/p['file']).read_text().splitlines()[1:]
 assert saved==[l for l in asm if lo<=int(l.split(':')[0],16)<hi]
 for line in saved:
  t=line.split('\t')
  if len(t)>2 and t[2].strip():inst[int(t[0].strip()[:-1],16)]=t[2].strip()
for pc,t in [(0x4bf2b0,0x554678),(0x4b0b30,0x554718),(0x554695,0x44b268),(0xe08bb7,0x44b268),(0xe0aa72,0x44bee8),(0xe0aac5,0x6412b4),(0xe0ab03,0x5aca52),(0xe0ab36,0x44bee8),(0xe0aba0,0x6412b4),(0xe0abde,0x5aca52),(0x64130f,0xf628c6),(0x641321,0xf628c6),(0xe0a338,0x506118),(0xe0a397,0x5aca52),(0xe0a3ba,0x58b442),(0xe0a412,0x5c115e),(0xe0a4ab,0x5aca52),(0x4ca8d2,0x4cb242),(0x5bf9d3,0x6dc642),(0x5bfbd9,0x6401f0),(0x5a1eb3,0x5a8c18),(0x5a1efa,0x640600),(0x5a29c7,0x506118),(0x5a2a30,0x5aca52),(0x58b2ca,0x58b1bc),(0x58b29d,0x58b1bc),(0xe090eb,0x58b2a4),(0xe0b630,0x58b248),(0x5b0a0b,0x5e2022),(0x5b0b1f,0x60abe0),(0x5b0b9a,0x60abe0)]:eps.append(edge(pc,t))
checks={0x5f764f:'mov    edx,0x18',0x5f765f:'mov    WORD PTR [rbp-0x544],ax',0x5f7691:'mov    edx,0x19',0x5f76a1:'mov    WORD PTR [rbp-0x542],ax',0x5add8c:'movzx  eax,WORD PTR [rax+0x7c]',0x5add90:'cwde',0xe092e2:'cmp    rax,0x41',0xe0b5c4:'cmp    rax,0x41',0xe09bef:'mov    rax,QWORD PTR [rbp-0x28]',0xe0a39c:'jmp    e0a4b7',0xe0a4b7:'mov    eax,DWORD PTR [rbp-0x18]',0xe0950c:'je     e0955d',0x4ca92d:'mov    DWORD PTR [rax+0x98],edx',0x4ca93e:'mov    DWORD PTR [rax+0x9c],edx',0x5b0982:'jne    5b0bb0',0x5b0b61:'je     5b0bb0'}
for pc,want in checks.items():assert inst[pc]==want,(hex(pc),inst[pc])
# Read only short diagnostic literal, not unrelated runtime configuration.
literal=0x13634e0;assert r.b[r.off(literal):r.off(literal)+7]==b'AddNpc\0'
out={'status':'PASS','sourceSha256':sha(r.b),'baseVerification':base,'registrySlots':24,'allocatedSlots':23,'unwrittenSlot':16,'initialRegistryClearBytes':192,'factory':'0x554718','registry':result,'nullSlotEvidence':'554678 memset0xc0;554718 exact23stores excludes16; no claim about unobserved later writes','memsetRelocation':memsetrel,'directEdges':eps,'configAiSwitch':{'tableVa':hex(table),'hex':r.b[r.off(table):r.off(table)+36].hex(),'targets':[hex(v)for v in targets],'map':[None,1,5,6,4,3,7,10,22],'gates':'actor1840<0; kind0..4; kind6->registry0; othersnull'},'slices':slices,'instructions':{hex(k):v for k,v in checks.items()},'originalExecuted':False,'originalCodeEmulated':False,'runtimeMutationKnown':False,'guaranteedReturnHomeProven':False,'unityIdJoinEstablished':False,'productionBound':False}
(r.ROOT/'evidence/phase8-registry-map.json').write_text(json.dumps(out,indent=2)+'\n')
print(json.dumps({'status':'PASS','registrySlots':24,'allocatedSlots':23,'vtableBytes':sum(x['vtableBytes']for x in result),'functions':base['functions'],'nativeCodeBytes':base['asmBytesCompared'],'directEdges':len(eps),'slices':len(slices),'originalExecuted':False}))
