#!/usr/bin/env python3
import argparse,importlib.util,shutil,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('delivery',Path(__file__).with_name('check_whitelist.py'));c=importlib.util.module_from_spec(spec);spec.loader.exec_module(c)
p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();m=c.verify(ROOT,a.published_root);dest=a.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
if dest.exists():raise ValueError('fresh output required; no deletion')
for group,source in [(m['newFiles'],ROOT),(m['dependencies'],a.published_root),(m['changedFiles'],ROOT),([{'path':c.MANIFEST}],ROOT)]:
 for row in group:
  target=dest/row['path'];target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(source/row['path'],target)
c.verify(dest,a.published_root);print('PASS: fresh whitelist-only snapshot:',len(m['newFiles'])+len(m['dependencies'])+len(m['changedFiles'])+1,'files')
