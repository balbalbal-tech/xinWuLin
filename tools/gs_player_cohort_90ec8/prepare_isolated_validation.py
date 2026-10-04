#!/usr/bin/env python3
"""Copy only verified source/evidence into a new validation directory; no execution."""
import argparse
import shutil
import sys
from pathlib import Path

sys.dont_write_bytecode = True
import check_whitelist as whitelist


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--published-root", required=True, type=Path)
    p.add_argument("--output", required=True, type=Path)
    args = p.parse_args()
    manifest = whitelist.verify(whitelist.ROOT, args.published_root)
    output = args.output.resolve()
    output.relative_to((whitelist.ROOT / "runtime").resolve())
    output.mkdir(parents=True, exist_ok=False)
    paths = [item["path"] for key in ("newFiles", "dependencies") for item in manifest[key]] + [whitelist.MANIFEST]
    for rel in paths:
        destination = output / rel
        destination.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(whitelist.ROOT / rel, destination)
    whitelist.verify(output, args.published_root)
    print(f"PASS: {len(paths)} exact source/evidence files copied; zero shared changes; no binaries, objects or caches")


if __name__ == "__main__":
    main()
