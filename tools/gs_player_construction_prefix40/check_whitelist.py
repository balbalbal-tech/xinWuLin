#!/usr/bin/env python3
"""Validate exact source/evidence scope and all514 accepted unchanged dependencies."""
import argparse
import hashlib
import json
from pathlib import Path
import check_shared_delta as delta

ROOT = Path(__file__).resolve().parents[2]
MANIFEST = 'docs/gs-foundation/player-construction-prefix40/evidence/delivery-whitelist.json'
SCOPES = {
    'tests/GsFoundation.PlayerConstructionPrefix40',
    'tools/gs_player_construction_prefix40',
    'docs/gs-foundation/player-construction-prefix40',
    'server/GS/PlayerConstructionPrefix',
    'tests/GsFoundation.PlayerConstructionPrefix34',
    'tests/GsFoundation.PlayerConstructionPrefix37',
}
NEW_SCOPES = {s for s in SCOPES if s.endswith('40')}
DEPENDENCY_DIGEST = '49d0d554f604b8117b617f092b64c42511d11d6c3266d62948cbce81cc1cd536'

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def source_only(rel):
    path = Path(rel)
    if any(p in {'bin', 'obj', '__pycache__', '.git', 'runtime'} for p in path.parts):
        raise ValueError('generated/cache path not permitted ' + rel)
    if path.suffix.lower() in {'.dll', '.exe', '.pdb', '.so', '.a', '.o', '.pyc', '.elf', '.zip'}:
        raise ValueError('binary/archive path not permitted ' + rel)

def verify(root, published):
    root, published = Path(root), Path(published)
    m = json.loads((root / MANIFEST).read_text())
    if m['baseCommit'] != delta.BASE:
        raise ValueError('accepted exact baseline commit')
    if len(m['scopedDirectories']) != len(SCOPES) or set(m['scopedDirectories']) != SCOPES:
        raise ValueError('exact six scoped directories required')
    delta.check_records(root, m['changedFiles'])
    shared = json.loads((root / delta.EVIDENCE / 'shared-delta.json').read_text())
    if shared['baseCommit'] != delta.BASE or shared['changedFiles'] != m['changedFiles']:
        raise ValueError('shared manifest agreement')
    bridge = json.loads((root / delta.EVIDENCE / 'dependency-baseline.json').read_text())
    expected_bridge = {'schemaVersion': 1, 'baseCommit': delta.BASE, 'historicalMismatches': [{
        'historicalManifest': 'docs/gs-foundation/player-construction-prefix37/evidence/delivery-whitelist.json',
        'path': 'server/GS/AttributeConstruction/Recovered_FreshAttributeParts.cs',
        'historicalSha256': '02b6d6d5be6d04c9789b59edefbbc5ef330d6a063b7b833ced1b62510c24e8a1',
        'acceptedBaselineSha256': '88034d855893caa815e094fbc8aafa6e19fe1db5bef15df859748834464ee2ee',
        'authority': 'docs/gs-foundation/player-cohort-875a8/evidence/shared-delta.json'}],
        'oldManifestsPreserved': True}
    if bridge != expected_bridge:
        raise ValueError('accepted historical header bridge')
    deps = m['dependencies']
    canonical = json.dumps(sorted((x['path'], x['sha256']) for x in deps), separators=(',', ':')).encode()
    if len(deps) != 514 or hashlib.sha256(canonical).hexdigest() != DEPENDENCY_DIGEST:
        raise ValueError('exact514 accepted dependency path/hash inventory')
    seen = set()
    for key in ('newFiles', 'changedFiles', 'dependencies'):
        for x in m[key]:
            rel = x['path']
            if rel in seen or rel == MANIFEST:
                raise ValueError('duplicate/self-referential manifest path ' + rel)
            seen.add(rel)
            source_only(rel)
            current = delta.safe_path(root, rel)
            if key == 'newFiles':
                if not any(rel.startswith(scope + '/') for scope in NEW_SCOPES):
                    raise ValueError('new file outside prefix40-only scopes ' + rel)
                if sha(current) != x['sha256']:
                    raise ValueError('new file ' + rel)
            elif key == 'changedFiles':
                if sha(delta.safe_path(published, rel)) not in {x['oldSha256'], x['newSha256']}:
                    raise ValueError('published shared base/current ' + rel)
            else:
                if len({x['sha256'], x['oldSha256'], x['newSha256'], sha(current),
                        sha(delta.safe_path(published, rel))}) != 1:
                    raise ValueError('unchanged accepted dependency ' + rel)
    expected = {p for p in seen | {MANIFEST} if any(p.startswith(s + '/') for s in SCOPES)}
    actual = {str(p.relative_to(root)) for s in SCOPES for p in (root / s).rglob('*') if p.is_file()}
    if actual != expected:
        raise ValueError('strict scope difference ' + str(sorted(actual ^ expected)))
    return m

if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--published-root', required=True, type=Path)
    a = p.parse_args()
    m = verify(ROOT, a.published_root)
    print(f"PASS: {len(m['newFiles'])} new source/evidence files; 5 reversible shared changes; 514 exact unchanged dependencies")
