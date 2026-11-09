from pathlib import Path
import hashlib,json,re,subprocess,sys
p=Path(sys.argv[1]);b=p.read_bytes();assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
root=Path('docs/skill-effect-record-producer-20261108/source')
for pin in json.loads((root/'NAME_PINS.json').read_text()):
 d=(root/pin['file']).read_bytes();assert len(d)==pin['bytes'] and hashlib.sha256(d).hexdigest()==pin['sha256'];a=int(pin['address'],16)-0x400000;assert d==b[a:a+len(d)]
frames=subprocess.check_output(['readelf','--debug-dump=frames',str(p)],text=True);assert 'pc=00000000006a7396..00000000006a7765' in frames
verified=0
for name in ['6a7396','5d6f4c','5d6fac']:
 for line in Path(f'docs/reverse/gs-ai/phase2/payload/evidence/{name}.asm').read_text().splitlines():
  m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2} )+)',line)
  if m:
   a=int(m[1],16)-0x400000;v=bytes.fromhex(m[2]);assert b[a:a+len(v)]==v;verified+=len(v)
assert b[0xfb43cc:0xfb43ce]==b',\0'
print(json.dumps({'passed':True,'codeBytes':verified,'originalNameBytes':38*32+578*64+64*64,'producerFdeComplete':True},indent=2))
