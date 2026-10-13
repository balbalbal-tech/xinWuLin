#!/usr/bin/env python3
"""Verify exact isolated production/tests/source identities and local unchanged reuse.
This manifest check is distinct from the compiler tests and static source interpretation.
"""
from pathlib import Path
import hashlib,json
D=Path(__file__).resolve().parent; OVERLAY=D.parents[1]; C=OVERLAY.parent; ROOT=C.parent
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 identity=json.loads((D/'TESTED_INPUT_IDENTITY.json').read_text())
 assert identity['scope']=='exact tested production, tests and complete frozen source evidence'
 expected={x['path']:x for x in identity['files']}
 actual={p.relative_to(OVERLAY).as_posix() for prefix in identity['coverage_prefixes'] for p in (OVERLAY/prefix).rglob('*') if p.is_file() and '__pycache__' not in p.parts}
 assert actual==set(expected),('input set drift',sorted(actual-set(expected)),sorted(set(expected)-actual))
 for rel,x in expected.items():
  p=OVERLAY/rel; assert p.stat().st_size==x['bytes'] and sha(p)==x['sha256'],('input changed',rel)
 reuse=json.loads((D/'REUSE_IDENTITY.json').read_text())['files']
 for x in reuse:
  source=ROOT/x['source']; staged=C/x['staged']
  assert source.stat().st_size==x['bytes'] and sha(source)==x['sha256'],('original reuse changed',x['source'])
  assert staged.stat().st_size==x['bytes'] and sha(staged)==x['sha256'],('staged reuse changed',x['staged'])
 for prefix in ['server/GS/Slot4AttributeCaller','tests/GsSlot4AttributeCaller']:
  for p in (OVERLAY/prefix).rglob('*'):
   if p.is_file(): assert p.read_bytes()==(C/'verification-tree'/p.relative_to(OVERLAY)).read_bytes(),('overlay/staging mismatch',str(p))
 result=json.loads((D/'VERIFICATION_RESULT.json').read_text())
 assert result['result']=='PASS' and result['sdk_version']=='8.0.425' and result['package_count']==0
 for item in result['log_files']:
  p=C/item['path'];assert p.stat().st_size==item['bytes'] and sha(p)==item['sha256'],('log identity changed',str(p))
 manifest=json.loads((C/'MANIFEST.json').read_text())
 listed={x['path']:x for x in manifest['overlay_files']}
 overlay_files={p.relative_to(OVERLAY).as_posix() for p in OVERLAY.rglob('*') if p.is_file() and '__pycache__' not in p.parts}
 assert overlay_files==set(listed),('overlay inventory changed',overlay_files-set(listed),set(listed)-overlay_files)
 for rel,x in listed.items():
  p=OVERLAY/rel;assert p.stat().st_size==x['bytes'] and sha(p)==x['sha256'],('manifest mismatch',rel)
 for x in manifest['local_reproduction_support']:
  p=C/x['path'];assert p.stat().st_size==x['bytes'] and sha(p)==x['sha256'],('support mismatch',x['path'])
 print(json.dumps({'result':'PASS','exact_tested_files':len(expected),'unchanged_reuse_files':len(reuse),'overlay_files':len(listed),'meaning':'Identity/reuse verification only; semantic results are independently recorded in VERIFICATION_RESULT.json.'},indent=2))
if __name__=='__main__':main()
