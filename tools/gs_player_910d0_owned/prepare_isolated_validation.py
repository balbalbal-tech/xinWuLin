#!/usr/bin/env python3
"""Copy exactly whitelisted source/evidence without build products or execution."""
import argparse
import shutil
from pathlib import Path
import check_whitelist as whitelist

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--output',required=True,type=Path);p.add_argument('--published-root',type=Path);a=p.parse_args()
    m=whitelist.verify(whitelist.ROOT,a.published_root);out=a.output.resolve();out.mkdir(parents=True,exist_ok=False)
    paths=[r['path'] for key in ('newFiles','dependencies') for r in m[key]]+[whitelist.MANIFEST]
    for rel in paths:
        dest=whitelist.safe_path(out,rel);dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(whitelist.ROOT/rel,dest)
    whitelist.verify(out,a.published_root,True);print(f'PASS: {len(paths)} exact source/evidence files; no bin/obj copied; no managed execution')

if __name__=='__main__':main()
