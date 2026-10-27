from pathlib import Path
import json,hashlib
D=Path(__file__).resolve().parent;m=json.loads((D/'manifest.json').read_text())
for f in m['files']:
 b=(D/f['path']).read_bytes();assert len(b)==f['bytes'] and hashlib.sha256(b).hexdigest()==f['sha256'],f['path']
print('PASS',len(m['files']),'frozen files')
