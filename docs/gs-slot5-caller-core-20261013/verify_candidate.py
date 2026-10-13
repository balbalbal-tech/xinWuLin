#!/usr/bin/env python3
"""Verify delivered identities; --local additionally checks reuse/staging/raw local logs.
This is identity verification, distinct from the managed executable test suites."""
from pathlib import Path
import argparse,hashlib,json
D=Path(__file__).resolve().parent;O=D.parents[1];C=O.parent;R=C.parent
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def check(base,row):
 p=base/row['path'];assert p.is_file(),('missing',p)
 assert p.stat().st_size==row['bytes'] and sha(p)==row['sha256'],('changed',p)
p=argparse.ArgumentParser(description=__doc__);p.add_argument('--local',action='store_true');a=p.parse_args()
manifest=json.loads((D/'DELIVERY_MANIFEST.json').read_text())
files={x['path'] for x in manifest['files']}
actual={f.relative_to(O).as_posix() for f in O.rglob('*') if f.is_file() and '__pycache__' not in f.parts and f!=D/'DELIVERY_MANIFEST.json'}
assert actual==files,('file set drift',actual-files,files-actual)
for row in manifest['files']:check(O,row)
identity=json.loads((D/'TESTED_INPUT_IDENTITY.json').read_text())
for row in identity['files']:check(O,row)
oracle=D/'source/oracle';frozen=json.loads((oracle/'FROZEN_ORACLE_MANIFEST.json').read_text())
for row in frozen['files']:check(oracle,row)
if a.local:
 for row in json.loads((D/'REUSE_IDENTITY.json').read_text())['files']:
  for base,key in [(R,'source'),(C,'staged')]:check(base,{'path':row[key],'bytes':row['bytes'],'sha256':row['sha256']})
 for prefix in ['server/GS/Slot5AttributeCaller','tests/GsSlot5AttributeCaller']:
  for file in (O/prefix).rglob('*'):
   if file.is_file():assert file.read_bytes()==(C/'verification-tree'/file.relative_to(O)).read_bytes(),('staging differs',file)
 for row in json.loads((D/'RAW_RESULT_INDEX.json').read_text())['files']:check(C,row)
 for row in json.loads((C/'MANIFEST.json').read_text())['local_reproduction_support']:check(C,row)
print(json.dumps({'result':'PASS','overlay_files':len(files)+1,'tested_input_files':len(identity['files']),'frozen_oracle_files':len(frozen['files']),'local_reuse_and_raw_logs_checked':a.local},indent=2))
