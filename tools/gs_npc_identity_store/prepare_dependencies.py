#!/usr/bin/env python3
"""Verify all inputs, then copy an isolated runtime checkout; no target writes."""
import argparse,hashlib,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
def prepare(root):
    manifest=json.loads((ROOT/'docs/gs-foundation/npc-identity-store/evidence/source-manifest.json').read_text());verified=[]
    for row in manifest['dependencies']:
        b=(root/row['path']).read_bytes()
        if hashlib.sha256(b).hexdigest()!=row['sha256']:raise ValueError('Dependency '+row['path'])
        verified.append((row['path'],b))
    target=ROOT/'runtime/gs-foundation/npc-identity-store/dependencies'
    for p,b in verified:
        out=target/p;out.parent.mkdir(parents=True,exist_ok=True);out.write_bytes(b)
    p=manifest['productionAddition'];(target/p).write_bytes((ROOT/p).read_bytes())
    print('Verified',len(verified),'inputs; isolated copies ready')
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--dependency-root',type=Path,required=True);prepare(p.parse_args().dependency_root)
