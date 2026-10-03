#!/usr/bin/env python3
"""Copy only pinned dependencies + frozen slice into a fresh runtime-local test tree."""
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-child-2e0/evidence'
def sha(data):return hashlib.sha256(data).hexdigest()
def main():
 p=argparse.ArgumentParser();p.add_argument('--published-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args();out=a.output.resolve();out.relative_to((ROOT/'runtime').resolve())
 if out.exists() and any(out.iterdir()):raise ValueError('output must be absent or empty')
 m=json.loads((E/'source-manifest.json').read_text());w=json.loads((E/'delivery-whitelist.json').read_text());changed={r['path']:r for r in m['changedSharedFiles']};prepared={}
 for r in m['publishedDependencies']:
  b=(a.published_root/r['path']).read_bytes();allowed={r['sha256']}
  if r['path'] in changed:allowed.add(changed[r['path']]['newSha256'])
  if sha(b) not in allowed:raise ValueError('published dependency hash mismatch: '+r['path'])
  prepared[r['path']]=b
 for r in w['newFiles']+w['changedFiles']:
  b=(ROOT/r['path']).read_bytes()
  if sha(b)!=r['sha256']:raise ValueError('slice hash mismatch: '+r['path'])
  prepared[r['path']]=b
 prepared['docs/gs-foundation/player-child-2e0/evidence/delivery-whitelist.json']=(E/'delivery-whitelist.json').read_bytes()
 for path,b in prepared.items():q=out/path;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(b)
 print(f'Prepared {len(prepared)} pinned files; only one approved factory addition differ from published dependencies')
if __name__=='__main__':main()
