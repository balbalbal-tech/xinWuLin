#!/usr/bin/env python3
import difflib,hashlib,json,shutil,subprocess,tempfile
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];EVIDENCE='docs/gs-foundation/player-construction-prefix34/evidence'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def verify(root):
 m=json.loads((root/EVIDENCE/'shared-delta.json').read_text());records=m['changedFiles']
 if len(records)!=3 or len({x['path'] for x in records})!=3:raise ValueError('three exact shared paths required')
 expected=''
 for x in records:
  a=root/x['beforePath'];b=root/x['path']
  if sha(a)!=x['oldSha256'] or sha(b)!=x['newSha256']:raise ValueError('before/current SHA '+x['path'])
  expected+=''.join(difflib.unified_diff(a.read_text().splitlines(True),b.read_text().splitlines(True),fromfile='a/'+x['path'],tofile='b/'+x['path']))
 patch=root/EVIDENCE/'shared.patch'
 if patch.read_text()!=expected:raise ValueError('exact reversible diff')
 (root/'runtime').mkdir(exist_ok=True)
 with tempfile.TemporaryDirectory(prefix='delta-check-',dir=root/'runtime') as temp:
  d=Path(temp)
  for x in records:
   q=d/x['path'];q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(root/x['beforePath'],q)
  for reverse,key in [(False,'newSha256'),(True,'oldSha256')]:
   subprocess.run(['patch','-p1','--batch',*(['-R'] if reverse else []),'--input',str(patch.resolve())],cwd=d,text=True,capture_output=True,check=True)
   for x in records:
    if sha(d/x['path'])!=x[key]:raise ValueError('patch direction '+x['path'])
 return records
if __name__=='__main__':verify(ROOT);print('PASS: exactly3 shared files; preserved before bytes and exact forward/reverse patch')
