"""Read ELF as bytes and disassemble only. No target loading/execution/emulation."""
from pathlib import Path
import hashlib,json,struct,subprocess,re
R=Path(__file__).resolve().parent;E=Path('/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf');b=E.read_bytes()
sha=lambda x:hashlib.sha256(x).hexdigest()
assert sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
p=struct.unpack_from('<Q',b,32)[0];sz,n=struct.unpack_from('<HH',b,54);loads=[]
for i in range(n):
 k,f,o,v,pa,fs,ms,al=struct.unpack_from('<IIQQQQQQ',b,p+i*sz)
 if k==1:loads.append((o,v,fs))
def raw(a,z):
 o,v,n=next(x for x in loads if x[1]<=a and z<=x[1]+x[2]);return b[o+a-v:o+z-v]
def dump(n,x):(R/n).write_text(json.dumps(x,indent=2)+'\n')
a,z=0x6e7f4e,0x6e8743
asm=subprocess.check_output(['objdump','-d','-Mintel','--insn-width=16',f'--start-address={a}',f'--stop-address={z}',str(E)],text=True)
cur=a;decoded=bytearray();calls=[];branches=[];instructions=[]
for line in asm.splitlines():
 m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)\s*(.*)',line)
 if not m:continue
 addr=int(m[1],16);bs=bytes.fromhex(m[2]);assert addr==cur;cur+=len(bs);decoded+=bs;instructions.append(dict(address=hex(addr),hex=bs.hex(),instruction=m[3]))
 if m[3].startswith('call'):calls.append(dict(address=hex(addr),target=m[3].split()[1],instruction=m[3]))
 if m[3].startswith('j'):branches.append(dict(address=hex(addr),instruction=m[3]))
assert cur==z and decoded==raw(a,z) and '(bad)' not in asm and '.byte' not in asm
(R/'source/6e7f4e.asm').write_text(asm);(R/'source/6e7f4e.bin').write_bytes(decoded)
dump('ASM_RANGES.json',[dict(start=hex(a),endExclusive=hex(z),bytes=z-a,instructions=len(instructions),sha256=sha(decoded))]);dump('CALLS.json',calls);dump('BRANCHES.json',branches)
fde=subprocess.check_output(['readelf','--debug-dump=frames',str(E)],text=True)
(R/'source/function_ranges.txt').write_text('\n'.join(x for x in fde.splitlines() if any(f'pc={v:016x}..' in x for v in [0x6e7f4e,0x64e55c,0x67b442,0x6e8744]))+'\n')
rel=subprocess.check_output(['readelf','-rW',str(E)],text=True)
(R/'source/relocations.txt').write_text('\n'.join(x for x in rel.splitlines() if any(v in x for v in ['1e8b250','1e8b2c8','1e8b8e8','1e8d240','1e8bdd0','1e89698','1e8e4c8','1e8c9e8','clock@','time@','localtime@']))+'\n')
structs=[]
for name,a,z in [('cie',0x18485c8+0x5698,0x18485c8+0x56b8),('fde',0x18485c8+0x37d08,0x18485c8+0x37d30),('lsda',0x1996674,0x1996689)]:
 v=raw(a,z);(R/'source'/f'{name}.bin').write_bytes(v);structs.append(dict(name=name,start=hex(a),endExclusive=hex(z),hex=v.hex(),sha256=sha(v)))
dump('STRUCTURES.json',structs)
assert 0x18802e1+struct.unpack('<i',raw(0x18802e1,0x18802e5))[0]==0x1996674
v=raw(0x1996674,0x1996689);assert v[:4]==bytes.fromhex('ffff0111');p=4

def u():
 global p
 n=s=0
 while True:
  c=v[p];p+=1;n|=(c&127)<<s
  if not c&128:return n
  s+=7
rows=[]
while p<len(v):
 st,n,l,ac=[u() for _ in range(4)];rows.append(dict(start=hex(0x6e7f4e+st),endExclusive=hex(0x6e7f4e+st+n),landing=hex(0x6e7f4e+l) if l else None,action=ac))
dump('LSDA.json',dict(address='0x1996674',typeTable='omitted',callSites=rows,meaning='ofstream destructor cleanup only; no catch or normal exception conversion'))
strings=[]
for a in [0x13d1872,0x13d1888,0x13d18aa,0x13d18b8,0x13d18e8,0x13d1918,0x13d1940,0x13d1965,0x13d1980]:
 v=raw(a,a+512).split(b'\0')[0]+b'\0';strings.append(dict(address=hex(a),hex=v.hex(),ascii=v[:-1].decode('ascii'),sha256=sha(v)))
dump('LITERALS.json',strings)
ids=[]
for receipt in sorted((R/'remote').glob('*.json')):
 x=json.loads(receipt.read_text())['structuredContent'];path=x['display_url'].split('/6878b0d09b2ee02ed761c7eb71114d15914faf07/')[1];v=x['content'].encode();assert hashlib.sha1(b'blob '+str(len(v)).encode()+b'\0'+v).hexdigest()==x['sha'];out=R/'main'/path;out.parent.mkdir(parents=True,exist_ok=True);out.write_bytes(v);ids.append(dict(path=path,blob=x['sha'],sha256=sha(v),url=x['display_url']))
dump('MAIN_IDENTITIES.json',dict(ref='6878b0d09b2ee02ed761c7eb71114d15914faf07',files=ids))
inputs=[]
for name in ['global-raw-counter24-study/REPORT.md','global-raw-counter24-study/PINS.json','worldset-time24-candidate/source/server/GS/WorldSetTime24/Recovered_WorldSetTime24.cs']:
 src=R.parent/name;inputs.append(dict(path='../'+name,sha256=sha(src.read_bytes())))
dump('INPUT_IDENTITIES.json',dict(elfPath=str(E),elfSha256=sha(b),priorInputs=inputs,scope='Static outer control flow only; no SDK, target execution, Host edits or publication'))
print('complete FDE2037B',len(instructions),'instructions',len(calls),'direct callsites')
# Narrow network appendix: complete helper FDE, independently byte matched.
a,z=0x64e55c,0x64e5bb
asm=subprocess.check_output(['objdump','-d','-Mintel','--insn-width=16',f'--start-address={a}',f'--stop-address={z}',str(E)],text=True)
cur=a;decoded=bytearray();count=0
for line in asm.splitlines():
 m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)\s*(.*)',line)
 if not m:continue
 assert int(m[1],16)==cur
 v=bytes.fromhex(m[2]);cur+=len(v);decoded+=v;count+=1
assert cur==z and decoded==raw(a,z)
(R/'source/64e55c.asm').write_text(asm);(R/'source/64e55c.bin').write_bytes(decoded)
ranges=json.loads((R/'ASM_RANGES.json').read_text());ranges.append(dict(start=hex(a),endExclusive=hex(z),bytes=z-a,instructions=count,sha256=sha(decoded)));dump('ASM_RANGES.json',ranges)
# Pin original mobile source already obtained by prior clock contract study.
mobile=[]
for name in ['GameSessionHandler.cs','MoveProver.cs','GAME_OPCODE.cs']:
 src=Path('/tmp/jianxia-mobile-movement-contract-20261014/source')/name
 v=src.read_bytes();out=R/'mobile'/name;out.parent.mkdir(exist_ok=True);out.write_bytes(v)
 mobile.append(dict(path='mobile/'+name,origin=str(src),sha256=sha(v),blob=hashlib.sha1(b'blob '+str(len(v)).encode()+b'\0'+v).hexdigest()))
dump('MOBILE_IDENTITIES.json',mobile)
