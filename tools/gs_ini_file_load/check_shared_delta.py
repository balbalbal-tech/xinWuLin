#!/usr/bin/env python3
import argparse,difflib,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];E='docs/gs-foundation/ini-file-load/evidence'
def sha(b):return hashlib.sha256(b).hexdigest()
def check(root):
 d=json.loads((root/E/'shared-delta.json').read_text());expected={'server/GS/Configuration/Recovered_KIniResources.cs':'49c73598a516b89943b56df792dc9c48683ced4722bf372df9f475504217a183','server/GS/VfsPackOpen/New_ClosedGsVfs.cs':'88c9a48d47be184691f54c15122370b6b4ba0571ad043f1595854de0bf7d6cdd'}
 if {r['path']:r['beforeSha256'] for r in d['files']}!=expected:raise ValueError('exact two approved baselines')
 for r in d['files']:
  before=(root/r['beforeFile']).read_text();after=(root/r['path']).read_text();value=before
  if sha(before.encode())!=r['beforeSha256']:raise ValueError('before identity')
  for change in r['replacements']:
   if value.count(change['before'])!=1:raise ValueError('unique exact delta selector')
   value=value.replace(change['before'],change['after'],1)
  if value!=after or sha(after.encode())!=r['afterSha256']:raise ValueError('shared after exceeds exact delta')
  label='ini-resources' if 'KIniResources' in r['path'] else 'vfs'
  diff=''.join(difflib.unified_diff(before.splitlines(True),after.splitlines(True),fromfile='before/'+r['path'],tofile='after/'+r['path']))
  if (root/E/(label+'.diff')).read_text()!=diff:raise ValueError('exact unified diff')
 ini=(root/'server/GS/Configuration/Recovered_KIniResources.cs').read_text()
 if ini.count('while(Cursor<length)')!=1 or ini.count('internal void ParseFilledSlice(')!=1:raise ValueError('unique actual parser')
 loader=(root/'server/GS/IniFileLoad/New_IniFileLoad.cs').read_text()
 if 'LoadPlain' in loader or 'Extract(' in loader or 'TryRead(' in loader:raise ValueError('loader must use same raw arena and actual VFS')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--root',type=Path,default=ROOT);a=p.parse_args();check(a.root);print('PASS: exact two shared deltas, old parser tail moved without behavioral edits, one parser, no eager/copy load path')
