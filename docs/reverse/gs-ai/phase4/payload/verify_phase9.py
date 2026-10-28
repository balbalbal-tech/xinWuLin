"""Static original-byte/decoded-address checks only. Does not run or emulate GS/Lua.
Writes one small Phase9 evidence map; use a materialized writable analysis copy.
"""
import hashlib,json,re,struct,subprocess
import recover as r
sha=lambda b:hashlib.sha256(b).hexdigest()
inst={};pins=[];seen=set()
def disasm(a,z):
 s=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(r.ELF)],text=True)
 return re.sub(r' <[^>]+>','',s).replace(str(r.ELF),'hash-verified-derived-ELF')
def index(s):
 for line in s.splitlines():
  t=line.split('\t')
  if len(t)>2 and re.match(r'^\s*[0-9a-f]+:$',t[0]) and t[2].strip():inst[int(t[0].strip()[:-1],16)]=t[2].strip()
for path in sorted((r.ROOT/'evidence').glob('phase9-*-pins.json')):
 for p in json.loads(path.read_text()):
  if 'sourceFde'in p:continue
  a,z=int(p['start'],16),int(p['endExclusive'],16)
  assert(a,z)in r.ranges and z-a==p['bytes'] and z-a<4096
  assert sha(r.b[r.off(a):r.off(a)+z-a])==p['sha256']
  text=disasm(a,z);assert text==(r.ROOT/f'evidence/{a:x}.asm').read_text()
  index(text)
  if a not in seen:pins.append(p);seen.add(a)
# Old pinned dependencies are checked against original bytes, not trusted by name.
reused=[]
for a in [0x5f6eec,0x5ad3f6,0x58b1bc,0x4f2eee,0x4b9edc,0x6412b4]:
 z=next(z for x,z in r.ranges if x==a);s=disasm(a,z)
 assert s==(r.ROOT/f'evidence/{a:x}.asm').read_text();index(s)
 reused.append({'start':hex(a),'endExclusive':hex(z),'sha256':sha(r.b[r.off(a):r.off(a)+z-a])})
slices=json.loads((r.ROOT/'evidence/phase9-creation-slice-pins.json').read_text())
for p in slices:
 a,z=map(lambda x:int(x,16),p['sourceFde']);assert(a,z)in r.ranges
 assert sha(r.b[r.off(a):r.off(a)+z-a])==p['sourceFdeSha256']
 lo,hi=int(p['start'],16),int(p['endExclusive'],16)
 assert hi-lo<=4096 and sha(r.b[r.off(lo):r.off(lo)+hi-lo])==p['sha256']
 allLines=[l for l in disasm(a,z).splitlines()if re.match(r'^\s*[0-9a-f]+:\t',l)]
 selected=[l for l in allLines if lo<=int(l.split(':')[0],16)<hi]
 assert selected==(r.ROOT/'evidence'/p['file']).read_text().splitlines()[1:]
 index('\n'.join(selected))
def edge(pc,target):
 raw=r.b[r.off(pc):r.off(pc)+5]
 assert raw[0]==0xe8 and pc+5+struct.unpack_from('<i',raw,1)[0]==target
 assert inst[pc].split()[:2]==['call',f'{target:x}'],hex(pc)
 return {'pc':hex(pc),'target':hex(target),'hex':raw.hex(),'decodedInstruction':True}
edges=[edge(pc,t)for pc,t in [
 (0x5f7cb2,0xf5680b),(0x4cab1a,0x5ad3f6),(0x5ae3aa,0x4b9edc),(0x5ae3d8,0x7edc15),
 (0x7edc99,0x6f641c),(0x6f6447,0xf68302),(0x7eddce,0xf668a8),(0xf66b13,0xf85a04),(0xf672e0,0xf89468),
 (0x4b0a58,0x4aff4f),(0x4aff90,0x9918a8),(0x9918b4,0xe7f3e8),(0x9918cc,0xf680ee),
 (0x99190b,0x9df4e1),(0x991923,0xf680ee),(0xf68146,0xf85b35),(0xf68168,0xf86223),
 (0xe389ce,0x4f2eee),(0xe389e9,0x58b1bc),(0xe452df,0x4f2eee),(0xe452fa,0x58b1bc),
 (0x9de05c,0x58bd76),(0x9de11a,0x58be4c),(0x58bda0,0x591e56),(0x58bde3,0x591e70),
 (0x58be67,0x591e96),(0x58be79,0x591e56),(0x566c6b,0x58be0e),(0x566cab,0x5ffc8a),
 (0x566d40,0x58bd76),(0x566d52,0x58bdee),(0x566d64,0x58be0e),(0x566db9,0x6412b4),(0x566df7,0x5aca52)]]
