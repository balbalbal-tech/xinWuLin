#!/usr/bin/env python3
"""Verify three NEW49 scopes, eight exact shared deltas and 734 accepted dependencies."""
import argparse
import hashlib
import json
from pathlib import Path
import check_shared_delta as delta

ROOT = delta.ROOT
EVIDENCE = delta.EVIDENCE
MANIFEST = EVIDENCE + '/delivery-whitelist.json'
SCOPES = {'tests/GsFoundation.PlayerConstructionPrefix49', 'tools/gs_player_construction_prefix49',
          'docs/gs-foundation/player-construction-prefix49'}
DEPENDENCY_DIGEST = '2647aceee7757353a21be17addf59814bbaa17760b4561e22e17e95f9afb51c9'
BASELINE_DIGEST = '861472c72c75de812b7afc828e2e136ca63aafb58efe623cd018f7dc2b709927'
BASELINE_PIN = 'bb10c9b5bc4d196e30285ed72e10445f71fa2dcfa2f87b56b793da15df7160ba'
INVENTORY_PIN = '2d624e3a6fe246e1a0228a002288f8c1edf6b71fd94f75cd0b447bb55aeda0a0'
sha, require, safe_path = delta.sha, delta.require, delta.safe_path


def inventory_digest(rows, key='sha256'):
    return hashlib.sha256(json.dumps(sorted((row['path'], row[key]) for row in rows), separators=(',', ':')).encode()).hexdigest()


def source_only(relative):
    path = Path(relative)
    require(not any(part in {'bin', 'obj', '__pycache__', '.git', 'runtime'} for part in path.parts),
            'generated/cache path not permitted ' + relative)
    require(path.suffix.lower() not in {'.dll', '.exe', '.pdb', '.so', '.a', '.o', '.pyc', '.elf', '.zip', '.bin', '.gz', '.tar', '.7z', '.nupkg'},
            'binary/archive path not permitted ' + relative)


def check_dependencies(rows):
    require(len(rows) == 734 and len({row['path'] for row in rows}) == 734 and
            inventory_digest(rows) == DEPENDENCY_DIGEST, 'exact734 accepted dependency path/hash inventory')
    for row in rows:
        require(row['sha256'] == row['oldSha256'] == row['newSha256'], 'immutable dependency metadata ' + row['path'])
    return rows


def baseline(root=ROOT):
    root = Path(root)
    path = safe_path(root, EVIDENCE + '/dependency-baseline.json')
    inventory = safe_path(root, EVIDENCE + '/current-input-inventory.json')
    require(sha(path) == BASELINE_PIN and sha(inventory) == INVENTORY_PIN, 'exact accepted metadata pins')
    evidence, current = json.loads(path.read_bytes()), json.loads(inventory.read_bytes())
    require(evidence['baseCommit'] == current['baseCommit'] == delta.BASE and evidence['baselineUnionFiles'] == 742 and
            evidence['unchangedDependencies'] == 734 and evidence['sharedFilesPlanned'] == 8 and
            evidence['historicalManifestsChecked'] == 25 and len(evidence['historicalMismatches']) == 54,
            '742 baseline / 25 historical manifests / 54 explicit bridges')
    dependencies = check_dependencies(evidence['dependencies'])
    before = evidence['sharedBeforeFiles']
    require(len(before) == 8 and {row['path']: row['oldSha256'] for row in before} == delta.BEFORE,
            'exact eight historical source pins')
    expected = {row['path']: row['sha256'] for row in dependencies}
    expected.update(delta.BEFORE)
    require(len(expected) == 742 and inventory_digest(current['inputs']) == BASELINE_DIGEST and
            {row['path']: row['sha256'] for row in current['inputs']} == expected,
            'exact742 current accepted baseline inventory')
    # Validate immutable documentary metadata only; never analyze historical source contents.
    historical = [row for row in dependencies if row['path'].endswith('/delivery-whitelist.json')]
    require(len(historical) == 25, 'exact25 retained historical manifests')
    for row in historical:
        require(sha(safe_path(root, row['path'])) == row['sha256'], 'historical manifest pin ' + row['path'])
    for row in evidence['historicalMismatches']:
        require(row['historicalManifestPreserved'] is True and expected[row['path']] == row['acceptedBaselineSha256'],
                'bridge endpoint metadata ' + row['path'])
        for name, digest in ((row['historicalManifest'], row['historicalManifestSha256']),
                             (row['acceptedAuthority'], row['acceptedAuthoritySha256'])):
            require(sha(safe_path(root, name)) == digest, 'historical bridge authority pin ' + name)
        chain = row['exactTransitionChain']
        previous = row['historicalSha256']
        for transition in chain:
            require(transition['path'] == row['path'] and transition['oldSha256'] == previous and
                    sha(safe_path(root, transition['authority'])) == transition['authoritySha256'],
                    'exact documented transition chain ' + row['path'])
            previous = transition['newSha256']
        if chain:
            require(previous == row['acceptedBaselineSha256'] and row['bridgeBasis'] == 'EXACT_RETAINED_TRANSITION_CHAIN',
                    'retained transition endpoint ' + row['path'])
        else:
            require(row['bridgeBasis'] == 'EXACT_CURRENT_FIXED46_MANIFEST_PIN', 'explicit fixed46 pin-only authority')
    return evidence, current, expected


