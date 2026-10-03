#!/usr/bin/env python3
"""Negative tests of the self-written verifier; no original executable code is run."""
import argparse,copy
from pathlib import Path
import sys
sys.dont_write_bytecode=True
import verify_elf as v

def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);p.add_argument('--reader',type=Path,default=v.ROOT/'tools/gs_network/verify_elf.py');p.add_argument('--baseline',type=Path,default=v.ROOT/'docs/gs-foundation/attribute-construction/evidence/normal-paths.json');a=p.parse_args()
 m=v.load('elf_reader_test',a.reader);elf=m.Elf(a.elf);funcs={x:v.decode(elf,a.elf,x,y) for x,y in v.RANGES.items()};good=v.analyze(funcs);count=0
 def rejects(fn):
  nonlocal count
  try:fn()
  except (ValueError,AssertionError):count+=1;return
  raise AssertionError('unsafe proof accepted')
 # Even supplying concrete prior zeros cannot authorize a read whose constructor write is missing.
 for entry,site in [(0x6385e4,0x638600),(0x6385e4,0x63860b),(0x638622,0x63863e),(0x638622,0x638649)]:
  bad=copy.deepcopy(funcs);h,_=bad[entry][site];bad[entry][site]=(h,'nop')
  rejects(lambda bad=bad:v.analyze(bad));rejects(lambda bad=bad:v.analyze(bad,prior_seed=0))
 bad=copy.deepcopy(funcs);h,op=bad[0x4f38e2][0x4f38f2];bad[0x4f38e2][0x4f38f2]=(h,'mov rdx,QWORD PTR [rax-0x8]')
 rejects(lambda:v.analyze(bad))
 bad=copy.deepcopy(funcs);del bad[0x638e0e];rejects(lambda:v.analyze(bad))
 bad=copy.deepcopy(funcs);h,_=bad[0x63016c][0x6301a7];bad[0x63016c][0x6301a7]=(h,'jne 6301e9');rejects(lambda:v.analyze(bad))
 class Changed:
  def __init__(self,base,at):self.base=base;self.at=at
  def __getattr__(self,n):return getattr(self.base,n)
  def read(self,a,n):
   b=bytearray(self.base.read(a,n))
   if a<=self.at<a+n:b[self.at-a]^=1
   return bytes(b)
 for site in [0x4d9054,0x638605,0x4f2a29,0x4fcd9a]:rejects(lambda site=site:v.build(Changed(elf,site),a.elf,a.baseline))
 assert good['unknownByteOffsets']==list(range(8))
 print(f'PASS: {count} rejection cases: missing write preconditions with unknown/concrete seeds, forbidden prefix read, missing leaf, unsupported branch, changed placement/store/memset/leaf bytes')
if __name__=='__main__':main()
