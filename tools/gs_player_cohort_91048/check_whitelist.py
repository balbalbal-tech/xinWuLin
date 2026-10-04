#!/usr/bin/env python3
"""Verify exact source-only scopes, 21 unchanged dependencies and one shared delta."""
from __future__ import annotations
import argparse
import hashlib
import json
import sys
from pathlib import Path
sys.dont_write_bytecode = True
ROOT=Path(__file__).resolve().parents[2]
EVIDENCE='docs/gs-foundation/player-cohort-91048/evidence'
MANIFEST=EVIDENCE+'/delivery-whitelist.json'
BASE='708c16dc2664c2473b5027e377be2c67d1c1142b'
SHARED='server/GS/AttributeConstruction/Recovered_FreshAttributeParts.cs'
BEFORE=EVIDENCE+'/before/'+SHARED
BEFORE_SHA='88034d855893caa815e094fbc8aafa6e19fe1db5bef15df859748834464ee2ee'
NEW_SCOPES={'server/GS/PlayerCohort91048','tests/GsFoundation.PlayerCohort91048','tools/gs_player_cohort_91048','docs/gs-foundation/player-cohort-91048'}
SCOPES=NEW_SCOPES|{'server/GS/AttributeConstruction'}
BINARY_SUFFIXES={'.dll','.exe','.pdb','.so','.a','.o','.pyc','.elf','.zip','.bin','.tar','.gz','.tgz','.7z','.nupkg'}


def require(ok,message):
    if not ok:raise ValueError(message)


def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()


def safe_path(root,rel):
    require(isinstance(rel,str),'non-string path');p=Path(rel)
    require(p.as_posix()==rel and not p.is_absolute() and bool(p.parts) and all(s not in ('.','..','bin','obj','__pycache__','.git') for s in p.parts),'unsafe/generated manifest path '+rel)
    require(p.suffix.lower() not in BINARY_SUFFIXES,'binary/archive delivery path '+rel)
    for part in [root/p,*(root/p).parents]:
        if part==root:break
        require(not part.is_symlink(),'symlink delivery path '+rel)
    return root/p


def verify(root,published):
    root,published=root.resolve(),published.resolve();m=json.loads(safe_path(root,MANIFEST).read_text())
    require(m['schemaVersion']==1 and m['baseCommit']==BASE,'exact delivery base')
    require(len(m['scopedDirectories'])==5 and set(m['scopedDirectories'])==SCOPES,'four exact new scopes plus the complete shared source scope')
    require(len(m['dependencies'])==21 and {x['path'] for x in m['dependencies']}==set(DEPENDENCIES),'21 exact dependencies')
    require(len(m['changedFiles'])==1 and m['changedFiles'][0]['path']==SHARED,'one exact shared source change')
    seen={MANIFEST}
    for key in ('newFiles','changedFiles','dependencies'):
        for item in m[key]:
            rel=item['path'];require(rel not in seen,'duplicate manifest path '+rel);seen.add(rel)
            path=safe_path(root,rel);require(path.is_file(),'missing source '+rel)
            if key=='newFiles':
                require(any(rel.startswith(scope+'/') for scope in NEW_SCOPES),'new source outside scopes '+rel)
                require(sha(path)==item['sha256'],'new source hash '+rel)
            elif key=='dependencies':
                digest=DEPENDENCIES[rel]
                require(item['sha256']==item['oldSha256']==item['newSha256']==sha(path)==sha(safe_path(published,rel))==digest,'unchanged dependency '+rel)
            else:
                require(item['beforePath']==BEFORE and item['oldSha256']==sha(safe_path(root,BEFORE))==BEFORE_SHA,'exact shared before archive')
                require(item['newSha256']==sha(path) and sha(safe_path(published,rel)) in (BEFORE_SHA,item['newSha256']),'shared before/current identity')
    expected={p for p in seen if any(p.startswith(s+'/') for s in SCOPES)};actual=set()
    for scope in SCOPES:
        require((root/scope).is_dir(),'missing scope '+scope)
        for p in (root/scope).rglob('*'):
            require(not p.is_symlink(),'symlink in scope')
            if p.is_file():actual.add(p.relative_to(root).as_posix())
    require(expected==actual,'strict delivery scope difference '+str(sorted(expected^actual)))
    from check_shared_delta import verify as verify_shared
    require(m['changedFiles']==verify_shared(root,apply_patch=False),'shared-delta/manifest agreement')
    return m


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--published-root',required=True,type=Path);a=p.parse_args()
    m=verify(ROOT,a.published_root);print(f"PASS: {len(m['newFiles'])} exact new files; one shared additive change; 21 unchanged pinned dependencies")

