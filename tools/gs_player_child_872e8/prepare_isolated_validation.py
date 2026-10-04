#!/usr/bin/env python3
import argparse,json,shutil
from pathlib import Path
import check_whitelist as w
p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();m=w.verify(w.ROOT,a.published_root);dest=a.output.resolve();dest.mkdir(parents=True,exist_ok=False)
paths=[r['path'] for k in ['newFiles','dependencies'] for r in m[k]]+[w.MANIFEST]
for rel in paths:
 target=dest/rel;target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(w.ROOT/rel,target)
w.verify(dest,a.published_root);print(f'PASS: {len(paths)} exact source/evidence files; no bin/obj/cache copied')
