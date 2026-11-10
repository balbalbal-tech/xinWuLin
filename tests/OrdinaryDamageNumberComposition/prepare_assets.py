# Reproduction preparation only. Never overwrites existing inputs or removes evidence.
from pathlib import Path
import json,hashlib,os
p=Path(__file__).resolve().parent;r=p.parents[1]
items=json.loads((p/'font-pins.json').read_text())
assert len(items)==2
size=sum(x.stat().st_blocks*512 for x in p.rglob('*') if x.is_file() and not x.is_symlink())
missing=sum((item['bytes']+4095)//4096*4096 for item in items if not (r/item['copy']).exists())
st=os.statvfs(r)
assert size+missing<=33554432,'cumulative target32MiB cap'
assert st.f_bavail*st.f_frsize-missing>=2415919104,'original free-space preflight after preparation'
for item in items:
 source=r/item['source'];target=r/item['copy'];data=source.read_bytes()
 assert len(data)==item['bytes'] and hashlib.sha256(data).hexdigest()==item['sha256']
 if not target.exists():
  target.parent.mkdir(parents=True,exist_ok=True)
  with target.open('xb') as out:out.write(data)
 assert not target.is_symlink() and hashlib.sha256(target.read_bytes()).hexdigest()==item['sha256']
print('two original fonts present with exact pins; no test executed')
