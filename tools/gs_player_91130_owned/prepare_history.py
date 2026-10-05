#!/usr/bin/env python3
"""Restore only the 16 exact Attribute regression baseline files; never execute."""
import argparse
from pathlib import Path
import shutil
import check_shared_delta as delta
import check_whitelist as whitelist


def expected_files(root):
    baseline = whitelist.baseline(root)
    dependencies = {x['path']: x['sha256'] for x in baseline['unchangedDependencies']}
    dependencies[delta.SHARED] = delta.BEFORE
    return {relative: dependencies[relative] for relative in baseline['beforeRegressionFiles']}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--published-root', required=True, type=Path)
    parser.add_argument('--proof-root', type=Path)
    parser.add_argument('--output', required=True, type=Path)
    args = parser.parse_args()
    root = whitelist.ROOT
    whitelist.verify_dependencies(root, args.published_root, args.proof_root)
    delta.verify(root)
    destination = args.output.resolve()
    destination.relative_to((root / 'runtime').resolve())
    destination.mkdir(parents=True, exist_ok=False)
    files = expected_files(root)
    for relative, digest in files.items():
        whitelist.source_only(relative)
        source = delta.RECORD['beforePath'] if relative == delta.SHARED else relative
        target = delta.safe_path(destination, relative)
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(delta.safe_path(root, source), target)
        if delta.sha(target) != digest:
            raise ValueError('exact restored baseline byte ' + relative)
    if len(files) != 16:
        raise ValueError('exact16 regression files')
    print('PASS: exactly16 baseline Attribute files; sole shared header restored; source only; no historical matrix')


if __name__ == '__main__':
    main()
