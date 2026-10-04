#!/usr/bin/env python3
"""Exact new component scope and eight immutable published evidence dependencies."""
import argparse
import hashlib
import json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
MANIFEST='docs/gs-foundation/player-910d0-owned/evidence/delivery-whitelist.json'
SOURCE_MANIFEST='docs/gs-foundation/player-910d0-contract/evidence/delivery-whitelist.json'
SOURCE_MANIFEST_SHA='4fd7681a4b80edf6485123f07ebcf2eb1aec632a6bd07fdbd32440b650e09be0'
SCOPES={'server/GS/PlayerChild910d0','tests/GsFoundation.PlayerChild910d0',
        'tools/gs_player_910d0_owned','docs/gs-foundation/player-910d0-owned'}

def require(ok,message):
    if not ok:raise ValueError(message)

def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()

def safe_path(root,relative):
    p=Path(relative);require(not p.is_absolute() and all(part not in {'..','.','bin','obj','__pycache__','.git','runtime'} for part in p.parts),'source-only relative path')
    require(p.suffix.lower() not in {'.dll','.exe','.pdb','.elf','.so','.pyc','.zip','.tar','.gz','.nupkg'},'source-only suffix')
    target=root/p;require(not any(x.is_symlink() for x in [target,*target.parents] if x!=root.parent),'symlink rejected')
    return target

def dependencies(root):
    p=root/SOURCE_MANIFEST;require(sha(p)==SOURCE_MANIFEST_SHA,'published static manifest unchanged')
    m=json.loads(p.read_text());deps={r['path']:r['sha256'] for k in ('newFiles','unchangedDependencies') for r in m[k]}
    deps[SOURCE_MANIFEST]=SOURCE_MANIFEST_SHA;require(len(deps)==8,'exact eight published proof inputs')
    return deps

def verify(root,published=None,standalone=False):
    root=Path(root);m=json.loads((root/MANIFEST).read_text());deps=dependencies(root)
    require(m['authority']=='NEW_OWNED_CONSTRUCTION_ONLY_NATIVE_CLEANUP_UNKNOWN','explicit authority')
    require(m['sharedFilesChanged']==[] and m['independentUnresolved']==15 and m['sourceCleanupBehavior']=='Unknown' and
            m['sourceCleanupExecuted'] is False and m['fixed46Modified'] is False,'bounded implementation inventory')
    require(m['scopedDirectories']==sorted(SCOPES),'exact four new scopes')
    require(m['dependencies']==[dict(path=p,sha256=h) for p,h in sorted(deps.items())],'exact unchanged dependency list')
    seen=set()
    for key in ('newFiles','dependencies'):
        for r in m[key]:
            require(set(r)=={'path','sha256'} and r['path'] not in seen,'file row/uniqueness')
            seen.add(r['path']);p=safe_path(root,r['path']);require(p.is_file() and sha(p)==r['sha256'],'file hash '+r['path'])
            if key=='newFiles':require(any(r['path'].startswith(s+'/') for s in SCOPES) and r['path']!=MANIFEST,'new scope')
            elif published is not None:require(sha(safe_path(Path(published),r['path']))==r['sha256'],'published dependency '+r['path'])
    expected={p for p in seen|{MANIFEST} if any(p.startswith(s+'/') for s in SCOPES)}
    actual={str(p.relative_to(root)) for s in SCOPES for p in (root/s).rglob('*') if p.is_file()}
    require(actual==expected,'exact new scope files')
    if standalone:
        actual={str(p.relative_to(root)) for p in root.rglob('*') if p.is_file()}
        require(actual==seen|{MANIFEST},'exact standalone source snapshot')
    return m

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--published-root',type=Path);p.add_argument('--standalone',action='store_true');a=p.parse_args()
    m=verify(ROOT,a.published_root,a.standalone)
    print(f"PASS: {len(m['newFiles'])} new component files; eight immutable proof dependencies; zero shared changes; native cleanup Unknown; inventory15")

if __name__=='__main__':main()
