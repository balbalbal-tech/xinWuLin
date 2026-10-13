#!/usr/bin/env python3
"""Verify artifact hashes and optionally unchanged local staging; no SDK or GS."""
from pathlib import Path
import argparse,hashlib,json
D=Path(__file__).resolve().parent;O=D.parents[1];C=O.parent
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def check(p,row):assert p.is_file() and p.stat().st_size==row['bytes'] and sha(p)==row['sha256'],str(p)
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--local-reuse',action='store_true');a=ap.parse_args()
 identity=json.loads((D/'TESTED_INPUT_IDENTITY.json').read_text());expected={x['path']:x for x in identity['files']}
 files={p.relative_to(O).as_posix() for prefix in identity['coverage_prefixes'] for p in (O/prefix).rglob('*') if p.is_file() and '__pycache__' not in p.parts}
 assert set(expected)==files, 'tested input set drift'
 for name,row in expected.items():check(O/name,row)
 v=json.loads((D/'VERIFICATION_RESULT.json').read_text());assert v['result']=='PASS' and v['caller_invocations']==414 and v['source_normal_caller_invocations']==396 and v['synthetic_order_probe_invocations']==18 and v['package_count']==0
 for row in v['evidence_files']:check(D/row['path'],row)
 assert sha(D/'source/oracle/ORACLE_MANIFEST.json')==v['oracle_frozen_manifest_sha256']
 reuse=json.loads((D/'REUSE_IDENTITY.json').read_text())['files']
 if a.local_reuse:
  for row in reuse:
   check(C.parent/row['source'],row);check(C/row['staged'],row)
  for prefix in ['server/GS/Slot6AttributeCaller','tests/GsSlot6AttributeCaller']:
   for p in (O/prefix).rglob('*'):
    if p.is_file():assert p.read_bytes()==(C/'verification-tree'/p.relative_to(O)).read_bytes(),str(p)
 assert (C/'MANIFEST.json').is_file(), 'Exact candidate MANIFEST.json is required'
 manifest=json.loads((C/'MANIFEST.json').read_text());listed={x['path']:x for x in manifest['overlay_files']}
 assert set(listed)=={p.relative_to(O).as_posix() for p in O.rglob('*') if p.is_file() and '__pycache__' not in p.parts}
 for name,row in listed.items():check(O/name,row)
 for row in manifest['local_reproduction_support']:check(C/row['path'],row)
 print(json.dumps({'result':'PASS','tested_input_files':len(expected),'local_reuse_checked':a.local_reuse,'meaning':'Exact artifact identity only; does not rerun compiler tests or prove original runtime equivalence.'},indent=2))
if __name__=='__main__':main()
