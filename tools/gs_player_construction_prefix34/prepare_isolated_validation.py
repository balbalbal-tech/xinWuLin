#!/usr/bin/env python3
import argparse,shutil
from pathlib import Path
import check_whitelist as w
p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();m=w.verify(w.ROOT,a.published_root);d=a.output.resolve();d.mkdir(parents=True,exist_ok=False)
paths=[x['path'] for key in ['newFiles','changedFiles','dependencies'] for x in m[key]]+[w.MANIFEST]
for rel in paths:
 p=d/rel;p.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(w.ROOT/rel,p)
w.verify(d,a.published_root);print('PASS:',len(paths),'exact source/evidence files; no binaries/objects/cache copied')
