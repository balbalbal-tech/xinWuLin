from pathlib import Path
import json,hashlib
s=Path(__file__).resolve().parent
for e in json.loads((s/'extraction.json').read_text()):
 p=Path(e['path']);assert hashlib.sha256(p.read_bytes()).hexdigest()==e['sha256'],str(p)
 t=p.read_text();a=t.index(e['start']);b=t.index(e['end'],a);assert t[a:b]==e['text'],str(p)
print('MAIN_GATES_EXACT_SOURCE')
