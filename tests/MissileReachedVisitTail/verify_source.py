import hashlib,json,re
from pathlib import Path
root=Path(__file__).resolve().parents[2]
folder=root/'docs/feature-gaps/missile-retirement-phase-20261108'
records=json.loads((folder/'SOURCE_PINS.json').read_text())['functions'];verified=[]
for entry in ['0xe236ae','0xe2769a']:
 pin=next(p for p in records if p['entry']==entry);address=int(entry,16);data=bytearray()
 for line in (root/pin['evidence']).read_text().splitlines():
  m=re.match(r'^\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)',line)
  if not m:continue
  assert int(m[1],16)==address
  part=bytes.fromhex(m[2]);data.extend(part);address+=len(part)
 assert len(data)==pin['bytes'] and address==int(pin['end_exclusive'],16) and hashlib.sha256(data).hexdigest()==pin['sha256']
 verified.append({'entry':entry,'bytes':len(data),'sha256':pin['sha256']})
pins=json.loads((Path(__file__).resolve().parent/'dependency-pins.json').read_text())
for path,digest in pins['files'].items():assert hashlib.sha256((root/path).read_bytes()).hexdigest()==digest,path
print(json.dumps({'scope':'retained full-function byte pins and unchanged validated dependencies; no ELF/FDE or GS execution','source':verified,'dependencies':pins}))
