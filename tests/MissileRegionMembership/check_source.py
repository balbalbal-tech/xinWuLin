"""Read the authorized data file only; never execute the original program."""
from pathlib import Path
import hashlib,json,re,subprocess,sys
pins=json.loads(Path('docs/missile-region-membership-20261108/source/SOURCE_PINS.json').read_text())
p=Path(sys.argv[1]);b=p.read_bytes()
assert len(b)==pins['derived_bytes'] and hashlib.sha256(b).hexdigest()==pins['derived_sha256']
frames=subprocess.check_output(['readelf','--debug-dump=frames',str(p)],text=True)
fdes={(int(a,16),int(z,16)) for a,z in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',frames)}
for f in pins['functions']:
 a,z=int(f['entry'],16),int(f['end_exclusive'],16);o=int(f['file_offset'],16)
 assert (a,z) in fdes and z-a==f['bytes']
 assert hashlib.sha256(b[o:o+f['bytes']]).hexdigest()==f['sha256']
print(json.dumps({'derivedSha256':pins['derived_sha256'],'functions':len(pins['functions']),
 'verifiedBytes':sum(f['bytes'] for f in pins['functions']),'fdeAndBytesPassed':True},indent=2))
