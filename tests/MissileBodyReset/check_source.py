from pathlib import Path
import hashlib,json,re,subprocess,sys
pins=json.loads(Path('docs/missile-body-reset-20261108/source/SOURCE_PINS.json').read_text())
p=Path(sys.argv[1]);b=p.read_bytes();assert hashlib.sha256(b).hexdigest()==pins['derived_sha256']
frames=subprocess.check_output(['readelf','--debug-dump=frames',str(p)],text=True)
fdes={(int(a,16),int(z,16)) for a,z in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',frames)}
for f in pins['functions']:
 a,z=int(f['entry'],16),int(f['end_exclusive'],16);o=int(f['file_offset'],16)
 if f.get('fde_verified'):assert (a,z) in fdes
 assert z-a==f['bytes'] and hashlib.sha256(b[o:o+f['bytes']]).hexdigest()==f['sha256']
rel=subprocess.check_output(['readelf','-Wr',str(p)],text=True)
assert any('1e8e7d8' in line and 'JUMP_SLOT' in line and 'memset@GLIBC_2.2.5' in line for line in rel.splitlines())
print(json.dumps({'derivedSha256':pins['derived_sha256'],'functions':len(pins['functions']),
 'verifiedBytes':sum(f['bytes'] for f in pins['functions']),'fdeBytesAndMemsetRelocationPassed':True},indent=2))
