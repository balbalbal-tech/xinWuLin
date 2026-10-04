#!/usr/bin/env python3
"""Check the finite static-only payload and two unchanged proof inputs."""
import argparse
import hashlib
import json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
DOC='docs/gs-foundation/player-91130-contract'
TOOL='tools/gs_player_91130_contract'
MANIFEST=DOC+'/evidence/delivery-whitelist.json'
NEW={DOC+'/README.md',DOC+'/evidence/contract.json',DOC+'/evidence/function-spans.json',
     DOC+'/evidence/verification-summary.json',TOOL+'/verify_elf.py',TOOL+'/check_whitelist.py'}
DEPS={'tools/gs_network/verify_elf.py':'d742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4',
      'docs/gs-foundation/player-cohort-875a8/evidence/parent-cleanup-audit.json':'9de69f302a066d29a3f6cad8ca00227261225d3325211fd6cac62137f0a5e4bb'}

def require(ok,message):
    if not ok:raise ValueError(message)

def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--published-root',type=Path);p.add_argument('--standalone',action='store_true');a=p.parse_args()
    m=json.loads((ROOT/MANIFEST).read_text())
    require(set(m)=={'schemaVersion','authority','newFiles','unchangedDependencies','sharedFilesChanged','limits'},'manifest schema')
    require(m['schemaVersion']==1 and m['authority']=='STATIC_CONTRACT_ONLY' and m['sharedFilesChanged']==[],'static-only authority')
    require(m['limits']==dict(managedImplementation=False,managedBuilds=0,independentUnresolved=15,prior910d0CleanupKnowledge='Unknown',next91158Followed=False),'exact bounded scope')
    for key,paths in [('newFiles',NEW),('unchangedDependencies',set(DEPS))]:
        rows=m[key];require([r['path'] for r in rows]==sorted(paths),'exact file paths')
        for r in rows:
            require(set(r)=={'path','bytes','sha256'},'file entry schema');path=ROOT/r['path']
            require(path.is_file() and not any(p.is_symlink() for p in [path,*path.parents] if p!=ROOT.parent),'regular file only')
            require(path.stat().st_size==r['bytes'] and sha(path)==r['sha256'],'file bytes/hash '+r['path'])
            if key=='unchangedDependencies':
                require(r['sha256']==DEPS[r['path']],'immutable prior proof')
                if a.published_root:require(sha(a.published_root/r['path'])==r['sha256'],'published proof unchanged')
    actual={str(p.relative_to(ROOT)) for scope in (DOC,TOOL) for p in (ROOT/ scope).rglob('*') if p.is_file()}
    require(actual==NEW|{MANIFEST},'exact static payload scopes')
    if a.standalone:
        require({str(p.relative_to(ROOT)) for p in ROOT.rglob('*') if p.is_file()}==NEW|set(DEPS)|{MANIFEST},'exact nine-file standalone evidence')
    print('PASS: nine files; seven new static payload files including manifest; two exact dependencies; zero shared changes; inventory15')

if __name__=='__main__':main()
