#!/usr/bin/env python3
"""Read-only adapter for the exact archived SceneInventory/33-test source.

Supply an existing pinned audit workspace. No download, game, runtime/export,
asset execution, or input write is performed. Reports are printed to stdout.
"""
from __future__ import annotations
import argparse
import hashlib
import importlib.util
import json
from pathlib import Path, PurePosixPath
import sys
import unittest

ROOT = Path(__file__).resolve().parent
REFERENCE = ROOT / 'reference-workspace/jx2res-map-dependencies-20261026'


def read_checked(root, row):
    relative = PurePosixPath(row['path'])
    if relative.is_absolute() or '..' in relative.parts or '\\' in row['path']:
        raise ValueError('unsafe prerequisite path')
    path = root.joinpath(*relative.parts)
    if path.is_symlink() or not path.is_file():
        raise ValueError('missing or symlink prerequisite: ' + row['path'])
    for parent in path.parents:
        if parent == root:
            break
        if parent.is_symlink():
            raise ValueError('symlink prerequisite parent')
    if path.stat().st_size != row['bytes']:
        raise ValueError('prerequisite byte count mismatch: ' + row['path'])
    raw = path.read_bytes()
    blob = hashlib.sha1(b'blob ' + str(len(raw)).encode() + b'\0' + raw).hexdigest()
    if hashlib.sha256(raw).hexdigest() != row['sha256'] or blob != row['gitBlob']:
        raise ValueError('prerequisite hash mismatch: ' + row['path'])


def verify_inputs(workspace):
    manifest = json.loads((ROOT / 'external-input-manifest.json').read_text())
    for row in manifest['files']:
        read_checked(workspace, row)
    for row in manifest['archivedSources']:
        read_checked(ROOT, row)
    return {'status': 'PASS', 'externalFiles': len(manifest['files']),
            'archivedFiles': len(manifest['archivedSources']), 'writes': 0}


def load_module(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    module = importlib.util.module_from_spec(spec)
    sys.modules[name] = module
    spec.loader.exec_module(module)
    return module


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--audit-workspace', type=Path, required=True,
                        help='existing root containing exact external audit inputs')
    parser.add_argument('command', choices=['verify-inputs', 'build', 'validate', 'test'])
    parser.add_argument('--inventory', type=Path,
                        help='existing JSON for validate; defaults to archived audit snapshot')
    args = parser.parse_args(argv)
    try:
        if args.inventory is not None and args.command != 'validate':
            raise ValueError('--inventory is only valid with validate')
        if args.audit_workspace.is_symlink() or not args.audit_workspace.is_dir():
            raise ValueError('audit workspace must be an existing non-symlink directory')
        workspace = args.audit_workspace.absolute()
        verified = verify_inputs(workspace)
        if args.command == 'verify-inputs':
            result = verified
        else:
            sys.dont_write_bytecode = True
            si = load_module('scene_inventory', REFERENCE / 'scene_inventory.py')
            # Only relocates the read-only source root. Immutable source pins,
            # exact validator and caller-supplied-expected rejection are unchanged.
            si.BASE = workspace
            if args.command == 'test':
                tests = load_module('archived_scene_inventory_tests', REFERENCE / 'test_scene_inventory.py')
                suite = unittest.defaultTestLoader.loadTestsFromModule(tests)
                outcome = unittest.TextTestRunner(verbosity=2).run(suite)
                return 0 if outcome.wasSuccessful() else 1
            if args.command == 'build':
                result = si.build_inventory()
            else:
                path = args.inventory or REFERENCE / 'scene-inventory.v1.json'
                result = si.validate_inventory(si.parse_json(si.read_bytes(path, 4*1024*1024)))
        print(json.dumps(result, ensure_ascii=False, indent=2, allow_nan=False))
        return 0
    except (ValueError, OSError) as error:
        print(json.dumps({'status': 'FAIL', 'reason': str(error)}, ensure_ascii=False), file=sys.stderr)
        return 2


if __name__ == '__main__':
    sys.exit(main())
