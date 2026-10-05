#!/usr/bin/env python3
"""Copy precisely verified whitelist source/evidence into a fresh isolated tree."""
import argparse
from pathlib import Path
import shutil
import check_shared_delta as delta
import check_whitelist as whitelist


def copy_verified(root, destination, published, proof_root=None):
    root, destination = Path(root).resolve(), Path(destination).resolve()
    manifest = whitelist.verify(root, published, proof_root)
    destination.mkdir(parents=True, exist_ok=False)
    paths = [x['path'] for key in ('newFiles', 'changedFiles', 'dependencies') for x in manifest[key]] + [whitelist.MANIFEST]
    for relative in paths:
        whitelist.source_only(relative)
        source = delta.safe_path(root, relative)
        target = delta.safe_path(destination, relative)
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(source, target)
        if delta.sha(target) != delta.sha(source):
            raise ValueError('copy byte mismatch ' + relative)
    whitelist.verify(destination, published, proof_root)
    return paths


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--published-root', required=True, type=Path)
    parser.add_argument('--proof-root', type=Path)
    parser.add_argument('--output', required=True, type=Path)
    args = parser.parse_args()
    destination = args.output.resolve()
    destination.relative_to((whitelist.ROOT / 'runtime').resolve())
    paths = copy_verified(whitelist.ROOT, destination, args.published_root, args.proof_root)
    print(f'PASS: {len(paths)} exact source/evidence files copied and hash checked; no runtime/bin/obj copied; no managed execution')


if __name__ == '__main__':
    main()
