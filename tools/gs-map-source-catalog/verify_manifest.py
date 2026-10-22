"""Verify this evidence bundle without loading or executing original GS code."""
from pathlib import Path
import json,hashlib
root=Path(__file__).resolve().parent
for name in ('FULL_REPORT_FILES.json','FIRST_SLICE_FILES.json'):
 entries=json.loads((root/name).read_text())
 for e in entries:
  path=root/e['path'];assert root in path.resolve().parents, e['path']
  b=path.read_bytes();assert len(b)==e['bytes'] and hashlib.sha256(b).hexdigest()==e['sha256'],e['path']
 print(name,'PASS',len(entries),'files')
