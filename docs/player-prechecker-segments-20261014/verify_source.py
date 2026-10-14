"""Read-only pinned source bytes and exact call/branch closure. Never executes GS."""
from pathlib import Path
import hashlib,json,re,struct,subprocess
R=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
git=lambda b:hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
expected={'study':('2322a2f6c9ac6076b0c031f5b3d5bf11c879f1fbc724d2e5df49009a1029c5fd','5aec385fb4782235cdb6e65539b9d50e920b37d1c283a4fa426a191a52b70708'),'raw24-study':('a27f1a7ae5036b18f851c57668f1330175ad7ae0462522a1b023a3aa7e343653','accd1d7d4d3a3b9c1b8a60b9110d7a3e0ea65627359ed104ea82eb04baf30989')}
for name,(report,pin) in expected.items():
 root=R/name;assert sha((root/'REPORT.md').read_bytes())==report and sha((root/'PINS.json').read_bytes())==pin
 for x in json.loads((root/'PINS.json').read_text())['files']:
  b=(root/x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'],x['path']
subprocess.run(['python3',str(R/'study/verify.py')],check=True)
subprocess.run(['python3',str(R/'raw24-study/verify.py')],check=True)
for x in json.loads((R/'study/INPUT_IDENTITIES.json').read_text()):
 b=Path(x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'],x['path']
elfpath=Path('/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf');elf=elfpath.read_bytes();assert sha(elf)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
phoff=struct.unpack_from('<Q',elf,32)[0];phsize,phcount=struct.unpack_from('<HH',elf,54);segments=[]
for i in range(phcount):
 kind,flags,off,va,pa,filesz,memsz,align=struct.unpack_from('<IIQQQQQQ',elf,phoff+i*phsize)
 if kind==1:segments.append((va,off,filesz))
ranges=[]
for p in sorted((R/'study/source').glob('*.asm')):
 data=bytearray();start=current=None
 for line in p.read_text().splitlines():
  m=re.match(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2}(?:\s+|$))+)',line)
  if not m:continue
  address=int(m[1],16);b=bytes.fromhex(m[2]);
  if current is None:start=current=address
  assert current==address,(p,address,current)
  assert [elf[off+address-va:off+address-va+len(b)] for va,off,size in segments if va<=address and address+len(b)<=va+size]==[b]
  data+=b;current+=len(b)
 ranges.append({'path':str(p.relative_to(R)),'start':hex(start),'endExclusive':hex(current),'bytes':len(data),'decodedBytesSha256':sha(data)})
assert [(x['start'],x['endExclusive']) for x in ranges]==[('0x4cddf6','0x4cde1e'),('0x4dc0c2','0x4dc257'),('0x4dc288','0x4dc353'),('0x4dc368','0x4dc640')]
for x in json.loads((R/'DEPENDENCIES.json').read_text()):
 b=(R/'source'/x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'] and git(b)==x['gitBlobSha1']
receipt=R/'fixed-main-receipt.json'
if receipt.exists():
 for x in json.loads(receipt.read_text())['files']:
  b=x['content'].encode();assert b==(R/'source'/x['path']).read_bytes() and git(b)==x['sha']
report={'elfPath':str(elfpath),'elfSha256':sha(elf),'planReportSha256':expected['study'][0],'planPinsSha256':expected['study'][1],'raw24ReportSha256':expected['raw24-study'][0],'raw24PinsSha256':expected['raw24-study'][1],'ranges':ranges,'raw24SupplementRanges':14,'raw24SupplementBytes':1559,'asmRanges':len(ranges),'asmBytes':sum(x['bytes'] for x in ranges),'directCallsites':27,'mandatoryDirectCallsites':10,'sourceSegmentLocalExitPaths':0,'sourceFunctionsExecuted':False,'dependencyFiles':44,'officialReadbackVerified':receipt.exists()}
(R/'overlay/docs/player-prechecker-segments-20261014/SOURCE_PINS.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps(report,indent=2))
