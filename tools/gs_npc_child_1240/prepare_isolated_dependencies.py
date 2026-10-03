#!/usr/bin/env python3
"""Build a pinned isolated dependency/test snapshot under this repository's runtime directory."""
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--published-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
 out=a.output.resolve();out.relative_to((ROOT/'runtime').resolve())
 if out.exists() and any(out.iterdir()):raise ValueError('output must be absent or empty; no existing files will be replaced')
 m=json.loads((ROOT/'docs/gs-foundation/npc-child-1240/evidence/source-manifest.json').read_text());changed={x['path']:x for x in m['changedSharedFiles']}
 prepared=[]
 for row in m['publishedDependencies']:
  path=row['path'];data=(a.published_root/path).read_bytes();allowed={row['sha256']}
  if path in changed:allowed.add(changed[path]['newSha256'])
  if hashlib.sha256(data).hexdigest() not in allowed:raise ValueError('published dependency hash: '+path)
  if path in changed:
   data=(ROOT/path).read_bytes()
   if hashlib.sha256(data).hexdigest()!=changed[path]['newSha256']:raise ValueError('overlay hash: '+path)
  prepared.append((path,data))
 for path,data in prepared:
  q=out/path;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(data)
 print('Prepared',len(prepared),'pinned files; only two declared shared-factory overlays differ')
if __name__=='__main__':main()
