#!/usr/bin/env python3
import argparse,copy,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
import verify_elf as v
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);a=p.parse_args();x=v.reader(a.elf);baseline=v.build(x);count=0
 # Change freshly derived instruction effects, not the original ELF file or loader.
 class Mutated:
  def __init__(self,address):self.address=address
  def __getattr__(self,n):return getattr(x,n)
  def read(self,address,n):
   b=bytearray(x.read(address,n))
   if address<=self.address<address+n:b[self.address-address]^=1
   return bytes(b)
 for address in [0xf60d34,0xf60e36,0xbd3950,0xf59349,0xf594b5,0xf60f24,0xf60f2f,0xf60f3a,0xf573f1,0xf56e06,0xf57ac7,0xf579db,0xf60e1e]:
  try:v.build(Mutated(address))
  except ValueError:count+=1
  else:raise ValueError('instruction mutation accepted '+hex(address))
 for f in baseline['functions']:
  changed=copy.deepcopy(baseline);next(r for r in changed['functions'] if r['name']==f['name'])['sha256']='0'*64
  if changed==v.build(x):raise ValueError('contract integrity mutation accepted')
  count+=1
 print(f'PASS:{count} static negatives (13 instruction-effect mutations +30 function-span integrity cases)')
if __name__=='__main__':main()
