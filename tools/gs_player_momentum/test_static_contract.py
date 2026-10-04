#!/usr/bin/env python3
import argparse,json
from pathlib import Path
import verify_elf as v
class Mutated:
 def __init__(self,x,address):self.x=x;self.address=address;self.data=x.data;self.relocations=x.relocations;self.segments=x.segments
 def named(self,n):return self.x.named(n)
 def read(self,a,n):
  b=bytearray(self.x.read(a,n))
  if a<=self.address<a+n:b[self.address-a]^=1
  return bytes(b)
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);a=p.parse_args();x=v.elf(a.elf);expected=json.loads((v.E/'momentum-contract.json').read_text());v.need(v.build(x)==expected,'positive contract');count=0
 for address in [a for a,z in v.RANGES.values()]+[a+1 for a in v.CALLS]+list(v.CHECKS)+[0x148a6a0,0x148a6be,0x44ae68,0x44b268]:
  try:actual=v.build(Mutated(x,address))
  except ValueError:count+=1;continue
  if actual==expected:raise ValueError('survived byte mutation '+hex(address))
  count+=1
 bad=Mutated(x,-1);bad.segments=[]
 try:v.build(bad)
 except ValueError:count+=1
 else:raise ValueError('missing zero-fill producer accepted')
 print(f'PASS: {count} source-byte/import/path/zero-fill negative checks')
if __name__=='__main__':main()
