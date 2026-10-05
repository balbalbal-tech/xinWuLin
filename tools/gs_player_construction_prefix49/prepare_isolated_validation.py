#!/usr/bin/env python3
"""Copy exactly the source-only whitelist into a fresh candidate/runtime destination."""
import argparse
from pathlib import Path
import shutil
import check_whitelist as whitelist
import check_shared_delta as delta


def copy_verified(root, destination, published):
    root, destination = Path(root).resolve(), Path(destination).resolve()
    destination.relative_to((root / 'runtime').resolve())
    manifest = whitelist.verify(root, published)
    destination.mkdir(parents=True, exist_ok=False)
    paths = [row['path'] for category in ('newFiles', 'changedFiles', 'dependencies') for row in manifest[category]] + [whitelist.MANIFEST]
    for relative in paths:
        whitelist.source_only(relative)
        target = delta.safe_path(destination, relative)
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(delta.safe_path(root, relative), target)
        delta.require(delta.sha(target) == delta.sha(delta.safe_path(root, relative)), 'copy bytes ' + relative)
    whitelist.verify(destination, published)
    return paths


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--published-root', required=True, type=Path)
    parser.add_argument('--output', required=True, type=Path)
    args = parser.parse_args()
    paths = copy_verified(whitelist.ROOT, args.output, args.published_root)
    print(f'PASS: {len(paths)} exact source/evidence files; no binaries/cache; managed validation remains pending')
