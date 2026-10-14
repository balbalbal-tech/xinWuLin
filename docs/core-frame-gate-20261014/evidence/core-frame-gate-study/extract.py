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
ranges=[]; calls=[]
for name,a,z in [('gate',0x67b2e5,0x67b441),('core',0x67b442,0x67b833),('elapsed',0xf6299e,0xf62a08),('reset',0x67df64,0x67dfba)]:
 asm=subprocess.check_output(['objdump','-d','-Mintel','--insn-width=16',f'--start-address={a}',f'--stop-address={z}',str(E)],text=True)
 cur=a;decoded=bytearray();n=0
 for line in asm.splitlines():
  m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)\s*(.*)',line)
  if not m:continue
  assert int(m[1],16)==cur
  v=bytes.fromhex(m[2]);cur+=len(v);decoded+=v;n+=1
  if m[3].startswith('call'):calls.append(dict(function=name,address=hex(int(m[1],16)),instruction=m[3]))
 assert cur==z and decoded==raw(a,z) and '(bad)' not in asm
 (R/'source'/f'{name}.asm').write_text(asm);(R/'source'/f'{name}.bin').write_bytes(decoded)
 ranges.append(dict(name=name,start=hex(a),endExclusive=hex(z),bytes=z-a,instructions=n,sha256=sha(decoded)))
dump('ASM_RANGES.json',ranges);dump('CALLS.json',calls)
fde=subprocess.check_output(['readelf','--debug-dump=frames',str(E)],text=True)
(R/'source/fde.txt').write_text('\n'.join(x for x in fde.splitlines() if any(f'pc={v:016x}..' in x for v in [0x67b2e5,0x67b442,0xf6299e,0x67df64,0x45318a,0x453868]))+'\n')
rel=subprocess.check_output(['readelf','-rW',str(E)],text=True)
(R/'source/imports.txt').write_text('\n'.join(x for x in rel.splitlines() if any(v in x for v in ['1e8e4c8','1e8df68','clock@','gettimeofday@','usleep@']))+'\n')
strings=[]
for a in [0x13af5e0,0x13ada08]:
 v=raw(a,a+512).split(b'\0')[0]+b'\0';strings.append(dict(address=hex(a),hex=v.hex(),ascii=v[:-1].decode('ascii'),sha256=sha(v)))
dump('LITERALS.json',strings)
print(ranges)
