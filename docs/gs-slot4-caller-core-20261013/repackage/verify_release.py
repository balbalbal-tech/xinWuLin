#!/usr/bin/env python3
"""Validate current exact publication and frozen decoded provenance identities.
No build, runtime execution, mutation, network, or independent-review claim.
"""
import argparse,hashlib,json
from pathlib import Path
from source_io import D,O,BY_NAME,decoded_bytes,sha,verify_frozen

def main():
 p=argparse.ArgumentParser();p.add_argument('--manifest',type=Path,required=True);a=p.parse_args()
 manifest=json.loads(a.manifest.read_text());rows=manifest['overlay_files'];expected={x['path']:x for x in rows}
 actual={f.relative_to(O).as_posix() for f in O.rglob('*') if f.is_file() and '__pycache__' not in f.parts};assert actual==set(expected),('publication set differs',actual-set(expected),set(expected)-actual)
 for rel,x in expected.items():
  f=O/rel;assert f.stat().st_size==x['bytes'] and sha(f)==x['sha256'],('publication identity',rel)
  assert x['bytes']<=4*1024*1024,('oversized Git file',rel)
  if rel.endswith('.gz'):assert x['bytes']<=1024*1024,('oversized binary gzip',rel)
 frozen=verify_frozen()
 old=json.loads((D/'repackage/HISTORICAL_CANDIDATE_MANIFEST.json').read_text())
 allow={'tests/GsSlot4AttributeCaller/Program.cs','tests/GsSlot4AttributeCaller/FrozenInputs.cs'}
 unchanged=0
 for row in old['overlay_files']:
  if row['path'] in allow:continue
  path=O/row['path'];data=decoded_bytes(path) if path.name in BY_NAME else path.read_bytes()
  assert len(data)==row['bytes'] and hashlib.sha256(data).hexdigest()==row['sha256'],('historical semantic evidence drift',row['path']);unchanged+=1
 result=json.loads((D/'repackage/CURRENT_VERIFICATION.json').read_text());assert result['result']=='PASS'
 print(json.dumps(dict(result='PASS',scope='Exact current publication inventory, complete historical decoded identities and current evidence references; not a new independent review',overlay_files=len(rows),overlay_bytes=sum(r['bytes'] for r in rows),old_logical_files_unchanged=unchanged,original_oracle_freeze_files=frozen,manifest_sha256=sha(a.manifest)),indent=2))
if __name__=='__main__':main()
