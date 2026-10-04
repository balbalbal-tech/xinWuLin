#!/usr/bin/env python3
"""Verify the small static-only payload and its two unchanged Git-source inputs."""
import argparse
import hashlib
import json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
DOC='docs/gs-foundation/player-910d0-contract'
TOOL='tools/gs_player_910d0_contract'
MANIFEST=DOC+'/evidence/delivery-whitelist.json'
NEW={DOC+'/README.md',DOC+'/evidence/contract.json',DOC+'/evidence/verification-summary.json',
     TOOL+'/verify_elf.py',TOOL+'/check_whitelist.py'}
DEPS={'tools/gs_network/verify_elf.py':'d742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4',
      'docs/gs-foundation/player-cohort-875a8/evidence/parent-cleanup-audit.json':'9de69f302a066d29a3f6cad8ca00227261225d3325211fd6cac62137f0a5e4bb'}

def require(ok,message):
    if not ok:raise ValueError(message)

def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()

def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--published-root',type=Path,help='Optional Git source checkout for unchanged input comparison')
    p.add_argument('--standalone',action='store_true',help='Also reject every unlisted file anywhere in this isolated candidate')
    args=p.parse_args();m=json.loads((ROOT/MANIFEST).read_text())
    require(set(m)=={'schemaVersion','authority','newFiles','unchangedDependencies','changedSharedFiles','limits'},'manifest schema')
    require(m['schemaVersion']==1 and m['authority']=='STATIC_CONTRACT_ONLY','manifest authority')
    require(m['changedSharedFiles']==[],'no shared production changes')
    require(m['limits']=={'managedImplementation':False,'managedBuilds':0,'managedTestRuns':0,'independentUnresolved':15,'nextMemberFollowed':False},'static-only scope')
    for rows,expected in [(m['newFiles'],NEW),(m['unchangedDependencies'],set(DEPS))]:
        require(all(set(r)=={'path','sha256','bytes'} for r in rows),'exact file-entry schema')
        require([r['path'] for r in rows]==sorted(expected),'exact sorted path set')
        for row in rows:
            rel=row['path'];path=ROOT/rel
            require(path.is_file() and not any(q.is_symlink() for q in [path,*path.parents] if q!=ROOT.parent),'regular file only')
            require(path.stat().st_size==row['bytes'] and sha(path)==row['sha256'],'file bytes/hash '+rel)
            if rel in DEPS:
                require(row['sha256']==DEPS[rel],'immutable accepted dependency '+rel)
                if args.published_root:require(sha(args.published_root/rel)==DEPS[rel],'published input '+rel)
    actual={str(f.relative_to(ROOT)) for prefix in (DOC,TOOL) for f in (ROOT/prefix).rglob('*') if f.is_file()}
    require(actual==NEW|{MANIFEST},'exact new scopes: no added source, cache, binaries or extras')
    if args.standalone:
        actual={str(f.relative_to(ROOT)) for f in ROOT.rglob('*') if f.is_file()}
        require(actual==NEW|set(DEPS)|{MANIFEST},'exact standalone eight-file source-only candidate')
    print('PASS: 8 files, 5 new static files + manifest, 2 exact unchanged inputs, 0 shared changes; no managed acceptance')

if __name__=='__main__':main()
