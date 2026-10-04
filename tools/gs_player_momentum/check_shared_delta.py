#!/usr/bin/env python3
import argparse,difflib,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];E='docs/gs-foundation/player-momentum/evidence'
def check(root):
 d=json.loads((root/E/'shared-delta.json').read_text());expected={'server/GS/Configuration/Recovered_KIniResources.cs':'34528d4c40c7899cf2881031e366c093d24e8dcb1ff36132dd1b7660771b74a3','server/GS/MomentumSpecified/New_MomentumSpecified.cs':'db95b1b9b00a18c1a2315ab1c9cb859494a018aa5fd4133ddb1d75634f3d81eb'}
 if {r['path']:r['beforeSha256'] for r in d['files']}!=expected:raise ValueError('exact approved two shared baselines')
 for r in d['files']:
  before=(root/r['beforeFile']).read_text();after=(root/r['path']).read_text();value=before
  if hashlib.sha256(before.encode()).hexdigest()!=r['beforeSha256']:raise ValueError('before pin')
  for edit in r['replacements']:
   if value.count(edit['before'])!=1:raise ValueError('unique approved selector')
   value=value.replace(edit['before'],edit['after'],1)
  if value!=after or hashlib.sha256(after.encode()).hexdigest()!=r['afterSha256']:raise ValueError('shared exact after')
  label='ini-resources' if 'KIniResources' in r['path'] else 'specified';delta=''.join(difflib.unified_diff(before.splitlines(True),after.splitlines(True),fromfile='before/'+r['path'],tofile='after/'+r['path']))
  if (root/E/(label+'.diff')).read_text()!=delta:raise ValueError('exact unified diff')
  if label=='specified':
   for start,end in [('    public static New_OwnedMomentumSpecified New_Load(', '    // NEW scoped managed global ownership.'),('    public static New_OwnedMomentumSpecified New_Load(', '    private void At(')]:
    if end not in before:continue
    if before[before.index(start):before.index(end)]!=after[after.index(start):after.index(end)]:raise ValueError('old public load bodies changed')
   if after.count('    private void RunParsedReader(')!=1:raise ValueError('one real shared loop')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--root',type=Path,default=ROOT);a=p.parse_args();check(a.root);print('PASS: two exact shared changes; unchanged old fresh load bodies; one real query loop')
