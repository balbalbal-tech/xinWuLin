from pathlib import Path
import re,hashlib,json,subprocess,sys
p=Path(sys.argv[1]);b=p.read_bytes();assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
frames=subprocess.check_output(['readelf','--debug-dump=frames',str(p)],text=True)
rows=[]
for a,z in [(0xcc2040,0xcc214d),(0xcc214e,0xcc21ce),(0xcc21ce,0xcc230b),(0xcc2b2e,0xcc2b91)]:
 assert f'pc={a:016x}..{z:016x}' in frames
 rows.append(dict(start=hex(a),end=hex(z),bytes=z-a,sha256=hashlib.sha256(b[a-0x400000:z-0x400000]).hexdigest()))
init=json.loads(Path('docs/skill-modifier-map-slice-20261108/source/INITIALIZATION_PINS.json').read_text())
for f in init['functions']:
 a,z=int(f['entry'],16),int(f['end_exclusive'],16)
 assert f'pc={a:016x}..{z:016x}' in frames
 assert hashlib.sha256(b[a-0x400000:z-0x400000]).hexdigest()==f['sha256']
print(json.dumps(dict(passed=True,functions=rows,initializationFunctions=len(init['functions']),initializationBytes=sum(f['bytes'] for f in init['functions']),derivedSha256=hashlib.sha256(b).hexdigest()),indent=2))
