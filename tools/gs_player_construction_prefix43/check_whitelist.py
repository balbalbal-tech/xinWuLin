#!/usr/bin/env python3
"""Validate exact delivery scope and all562 unchanged accepted source dependencies."""
import argparse
import hashlib
import json
from pathlib import Path
import check_shared_delta as delta

ROOT = Path(__file__).resolve().parents[2]
MANIFEST = 'docs/gs-foundation/player-construction-prefix43/evidence/delivery-whitelist.json'
SCOPES = {
    'tests/GsFoundation.PlayerConstructionPrefix43',
    'tools/gs_player_construction_prefix43',
    'docs/gs-foundation/player-construction-prefix43',
    'server/GS/PlayerConstructionPrefix',
    'tests/GsFoundation.PlayerConstructionPrefix34',
    'tests/GsFoundation.PlayerConstructionPrefix37',
    'tests/GsFoundation.PlayerConstructionPrefix40',
}
NEW_SCOPES = {s for s in SCOPES if s.endswith('43')}
DEPENDENCY_DIGEST = '5a25dd48df9ab1d7a924f889c2ad693173e3eb82baefc38a71886936710a9c5c'


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def source_only(rel):
    path = Path(rel)
    if any(p in {'bin', 'obj', '__pycache__', '.git', 'runtime'} for p in path.parts):
        raise ValueError('generated/cache path not permitted ' + rel)
    if path.suffix.lower() in {'.dll', '.exe', '.pdb', '.so', '.a', '.o', '.pyc', '.elf', '.zip'}:
        raise ValueError('binary/archive path not permitted ' + rel)

def check_dependencies(deps):
    canonical = json.dumps(sorted((x['path'], x['sha256']) for x in deps), separators=(',', ':')).encode()
    if len(deps) != 562 or hashlib.sha256(canonical).hexdigest() != DEPENDENCY_DIGEST:
        raise ValueError('exact562 accepted dependency path/hash inventory')
    return deps

def verify(root, published):
    root, published = Path(root), Path(published)
    m = json.loads((root / MANIFEST).read_text())
    if m['baseCommit'] != delta.BASE:
        raise ValueError('accepted exact baseline commit')
    if len(m['scopedDirectories']) != len(SCOPES) or set(m['scopedDirectories']) != SCOPES:
        raise ValueError('exact seven scoped directories required')
    delta.verify(root)
    shared = json.loads((root / delta.EVIDENCE / 'shared-delta.json').read_text())
    if shared['changedFiles'] != m['changedFiles']:
        raise ValueError('shared manifest agreement')
    deps = check_dependencies(m['dependencies'])
    # The old documentary bridge and both accepted manifests remain ordinary immutable
    # dependencies. The exact inventory above does not permit a new hash exception.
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
                    raise ValueError('new file outside prefix43-only scopes ' + rel)
                if sha(current) != x['sha256']:
                    raise ValueError('new file ' + rel)
            elif key == 'changedFiles':
                if sha(delta.safe_path(published, rel)) not in {x['oldSha256'], x['newSha256']}:
                    raise ValueError('published shared base/current ' + rel)
            elif len({x['sha256'], x['oldSha256'], x['newSha256'], sha(current),
                      sha(delta.safe_path(published, rel))}) != 1:
                raise ValueError('unchanged accepted dependency ' + rel)
    expected = {p for p in seen | {MANIFEST} if any(p.startswith(s + '/') for s in SCOPES)}
    actual = set()
    for scope in SCOPES:
        for p in (root / scope).rglob('*'):
            relative = str(p.relative_to(root))
            delta.safe_path(root, relative)
            if p.is_file():
                actual.add(relative)
    if actual != expected:
        raise ValueError('strict scope difference ' + str(sorted(actual ^ expected)))
    return m

if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--published-root', required=True, type=Path)
    a = p.parse_args()
    m = verify(ROOT, a.published_root)
    print(f"PASS: {len(m['newFiles'])} new source/evidence files; 6 reversible shared changes; 562 exact unchanged dependencies")
