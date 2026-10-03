#!/usr/bin/env python3
import argparse,hashlib,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
def prepare(root):
    rows=json.loads((ROOT/'docs/gs-foundation/identity-registry-nodes/evidence/source-manifest.json').read_text())['dependencies'];verified=[]
    for r in rows:
        b=(root/r['path']).read_bytes()
        if hashlib.sha256(b).hexdigest()!=r['sha256']:raise ValueError('Dependency '+r['path'])
        verified.append((r['path'],b))
    for p,b in verified:
        out=ROOT/'runtime/gs-foundation/identity-registry-nodes/dependencies'/p;out.parent.mkdir(parents=True,exist_ok=True);out.write_bytes(b)
    print('Verified/copied',len(rows),'read-only dependencies into runtime')
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--dependency-root',type=Path,required=True);prepare(p.parse_args().dependency_root)
