#!/usr/bin/env python3
"""Fail-closed tests of static proof only; no original code execution."""
import argparse,copy,sys
from pathlib import Path
sys.dont_write_bytecode=True
import verify_elf as v

def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);p.add_argument('--reader',type=Path,default=v.ROOT/'tools/gs_network/verify_elf.py');p.add_argument('--baseline',type=Path,default=v.ROOT/'docs/gs-foundation/attribute-construction/evidence/normal-paths.json');a=p.parse_args();m=v.load('reader_tests',a.reader);elf=m.Elf(a.elf);count=0
 def rejects(fn):
  nonlocal count
  try:fn()
  except (ValueError,AssertionError):count+=1;return
  raise AssertionError('unsafe proof accepted')
 class Changed:
  def __init__(self,base,at):self.base=base;self.at=at
  def __getattr__(self,n):return getattr(self.base,n)
  def read(self,a,n):
   b=bytearray(self.base.read(a,n))
   if a<=self.at<a+n:b[self.at-a]^=1
   return bytes(b)
 for site in [0x4d9066,0x828774,0x828797,0x8287ea,0x82f173,0x82f2fa,0x1c230c8,0x1412920]:rejects(lambda site=site:v.build(Changed(elf,site),a.elf,a.baseline))
 bad=copy.copy(elf);bad.relocations=copy.deepcopy(elf.relocations);bad.relocations[0x1e8c478]['symbol']='UNPROVEN';rejects(lambda:v.build(bad,a.elf,a.baseline))
 funcs={x:v.decode(elf,a.elf,x,y) for x,y in v.RANGES.items()};bad=copy.deepcopy(funcs);del bad[0x82f2f2];rejects(lambda:v.analyze(bad))
 bad=copy.deepcopy(funcs);h,_=bad[0x828760][0x82878e];bad[0x828760][0x82878e]=(h,'mov rax,QWORD PTR [rdi+0x71]')
 # rdi is clobbered by the preceding call, so this deliberately fails address provenance too.
 rejects(lambda:v.analyze(bad))
 bad=copy.deepcopy(funcs);h,_=bad[0x828760][0x8287ac];bad[0x828760][0x8287ac]=(h,'jne 8287b6');rejects(lambda:v.analyze(bad))
 print(f'PASS: {count} rejection cases: placement/vptr/type/constant/fill/vector/leaf bytes, wrong vtable symbol, unclosed leaf, unproved read and unsupported branch')
if __name__=='__main__':main()
