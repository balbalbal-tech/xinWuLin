"""Read-only ELF byte/provenance and unchanged fixed-main dependency audit."""
from pathlib import Path
import hashlib,json,re,struct
R=Path(__file__).resolve().parent;D=R/'overlay/docs/player-prechecker-leaf-20261014';S=R/'source'
pinsbytes=(D/'PINS.json').read_bytes()
assert hashlib.sha256(pinsbytes).hexdigest()=='5ac762b169f9bd733fc1f9d9aaadd74f5d7a2fa13d9184efbaad208ca87b0e6d'
pins=json.loads(pinsbytes)
assert pins['fixedMain']=='48b0558e107ff5dc37b63e76cad5bd821e56f7ce'
for record in pins['files']:
    rel=record['path']
    if rel=='REPORT.md':p=D/'SOURCE_STUDY.md'
    elif rel.startswith('source/'):p=D/'evidence'/Path(rel).name
    elif rel.startswith('main/'):p=D/'evidence'/rel
    else:p=D/rel
    b=p.read_bytes();assert len(b)==record['bytes'] and hashlib.sha256(b).hexdigest()==record['sha256'],p
elf=Path(pins['elfPath']).read_bytes();assert hashlib.sha256(elf).hexdigest()==pins['elfSha256']
phoff=struct.unpack_from('<Q',elf,32)[0];phsize,phcount=struct.unpack_from('<HH',elf,54);segments=[]
for i in range(phcount):
    kind,flags,off,va,pa,size,ms,align=struct.unpack_from('<IIQQQQQQ',elf,phoff+i*phsize)
    if kind==1:segments.append((va,off,size))
total=0
for record in pins['asmRanges']:
    p=D/'evidence'/Path(record['path']).name;decoded=bytearray();expected=int(record['start'],16)
    for line in p.read_text().splitlines():
        m=re.match(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2}(?:\s+|$))+)',line)
        if not m:continue
        address=int(m[1],16);value=bytes.fromhex(m[2]);assert address==expected
        actual=[elf[off+address-va:off+address-va+len(value)] for va,off,sz in segments if va<=address and address+len(value)<=va+sz]
        assert actual==[value];decoded.extend(value);expected+=len(value)
    assert expected==int(record['endExclusive'],16)
    assert len(decoded)==record['contiguousInstructionBytes']
    assert hashlib.sha256(decoded).hexdigest()==record['decodedBytesSha256'];total+=len(decoded)
assert total==338
deps=json.loads((R/'remote-dependencies.json').read_text());assert deps['commit']==pins['fixedMain']
for record in deps['files']:
    b=(S/record['path']).read_bytes();assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==record['remoteBlob']
assert len(deps['files'])==6
print('PASS: pinned report/PINS and all retained study files; six contiguous ASM ranges / 338 ELF bytes; six unchanged fixed-main dependency blobs. Original GS read only, never executed.')
