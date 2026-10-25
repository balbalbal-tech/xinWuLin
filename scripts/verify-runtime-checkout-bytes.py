#!/usr/bin/env python3
"""Read-only raw-blob/worktree verifier; no checkout, config changes or normalization."""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess
import sys


def git(root, *args, data=None):
    return subprocess.run(['git', '-C', str(root), *args], input=data,
                          stdout=subprocess.PIPE, stderr=subprocess.PIPE, check=True).stdout


def scoped(path):
    return ((path.startswith('server-business/Online/') and '/Resources/' in path)
            or path.startswith(('shared/Resources/', 'config/')))


def verify(root, ref='HEAD'):
    # A committed tree is the reference; staged edits are deliberately not accepted as truth.
    tree = git(root, 'ls-tree', '-r', '-z', ref).split(b'\0')
    entries = []
    for row in tree:
        if not row:
            continue
        meta, name = row.split(b'\t', 1)
        mode, kind, oid = meta.split()
        path = name.decode('utf-8')
        if scoped(path):
            entries.append((path, mode, kind, oid))
    failures = []
    if not entries:
        failures.append({'reason': 'no_scoped_tracked_resources'})
    names = b'\0'.join(p.encode('utf-8') for p, *_ in entries) + b'\0'
    attrs = git(root, 'check-attr', '-z', '--stdin', 'text', data=names).split(b'\0') if entries else []
    values = {attrs[i].decode('utf-8'): attrs[i+2].decode('utf-8')
              for i in range(0, len(attrs)-1, 3)}
    for path, mode, kind, oid in entries:
        if kind != b'blob' or mode not in (b'100644', b'100755'):
            failures.append({'path': path, 'reason': 'not_regular_blob'})
            continue
        expected = git(root, 'cat-file', 'blob', oid.decode('ascii'))
        target = root / path
        if target.is_symlink() or not target.is_file():
            failures.append({'path': path, 'reason': 'missing_or_symlink'})
            continue
        actual = target.read_bytes()
        if actual != expected:
            failures.append({'path': path, 'reason': 'worktree_bytes_differ',
                             'expectedSha256': hashlib.sha256(expected).hexdigest(),
                             'actualSha256': hashlib.sha256(actual).hexdigest()})
        if values.get(path) != 'unset':
            failures.append({'path': path, 'reason': 'text_attribute_not_unset',
                             'text': values.get(path)})
    return {'reference': ref, 'checked': len(entries), 'failures': failures,
            'passed': not failures}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', type=Path, default=Path(__file__).resolve().parents[1])
    parser.add_argument('--ref', default='HEAD', help='trusted committed tree, default HEAD')
    args = parser.parse_args()
    try:
        result = verify(args.root.resolve(), args.ref)
    except (OSError, subprocess.CalledProcessError, ValueError) as error:
        print(json.dumps({'passed': False, 'error': str(error)}))
        return 2
    print(json.dumps(result, indent=2))
    return 0 if result['passed'] else 1


if __name__ == '__main__':
    sys.exit(main())
