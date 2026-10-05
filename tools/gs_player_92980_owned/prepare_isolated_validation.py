#!/usr/bin/env python3
"""Copy only the frozen source/evidence whitelist into a fresh standalone tree."""
import argparse
from pathlib import Path
import shutil
import check_whitelist as whitelist


def copy_verified(root, destination, published):
    root, destination = Path(root).resolve(), Path(destination).resolve()
    manifest = whitelist.verify(root, published)
    destination.mkdir(parents=True, exist_ok=False)
    paths = [row['path'] for key in ('newFiles', 'dependencies') for row in manifest[key]] + [whitelist.MANIFEST]
    for relative in sorted(paths):
        source = whitelist.safe_path(root, relative)
        target = whitelist.safe_path(destination, relative)
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(source, target)
        whitelist.require(whitelist.sha(target) == whitelist.sha(source), 'copy mismatch ' + relative)
    whitelist.verify(destination, published, standalone=True)
    return sorted(paths)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--published-root', required=True, type=Path)
    parser.add_argument('--output', required=True, type=Path)
    args = parser.parse_args()
    destination = args.output.resolve()
    destination.relative_to((whitelist.ROOT / 'runtime').resolve())
    paths = copy_verified(whitelist.ROOT, destination, args.published_root)
    print(f'PASS: {len(paths)} exact source/evidence files copied; no generated files; no managed execution')
