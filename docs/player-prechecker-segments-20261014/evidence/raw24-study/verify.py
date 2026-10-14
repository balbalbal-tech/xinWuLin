#!/usr/bin/env python3
"""Read-only pins and narrow-byte verification, no original execution or SDK."""
from pathlib import Path
import hashlib,json,re,struct
root=Path(__file__).resolve().parent
pins=json.loads((root/'PINS.json').read_text())
for p in pins['files']:
    data=(root/p['path']).read_bytes()
    assert len(data)==p['bytes'] and hashlib.sha256(data).hexdigest()==p['sha256'],p['path']
elf=Path(pins['elfPath']).read_bytes()
assert hashlib.sha256(elf).hexdigest()==pins['elfSha256']
phoff=struct.unpack_from('<Q',elf,32)[0];ents,count=struct.unpack_from('<HH',elf,54)
loads=[]
for i in range(count):
    typ,flags,off,va,pa,fs,ms,align=struct.unpack_from('<IIQQQQQQ',elf,phoff+i*ents)
    if typ==1:loads.append((off,va,fs))
ranges=json.loads((root/'ASM_RANGES.json').read_text())
for row in ranges:
    a,b=int(row['start'],16),int(row['endExclusive'],16)
    off,va,fs=next(x for x in loads if x[1]<=a and b<=x[1]+x[2])
    raw=elf[off+a-va:off+b-va]
    assert hashlib.sha256(raw).hexdigest()==row['machineBytesSha256']
    joined=bytearray();cursor=a
    asm=(root/'source'/(row['name']+'.asm')).read_text()
    assert '(bad)' not in asm and '.byte' not in asm,row['name']
    for line in asm.splitlines():
        m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)\s*(.*)',line)
        if m:
            addr=int(m[1],16);chunk=bytes.fromhex(m[2]);assert addr==cursor
            joined+=chunk;cursor+=len(chunk)
    assert cursor==b and joined==raw
search=json.loads((root/'VISIBLE_WRITE_SEARCH.json').read_text())
assert search['gotCommentReferences']==4952
assert len(search['exact24Candidates'])==4 and len(search['near20To27Candidates'])==9
assert len(search['address24FormationCandidates'])==0
print(json.dumps({'pinnedFiles':len(pins['files']),'narrowRanges':len(ranges),
 'elfBytesMatched':sum(r['bytes'] for r in ranges),'originalExecuted':False,'sdkInvoked':False,
 'runtimeObserved':False,'exhaustiveAliasClosure':False},indent=2))
