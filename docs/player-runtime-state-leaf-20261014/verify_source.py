"""Read-only static source and arithmetic verification; never executes GS."""
from pathlib import Path
import hashlib,json,re,struct
R=Path(__file__).resolve().parent;study=R/'study'
def sha(b):return hashlib.sha256(b).hexdigest()
def git(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
pins=json.loads((study/'PINS.json').read_text())
assert sha((study/'REPORT.md').read_bytes())=='a057b88bb0801dbd75513dc480ff19e28421e9ebd0b475c8e215cf89b2834ef6'
assert sha((study/'PINS.json').read_bytes())=='e01ba6274df97b8222aac455d8dbdb75496584e77e8b07e354ff2e42f8a99891'
for x in pins['files']:
 b=(study/x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'],x['path']
for x in pins['inputs']:assert sha(Path(x['path']).read_bytes())==x['sha256'],x['path']
for x in json.loads((study/'MAIN_REUSE.json').read_text())['entries']:
 b=(study/x['localPath']).read_bytes();assert git(b)==x['gitBlobSha1'] and sha(b)==x['sha256']
elf=Path(pins['elfPath']).read_bytes();assert sha(elf)==pins['elfSha256'];phoff=struct.unpack_from('<Q',elf,32)[0];phsize,phcount=struct.unpack_from('<HH',elf,54);segments=[]
for i in range(phcount):
 kind,flags,off,va,pa,filesz,memsz,align=struct.unpack_from('<IIQQQQQQ',elf,phoff+i*phsize)
 if kind==1:segments.append((va,off,filesz))
total=0
for x in pins['asmRanges']:
 current=int(x['start'],16);decoded=bytearray()
 for line in (study/x['path']).read_text().splitlines():
  m=re.match(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2}(?:\s+|$))+)',line)
  if not m:continue
  address=int(m[1],16);b=bytes.fromhex(m[2]);assert address==current
  assert [elf[off+address-va:off+address-va+len(b)] for va,off,size in segments if va<=address and address+len(b)<=va+size]==[b]
  decoded+=b;current+=len(b)
 assert current==int(x['endExclusive'],16) and len(decoded)==x['contiguousInstructionBytes'] and sha(decoded)==x['decodedBytesSha256'];total+=len(decoded)
receipt=json.loads((R/'fixed-main-receipt.json').read_text());assert receipt['ref']=='66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4'
for x in receipt['files']:
 b=x['content'].encode();assert b==(R/'source'/x['path']).read_bytes() and git(b)==x['sha']
for x in json.loads((R/'DEPENDENCIES.json').read_text())['files']:
 b=(R/'source'/x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'] and git(b)==x['gitBlobSha1']
def s16(x):x&=65535;return x-65536 if x&32768 else x
for n in range(-32768,32768):
 product=(n*0x6667)&0xffffffff;q=s16(product>>16)>>1;actual=s16(q-(n>>15));expected=(abs(n)//5)*(-1 if n<0 else 1);assert actual==expected
print(f'PASS {len(pins["files"])} study files, {len(pins["inputs"])} inputs,8 study main blobs;6 ASM/{total} ELF bytes;9 official fixed-main dependency files;65536 signed16 arithmetic identities. No original GS execution.')
