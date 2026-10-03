#!/usr/bin/env python3
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-child-268/evidence'
def main():
 p=argparse.ArgumentParser();p.add_argument('--published-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args();out=a.output.resolve();out.relative_to((ROOT/'runtime').resolve())
 if out.exists() and any(out.iterdir()):raise ValueError('output must be absent or empty')
 m=json.loads((E/'source-manifest.json').read_text());w=json.loads((E/'delivery-whitelist.json').read_text());assert m['changedSharedFiles']==[] and w['changedFiles']==[];prepared={}
 for root,rows in [(a.published_root,m['publishedDependencies']),(ROOT,w['newFiles'])]:
  for r in rows:
   b=(root/r['path']).read_bytes()
   if hashlib.sha256(b).hexdigest()!=r['sha256']:raise ValueError('pinned input mismatch: '+r['path'])
   prepared[r['path']]=b
 prepared['docs/gs-foundation/player-child-268/evidence/delivery-whitelist.json']=(E/'delivery-whitelist.json').read_bytes()
 for path,b in prepared.items():q=out/path;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(b)
 print(f'Prepared {len(prepared)} pinned files; no shared overlays')
if __name__=='__main__':main()
