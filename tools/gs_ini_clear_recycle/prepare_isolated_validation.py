#!/usr/bin/env python3
import argparse,shutil,sys
from pathlib import Path
sys.dont_write_bytecode=True
import check_whitelist as c
ROOT=Path(__file__).resolve().parents[2]
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();m=c.verify(ROOT,a.published_root);dest=a.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh source-only snapshot required')
 paths={r['path'] for r in m['newFiles']+m['changedFiles']+m['dependencies']}|{c.MANIFEST}
 for rel in sorted(paths):
  src=ROOT/rel if (ROOT/rel).exists() else a.published_root/rel;q=dest/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,q)
 c.verify(dest,a.published_root);print(f'PASS:{len(paths)} files in fresh source-only snapshot; no prior binaries or obj directories copied')
