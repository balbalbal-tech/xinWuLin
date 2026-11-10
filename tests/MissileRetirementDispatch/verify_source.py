import hashlib,json,re
from pathlib import Path
root=Path(__file__).resolve().parents[2]
folder=root/'docs/feature-gaps/missile-retirement-phase-20261108'
pin=next(p for p in json.loads((folder/'SOURCE_PINS.json').read_text())['functions'] if p['entry']=='0xe275c4')
address=int(pin['entry'],16);data=bytearray()
for line in (root/pin['evidence']).read_text().splitlines():
 m=re.match(r'^\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)',line)
 if not m:continue
 assert int(m[1],16)==address
 part=bytes.fromhex(m[2]);data.extend(part);address+=len(part)
assert len(data)==pin['bytes'] and address==int(pin['end_exclusive'],16) and hashlib.sha256(data).hexdigest()==pin['sha256']
print(json.dumps({'scope':'existing retained retirement assembly byte-pin verification only; no ELF/FDE or GS execution','bytes':len(data),'sha256':pin['sha256']}))

expiry=json.loads((Path(__file__).resolve().parent/"expiry-dependency-pin.json").read_text())
assert hashlib.sha256((root/expiry["path"]).read_bytes()).hexdigest()==expiry["sha256"],"451-tested expiry dependency changed"
print(json.dumps({"unchanged_expiry_dependency":expiry}))
