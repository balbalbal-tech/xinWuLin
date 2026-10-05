#!/usr/bin/env python3
"""Check four new scopes, one shared insertion and exactly 24 frozen dependencies."""
import argparse
import hashlib
import json
from pathlib import Path
import check_shared_delta as delta

ROOT = delta.ROOT
EVIDENCE = delta.EVIDENCE
MANIFEST = EVIDENCE + '/delivery-whitelist.json'
BASELINE = EVIDENCE + '/dependency-baseline.json'
NEW_SCOPES = {'server/GS/PlayerChild91130', 'tests/GsFoundation.PlayerChild91130',
    'tools/gs_player_91130_owned', 'docs/gs-foundation/player-91130-owned'}
SCOPES = NEW_SCOPES | {'server/GS/AttributeConstruction'}
DEPENDENCY_DIGEST = '578cc67e6cb8084732e78fced8bd77c74a55800f6aed63d1b9c2d9e687033ef9'
BEFORE_FILES_DIGEST = 'e52f96181384bcce83541b92e4551dd4627b6678022783a717b3182c71a326ac'
PROOF_MANIFEST = 'docs/gs-foundation/player-91130-contract/evidence/delivery-whitelist.json'
PROOF_MANIFEST_SHA256 = '6d0b4ee513892e90eb55f32101b652533057761d41a60dff757d73cd3d052acc'
PROOF_PATHS = {PROOF_MANIFEST, 'docs/gs-foundation/player-91130-contract/README.md',
    'docs/gs-foundation/player-91130-contract/evidence/contract.json',
    'docs/gs-foundation/player-91130-contract/evidence/function-spans.json',
    'docs/gs-foundation/player-91130-contract/evidence/verification-summary.json',
    'tools/gs_player_91130_contract/check_whitelist.py', 'tools/gs_player_91130_contract/verify_elf.py'}
sha = delta.sha
safe_path = delta.safe_path


def source_only(relative):
    path = Path(relative)
    if any(p in {'bin', 'obj', '__pycache__', '.git', 'runtime'} for p in path.parts):
        raise ValueError('generated/cache path is not deliverable ' + relative)
    if path.suffix.lower() in {'.dll', '.exe', '.pdb', '.so', '.a', '.o', '.pyc', '.elf', '.zip', '.bin', '.gz', '.tar', '.7z', '.nupkg'}:
        raise ValueError('binary/archive path is not deliverable ' + relative)


def check_dependencies(dependencies):
    canonical = json.dumps(sorted((x['path'], x['sha256']) for x in dependencies), separators=(',', ':')).encode()
    if len(dependencies) != 24 or hashlib.sha256(canonical).hexdigest() != DEPENDENCY_DIGEST:
        raise ValueError('exact24 immutable dependency inventory required')
    if any(set(x) != {'path', 'sha256'} for x in dependencies):
        raise ValueError('dependencies require path/sha256 only')
    return dependencies


def baseline(root=ROOT):
    data = json.loads(safe_path(root, BASELINE).read_text())
    if data['schemaVersion'] != 1 or data['sharedPath'] != delta.SHARED or data['sharedBeforeSha256'] != delta.BEFORE or data['productionSharedDeltaFiles'] != 1:
        raise ValueError('exact shared baseline declaration required')
    check_dependencies(data['unchangedDependencies'])
    before = data['beforeRegressionFiles']
    if len(before) != 16 or len(set(before)) != 16 or hashlib.sha256(json.dumps(sorted(before), separators=(',', ':')).encode()).hexdigest() != BEFORE_FILES_DIGEST:
        raise ValueError('exact16 Attribute before regression inventory required')
    return data


def verify_static_proof(root, dependencies):
    manifest_path = safe_path(root, PROOF_MANIFEST)
    if sha(manifest_path) != PROOF_MANIFEST_SHA256:
        raise ValueError('frozen static proof manifest identity')
    proof = json.loads(manifest_path.read_text())
    inventory = {x['path']: x['sha256'] for x in dependencies}
    if {x['path'] for x in proof['newFiles']} | {PROOF_MANIFEST} != PROOF_PATHS or len(proof['newFiles']) != 6:
        raise ValueError('exact7 static proof payloads required')
    for entry in proof['newFiles'] + proof['unchangedDependencies']:
        if inventory.get(entry['path']) != entry['sha256']:
            raise ValueError('frozen proof inventory agreement ' + entry['path'])
        path = safe_path(root, entry['path'])
        if sha(path) != entry['sha256'] or path.stat().st_size != entry['bytes']:
            raise ValueError('frozen proof exact bytes ' + entry['path'])


