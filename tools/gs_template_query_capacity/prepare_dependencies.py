#!/usr/bin/env python3
"""Create exact historical and 3-file-overlay build trees under runtime only."""
import argparse,hashlib,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
E=ROOT/'docs/gs-foundation/template-query-capacity/evidence'
EXPECTED={
 'server/GS/IdentityRegistryNodes/Recovered_IdentityRegistryNodes.cs',
 'server/GS/IdentityRegistry/Recovered_IdentityRegistry.cs',
 'server/GS/NpcTemplateQuery/New_NpcTemplateQueryFragment.cs'}
def sha(b):return hashlib.sha256(b).hexdigest()
def collect(root):
    baseline=json.loads((E/'baseline-files.json').read_text());delta=json.loads((E/'shared-delta.json').read_text());changes={x['path']:x for x in delta['changes']}
    if set(changes)!=EXPECTED or len(delta['changes'])!=3:raise ValueError('Exact three-file delta required')
    result=[]
    for row in baseline['files']:
        p=row['path'];current=(root/p).read_bytes();after=current
        if p in changes:
            c=changes[p];before=(ROOT/c['beforeCopy']).read_bytes();after=(ROOT/p).read_bytes()
            if sha(before)!=c['beforeSha256'] or sha(after)!=c['afterSha256'] or sha(before)!=row['sha256']:raise ValueError('Invalid delta '+p)
            if sha(current) not in [c['beforeSha256'],c['afterSha256']]:raise ValueError('Unapproved current source '+p)
        else:
            before=current
            if sha(before)!=row['sha256']:raise ValueError('Fourth-file or dependency drift '+p)
        result.append((p,before,after))
    if not EXPECTED.issubset({p for p,b,a in result}):raise ValueError('Missing changed source')
    return result
def prepare(root):
    rows=collect(root)
    for p,before,after in rows:
        for name,b in [('historical',before),('historical-nodes',before),('current',after)]:
            out=ROOT/'runtime/gs-foundation/template-query-capacity'/name/p;out.parent.mkdir(parents=True,exist_ok=True);out.write_bytes(b)
    # The old node proof predates the separately published compact-root change.
    # Its four pinned dependencies belong only in its historical static tree.
    old=json.loads((E/'historical-node-dependencies.json').read_text())
    for r in old['files']:
        b=(ROOT/r['copy']).read_bytes()
        if sha(b)!=r['sha256']:raise ValueError('Historical node dependency '+r['path'])
        (ROOT/'runtime/gs-foundation/template-query-capacity/historical-nodes'/r['path']).write_bytes(b)
    print('Verified',len(rows),'baseline files; exact 3-source overlay; built historical/current trees')
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--dependency-root',type=Path,required=True);a=p.parse_args();prepare(a.dependency_root)
