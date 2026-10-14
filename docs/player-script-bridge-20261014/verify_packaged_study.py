"""Decode static evidence package and check exact source identities. No script/VM execution."""
from pathlib import Path
import base64,hashlib,json,tempfile,subprocess
R=Path(__file__).resolve().parent
mapping=json.loads((R/'STUDY_PACKAGE_MAP.json').read_text())
with tempfile.TemporaryDirectory(prefix='script-bridge-static-evidence-',dir='/workspace/scratch/82170c2f696a') as directory:
 root=Path(directory)
 for row in mapping:
  stored=(R/row['packagedPath']).read_bytes()
  assert hashlib.sha256(stored).hexdigest()==row['packagedSha256']
  raw=base64.b64decode(stored,validate=False) if row['encoding']=='base64' else stored
  assert len(raw)==row['bytes'] and hashlib.sha256(raw).hexdigest()==row['sha256']
  dest=root/row['studyPath'];dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(raw)
 subprocess.run(['python3',str(root/'verify.py')],check=True)
print('PASS exact decoded study package; no original GS or Lua execution')
