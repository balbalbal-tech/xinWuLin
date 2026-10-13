#!/usr/bin/env python3
"""Materialize only code into isolated verification tree; fixtures remain canonical in overlay."""
from pathlib import Path
import hashlib,json,shutil
C=Path(__file__).resolve().parent
while not (C/"overlay/server/GS/Slot3AttributeCaller").is_dir() and C!=C.parent:C=C.parent
assert (C/"overlay/server/GS/Slot3AttributeCaller").is_dir(),"Place this script in the local candidate tree"
ROOT=C.parent;O=C/'overlay';V=C/'verification-tree';D=O/'docs/gs-slot3-caller-core-20261013'
for base in ('server','tests'):
 for p in (O/base).rglob('*'):
  if p.is_file():
   dest=V/p.relative_to(O);dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,dest)
rows=[]
upstreams=[('gs-attribute-core-candidate-20261013',('server/GS/AttributePackets','tests/GsAttributePackets')),('gs-scalar-pair-core-candidate-20261013',('server/GS/ScalarPairAttributeHelpers','tests/GsScalarPairAttributeHelpers'))]
for candidate,trees in upstreams:
 for tree in trees:
  for p in sorted((ROOT/candidate/'overlay'/tree).rglob('*')):
   if not p.is_file():continue
   assert p.suffix in ('.cs','.csproj','.tsv'),p
   relative=p.relative_to(ROOT/candidate/'overlay');dest=V/relative;dest.parent.mkdir(parents=True,exist_ok=True)
   shutil.copyfile(p,dest);raw=p.read_bytes();assert dest.read_bytes()==raw
   rows.append({'path':str(relative),'source_candidate_path':str(p.relative_to(ROOT)),'bytes':len(raw),'sha256':hashlib.sha256(raw).hexdigest(),'reuse':'unchanged existing dependency, copied only to verification tree; not part of new overlay'})
(D/'REUSE_IDENTITY.json').write_text(json.dumps({'dependencies':rows},indent=2)+'\n')
(C/'logs/dependency-copies.json').write_text(json.dumps({'result':'PASS','copied_files':len(rows),'dependencies':rows},indent=2)+'\n')
print('Prepared isolated code and unchanged dependencies; no fixture duplication.')
