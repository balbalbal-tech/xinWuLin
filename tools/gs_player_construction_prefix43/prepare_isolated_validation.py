#!/usr/bin/env python3
"""Materialize precisely the whitelist for fresh source-only validation; never build or run."""
import argparse
from pathlib import Path
import shutil
import check_whitelist as whitelist
import check_shared_delta as delta


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--published-root', required=True, type=Path)
    p.add_argument('--output', required=True, type=Path)
    a = p.parse_args()
    m = whitelist.verify(whitelist.ROOT, a.published_root)
    destination = a.output.resolve()
    destination.mkdir(parents=True, exist_ok=False)
    paths = [x['path'] for key in ('newFiles', 'changedFiles', 'dependencies') for x in m[key]] + [whitelist.MANIFEST]
    for relative in paths:
        whitelist.source_only(relative)
        target = delta.safe_path(destination, relative)
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(delta.safe_path(whitelist.ROOT, relative), target)
    whitelist.verify(destination, a.published_root)
    print('PASS:', len(paths), 'exact source/evidence files; no binaries/objects/cache copied; managed execution remains pending')

if __name__ == '__main__':
    main()
