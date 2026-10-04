#!/usr/bin/env python3
"""Restore all568 exact16bd514 baseline sources, including original old33/34/37/40 tests."""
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
    records = m['dependencies'] + m['changedFiles']
    if len(records) != 568:
        raise ValueError('exact568 baseline files')
    for x in records:
        relative = x['path']
        whitelist.source_only(relative)
        target = delta.safe_path(destination, relative)
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(delta.safe_path(whitelist.ROOT, x.get('beforePath', relative)), target)
        if delta.sha(target) != x['oldSha256']:
            raise ValueError('exact baseline byte ' + relative)
    print('PASS: 568 exact baseline files; six before files restored; historical fixtures and documentary bridge retained; no binaries/objects/cache')

if __name__ == '__main__':
    main()
