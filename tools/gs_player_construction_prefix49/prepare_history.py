#!/usr/bin/env python3
"""Restore exactly742 accepted baseline files; no build, native execution or historical matrix."""
import argparse
from pathlib import Path
import shutil
import check_whitelist as whitelist
import check_shared_delta as delta


def restore(root, destination, published):
    root, destination = Path(root), Path(destination).resolve()
    destination.relative_to((root / 'runtime').resolve())
    rows = whitelist.verify_dependencies(root, published)
    delta.verify(root)
    _, _, expected = whitelist.baseline(root)
    destination.mkdir(parents=True, exist_ok=False)
    for relative, digest in expected.items():
        whitelist.source_only(relative)
        source = delta.EVIDENCE + '/before/' + relative if relative in delta.BEFORE else relative
        target = delta.safe_path(destination, relative)
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(delta.safe_path(root, source), target)
        delta.require(delta.sha(target) == digest, 'exact baseline copy ' + relative)
    delta.require(len(expected) == 742, 'exact742 accepted baseline files')
    return expected


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--published-root', required=True, type=Path)
    parser.add_argument('--output', required=True, type=Path)
    args = parser.parse_args()
    restore(whitelist.ROOT, args.output, args.published_root)
    print('PASS: 742 exact baseline files restored; all8 before bytes; old33/34/37/40/43/46 original tests; no build/cache copied')
