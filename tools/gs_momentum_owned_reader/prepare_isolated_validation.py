#!/usr/bin/env python3
import argparse,shutil,sys
from pathlib import Path
sys.dont_write_bytecode=True
import check_whitelist as c
ROOT=Path(__file__).resolve().parents[2]
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();m=c.verify(ROOT,a.published_root);dest=a.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh source-only destination required')
 paths={r['path'] for k in ['newFiles','changedFiles','dependencies'] for r in m[k]}|{c.MANIFEST}
 for rel in paths:q=dest/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/rel,q)
 c.verify(dest,a.published_root);print(f'PASS:{len(paths)} source-only files; no previous bin/obj outputs copied')
