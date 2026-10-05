#!/usr/bin/env python3
"""Exact four owned scopes and eleven byte-pinned published dependencies."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parents[2]
EVIDENCE = 'docs/gs-foundation/player-92980-owned/evidence'
MANIFEST = EVIDENCE + '/delivery-whitelist.json'
BASELINE = EVIDENCE + '/dependency-pins.json'
BASELINE_SHA = '138ad0e1c7ec872c970390c5ff881f72fdc1afd935d318f59532270382eb326b'
BASELINE_BYTES = 1889
PUBLICATION = EVIDENCE + '/published-baseline.json'
PROOF = 'docs/gs-foundation/player-92980-contract/evidence/delivery-whitelist.json'
PROOF_SHA = '847f76e04220f754479c3c5393f2a42d02438afe2959fb954f65888cf777f440'
SCOPES = {'server/GS/PlayerChild92980', 'tests/GsFoundation.PlayerChild92980',
          'tools/gs_player_92980_owned', 'docs/gs-foundation/player-92980-owned'}
GENERATED = {'bin', 'obj'}


def require(ok, message):
    if not ok:
        raise ValueError(message)


def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def source_only(relative):
    require(isinstance(relative, str) and relative, 'nonempty relative source path required')
    path = Path(relative)
    require(not path.is_absolute() and path.as_posix() == relative and
            not any(x in {'..', '.', 'bin', 'obj', '__pycache__', '.git', 'runtime'} for x in path.parts),
            'unsafe/generated source path ' + relative)
    require(path.suffix.lower() not in {'.dll', '.exe', '.pdb', '.elf', '.so', '.a', '.o', '.pyc',
            '.zip', '.tar', '.gz', '.7z', '.bin', '.nupkg'}, 'binary/archive path ' + relative)


def safe_path(root, relative):
    source_only(relative)
    root, relative = Path(root).resolve(), Path(relative)
    require(not any((root / Path(*relative.parts[:i])).is_symlink()
                    for i in range(1, len(relative.parts) + 1)), 'symlink path ' + str(relative))
    result = root / relative
    result.resolve().relative_to(root)
    return result


def source_inventory(root=ROOT, scoped=True):
    """Ignore generated bin/obj trees, and the root runtime output tree only."""
    root = Path(root).resolve()
    found = set()
    starts = [safe_path(root, x) for x in sorted(SCOPES)] if scoped else [root]
    for start in starts:
        require(start.is_dir(), 'missing source scope ' + str(start))
        for directory, directories, files in os.walk(start, followlinks=False):
            directory = Path(directory)
            for name in list(directories):
                path = directory / name
                require(not path.is_symlink(), 'symlink directory ' + str(path))
                if name in GENERATED or (directory == root and name == 'runtime'):
                    directories.remove(name)
                else:
                    safe_path(root, path.relative_to(root).as_posix())
            for name in files:
                path = directory / name
                relative = path.relative_to(root).as_posix()
                require(safe_path(root, relative).is_file(), 'nonregular source ' + relative)
                found.add(relative)
    return found


def pin_inventory(root, paths):
    return {relative: dict(bytes=safe_path(root, relative).stat().st_size,
                           sha256=sha(safe_path(root, relative))) for relative in sorted(paths)}


def published_baseline(root=ROOT):
    """Record only the explicit parent-confirmed publication; never infer a commit."""
    receipt = json.loads(safe_path(root, PUBLICATION).read_text())
    require(set(receipt) == {'schemaVersion', 'publishedCommit', 'staticManifestSha256', 'source'},
            'exact parent-confirmed publication receipt schema')
    require(type(receipt['schemaVersion']) is int and receipt['schemaVersion'] == 1 and
            isinstance(receipt['publishedCommit'], str) and
            re.fullmatch(r'[0-9a-f]{40}', receipt['publishedCommit']) is not None and
            receipt['staticManifestSha256'] == PROOF_SHA and
            receipt['source'] == 'parent-confirmed main publication',
            'parent-confirmed commit and exact static manifest identity required')
    return receipt


def verify_dependencies(root=ROOT, published=None):
    published_baseline(root)
    pins = safe_path(root, BASELINE)
    require(pins.stat().st_size == BASELINE_BYTES and sha(pins) == BASELINE_SHA,
            'fixed eleven-dependency pin manifest identity')
    expected = json.loads(pins.read_text())
    require(len(expected) == 11, 'exact eleven published dependencies required')
    for relative, row in expected.items():
        require(set(row) == {'bytes', 'sha256'} and type(row['bytes']) is int and row['bytes'] >= 0 and
                isinstance(row['sha256'], str) and re.fullmatch(r'[0-9a-f]{64}', row['sha256']) is not None,
                'exact dependency pin row ' + relative)
        for candidate in (root,) if published is None else (root, published):
            path = safe_path(candidate, relative)
            require(path.is_file() and path.stat().st_size == row['bytes'] and sha(path) == row['sha256'],
                    'unchanged published dependency ' + relative)
    require(expected[PROOF]['sha256'] == PROOF_SHA, 'fixed published static proof identity')
    proof = json.loads(safe_path(root, PROOF).read_text())
    require(set(expected) == set(proof['files']) | {PROOF} and len(proof['files']) == 10,
            'exact accepted eleven-file static contract; no production dependencies')
    require(all(expected[path] == row for path, row in proof['files'].items()),
            'dependency rows match published static manifest')
    return [dict(path=path, **row) for path, row in sorted(expected.items())]


def verify(root=ROOT, published=None, standalone=False):
    root = Path(root).resolve()
    dependencies = verify_dependencies(root, published)
    manifest = json.loads(safe_path(root, MANIFEST).read_text())
    require(manifest['schemaVersion'] == 1 and manifest['scopedDirectories'] == sorted(SCOPES),
            'exact four new scoped directories required')
    require(manifest['changedFiles'] == [] and manifest['dependencies'] == dependencies,
            'zero shared changes and exact dependency inventory required')
    seen = set()
    for key in ('newFiles', 'dependencies'):
        rows = manifest[key]
        require(rows == sorted(rows, key=lambda row: row['path']), 'sorted file rows ' + key)
        for row in rows:
            require(set(row) == {'path', 'sha256', 'bytes'}, 'exact file row required')
            relative = row['path']
            require(relative not in seen and relative != MANIFEST, 'file row uniqueness ' + relative)
            seen.add(relative)
            path = safe_path(root, relative)
            require(path.is_file() and path.stat().st_size == row['bytes'] and sha(path) == row['sha256'],
                    'file bytes/hash ' + relative)
            if key == 'newFiles':
                require(any(relative.startswith(scope + '/') for scope in SCOPES), 'new file scope ' + relative)
    expected = {row['path'] for row in manifest['newFiles']} | {MANIFEST}
    actual = source_inventory(root)
    require(actual == expected, 'strict new source inventory differs: ' + repr(sorted(actual ^ expected)))
    if standalone:
        actual = source_inventory(root, scoped=False)
        require(actual == seen | {MANIFEST}, 'exact standalone source inventory differs: ' +
                repr(sorted(actual ^ (seen | {MANIFEST}))))
    return manifest


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', type=Path, default=ROOT)
    parser.add_argument('--published-root', required=True, type=Path)
    parser.add_argument('--standalone', action='store_true')
    parser.add_argument('--dependencies-only', action='store_true')
    args = parser.parse_args()
    if args.dependencies_only:
        verify_dependencies(args.root, args.published_root)
        print('PASS: exact11 unchanged published dependencies; zero shared changes')
    else:
        manifest = verify(args.root, args.published_root, args.standalone)
        print(f"PASS: {len(manifest['newFiles'])} new files; exact11 published dependencies; four scopes; zero shared changes")
