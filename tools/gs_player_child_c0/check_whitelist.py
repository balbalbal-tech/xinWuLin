#!/usr/bin/env python3
"""Verify frozen slice and exact original/shared-factory dependency hashes."""
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-child-c0/evidence'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 p=argparse.ArgumentParser();p.add_argument('--published-root',type=Path,required=True);a=p.parse_args();w=json.loads((E/'delivery-whitelist.json').read_text());m=json.loads((E/'source-manifest.json').read_text());changed={r['path']:r for r in m['changedSharedFiles']}
 assert len(changed)==1
 for r in w['newFiles']+w['changedFiles']:assert sha(ROOT/r['path'])==r['sha256'],'slice hash: '+r['path']
 scopes=['server/GS/PlayerChildC0','tests/GsFoundation.PlayerChildC0','tools/gs_player_child_c0','docs/gs-foundation/player-child-c0']
 actual={str(p.relative_to(ROOT)) for b in scopes for p in (ROOT/b).rglob('*') if p.is_file() and '__pycache__' not in p.parts}
 expected={r['path'] for r in w['newFiles']}|{'docs/gs-foundation/player-child-c0/evidence/delivery-whitelist.json'}
 assert actual==expected,('undeclared/missing artifacts',actual^expected)
 for r in m['publishedDependencies']:
  allowed={r['sha256']}
  if r['path'] in changed:allowed.add(changed[r['path']]['newSha256'])
  assert sha(a.published_root/r['path']) in allowed,'published dependency: '+r['path']
 for path,r in changed.items():assert sha(ROOT/path)==r['newSha256'],'changed overlay hash'
 # The only overlay difference must be the two exact approved address-qualified factories.
 row=next(iter(changed.values()));new=(ROOT/row['path']).read_text();addition='''    /// <summary>Independently proved three-null-word closure used at Player+0xc8.</summary>
    public static Recovered_FreshVectorHeader Recovered_ConstructAt6379d0() => new(0x6379d0);
    /// <summary>Independently proved three-null-word closure used at Player+0xf0.</summary>
    public static Recovered_FreshVectorHeader Recovered_ConstructAt6379ea() => new(0x6379ea);
'''
 assert new.count(addition)==1
 assert hashlib.sha256(new.replace(addition,'').encode()).hexdigest()==row['oldSha256'],'overlay expands beyond approved factories'
 print(f"PASS: {len(w['newFiles'])} new frozen files + whitelist; 1 exactly bounded shared overlay; {len(m['publishedDependencies'])} pinned dependencies")
if __name__=='__main__':main()
