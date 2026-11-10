from pathlib import Path
import json,hashlib,shutil,os
p=Path(__file__).resolve().parent
for row in json.loads((p/'resource-closure.json').read_text())['resources']:
 s=Path(row['source']);assert s.stat().st_size==row['bytes'] and hashlib.sha256(s.read_bytes()).hexdigest()==row['sha256']
 t=p/row['relative'];t.parent.mkdir(parents=True,exist_ok=True)
 if not t.exists():shutil.copy2(s,t)
 assert t.is_file() and not t.is_symlink() and not os.path.samefile(s,t)
 assert t.stat().st_size==row['bytes'] and hashlib.sha256(t.read_bytes()).hexdigest()==row['sha256']
print('COMPOSITION16_INDEPENDENT_COPIES_SOURCE_AND_TARGET_SHA_OK')
