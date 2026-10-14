from pathlib import Path
import hashlib,json
D=Path(__file__).resolve().parent;R=D.parent.parent
for x in json.loads((D/'DEPENDENCIES.json').read_text()):
 b=(R/x['path']).read_bytes();assert hashlib.sha256(b).hexdigest()==x['sha256'];assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==x['blob']
for x in json.loads((D/'NEW_SOURCE_PINS.json').read_text()):assert hashlib.sha256((R/x['path']).read_bytes()).hexdigest()==x['sha256']
print('PASS four new source/project inputs + four fixed official dependency inputs')