checks={0x5f7c93:'mov    edx,0x35',0x5f7cb7:'mov    DWORD PTR [rbp-0x46c],eax',
 0x5ae399:'mov    eax,DWORD PTR [rax+0x154]',0x5ae3dd:'mov    eax,0x1',
 0xe7f3ec:'mov    eax,0x3e4',0x9df4e5:'mov    eax,0x13',
 0xe38927:'cmp    DWORD PTR [rbp-0xc],0x17',0xe389de:'mov    edx,0x0',0xe452ef:'mov    edx,0x0',
 0x58b213:'cmp    DWORD PTR [rbp-0x14],0x0',0x58b217:'je     58b228',
 0x58b221:'mov    QWORD PTR [rax+0xb0],rdx',0x9ddf74:'jg     9ddf8f',0x9ddf83:'jg     9ddf8f',
 0x58bda5:'cmp    rax,0x9',0x58bda9:'seta   al',0x566cd9:'cmp    eax,0x60',
 0x566cdc:'jg     566d92',0x566cfe:'cmp    eax,0x13',0x566da0:'mov    r9d,0x60',
 0x566def:'mov    esi,0x2',0x566dfc:'mov    eax,DWORD PTR [rbp-0x1c]',
 0xf5686a:'cmp    edx,0x8000000b',0xf5688d:'neg    DWORD PTR [rbp-0xc]',0xf568b0:'xor    eax,0x12345678'}
for pc,w in checks.items():assert inst[pc]==w,(hex(pc),inst[pc],w)
def literal(a,w):
 raw=w.encode('ascii')+b'\0';assert r.b[r.off(a):r.off(a)+len(raw)]==raw
 return {'va':hex(a),'text':w,'hex':raw.hex()}
strings=[literal(a,w)for a,w in [(0x13876e4,'d'),(0x13876e6,'OnCreate'),(0x1403692,'PlayerIndex'),(0x140369e,'PlayerId'),(0x14036a7,'SubWorld')]]
rels=subprocess.check_output(['readelf','-rW',str(r.ELF)],text=True).splitlines()
syms=subprocess.check_output(['readelf','-Ws',str(r.ELF)],text=True).splitlines();tables=[]
for name,va,size,got in [('GameScriptFuns',0x1e98900,15936,0x1e8b938),('g_NpcScriptFuncs',0x1e97920,304,0x1e8e138)]:
 sym=next(x.split()for x in syms if x.split()[-1:]==[name]);assert int(sym[1],16)==va and int(sym[2])==size
 rel=next(x for x in rels if x.startswith(f'{got:016x} '));assert name in rel
 tables.append({'name':name,'va':hex(va),'bytes':size,'entryCount':size//16,'sha256':sha(r.b[r.off(va):r.off(va)+size]),'got':hex(got),'relocation':rel})
exports=[]
for va,name,target in [(0x1e9a400,'ChangeNpcToFight',0xe3889b),(0x1e9b190,'AddUnitStates',0xe44dc0),(0x1e979b0,'PushAiParam',0x9ddf2c),(0x1e979c0,'ClearAiParam',0x9de081)]:
 nameva,ptr=struct.unpack_from('<QQ',r.b,r.off(va));assert ptr==target
 strings.append(literal(nameva,name));exports.append({'pairVa':hex(va),'nameVa':hex(nameva),'name':name,'function':hex(target),'hex':r.b[r.off(va):r.off(va)+16].hex()})
j=0x154add4;assert j+struct.unpack_from('<i',r.b,r.off(j)+7*4)[0]==0xe452a6
j2=0x157c9ac;assert j2+struct.unpack_from('<i',r.b,r.off(j2)+(ord('d')-0x4e)*4)[0]==0xf66a99
for a,value in [(0x1468e78,1.0),(0x1404ec0,-1.0),(0x1551048,1.0)]:assert struct.unpack_from('<d',r.b,r.off(a))[0]==value
# Bind the previously proved SMAI member image to original vtable bytes again.
category=json.loads((r.ROOT/'evidence/phase8-registry-map.json').read_text())
# JSON layout is intentionally discovered by an explicit stable field below.
rows=category['registry']
smai=[]
for x in rows:
 if x['slot']not in [17,18,19]:continue
 vp=int(x['addressPoint'],16);assert struct.unpack_from('<Q',r.b,r.off(vp+0xf8))[0]==0x566c42
 smai.append({'registry':x['slot'],'className':x['className'],'vtableAddressPoint':x['addressPoint'],'virtualOffset':'0xf8','function':'0x566c42'})
assert len(smai)==3
out={'status':'PASS','sourceElfSha256':sha(r.b),'scope':'static new FDEs, reused dependency bytes, bounded callers, export relocations and branch assertions only',
 'newFunctionPins':pins,'reusedFunctionPins':reused,'slices':slices,'directCallEdges':edges,'checkedInstructions':{hex(k):v for k,v in checks.items()},
 'exportTables':tables,'selectedExports':exports,'selectedLiterals':strings,'smaiIdleDispatch':smai,
 'jumpEntries':[{'table':hex(j),'index':7,'target':'0xe452a6'},{'table':hex(j2),'index':ord('d')-0x4e,'target':'0xf66a99'}],
 'originalExecuted':False,'onCreateBodyAvailable':False,'ai32ToSmaiProven':False,'graphRegistrationProven':False,'unityJoinUnknown':True}
(r.ROOT/'evidence/phase9-native-map.json').write_text(json.dumps(out,indent=2)+'\n')
print(json.dumps({'status':'PASS','newFunctions':len(pins),'newCodeBytes':sum(x['bytes']for x in pins),'slices':len(slices),'calls':len(edges),'selectedExports':len(exports),'originalExecuted':False}))
