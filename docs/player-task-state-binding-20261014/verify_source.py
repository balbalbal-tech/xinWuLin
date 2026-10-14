"""Static-only evidence, fixed-dependency and original-byte fixture verification."""
from pathlib import Path
import hashlib,json,struct,re,base64
R=Path(__file__).resolve().parent;study=R/'study'
def sha(b):return hashlib.sha256(b).hexdigest()
def git(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
pins=json.loads((study/'PINS.json').read_text())
assert sha((study/'REPORT.md').read_bytes())=='9887a6bef7a9f9d93fbc1c84910398140e8f541b593df113d47bfe53feebd542'
assert sha((study/'PINS.json').read_bytes())=='447e6ac4079ea09d06ef70670492d5ca9af5c427b442f91e55daa0d2a5a9f274'
for x in pins['files']:
 b=(study/x['path']).read_bytes();assert sha(b)==x['sha256'] and len(b)==x['bytes'],x['path']
for x in pins['inputs']:assert sha(Path(x['path']).read_bytes())==x['sha256'],x['path']
supp=json.loads((study/'TABLE_GIT_SEARCH_PINS.json').read_text())
assert sha((study/'TABLE_GIT_SEARCH_PINS.json').read_bytes())=='a86efa5982e94a88b6c9d5d3235a0023298a0e19ae935e7e4cfd0f963adfae3c'
for x in supp['files']:
 b=(study/x['path']).read_bytes();assert sha(b)==x['sha256'] and len(b)==x['bytes'],x['path']
elf=Path(pins['elfPath']).read_bytes();assert sha(elf)==pins['elfSha256']
phoff=struct.unpack_from('<Q',elf,32)[0];phsize,phcount=struct.unpack_from('<HH',elf,54);segments=[]
for i in range(phcount):
 kind,flags,off,va,pa,filesz,memsz,align=struct.unpack_from('<IIQQQQQQ',elf,phoff+i*phsize)
 if kind==1:segments.append((va,off,filesz))
total=0
for x in pins['asmRanges']:
 current=int(x['start'],16);start=current;decoded=bytearray()
 for line in (study/x['file']).read_text().splitlines():
  m=re.match(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2}(?:\s+|$))+)',line)
  if not m:continue
  address=int(m[1],16);b=bytes.fromhex(m[2]);assert address==current,(x['file'],address,current)
  matches=[elf[off+address-va:off+address-va+len(b)] for va,off,size in segments if va<=address and address+len(b)<=va+size]
  assert matches==[b],(x['file'],line);decoded+=b;current+=len(b)
 assert current==int(x['endExclusive'],16) and len(decoded)==x['verifiedContiguousBytes'] and sha(decoded)==x['decodedBytesSha256']
 total+=len(decoded)
receipt=json.loads((R/'fixed-main-receipt.json').read_text())
assert receipt['ref']=='66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4'
for x in receipt['files']:
 b=x['content'].encode();assert b==(R/'source'/x['path']).read_bytes() and git(b)==x['sha']
for x in json.loads((R/'DEPENDENCIES.json').read_text())['files']:
 b=(R/'source'/x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'] and git(b)==x['gitBlobSha1'],x['path']
fixture=base64.b64decode((R/'source/tests/GsPlayerTaskStateBinding/Fixtures/taskid_status.original-base64.txt').read_text())
assert len(fixture)==139423 and sha(fixture)==supp['originalTableSha256'] and git(fixture)==supp['originalTableBlobSha1']
assert fixture==(study/'git-table-input/taskid_status.txt').read_bytes()
rows=fixture.splitlines();assert len(rows)==5902 and rows[0].split(b'\t')[:5]==[b'TaskId',b'RecycleVersion',b'AccessCode',b'ClientModify',b'ClearFlag']
expected=bytearray(b'\xff'*0x80000);keys=[];zeros=nonzeros=0
for row in rows[2:]:
 cells=row.split(b'\t');assert len(cells)>=5
 for cell in cells[:5]:assert not cell or re.fullmatch(rb'[+-]?[0-9]+',cell)
 key,version,access,client,clear=[int(cell or b'0') for cell in cells[:5]];keys.append(key)
 assert 0<=key<=65535
 packed=(version&0x7ffffff)|((clear&15)<<27)|(0x80000000 if clear else 0)
 struct.pack_into('<II',expected,key*8,access&0xffffffff,packed)
 if access:nonzeros+=1
 else:zeros+=1
assert keys==list(range(5900)) and (zeros,nonzeros)==(5652,248)
observations=json.loads((R/'FIXTURE_EXPECTED.json').read_text());assert sha(expected)==observations['expectedConfigSha256']=='19fc447799cbffa749d8541642e0567619af36e4473a857cfd9aabce524f55ec'
print(f'PASS {len(pins["files"])} original study files, {len(pins["inputs"])} inputs, {len(supp["files"])} supplement pins; {len(pins["asmRanges"])} ASM ranges/{total} contiguous ELF bytes; 11 dependency files; exact 139423-byte source fixture and all 65536 expected records. Original GS was not executed.')
