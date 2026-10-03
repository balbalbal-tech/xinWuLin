#!/usr/bin/env python3
"""Verify and copy pinned sources to runtime for isolated tests; target remains read-only."""
import argparse,hashlib,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]

def prepare(dependency_root):
    manifest=json.loads((ROOT/'docs/gs-foundation/npc-index-setup/evidence/source-manifest.json').read_text())
    destination=ROOT/'runtime/gs-foundation/npc-index-setup/dependencies'
    change=manifest['sharedChanges'][0]
    verified=[]
    for x in manifest['dependencies']:
        content=(dependency_root/x['path']).read_bytes()
        allowed={x['sha256']}
        if x['path']==change['path']:allowed.add(change['afterSha256'])
        if hashlib.sha256(content).hexdigest() not in allowed:raise ValueError('Dependency hash: '+x['path'])
        verified.append((x['path'],content))
    # All inputs validated before writing copies. No copy-back operation exists.
    for name,content in verified:
        path=destination/name;path.parent.mkdir(parents=True,exist_ok=True);path.write_bytes(content)
    for name in [change['path'],'server/GS/NpcFreshConstruction/Recovered_NpcIndexSetup.cs']:
        content=(ROOT/name).read_bytes();path=destination/name;path.parent.mkdir(parents=True,exist_ok=True);path.write_bytes(content)
    print('Verified',len(verified),'dependencies; copied reviewed partial delta and new current-index component to',destination)
    return destination

if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--dependency-root',type=Path,required=True)
    prepare(p.parse_args().dependency_root.resolve())
