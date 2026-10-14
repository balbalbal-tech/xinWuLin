from pathlib import Path
import json,hashlib,struct,subprocess,re
R=Path(__file__).resolve().parent;E=Path('/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf');b=E.read_bytes();sha=lambda x:hashlib.sha256(x).hexdigest();assert sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
p=struct.unpack_from('<Q',b,32)[0];sz,n=struct.unpack_from('<HH',b,54);loads=[]
for i in range(n):
 k,f,o,v,pa,fs,ms,al=struct.unpack_from('<IIQQQQQQ',b,p+i*sz)
 if k==1:loads.append((o,v,fs))
def raw(a,z):
 o,v,n=next(x for x in loads if x[1]<=a and z<=x[1]+x[2]);return b[o+a-v:o+z-v]
frames=subprocess.check_output(['readelf','--debug-dump=frames',str(E)],text=True);ranges={int(m[1],16):int(m[2],16) for m in re.finditer(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',frames)}
entries=[]
for a in [0x6ce6a4,0x64a1ae,0x64844a,0x6d1478,0x6dd502,0x6dd0de,0x6d0e58,0x6dd9c4,0x4ca324,0x6495a0,0x6648f8,0x5d0c1a,0x5d0dfc,0x5ffd94,0x53b546,0x54b458,0x54b412,0x60ce14,0x52f964,0x650380,0x64a6a0,0x6d0ee4,0x6ddb00,0x6401f0,0x6406da,0x6745d6,0x6d9762]:
 z=ranges[a];out=subprocess.check_output(['objdump','-d','-Mintel','--insn-width=16',f'--start-address={a}',f'--stop-address={z}',str(E)],text=True);rows=[m for l in out.splitlines() if (m:=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)\s*(.*)',l))];cur=a;bs=bytearray()
 for m in rows:
  assert int(m[1],16)==cur;v=bytes.fromhex(m[2]);bs+=v;cur+=len(v)
 assert cur==z and bs==raw(a,z) and '(bad)' not in out
 (R/'gs'/f'{a:x}.asm').write_text(out)
 entries.append(dict(start=hex(a),endExclusive=hex(z),bytes=z-a,instructions=len(rows),sha256=sha(bs),calls=[dict(address=m[1],instruction=m[3]) for m in rows if m[3].startswith('call')]))
(R/'GS_FUNCTIONS.json').write_text(json.dumps(entries,indent=2)+'\n');print('static full FDE bytes matched',len(entries),sum(x['bytes'] for x in entries))
