"""Copy already-retained, pinned assets only into this adapter validation tree."""
from pathlib import Path
import json,hashlib,shutil
R=Path(__file__).resolve().parent; B=R.parent/'owner-hp-wire-candidate';T=R/'adapter-validation'
pin=B/'evidence/RETAINED_GODOT_ASSETS.json';rows=json.loads(pin.read_text())['files']
for row in rows:
 p=B/'source'/row['path'];b=p.read_bytes()
 assert len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256'],row['path']
 dest=T/row['path'];dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,dest)
(R/'ASSET_INPUTS.json').write_text(json.dumps(dict(sourceManifestSha256=hashlib.sha256(pin.read_bytes()).hexdigest(),source='frozen_owner_hp_retained_assets',files=rows),indent=2)+'\n')
print('PASS pinned assets copied',len(rows))