def verify_dependencies(root=ROOT, published=None):
    root = Path(root)
    evidence, inventory, expected = baseline(root)
    rows = check_dependencies(evidence['dependencies'])
    for row in rows:
        relative = row['path']
        source_only(relative)
        require(sha(safe_path(root, relative)) == row['sha256'], 'accepted dependency bytes ' + relative)
        if published is not None:
            require(sha(safe_path(published, relative)) == row['sha256'], 'published dependency bytes ' + relative)
    for row in evidence['sharedBeforeFiles']:
        require(sha(safe_path(root, row['beforePath'])) == row['oldSha256'], 'immutable before bytes ' + row['path'])
    return rows


def verify(root=ROOT, published=None):
    root = Path(root)
    manifest = json.loads(safe_path(root, MANIFEST).read_bytes())
    require(manifest['baseCommit'] == delta.BASE, 'accepted exact baseline commit')
    require(len(manifest['scopedDirectories']) == 3 and set(manifest['scopedDirectories']) == SCOPES,
            'only three NEW49 scoped directories')
    shared = delta.verify(root)
    require(manifest['changedFiles'] == shared, 'shared manifest agreement')
    dependencies = verify_dependencies(root, published)
    require(manifest['dependencies'] == dependencies, 'exact accepted dependency records')
    seen = set()
    for category in ('newFiles', 'changedFiles', 'dependencies'):
        for row in manifest[category]:
            relative = row['path']
            require(relative not in seen and relative != MANIFEST, 'duplicate/self-referential manifest path ' + relative)
            seen.add(relative)
            source_only(relative)
            if category == 'newFiles':
                require(any(relative.startswith(scope + '/') for scope in SCOPES), 'new file outside NEW49 scopes ' + relative)
                require(sha(safe_path(root, relative)) == row['sha256'], 'new source/evidence hash ' + relative)
            elif category == 'changedFiles' and published is not None:
                require(sha(safe_path(published, relative)) in {row['oldSha256'], row['newSha256']},
                        'published shared baseline/current hash ' + relative)
    expected = {relative for relative in seen | {MANIFEST} if any(relative.startswith(scope + '/') for scope in SCOPES)}
    actual = set()
    for scope in SCOPES:
        for path in safe_path(root, scope).rglob('*'):
            relative = path.relative_to(root).as_posix()
            safe_path(root, relative)
            if path.is_file():
                source_only(relative)
                actual.add(relative)
    require(actual == expected, 'strict NEW49 scope difference ' + str(sorted(actual ^ expected)))
    return manifest


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--published-root', required=True, type=Path)
    parser.add_argument('--dependencies-only', action='store_true')
    args = parser.parse_args()
    if args.dependencies_only:
        verify_dependencies(ROOT, args.published_root)
        delta.verify(ROOT)
        print('PASS: 734 exact unchanged dependencies; 742 baseline inventory; 25 historical manifest pins/54 bridges; exact8 shared changes')
    else:
        manifest = verify(ROOT, args.published_root)
        print(f"PASS: {len(manifest['newFiles'])} NEW49 files; exact8 shared changes; 734 immutable dependencies; three NEW49 scopes")
