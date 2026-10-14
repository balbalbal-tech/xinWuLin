"""Read-only source-study verification; never execute original GS or SDK."""
from pathlib import Path
import hashlib,json,re,struct
R=Path(__file__).resolve().parent;pins=json.loads((R/'PINS.json').read_text())
for row in pins['files']:
    b=(R/row['path']).read_bytes();assert len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256'],row['path']
elf=Path(pins['elfPath']).read_bytes();assert hashlib.sha256(elf).hexdigest()==pins['elfSha256']
phoff=struct.unpack_from('<Q',elf,32)[0];ents,count=struct.unpack_from('<HH',elf,54);loads=[]
for i in range(count):
    kind,flags,off,va,pa,fs,ms,align=struct.unpack_from('<IIQQQQQQ',elf,phoff+i*ents)
    if kind==1:loads.append((off,va,fs))
rows=json.loads((R/'ASM_RANGES.json').read_text());total=0
for row in rows:
    start,end=int(row['start'],16),int(row['endExclusive'],16)
    off,va,fs=next(x for x in loads if x[1]<=start and end<=x[1]+x[2]);raw=elf[off+start-va:off+end-va]
    assert hashlib.sha256(raw).hexdigest()==row['machineBytesSha256']
    asm=(R/'source'/(row['name']+'.asm')).read_text();assert '.byte' not in asm and '(bad)' not in asm
    cursor=start;joined=bytearray();count=0
    for line in asm.splitlines():
        m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)\s*(.*)',line)
        if m:
            assert int(m[1],16)==cursor;v=bytes.fromhex(m[2]);joined+=v;cursor+=len(v);count+=1
    assert cursor==end and joined==raw and count==row['instructionCount'];total+=len(raw)
assert len(rows)==6 and total==624
fdes=(R/'source/function_ranges.txt').read_text()
for start,end in [('4e6e18','4e6ea8'),('4e6ea8','4e6f38'),('4e6c82','4e6d53'),('4b1c86','4b1dad'),('703d6c','703f48')]:
    assert f'pc={int(start,16):016x}..{int(end,16):016x}' in fdes
strings=json.loads((R/'LITERAL_STRINGS.json').read_text());assert len(strings)==4 and sum(x['bytes'] for x in strings)==76
for row in strings:
    start,end=int(row['address'],16),int(row['endExclusive'],16)
    off,va,fs=next(x for x in loads if x[1]<=start and end<=x[1]+x[2]);raw=elf[off+start-va:off+end-va]
    assert off+start-va==row['fileOffset'] and raw.hex()==row['hex'] and raw[-1:]==b'\0'
    assert raw[:-1].decode('ascii')==row['ascii'] and hashlib.sha256(raw).hexdigest()==row['sha256']
main=json.loads((R/'MAIN_REUSE.json').read_text());assert len(main['files'])==2
for row in main['files']:
    b=(R/row['path']).read_bytes();assert hashlib.sha256(b).hexdigest()==row['sha256']
    assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==row['gitBlobSha1']
for row in json.loads((R/'INPUT_IDENTITIES.json').read_text()):
    b=Path(row['path']).read_bytes();assert len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256']
matrix=json.loads((R/'MEMORY_CALL_MATRIX.json').read_text());assert [x['bytes'] for x in matrix]==[144,144,209]
for row,name in zip(matrix,['timer_4e6e18','timer_4e6ea8','counter_4e6c82']):
    asm=(R/'source'/(name+'.asm')).read_text()
    calls=[dict(site='0x'+m[1],target='0x'+m[2]) for m in re.finditer(r'^\s*([0-9a-f]+):.*?\bcall\s+([0-9a-f]+)\b',asm,re.M)]
    assert calls==row['directCalls']
print('PASS',len(pins['files']),'pins; six complete windows / 624 ELF bytes; three full FDE bodies / 497 bytes; four literals / 76 bytes; two fixed-main blobs and four input identities. No original execution, SDK, or deeper helper recovery.')
