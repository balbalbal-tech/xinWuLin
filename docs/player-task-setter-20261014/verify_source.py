"""Static source identity and ELF-byte verifier. Never executes the original GS."""
from pathlib import Path
import hashlib,json,re,struct
R=Path(__file__).resolve().parent
D=R/'overlay/docs/player-task-setter-20261014'
pins=json.loads((D/'SOURCE_PINS.json').read_text())
elfpath=Path('/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf')
elf=elfpath.read_bytes();assert hashlib.sha256(elf).hexdigest()==pins['elfSha256']
phoff=struct.unpack_from('<Q',elf,32)[0];phsize,phcount=struct.unpack_from('<HH',elf,54);segments=[]
for i in range(phcount):
 kind,flags,off,va,pa,filesz,memsz,align=struct.unpack_from('<IIQQQQQQ',elf,phoff+i*phsize)
 if kind==1:segments.append((va,off,filesz))
for record in pins['asm']:
 p=R/'overlay'/record['path'];b=p.read_bytes();assert hashlib.sha256(b).hexdigest()==record['sha256'];count=0
 for line in b.decode().splitlines():
  m=re.match(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2}(?:\s+|$))+)',line)
  if not m:continue
  addr=int(m[1],16);v=bytes.fromhex(m[2]);matches=[elf[off+addr-va:off+addr-va+len(v)] for va,off,sz in segments if va<=addr and addr+len(v)<=va+sz]
  assert matches==[v],(p,line);count+=len(v)
 assert count==record['verifiedBytes']
assert hashlib.sha256((D/'evidence/ORIGINAL_STUDY.md').read_bytes()).hexdigest()==pins['originalStudySha256']
for record in json.loads((R/'remote-dependencies.json').read_text())['files']:
 b=(R/'source'/record['path']).read_bytes();assert hashlib.sha256(b).hexdigest()==record['sha256'];assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==record['gitBlobSha1']
print('PASS static ELF/source pin and fixed-main dependency identities; no original GS execution')
