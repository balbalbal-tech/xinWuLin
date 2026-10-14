#!/usr/bin/env python3
"""Static text/byte identity only; never runs or emulates original GS."""
from pathlib import Path
import argparse,hashlib,json,re
P=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--output',type=Path);a=ap.parse_args()
full=(P/'source/4dc0c2.asm').read_bytes()
assert hashlib.sha1(b'blob '+str(len(full)).encode()+b'\0'+full).hexdigest()=='279e8f3baafea3791ad27a0eb07a2cf67af09a08'
rows=[]
for line in full.decode().splitlines():
 m=re.match(r'\s*([0-9a-f]+):\s*([0-9a-f]{2}(?: [0-9a-f]{2})*)\s+(.+)$',line)
 if m and 0x4dc7a0<=int(m[1],16)<0x4dc7f8: rows.append((int(m[1],16),bytes.fromhex(m[2]),m[3],line))
assert len(rows)==20
cursor=0x4dc7a0
for address,raw,_,_ in rows:assert address==cursor;cursor+=len(raw)
assert cursor==0x4dc7f8
raw=b''.join(r[1] for r in rows)
assert len(raw)==88 and hashlib.sha256(raw).hexdigest()=='99064b4614d081cb8e0b7d54465452f968343a5e2f654f11623607540a4fedc9'
assert (P/'source/4dc7a0-4dc7f8.asm').read_text()==''.join(r[3]+'\n' for r in rows)
out={'result':'PASS','fixedCommit':'4d4a1a3875102093d4f13109905bfe28da091342','fullTextGitBlobSha1':'279e8f3baafea3791ad27a0eb07a2cf67af09a08','instructionCount':20,'byteCount':len(raw),'fragmentSha256':hashlib.sha256(raw).hexdigest(),'sourceEntry':'0x4dc7a0','endExclusive':'0x4dc7f8','declaredOriginalElfSha256':'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','elfReverified':False,'originalGsExecutedOrEmulated':False}
if a.output:a.output.write_text(json.dumps(out,indent=2)+'\n')
print(json.dumps(out))
