from pathlib import Path
import json,hashlib
D=Path(__file__).resolve().parent;R=D.parent.parent
for x in json.loads((D/'DEPENDENCY_IDENTITIES.json').read_text())['files']:
 b=(R/x['path']).read_bytes();assert hashlib.sha256(b).hexdigest()==x['sha256'];assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==x['blob']
for x in json.loads((D/'NEW_SOURCE_PINS.json').read_text()):assert hashlib.sha256((R/x['path']).read_bytes()).hexdigest()==x['sha256']
print('PASS four new inputs and seven fixed dependency inputs')
