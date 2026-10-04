#!/usr/bin/env python3
"""Restore exactly the accepted three before files in a fresh tree for the original33 test."""
import argparse,hashlib,json,shutil,subprocess,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];EVIDENCE=ROOT/'docs/gs-foundation/player-construction-prefix34/evidence'
p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();d=a.output.resolve();d.mkdir(parents=True,exist_ok=False)
# Read the two immutable accepted manifests, not a repinned historical contract.
paths=set()
for stage in ['player-construction-prefix','player-child-872e8']:
 rel=f'docs/gs-foundation/{stage}/evidence/delivery-whitelist.json';m=json.loads((ROOT/rel).read_text());paths.add(rel)
 for key in ['newFiles','changedFiles','dependencies']:paths.update(x['path'] for x in m[key])
changes={x['path']:x for x in json.loads((EVIDENCE/'shared-delta.json').read_text())['changedFiles']}
for rel in sorted(paths):
 source=ROOT/(changes[rel]['beforePath'] if rel in changes else rel)
 if rel in changes:
  c=changes[rel]
  if hashlib.sha256(source.read_bytes()).hexdigest()!=c['oldSha256'] or hashlib.sha256((a.published_root/rel).read_bytes()).hexdigest() not in {c['oldSha256'],c['newSha256']}:raise ValueError('historical before identity '+rel)
 elif source.read_bytes()!=(a.published_root/rel).read_bytes():raise ValueError('published dependency drift '+rel)
 dest=d/rel;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,dest)
subprocess.run([sys.executable,'-B',str(d/'tools/gs_player_construction_prefix/check_whitelist.py'),'--published-root',str(d)],check=True)
subprocess.run([sys.executable,'-B',str(d/'tools/gs_player_child_872e8/check_whitelist.py'),'--published-root',str(d)],check=True)
print('PASS:',len(paths),'exact historical source/evidence files; original manifests pass without repinning; no bins/objects/cache')
