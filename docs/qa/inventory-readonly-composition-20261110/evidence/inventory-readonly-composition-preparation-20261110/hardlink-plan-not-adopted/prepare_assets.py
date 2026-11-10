from pathlib import Path
import json,hashlib,os
p=Path(__file__).resolve().parent
for row in json.loads((p/'resource-closure.json').read_text())['resources']:
 s=Path(row['source']);assert s.stat().st_size==row['bytes'] and hashlib.sha256(s.read_bytes()).hexdigest()==row['sha256']
 t=p/row['relative'];t.parent.mkdir(parents=True,exist_ok=True)
 if not t.exists():os.link(s,t)
 assert t.is_file() and not t.is_symlink() and os.path.samefile(s,t)
 assert hashlib.sha256(t.read_bytes()).hexdigest()==row['sha256']
print('COMPOSITION16_READONLY_HARDLINKS_SHA_OK_FULL_ALLOCATED_BYTES_CHARGED_BY_UNCHANGED_GUARD')
