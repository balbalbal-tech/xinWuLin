from pathlib import Path
import hashlib,subprocess,re,json,sys
p=Path(sys.argv[1]);b=p.read_bytes();assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
fdes={(int(a,16),int(z,16)) for a,z in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',subprocess.check_output(['readelf','--debug-dump=frames',str(p)],text=True))}
for a,z,sha in [(0x6cfab6,0x6d048b,'89f69edf7978dddcf3d8c26459f0368dc84b0791b9e33957c82d66006985ea69'),(0x6d048c,0x6d0e58,'dc005f327be096e2eb350d88e7f42c29c6d95a60de0b0638c1f03b906e0c663c')]:
 assert (a,z) in fdes;assert hashlib.sha256(b[a-0x400000:z-0x400000]).hexdigest()==sha
print(json.dumps({'functions':2,'verifiedBytes':5025,'passed':True}))
