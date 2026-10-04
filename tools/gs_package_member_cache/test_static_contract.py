#!/usr/bin/env python3
import argparse,copy,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
import verify_elf as v
class Patch:
 def __init__(self,x,at=None):self.x=x;self.at=at;self.data=x.data;self.segments=x.segments
 def read(self,a,n):
  b=bytearray(self.x.read(a,n))
  if self.at is not None and a<=self.at<a+n:b[self.at-a]^=1
  return bytes(b)
 def named(self,n):return self.x.named(n)
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);a=p.parse_args();x=v.elf(a.elf);frozen=v.build(x);v.need(json.loads((v.E/'cache-contract.json').read_text())==frozen,'baseline contract');count=0
 for address in list(v.CALLS)+list(v.CHECKS)+[a for a,z in v.RANGES.values()]:
  try:
   observed=v.build(Patch(x,address))
   if observed==frozen:raise AssertionError('instruction/span mutant accepted')
  except ValueError:pass
  count+=1
 for name in ['_ZN9XPackFile16ms_ElemFileCacheE','_ZN9XPackFile20ms_nNumElemFileCacheE','_ZN9XPackFile16ms_HasInitializeE']:
  class WrongSymbol(Patch):
   def named(self,n):
    s=dict(self.x.named(n))
    if n==name:s['size']+=1
    return s
  try:v.build(WrongSymbol(x))
  except ValueError:count+=1
  else:raise AssertionError('static producer identity accepted')
 pch=Patch(x);pch.segments=[tuple([*p[:5],p[6],*p[6:]]) if p[0]==1 else p for p in x.segments]
 try:v.build(pch)
 except ValueError:count+=1
 else:raise AssertionError('file-backed data mislabeled zero-fill')
 print(f'PASS: {count} static negatives: call/operand/span integrity plus actual global zero-fill producers')
if __name__=='__main__':main()
