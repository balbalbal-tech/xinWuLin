#!/usr/bin/env python3
import argparse,copy,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
import verify_elf as v
class Patch:
 def __init__(self,x,at=None):self.x=x;self.at=at;self.data=x.data;self.relocations=copy.deepcopy(x.relocations)
 def read(self,a,n):
  b=bytearray(self.x.read(a,n))
  if self.at is not None and a<=self.at<a+n:b[self.at-a]^=1
  return bytes(b)
 def named(self,n):return self.x.named(n)
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);a=p.parse_args();x=v.elf(a.elf);frozen=v.build(x);v.need(json.loads((v.E/'vfs-contract.json').read_text())==frozen,'baseline');count=0
 for address in list(v.CALLS)+list(v.CHECKS)+[a for a,z in v.RANGES.values()]+[r['address'] for r in frozen['virtualSlots']]:
  try:
   result=v.build(Patch(x,address))
   if result==frozen:raise AssertionError('byte mutant survived')
  except ValueError:pass
  count+=1
 for row in frozen['got']:
  pch=Patch(x);address=next(a for a,r in pch.relocations.items() if r==row);pch.relocations[address]['symbol']='wrong'
  try:v.build(pch)
  except ValueError:count+=1
  else:raise AssertionError('GOT mutant survived')
 for row in frozen['symbols']:
  class Wrong(Patch):
   def named(self,n):
    r=dict(self.x.named(n))
    if n==row['symbol']:r['size']+=1
    return r
  try:v.build(Wrong(x))
  except ValueError:count+=1
  else:raise AssertionError('symbol mutant survived')
 print(f'PASS: {count} static negative checks (call/store/full-span/virtual-slot/GOT/symbol)')
if __name__=='__main__':main()
