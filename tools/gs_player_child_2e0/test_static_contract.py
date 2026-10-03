#!/usr/bin/env python3
import argparse,copy,sys
from pathlib import Path
sys.dont_write_bytecode=True
import verify_elf as v

def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);p.add_argument('--reader',type=Path,default=v.ROOT/'tools/gs_network/verify_elf.py');p.add_argument('--baseline',type=Path,default=v.ROOT/'docs/gs-foundation/attribute-construction/evidence/normal-paths.json');a=p.parse_args();m=v.load('reader_test',a.reader);elf=m.Elf(a.elf);count=0
 def rejects(fn):
  nonlocal count
  try:fn()
  except (ValueError,AssertionError):count+=1;return
  raise AssertionError('modified/unclosed source accepted')
 class Changed:
  def __init__(self,base,at):self.base=base;self.at=at
  def __getattr__(self,n):return getattr(self.base,n)
  def read(self,a,n):
   b=bytearray(self.base.read(a,n))
   if a<=self.at<a+n:b[self.at-a]^=1
   return bytes(b)
 for site in [0x4d9092,0x4f4046,0x4f9bce,0x4f9bde,0x4f9be6,0x4fe8c8,0x4d90a4,0x44af6a]:rejects(lambda site=site:v.build(Changed(elf,site),a.elf,a.baseline))
 bad=copy.copy(elf);bad.relocations=copy.deepcopy(elf.relocations);bad.relocations[0x1e8e658]['symbol']='UNPROVEN';rejects(lambda:v.build(bad,a.elf,a.baseline))
 funcs={x:v.decode(elf,a.elf,x,y) for x,y in v.RANGES.items()};del funcs[0x4fe8c0];rejects(lambda:v.analyze(funcs))
 print(f'PASS: {count} rejection cases; changed placement/call/null stores/leaf/next string binding and missing no-effect leaf')
if __name__=='__main__':main()
