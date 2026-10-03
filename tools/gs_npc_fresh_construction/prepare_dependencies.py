#!/usr/bin/env python3
"""Copy pinned, read-only published sources into runtime and overlay the reviewed shared delta."""
import argparse,hashlib,json,shutil
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def prepare(dependency_root,destination):
    m=json.loads((ROOT/'docs/gs-foundation/npc-fresh-construction/evidence/source-manifest.json').read_text())
    changes={x['path']:x for x in m['sharedChanges']}
    regressions=json.loads((ROOT/'docs/gs-foundation/npc-fresh-construction/evidence/unchanged-regressions.json').read_text())
    for x in m['dependencies']+regressions:
        src=dependency_root/x['path'];sha=hashlib.sha256(src.read_bytes()).hexdigest();allowed=[x['sha256']]
        if x['path'] in changes:allowed.append(changes[x['path']]['afterSha256'])
        assert sha in allowed,'unreviewed dependency change: '+x['path']
        dst=destination/x['path'];dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,dst)
    for x in m['sharedChanges']:
        src=ROOT/x['path'];assert hashlib.sha256(src.read_bytes()).hexdigest()==x['afterSha256'],'shared delta drift';shutil.copyfile(src,destination/x['path'])
    friend=Path('server/GS/AttributeFreshReset/NpcFreshConstructionFriend.cs');shutil.copyfile(ROOT/friend,destination/friend)
    return destination
if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--dependency-root',type=Path,required=True);p.add_argument('--destination',type=Path,default=ROOT/'runtime/dependencies');a=p.parse_args();print(prepare(a.dependency_root,a.destination))
