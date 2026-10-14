"""Read-only source/evidence validation. No SDK, original GS execution or emulation."""
from pathlib import Path
import hashlib,json,re,struct
R=Path(__file__).resolve().parent
pins=json.loads((R/'PINS.json').read_text())
for row in pins['files']:
    b=(R/row['path']).read_bytes();assert len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256'],row['path']
elf=Path(pins['elfPath']).read_bytes();assert hashlib.sha256(elf).hexdigest()==pins['elfSha256']
phoff=struct.unpack_from('<Q',elf,32)[0];ents,count=struct.unpack_from('<HH',elf,54);loads=[]
for i in range(count):
    kind,flags,off,va,pa,fs,ms,align=struct.unpack_from('<IIQQQQQQ',elf,phoff+i*ents)
    if kind==1:loads.append((off,va,fs))
ranges=json.loads((R/'ASM_RANGES.json').read_text());total=0
for row in ranges:
    start,end=int(row['start'],16),int(row['endExclusive'],16)
    off,va,fs=next(x for x in loads if x[1]<=start and end<=x[1]+x[2]);raw=elf[off+start-va:off+end-va]
    assert hashlib.sha256(raw).hexdigest()==row['machineBytesSha256']
    cursor=start;joined=bytearray();count=0;asm=(R/'source'/(row['name']+'.asm')).read_text()
    assert '.byte' not in asm and '(bad)' not in asm
    for line in asm.splitlines():
        m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)\s*(.*)',line)
        if m:
            assert int(m[1],16)==cursor;v=bytes.fromhex(m[2]);joined+=v;cursor+=len(v);count+=1
    assert cursor==end and joined==raw and count==row['instructionCount'];total+=len(raw)
assert len(ranges)==7 and total==1054
fdes=(R/'source/function_ranges.txt').read_text()
assert 'pc=000000000064f77a..000000000064f7de' in fdes and 'pc=000000000064926e..00000000006492ec' in fdes
for index,n in [('MOBILE_IDENTITIES.json',11),('MAIN_REUSE.json',2)]:
    rows=json.loads((R/index).read_text())['files'];assert len(rows)==n
    for row in rows:
        b=(R/row['path']).read_bytes();assert hashlib.sha256(b).hexdigest()==row['sha256']
        assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==row['gitBlobSha1']
search=json.loads((R/'MOBILE_SEARCH.json').read_text())
for name,pattern in search['patterns'].items():
    hits=[dict(path='mobile/'+f,line=n,text=line.strip()) for f in search['files'] for n,line in enumerate((R/'mobile'/f).read_text().splitlines(),1) if re.search(pattern,line,re.I)]
    assert hits==search['hits'][name]
for row in json.loads((R/'INPUT_IDENTITIES.json').read_text()):
    b=Path(row['path']).read_bytes();assert len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256']
table=json.loads((R/'TABLE_ROWS.json').read_text());b=Path(table['path']).read_bytes();assert hashlib.sha256(b).hexdigest()==table['sha256']
lines=b.decode(table['encoding']).splitlines()
for row in table['rows']:assert lines[row['line']-1]==row['text']
print('PASS',len(pins['files']),'pins; 7 complete windows / 1054 ELF bytes; two complete FDE bodies; 11 fixed-mobile and two fixed-main Git blobs; bounded search and nine input identities. No SDK or original execution.')
