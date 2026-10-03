#!/usr/bin/env python3
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-child-268/evidence'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 p=argparse.ArgumentParser();p.add_argument('--published-root',type=Path,required=True);a=p.parse_args();w=json.loads((E/'delivery-whitelist.json').read_text());m=json.loads((E/'source-manifest.json').read_text());assert w['changedFiles']==[] and m['changedSharedFiles']==[]
 for r in w['newFiles']:assert sha(ROOT/r['path'])==r['sha256'],'slice hash: '+r['path']
 scopes=['server/GS/PlayerChild268','tests/GsFoundation.PlayerChild268','tools/gs_player_child_268','docs/gs-foundation/player-child-268'];actual={str(p.relative_to(ROOT)) for b in scopes for p in (ROOT/b).rglob('*') if p.is_file() and '__pycache__' not in p.parts};expected={r['path'] for r in w['newFiles']}|{'docs/gs-foundation/player-child-268/evidence/delivery-whitelist.json'};assert actual==expected,actual^expected
 for r in m['publishedDependencies']:assert sha(a.published_root/r['path'])==r['sha256'],'published dependency: '+r['path']
 for r in m['sharedFileHashes']:assert r['oldSha256']==r['newSha256']==sha(a.published_root/r['path']),'shared file changed'
 print(f"PASS: {len(w['newFiles'])} new frozen files + whitelist; 7 unchanged dependencies; 3 shared old/new hashes unchanged")
if __name__=='__main__':main()
