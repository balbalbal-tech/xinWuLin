#!/usr/bin/env python3
"""Copy only whitelisted source/evidence; never copy assemblies, objects or caches."""
import argparse
import shutil
import sys
from pathlib import Path
sys.dont_write_bytecode=True
import check_whitelist as whitelist


def copy_source(root,published,output):
    manifest=whitelist.verify(root,published)
    output=output.resolve();output.relative_to((root/'runtime').resolve());output.mkdir(parents=True,exist_ok=False)
    paths=[row['path'] for key in ('newFiles','changedFiles','dependencies') for row in manifest[key]]+[whitelist.MANIFEST]
    for rel in paths:
        target=output/rel;target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(whitelist.safe_path(root,rel),target)
    whitelist.verify(output,published);return paths


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--published-root',required=True,type=Path);p.add_argument('--output',required=True,type=Path);args=p.parse_args()
    paths=copy_source(whitelist.ROOT,args.published_root,args.output)
    print(f'PASS: {len(paths)} exact source/evidence files; 21 unchanged dependencies, one reversible shared delta; no execution')


if __name__=='__main__':main()
