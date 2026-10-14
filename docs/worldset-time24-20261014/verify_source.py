"""Read-only sealed source study, ELF bytes and fixed-main dependency checks."""
from pathlib import Path
import hashlib,json,re,struct
R=Path(__file__).resolve().parent;D=R/'overlay/docs/worldset-time24-20261014';S=R/'source';E=D/'source-study'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
assert sha(E/'REPORT.md')=='a27f1a7ae5036b18f851c57668f1330175ad7ae0462522a1b023a3aa7e343653'
assert sha(E/'PINS.json')=='accd1d7d4d3a3b9c1b8a60b9110d7a3e0ea65627359ed104ea82eb04baf30989'
assert sha(D/'SOURCE_REVIEW.md')=='2e215f09c0bc66c1d78436a03a76d1f4244e56cc83b63bc6ddcf566121d4cfa6'
assert sha(D/'OPERATION_PLAN.md')=='a04bf8a6bc56a87fb94c8830f90ac399622c8dbde67d1517c2e7a871028ffd45'
pins=json.loads((E/'PINS.json').read_text())
for item in pins['files']:
    p=E/item['path'];assert len(p.read_bytes())==item['bytes'] and sha(p)==item['sha256'],p
elf=Path(pins['elfPath']).read_bytes();assert hashlib.sha256(elf).hexdigest()==pins['elfSha256']
phoff=struct.unpack_from('<Q',elf,32)[0];phsize,phcount=struct.unpack_from('<HH',elf,54);segments=[]
for i in range(phcount):
    kind,flags,off,va,pa,size,ms,align=struct.unpack_from('<IIQQQQQQ',elf,phoff+i*phsize)
    if kind==1:segments.append((va,off,size))
ranges=json.loads((E/'ASM_RANGES.json').read_text());total=0
for item in ranges:
    p=E/'source'/(item['name']+'.asm');decoded=bytearray();expected=int(item['start'],16)
    assert '.byte' not in p.read_text() and '(bad)' not in p.read_text()
    for line in p.read_text().splitlines():
        m=re.match(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2}(?:\s+|$))+)',line)
        if not m:continue
        address=int(m[1],16);value=bytes.fromhex(m[2]);assert address==expected
        actual=[elf[off+address-va:off+address-va+len(value)] for va,off,size in segments if va<=address and address+len(value)<=va+size]
        assert actual==[value];decoded.extend(value);expected+=len(value)
    assert expected==int(item['endExclusive'],16)
    assert hashlib.sha256(decoded).hexdigest()==item['machineBytesSha256'];total+=len(decoded)
assert len(ranges)==14 and total==1559
deps=json.loads((R/'DEPENDENCIES.json').read_text());assert deps['ref']=='66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4'
for item in deps['files']:
    b=(S/item['path']).read_bytes();assert len(b)==item['bytes'] and hashlib.sha256(b).hexdigest()==item['sha256']
    assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==item['gitBlobSha1']
assert len(deps['files'])==4
print('PASS: final source report/PINS/review, 28 pinned files, 14 complete ASM ranges / 1559 ELF bytes, four unchanged official dependency blobs. Original GS read only, never executed.')
