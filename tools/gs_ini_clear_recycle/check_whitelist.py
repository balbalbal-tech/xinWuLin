#!/usr/bin/env python3
import argparse,difflib,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];MANIFEST='docs/gs-foundation/ini-clear-recycle/evidence/delivery-whitelist.json';E='docs/gs-foundation/ini-clear-recycle/evidence'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def delta(root):
 old=(root/E/'KIniFile.before.cs.txt').read_text();after=(root/'server/GS/Configuration/KIniFile.cs').read_text();d=json.loads((root/E/'shared-delta.json').read_text())
 expected=old.replace('public sealed class KIniFile','public sealed partial class KIniFile : Recovered_IIniRead',1)
 expected=expected.replace('        Recovered_ByteContract.ValidateCapacity(capacity);','        if (_ownedState is not null) return _ownedState.GetString(section, key, defaultValue, capacity);\n        Recovered_ByteContract.ValidateCapacity(capacity);',1)
 expected=expected.replace('    public int Recovered_SectionExists(ReadOnlySpan<byte> section)\n        => _sections.ContainsKey(SectionHash(section)) ? 1 : 0;','    public int Recovered_SectionExists(ReadOnlySpan<byte> section)\n        => _ownedState is not null ? _ownedState.SectionExists(section)\n                                  : _sections.ContainsKey(SectionHash(section)) ? 1 : 0;')
 if expected!=after:raise ValueError('shared delta exceeds exact three approved replacements')
 if hashlib.sha256(old.encode()).hexdigest()!=d['beforeSha256'] or hashlib.sha256(after.encode()).hexdigest()!=d['afterSha256']:raise ValueError('shared before/after pins')
 diff=''.join(difflib.unified_diff(old.splitlines(True),after.splitlines(True),fromfile='before/'+d['path'],tofile='after/'+d['path']))
 if (root/E/'KIniFile.cs.diff').read_text()!=diff:raise ValueError('exact shared diff')
def verify(root,published):
 m=json.loads((root/MANIFEST).read_text());delta(root)
 for r in m['newFiles']:
  if sha(root/r['path'])!=r['sha256']:raise ValueError('delivery hash '+r['path'])
 for r in m['changedFiles']:
  if r['path']!='server/GS/Configuration/KIniFile.cs' or sha(root/r['path'])!=r['newSha256']:raise ValueError('unapproved shared mutation')
  if sha(published/r['path']) not in [r['oldSha256'],r['newSha256']]:raise ValueError('published shared basis changed')
 for r in m['dependencies']:
  if r['oldSha256']!=r['newSha256'] or r['sha256']!=r['oldSha256']:raise ValueError('unchanged pin changed')
  if sha(published/r['path'])!=r['sha256']:raise ValueError('published dependency '+r['path'])
  if (root/r['path']).exists() and sha(root/r['path'])!=r['sha256']:raise ValueError('local dependency '+r['path'])
 expected={r['path'] for r in m['newFiles'] if any(r['path'].startswith(s+'/') for s in m['scopedDirectories'])}|{MANIFEST}
 actual={str(p.relative_to(root)) for s in m['scopedDirectories'] for p in (root/s).rglob('*') if p.is_file()}
 if expected!=actual:raise ValueError('scoped files differ '+str(expected^actual))
 return m
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--published-root',required=True,type=Path);a=p.parse_args();m=verify(ROOT,a.published_root);print(f"PASS:{len(m['newFiles'])} new files,1 exact KIni delta,{len(m['dependencies'])} unchanged dependencies")
