#!/usr/bin/env python3
"""Check the exact standalone static payload; no source or managed writes."""
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
DOC='docs/gs-foundation/player-91158-contract'
TOOL='tools/gs_player_91158_contract'
MANIFEST=DOC+'/evidence/delivery-whitelist.json'
NEW={DOC+'/README.md',DOC+'/evidence/contract.json',DOC+'/evidence/function-spans.json',DOC+'/evidence/verification-summary.json',DOC+'/evidence/managed-prefix48-plan.json',TOOL+'/verify_elf.py',TOOL+'/check_whitelist.py'}
DEPS={'tools/gs_network/verify_elf.py':'d742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4','docs/gs-foundation/player-cohort-875a8/evidence/parent-cleanup-audit.json':'9de69f302a066d29a3f6cad8ca00227261225d3325211fd6cac62137f0a5e4bb','tools/gs_player_91130_contract/verify_elf.py':'c53072ca72a9d6c63d576d3cbaa20004da44d971458da0adceb9f4d8aa8b5820'}
def require(ok,message):
    if not ok:raise ValueError(message)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('--standalone',action='store_true');parser.add_argument('--published-root',type=Path);args=parser.parse_args()
    d=json.loads((ROOT/MANIFEST).read_text());require(set(d)=={'schemaVersion','authority','newFiles','unchangedDependencies','sharedFilesChanged','limits'},'manifest schema')
    require(d['schemaVersion']==1 and d['authority']=='STATIC_CONTRACT_AND_READ_ONLY_PLAN' and d['sharedFilesChanged']==[],'static-only deliverable')
    require(d['limits']==dict(managedImplementation=False,managedBuilds=0,inventoryReduction=0,prior910d0CleanupKnowledge='Unknown',next91168Followed=False,prefix48Implementation=False),'scope and unresolved cleanup')
    for key,expected in [('newFiles',NEW),('unchangedDependencies',set(DEPS))]:
        require([x['path'] for x in d[key]]==sorted(expected),'exact file inventory')
        for x in d[key]:
            require(set(x)=={'path','bytes','sha256'},'file metadata schema');p=ROOT/x['path']
            require(p.is_file() and not any(q.is_symlink() for q in [p,*p.parents] if q!=ROOT.parent),'ordinary immutable source/evidence file')
            require(p.stat().st_size==x['bytes'] and sha(p)==x['sha256'],'file bytes/hash '+x['path'])
            if key=='unchangedDependencies':
                require(x['sha256']==DEPS[x['path']],'exact accepted source dependency')
                if args.published_root:require(sha(args.published_root/x['path'])==x['sha256'],'published dependency unchanged')
    actual={str(p.relative_to(ROOT)) for scope in (DOC,TOOL) for p in (ROOT/scope).rglob('*') if p.is_file()}
    require(actual==NEW|{MANIFEST},'no unlisted static payload')
    if args.standalone:require({str(p.relative_to(ROOT)) for p in ROOT.rglob('*') if p.is_file()}==NEW|set(DEPS)|{MANIFEST},'exact eleven-file standalone copy')
    plan=json.loads((ROOT/DOC/'evidence/managed-prefix48-plan.json').read_text())
    require(len(plan['sharedBefore'])==8 and sum(len(x['lines']) for x in plan['strictOldTestMigrations'])==plan['physicalOldTestLinesChanged']==10,'bounded proposed shared scope')
    require(plan['implementationStarted'] is False and plan['dotnetRun'] is False and plan['inventoryReductionFromComposition']==0,'read-only plan')
    print('PASS: eleven source/evidence files; eight new payloads including manifest; three exact dependencies; zero production changes/builds/inventory reduction')
if __name__=='__main__':main()
