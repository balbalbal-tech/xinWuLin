#!/usr/bin/env python3
import argparse,copy,json,tempfile,shutil,sys
from pathlib import Path
sys.dont_write_bytecode=True
import verify_elf as v
import delta
ROOT=v.ROOT
class Patch:
 def __init__(self,x,a):self.x=x;self.a=a;self.data=x.data
 def read(self,a,n):
  data=bytearray(self.x.read(a,n))
  if a<=self.a<a+n:data[self.a-a]^=1
  return bytes(data)
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);a=p.parse_args();x=v.check(ROOT,a.elf);count=0
 frozen=v.build(x)
 for site in list(v.CALLS)+list(v.CHECKS)+list(v.RANGES):
  try:
   result=v.build(Patch(x,site))
   if result==frozen:raise AssertionError('mutation accepted')
  except ValueError:pass
  count+=1
 for path in [delta.GENERAL,delta.SPECIFIED]:
  for mutation in ['extra-method','return-false-flag','wrong-before','wrong-diff']:
   with tempfile.TemporaryDirectory() as td:
    r=Path(td)
    for pth in [delta.GENERAL,delta.SPECIFIED,*[str(p.relative_to(ROOT)) for p in (ROOT/delta.E).glob('*') if p.name.endswith(('.txt','.json','.diff'))]]:
     q=r/pth;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/pth,q)
    if mutation=='wrong-before':q=r/delta.E/('General.before.cs.txt' if path==delta.GENERAL else 'Specified.before.cs.txt');q.write_text(q.read_text()+'\n')
    elif mutation=='wrong-diff':q=r/delta.E/('General.cs.diff' if path==delta.GENERAL else 'Specified.cs.diff');q.write_text(q.read_text()+'\n')
    elif mutation=='return-false-flag':
     q=r/path;text=q.read_text();needle='=> false;' if path==delta.GENERAL else '=>false;';q.write_text(text.replace(needle,'=>true;',1))
    else:q=r/path;q.write_text(q.read_text()+'\npublic static class UnapprovedAdditionalProductionType {}\n')
    try:delta.verify(r)
    except ValueError:count+=1
    else:raise AssertionError('delta mutation accepted')
 print(f'PASS: {count} static call/span/delta negative checks')
if __name__=='__main__':main()
