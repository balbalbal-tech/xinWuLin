#!/usr/bin/env python3
import argparse,json
from pathlib import Path
import verify_elf as v
class Mutated:
 def __init__(self,x,address):self.x=x;self.address=address;self.data=x.data;self.relocations=x.relocations
 def read(self,a,n):
  b=bytearray(self.x.read(a,n))
  if a<=self.address<a+n:b[self.address-a]^=1
  return bytes(b)
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);a=p.parse_args();x=v.elf(a.elf);expected=json.loads((v.E/'file-load-contract.json').read_text());v.need(v.build(x)==expected,'positive frozen contract');count=0
 cases=[(name,a) for name,(a,z) in v.RANGES.items()]+[(f'call{a:x}',a+1) for a in v.CALLS]+[(f'branch{a:x}',a) for a in v.CHECKS]+[(f'vtable{a:x}',a) for a in v.SLOTS]+[('path',0x148a6a0)]
 for name,address in cases:
  try:actual=v.build(Mutated(x,address))
  except ValueError:count+=1;continue
  if actual==expected:raise ValueError('surviving static mutation '+name)
  count+=1
 print(f'PASS: {count} independent source-byte/slot/path negative checks')
if __name__=='__main__':main()