def verify_dependencies(root, published, proof_root=None):
    root, published = Path(root).resolve(), Path(published).resolve()
    data = baseline(root)
    dependencies = data['unchangedDependencies']
    verify_static_proof(root, dependencies)
    missing_proof = []
    for entry in dependencies:
        relative = entry['path']
        source_only(relative)
        if sha(safe_path(root, relative)) != entry['sha256']:
            raise ValueError('candidate immutable dependency ' + relative)
        accepted = safe_path(published, relative)
        if not accepted.exists() and relative in PROOF_PATHS:
            if proof_root is None:
                raise ValueError('unpublished static proof requires explicit --proof-root: ' + relative)
            accepted = safe_path(proof_root, relative)
            missing_proof.append(relative)
        if not accepted.is_file() or sha(accepted) != entry['sha256']:
            raise ValueError('published dependency absent or changed ' + relative)
    if missing_proof:
        # The fallback is bounded to the exact seven unpublished proof payloads.
        # Its manifest and six payload bytes are independently verified; its two
        # shared proof dependencies still must exist unchanged in published-root.
        proof_root = Path(proof_root).resolve()
        if sha(safe_path(proof_root, PROOF_MANIFEST)) != PROOF_MANIFEST_SHA256:
            raise ValueError('explicit proof-root has the wrong frozen manifest')
        proof = json.loads(safe_path(proof_root, PROOF_MANIFEST).read_text())
        for entry in proof['newFiles']:
            path = safe_path(proof_root, entry['path'])
            if entry['path'] not in PROOF_PATHS or sha(path) != entry['sha256'] or path.stat().st_size != entry['bytes']:
                raise ValueError('explicit proof-root payload differs ' + entry['path'])
    current_shared = safe_path(published, delta.SHARED)
    if sha(current_shared) not in {delta.BEFORE, delta.AFTER}:
        raise ValueError('published shared header must be exact before or after bytes')
    return data


def verify(root, published, proof_root=None):
    root = Path(root).resolve()
    data = verify_dependencies(root, published, proof_root)
    changed = delta.verify(root)
    manifest = json.loads(safe_path(root, MANIFEST).read_text())
    if manifest['schemaVersion'] != 1 or len(manifest['scopedDirectories']) != 5 or set(manifest['scopedDirectories']) != SCOPES:
        raise ValueError('exact4 new scopes plus shared Attribute directory required')
    if manifest['changedFiles'] != changed or manifest['dependencies'] != data['unchangedDependencies']:
        raise ValueError('delivery/baseline/shared-delta agreement')
    seen = set()
    for key in ('newFiles', 'changedFiles', 'dependencies'):
        for entry in manifest[key]:
            relative = entry['path']
            if relative in seen or relative == MANIFEST:
                raise ValueError('duplicate/self-referential manifest path ' + relative)
            seen.add(relative)
            source_only(relative)
            path = safe_path(root, relative)
            if key == 'newFiles':
                if not any(relative.startswith(scope + '/') for scope in NEW_SCOPES) or sha(path) != entry['sha256']:
                    raise ValueError('new file scope/hash ' + relative)
                if 'bytes' in entry and path.stat().st_size != entry['bytes']:
                    raise ValueError('new file size ' + relative)
    expected = {p for p in seen | {MANIFEST} if any(p.startswith(scope + '/') for scope in SCOPES)}
    actual = set()
    for scope in SCOPES:
        directory = safe_path(root, scope)
        if not directory.is_dir():
            raise ValueError('missing scoped directory ' + scope)
        for path in directory.rglob('*'):
            relative = str(path.relative_to(root))
            safe_path(root, relative)
            if path.is_file():
                source_only(relative)
                actual.add(relative)
    if actual != expected:
        raise ValueError('strict scoped inventory differs: ' + repr(sorted(actual ^ expected)))
    return manifest


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', type=Path, default=ROOT)
    parser.add_argument('--published-root', required=True, type=Path)
    parser.add_argument('--proof-root', type=Path)
    args = parser.parse_args()
    manifest = verify(args.root, args.published_root, args.proof_root)
    print(f"PASS: {len(manifest['newFiles'])} new files; one exact shared insertion; 24 locked dependencies; bounded explicit proof fallback")
