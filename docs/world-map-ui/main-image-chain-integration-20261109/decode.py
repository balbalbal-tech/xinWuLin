from pathlib import Path
import json,hashlib
from PIL import Image
r=Path('/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108');s=Path(__file__).resolve().parent
m=json.loads((r/'client/assets/ui/source/worldmap/provenance.json').read_text());out=[]
for a in m['assets']:
 p=r/a['destination'];data=p.read_bytes();assert hashlib.sha256(data).hexdigest()==a['sha256']
 with Image.open(p) as im: im.verify()
 with Image.open(p) as im: im.load();assert list(im.size)==a['pixelSize'];out.append({'destination':a['destination'],'pixel_size':list(im.size),'sha256':a['sha256']})
assert len(out)==37
(s/'decoded.json').write_text(json.dumps({'count':len(out),'assets':out,'scope':'Pillow full PNG decoding only; no rendering or map admission'},indent=2));print('PASS 37 actual PNG full decodes; no renderer or map admission')
