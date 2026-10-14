"""Static ELF only: retain complete instruction windows and exact function FDEs."""
from pathlib import Path
import hashlib,json,re,struct,subprocess
R=Path(__file__).resolve().parent;E=Path('/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf')
b=E.read_bytes();assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
windows=[('bridge_4b1c86',0x4b1c86,0x4b1dad),('lookup_6f648c',0x6f648c,0x6f654b),('path_hash_f5680b',0xf5680b,0xf568b7)]
phoff=struct.unpack_from('<Q',b,32)[0];ents,count=struct.unpack_from('<HH',b,54);loads=[]
for i in range(count):
    kind,flags,off,va,pa,fs,ms,align=struct.unpack_from('<IIQQQQQQ',b,phoff+i*ents)
    if kind==1:loads.append((off,va,fs))
rows=[]
for name,start,end in windows:
    asm=subprocess.check_output(['objdump','-d','-Mintel','--insn-width=16',f'--start-address={start}',f'--stop-address={end}',str(E)],text=True)
    assert '.byte' not in asm and '(bad)' not in asm
    cursor=start;decoded=bytearray();instructions=0
    for line in asm.splitlines():
        m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)\s*(.*)',line)
        if m:
            addr=int(m[1],16);v=bytes.fromhex(m[2]);assert addr==cursor;decoded+=v;cursor+=len(v);instructions+=1
    assert cursor==end
    off,va,fs=next(x for x in loads if x[1]<=start and end<=x[1]+x[2]);assert decoded==b[off+start-va:off+end-va]
    (R/'source'/f'{name}.asm').write_text(asm)
    rows.append(dict(name=name,start=hex(start),endExclusive=hex(end),bytes=end-start,instructionCount=instructions,machineBytesSha256=hashlib.sha256(decoded).hexdigest()))
(R/'ASM_RANGES.json').write_text(json.dumps(rows,indent=2)+'\n')
frames=subprocess.check_output(['readelf','--debug-dump=frames',str(E)],text=True)
lines=[x for x in frames.splitlines() if re.search(r'pc=0000000000(?:4b1c86|6f648c|f5680b|4b1dae)',x)]
assert len(lines)==4
(R/'source/function_ranges.txt').write_text('\n'.join(lines)+'\n')
rel=subprocess.check_output(['readelf','-rW',str(E)],text=True)
(R/'source/relocations.txt').write_text('\n'.join(x for x in rel.splitlines() if re.match(r'0000000001e8(?:d2a0|de60) ',x))+'\n')
sym=subprocess.check_output(['readelf','-sW',str(E)],text=True)
(R/'source/symbols.txt').write_text('\n'.join(x for x in sym.splitlines() if re.search(r'\b(?:g_LuaScript|g_dwLastGetScriptID)$',x))+'\n')
print('static complete windows',len(rows),'bytes',sum(x['bytes'] for x in rows))

strings=[]
for address in [0x135de3f,0x135dfb0,0x135dff8,0x1363ca2,0x1363cad,0x1363ccb,0x1363c7c]:
    off,va,fs=next(x for x in loads if x[1]<=address<x[1]+x[2]);start=off+address-va
    end=b.index(0,start,min(start+256,off+fs));raw=b[start:end+1]
    strings.append(dict(address=hex(address),endExclusive=hex(address+len(raw)),fileOffset=start,bytes=len(raw),hex=raw.hex(),ascii=raw[:-1].decode('ascii'),sha256=hashlib.sha256(raw).hexdigest()))
(R/'LITERAL_STRINGS.json').write_text(json.dumps(strings,indent=2)+'\n')
