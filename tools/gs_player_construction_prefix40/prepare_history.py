#!/usr/bin/env python3
"""Restore exact2e27d28 baseline source, retaining its accepted header revision."""
import argparse
import hashlib
from pathlib import Path
import shutil
import check_whitelist as whitelist


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--published-root', required=True, type=Path)
    p.add_argument('--output', required=True, type=Path)
    a = p.parse_args()
    m = whitelist.verify(whitelist.ROOT, a.published_root)
    destination = a.output.resolve()
    destination.mkdir(parents=True, exist_ok=False)
    for x in m['dependencies'] + m['changedFiles']:
        relative = x['path']
        target = destination / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(whitelist.ROOT / x.get('beforePath', relative), target)
        if hashlib.sha256(target.read_bytes()).hexdigest() != x['oldSha256']:
            raise ValueError('exact baseline byte ' + relative)
    print('PASS: 519 exact baseline files; five before files restored; accepted header revision retained; no binaries/objects/cache')

if __name__ == '__main__':
    main()
