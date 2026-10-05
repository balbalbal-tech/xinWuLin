#!/usr/bin/env python3
"""Exact four new scopes, zero shared changes, and fourteen published dependencies."""
import argparse
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
EVIDENCE = 'docs/gs-foundation/player-91158-owned/evidence'
MANIFEST = EVIDENCE + '/delivery-whitelist.json'
BASELINE = EVIDENCE + '/dependency-baseline.json'
PROOF = 'docs/gs-foundation/player-91158-contract/evidence/delivery-whitelist.json'
PROOF_SHA = '85bacbabb173b6398bc0394ffded89c3f5c07fbe5f1ecf70a7bb129e904062c7'
PUBLISHED_COMMIT = '39fac106be95d86bd811ca54e974a2f96a28ef25'
SCOPES = {'server/GS/PlayerChild91158', 'tests/GsFoundation.PlayerChild91158',
          'tools/gs_player_91158_owned', 'docs/gs-foundation/player-91158-owned'}
ACTOR = {
    'server/GS/ActorSubobjects/GsFoundation.ActorSubobjects.csproj': '82c53cafe721a7a6333adab3ee7360f8b4cc59314ddd42ff0800b2c5b1460f05',
    'server/GS/ActorSubobjects/Recovered_NpcIndexSetupFragment.cs': '58ce159ca3270a1f50235b78dff24ba838c9b4b96bda0fd4307f2e21cd2d8800',
    'server/GS/ActorSubobjects/Recovered_OwnerSubobject.cs': '0cfabec20671e41b94ac290f1d3c9e999f84975d0cce0f12de242d6a6e013a07'}


def require(ok, message):
    if not ok:
        raise ValueError(message)


def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def source_only(relative):
    require(isinstance(relative, str) and relative, 'nonempty relative source path required')
    path = Path(relative)
    require(path.parts and not path.is_absolute() and str(path) == relative and
            not any(x in {'..', '.', 'bin', 'obj', '__pycache__', '.git', 'runtime'} for x in path.parts),
            'unsafe/generated path ' + relative)
    require(path.suffix.lower() not in {'.dll', '.exe', '.pdb', '.elf', '.so', '.a', '.o', '.pyc',
            '.zip', '.tar', '.gz', '.7z', '.bin', '.nupkg'}, 'binary/archive path ' + relative)


def safe_path(root, relative):
    source_only(relative)
    root, path = Path(root).resolve(), Path(relative)
    require(not any((root / Path(*path.parts[:i])).is_symlink() for i in range(1, len(path.parts) + 1)),
            'symlink path ' + relative)
    result = root / path
    result.resolve().relative_to(root)
    return result


def dependencies(root=ROOT):
    proof_path = safe_path(root, PROOF)
    require(sha(proof_path) == PROOF_SHA, 'frozen eleven-file contract manifest identity')
    proof = json.loads(proof_path.read_text())
    require(len(proof['newFiles']) == 7 and len(proof['unchangedDependencies']) == 3,
            'frozen contract inventory requires seven new and three dependency files')
    result = {PROOF: PROOF_SHA, **ACTOR}
    for row in proof['newFiles'] + proof['unchangedDependencies']:
        require(row['path'] not in result, 'duplicate frozen dependency')
        path = safe_path(root, row['path'])
        require(path.is_file() and sha(path) == row['sha256'] and path.stat().st_size == row['bytes'],
                'frozen contract bytes ' + row['path'])
        result[row['path']] = row['sha256']
    require(len(result) == 14, 'exact fourteen immutable dependencies')
    return [dict(path=path, sha256=digest) for path, digest in sorted(result.items())]


def verify_dependencies(root=ROOT, published=None):
    expected = dependencies(root)
    baseline = json.loads(safe_path(root, BASELINE).read_text())
    require(baseline == dict(schemaVersion=1, authority='PUBLISHED_EXACT_DEPENDENCIES',
            publishedStaticCommit=PUBLISHED_COMMIT, staticManifest=PROOF,
            staticManifestSha256=PROOF_SHA, unchangedDependencies=expected, sharedFilesChanged=0),
            'exact dependency baseline and zero shared changes required')
    for row in expected:
        require(sha(safe_path(root, row['path'])) == row['sha256'], 'candidate dependency ' + row['path'])
        if published is not None:
            path = safe_path(published, row['path'])
            require(path.is_file() and sha(path) == row['sha256'], 'published dependency ' + row['path'])
    return expected


def verify(root=ROOT, published=None, standalone=False):
    root = Path(root).resolve()
    expected_dependencies = verify_dependencies(root, published)
    manifest = json.loads(safe_path(root, MANIFEST).read_text())
    require(manifest['schemaVersion'] == 1 and manifest['scopedDirectories'] == sorted(SCOPES),
            'exact four new scoped directories required')
    require(manifest['changedFiles'] == [] and manifest['dependencies'] == expected_dependencies,
            'zero shared changes and exact dependency inventory required')
    seen = set()
    for key in ('newFiles', 'dependencies'):
        for row in manifest[key]:
            relative = row['path']
            require(set(row) in ({'path', 'sha256'}, {'path', 'sha256', 'bytes'}) and
                    relative not in seen and relative != MANIFEST, 'file row/uniqueness ' + relative)
            seen.add(relative)
            path = safe_path(root, relative)
            require(path.is_file() and sha(path) == row['sha256'], 'file hash ' + relative)
            require('bytes' not in row or path.stat().st_size == row['bytes'], 'file size ' + relative)
            if key == 'newFiles':
                require(any(relative.startswith(scope + '/') for scope in SCOPES), 'new file scope ' + relative)
    expected = {path for path in seen | {MANIFEST} if any(path.startswith(scope + '/') for scope in SCOPES)}
    actual = set()
    for scope in SCOPES:
        directory = safe_path(root, scope)
        require(directory.is_dir(), 'missing scope ' + scope)
        for path in directory.rglob('*'):
            relative = path.relative_to(root).as_posix()
            safe_path(root, relative)
            if path.is_file():
                actual.add(relative)
    require(actual == expected, 'strict new scoped inventory differs: ' + repr(sorted(actual ^ expected)))
    if standalone:
        actual = set()
        for path in root.rglob('*'):
            relative = path.relative_to(root).as_posix()
            safe_path(root, relative)
            if path.is_file():
                actual.add(relative)
        require(actual == seen | {MANIFEST}, 'exact standalone source-only snapshot required')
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
        print('PASS: exact14 unchanged published dependencies; zero shared changes')
    else:
        manifest = verify(args.root, args.published_root, args.standalone)
        print(f"PASS: {len(manifest['newFiles'])} new files; exact14 published dependencies; four new scopes; zero shared changes")
