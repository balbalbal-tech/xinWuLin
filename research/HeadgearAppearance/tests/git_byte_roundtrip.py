#!/usr/bin/env python3
"""Actual disposable Git index/blob/checkout test. No remote or source repo writes."""
from pathlib import Path
import argparse,hashlib,json,shutil,subprocess,tempfile
HERE=Path(__file__).resolve().parents[1]
PREFIX=Path('research/HeadgearAppearance')

def run(repo):
 files=[p for p in sorted(HERE.rglob('*')) if p.is_file() and '.git' not in p.parts and '__pycache__' not in p.parts]
 with tempfile.TemporaryDirectory(prefix='headgear-git-bytes-') as temp:
  root=Path(temp)/'index';root.mkdir();checkout=Path(temp)/'checkout';checkout.mkdir()
  for inherited in ['.gitattributes','.gitignore']:
   if (repo/inherited).is_file():shutil.copyfile(repo/inherited,root/inherited)
  for p in files:
   dst=root/PREFIX/p.relative_to(HERE);dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,dst)
  def git(*args):return subprocess.check_output(['git','-C',str(root),*args],stderr=subprocess.STDOUT)
  git('init','-q');git('config','core.autocrlf','true');git('config','core.safecrlf','false')
  git('add','--all');git('write-tree')
  for p in files:
   relative=(PREFIX/p.relative_to(HERE)).as_posix()
   attr=git('check-attr','text','--',relative).decode().strip()
   assert attr.endswith(': text: unset'),relative
   assert git('show',':'+relative)==p.read_bytes(),'index normalization: '+relative
  git('checkout-index','--all','--prefix='+str(checkout)+'/')
  for p in files:
   q=checkout/PREFIX/p.relative_to(HERE);assert q.read_bytes()==p.read_bytes(),'checkout normalization: '+str(p.relative_to(HERE))
 return {'passed':True,'payloadFiles':len(files),'allScopedTextAttributesUnset':True,'coreAutocrlf':'true','indexBlobBytesEqual':True,'checkedOutBytesEqual':True,'remoteOperations':False,'sourceRepositoryWrites':False}

if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--repo-root',type=Path,required=True);a=p.parse_args()
 print(json.dumps(run(a.repo_root.resolve()),indent=2))
