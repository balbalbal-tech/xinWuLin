#!/usr/bin/env python3
"""Verify the sole exact factory insertion and both directions of its patch."""
import argparse
import difflib
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parents[2]
EVIDENCE = 'docs/gs-foundation/player-91130-owned/evidence'
SHARED = 'server/GS/AttributeConstruction/Recovered_FreshAttributeParts.cs'
BEFORE = '453f3f1c7d8e0e2ec3e0e5932ba13298e906f8965628263a8101ec5bd6e09503'
AFTER = 'c3f1203eb1dbbf64ef7bfeccea24e4cb5c2607c6869ce6df7cd3b113173bb580'
ANCHOR = b'    public static Recovered_FreshVectorHeader Recovered_ConstructAt988a88() => new(0x988a88);\n'
INSERTION = b'    public static Recovered_FreshVectorHeader Recovered_ConstructAt4f6aee() => new(0x4f6aee);\n'
RECORD = dict(path=SHARED, oldSha256=BEFORE, newSha256=AFTER,
    beforePath=EVIDENCE + '/before/' + SHARED, addedFactory='Recovered_ConstructAt4f6aee',
    addedSourceEntry=0x4f6aee, physicalAddedLines=1, physicalRemovedLines=0)


def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def safe_path(root, relative):
    root = Path(root).resolve()
    rel = Path(relative)
    if not isinstance(relative, str) or not relative or rel.is_absolute() or '..' in rel.parts or str(rel) != relative:
        raise ValueError('unsafe relative path ' + str(relative))
    result = root / rel
    result.resolve().relative_to(root)
    if any((root / Path(*rel.parts[:i])).is_symlink() for i in range(1, len(rel.parts) + 1)):
        raise ValueError('symlink path ' + relative)
    return result


def verify(root=ROOT):
    root = Path(root).resolve()
    metadata = json.loads(safe_path(root, EVIDENCE + '/shared-delta.json').read_text())
    if metadata != dict(schemaVersion=1, changedFiles=[RECORD], allOtherSharedBytesUnchanged=True):
        raise ValueError('exact one-file shared delta metadata required')
    before = safe_path(root, RECORD['beforePath']).read_bytes()
    after = safe_path(root, SHARED).read_bytes()
    if hashlib.sha256(before).hexdigest() != BEFORE or hashlib.sha256(after).hexdigest() != AFTER:
        raise ValueError('exact before/after SHA256 required')
    if before.count(ANCHOR) != 1 or INSERTION in before or after != before.replace(ANCHOR, ANCHOR + INSERTION, 1):
        raise ValueError('only the one physical 4f6aee factory line may be inserted after 988a88')
    expected = ''.join(difflib.unified_diff(before.decode().splitlines(True), after.decode().splitlines(True),
        fromfile='a/' + SHARED, tofile='b/' + SHARED)).encode()
    patch = safe_path(root, EVIDENCE + '/shared.patch')
    if patch.read_bytes() != expected:
        raise ValueError('patch does not exactly encode the authorized insertion')
    runtime = root / 'runtime/gs-foundation/player-91130-owned/delta-checks'
    runtime.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory(prefix='check-', dir=runtime) as temp:
        dest = Path(temp) / SHARED
        dest.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(safe_path(root, RECORD['beforePath']), dest)
        for reverse, digest in ((False, AFTER), (True, BEFORE)):
            result = subprocess.run(['patch', '-p1', '--batch', '--fuzz=0', *(['-R'] if reverse else []),
                '--input', str(patch)], cwd=temp, capture_output=True, timeout=30)
            if result.returncode or sha(dest) != digest:
                raise ValueError('exact forward/reverse patch failed: ' + result.stderr.decode(errors='replace'))
    return [RECORD.copy()]


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', type=Path, default=ROOT)
    args = parser.parse_args()
    verify(args.root)
    print('PASS: one exact factory line; immutable before/after bytes; exact forward/reverse patch')