DEPENDENCIES = {'docs/gs-foundation/attribute-construction/evidence/attribute-construction-contract.json': 'f317cdec9e0928d0c24ce6f366a4837da41dd1341f994a9be9f742227e07d3de', 'docs/gs-foundation/attribute-construction/evidence/normal-paths.json': 'b1ebfcfcdee9e1f4f53e97840f64eb5bd84fc0fd7b8c79c4ddc4847b5b5037ed', 'server/GS/ActorInitialization/GsFoundation.ActorInitialization.csproj': '64f93460a2a11e5bc300fbcc48d9b4681c4f76b8039f31e8f7b7617a926e57da', 'server/GS/ActorInitialization/Recovered_CharacterResetFragment.cs': 'efd3014785d8c36bfa9ca0eed55b35b1e220b2b8c392036fa3202b4704f1710a', 'server/GS/ActorSubobjects/GsFoundation.ActorSubobjects.csproj': '82c53cafe721a7a6333adab3ee7360f8b4cc59314ddd42ff0800b2c5b1460f05', 'server/GS/ActorSubobjects/Recovered_NpcIndexSetupFragment.cs': '58ce159ca3270a1f50235b78dff24ba838c9b4b96bda0fd4307f2e21cd2d8800', 'server/GS/ActorSubobjects/Recovered_OwnerSubobject.cs': '0cfabec20671e41b94ac290f1d3c9e999f84975d0cce0f12de242d6a6e013a07', 'server/GS/AttributeConstruction/GsFoundation.AttributeConstruction.csproj': '58cfa56daade1b422ba1380b8e1d3208ab042489915e2f94dd8fb4b4c3f6157d', 'server/GS/AttributeConstruction/Recovered_AttributeConstruction.cs': '7ee257a8bf963e673f455f26600cfb61c0f8c8506279ab031cf799f6fcb528de', 'server/GS/CharacterConstruction/GsFoundation.CharacterConstruction.csproj': '60d1f90f10f72b639ea6fb9d718246c17aae440ed0dbc405fd5a82aad3bbbfbb', 'server/GS/CharacterConstruction/Recovered_CoreCharacterConstruction.cs': 'a9149ead6755c62057e2c63a5028a71cd0b8da43cc2ba91fbda1659466f43bbf', 'server/GS/CharacterConstruction/Recovered_FreshConstructionParts.cs': '24269f9fe7f708308547f7a2cb1f9443e27701400badcf7349aa6eb07e5916bb', 'server/GS/IntrusiveLists/GsFoundation.IntrusiveLists.csproj': '35a7563697db28f08dd4c0fe55d74020ec23099f442fbe6afd6aee0094add187', 'server/GS/IntrusiveLists/Recovered_IntrusiveLists.cs': '5e8b8551b19d914b09d93ee1fb78a71b41cbf929c2a3a2c32b9f5e04f48778c5', 'tests/GsFoundation.AttributeConstruction/GsFoundation.AttributeConstruction.Tests.csproj': 'f655f853658cfd9c4a828ff25205b202d0f808be690c1bb28a57a0da7043249e', 'tests/GsFoundation.AttributeConstruction/Program.cs': 'e531d047f7f62bbd3ddbac1387af2ba8cb4b0c34757ce1c68484ace285a434b4', 'tests/GsFoundation.AttributeConstruction/test_elf_verifier.py': '11418f432b1e0d03b1d7046a98df1f2790638820906cd07146a4ca066e15493b', 'tools/gs_attribute_construction/verify_elf.py': '87c6419c9e6b2e6b76a63f3d5d649cae51a541e0ccc4d696b662c51459287782', 'tools/gs_network/verify_elf.py': 'd742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4', 'docs/gs-foundation/player-cohort-875a8/evidence/parent-cleanup-audit.json': '9de69f302a066d29a3f6cad8ca00227261225d3325211fd6cac62137f0a5e4bb', 'docs/gs-foundation/character-construction/evidence/character-construction-contract.json': 'e2bc2d58f42611c9314ce996b91a7d492e3d6c8bcdb01778cdd38f94251dbd6b'}

if __name__=="__main__":main()
