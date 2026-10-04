#!/usr/bin/env python3
import argparse,shutil,sys
from pathlib import Path
sys.dont_write_bytecode=True
import check_whitelist as c
ROOT=Path(__file__).resolve().parents[2]
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--published-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args();m=c.verify(ROOT,a.published_root);out=a.output.resolve();out.relative_to((ROOT/'runtime').resolve())
 if out.exists():raise ValueError('fresh source-only snapshot required')
 files={r['path'] for k in ['newFiles','changedFiles','dependencies'] for r in m[k]}|{c.MANIFEST}
 for rel in files:q=out/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/rel,q)
 c.verify(out,a.published_root);print(f'PASS: {len(files)} exact whitelist-only files; no previous bin/obj outputs')
