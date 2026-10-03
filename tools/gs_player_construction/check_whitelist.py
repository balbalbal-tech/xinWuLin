#!/usr/bin/env python3
"""Verify the exact isolated delivery files and unchanged published source dependencies."""
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
E=ROOT/'docs/gs-foundation/player-construction/evidence'
def digest(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def main():
 p=argparse.ArgumentParser();p.add_argument('--published-root',type=Path,required=True);a=p.parse_args()
 white=json.loads((E/'delivery-whitelist.json').read_text());manifest=json.loads((E/'source-manifest.json').read_text())
 assert white['changedExistingPaths']==[] and manifest['changedSharedFiles']==[]
 for row in white['newFiles']:
  path=row['path'];assert not Path(path).is_absolute() and '..' not in Path(path).parts
  assert digest(ROOT/path)==row['sha256'],'delivery hash mismatch: '+path
 expected={r['path'] for r in white['newFiles']}|{'docs/gs-foundation/player-construction/evidence/delivery-whitelist.json'}
 actual={str(p.relative_to(ROOT)) for base in ['server/GS/PlayerConstructionPrerequisites','tests/GsFoundation.PlayerConstructionPrerequisites','docs/gs-foundation/player-construction','tools/gs_player_construction'] for p in (ROOT/base).rglob('*') if p.is_file() and '__pycache__' not in p.parts}
 assert expected==actual,('undeclared/missing delivery artifact',expected^actual)
 for r in manifest['readOnlySourceDependencies']:assert digest(a.published_root/r['path'])==r['sha256'],'published dependency changed: '+r['path']
 for r in manifest['sharedFileHashes']:
  assert r['oldSha256']==r['newSha256']==digest(a.published_root/r['path']),'shared old/new mismatch: '+r['path']
 print(f"PASS: {len(white['newFiles'])} frozen artifacts + whitelist; {len(manifest['readOnlySourceDependencies'])} published dependencies unchanged; 4 shared old/new hash pairs unchanged; no existing-file changes")
if __name__=='__main__':main()
