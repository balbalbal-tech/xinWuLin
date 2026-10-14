"""Read-only source verification; original retained DLL/PDB evidence is archival."""
from pathlib import Path
import json,hashlib
D=Path(__file__).resolve().parent;R=D.parent.parent
for x in json.loads((D/'DEPENDENCY_IDENTITIES.json').read_text()):
 v=json.loads((D/x['receipt']).read_text())['structuredContent'];path=v['display_url'].split('/6878b0d09b2ee02ed761c7eb71114d15914faf07/')[1];b=(R/path).read_bytes()
 assert hashlib.sha256(b).hexdigest()==x['sha256'],path
 assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==x['blob'],path
for x in json.loads((D/'NEW_SOURCE_PINS.json').read_text()):
 assert hashlib.sha256((R/x['path']).read_bytes()).hexdigest()==x['sha256'],x['path']
print('PASS four new source/project inputs and six fixed official dependency inputs')
