#!/usr/bin/env python3
"""Portable static fixture verification, no SDK, network or original GS execution."""
import hashlib,json,pathlib,sys
root=pathlib.Path(__file__).resolve().parent
pins={
 'fixtures.json':'db4915c41790c05530ac354fc1e60a45e2d5f0df72c3ed134d0937e946705a47',
 'evidence/WALK_DISPATCH_CONTRACT.md':'24089a6dd3f1de0ad604e4ec03ebbbf4ac6e050239a2ec4244f2e4bf60ae4497',
 'evidence/WALK_STEP_CONTRACT.md':'674c8884b8249aabc0ba80a274161ccd175b083ae3aced127d9758dc21388731'}
for name,sha in pins.items():
 path=pathlib.Path(sys.argv[1]) if name=='fixtures.json' and len(sys.argv)>1 else root/name
 assert hashlib.sha256(path.read_bytes()).hexdigest()==sha, f'Pinned source/fixture mismatch: {name}'
f=json.loads((root/'fixtures.json').read_text())
assert f['schema']=='gs-walk-authority-independent-literals-v1'
p=f['primary'];assert p['startX']==31 and p['speed']==2 and p['endX']==33
assert p['direction']==48 and p['establishmentProbe']==10
assert p['oldByteOffset']==0x1170+2*16 and p['newByteOffset']==0x1170+2*16+1
assert p['oldBefore']==1 and p['oldAfter']==0 and p['newBefore']==0 and p['newAfter']==1
assert f['partial']['endX']==95 and f['partial']['idleCounter']==0
assert f['boundary']['endCellX']==0 and f['boundary']['endOffsetX']==32768
print('PASS independently authored literal fixtures and two exact source-contract hashes; no implementation execution')
