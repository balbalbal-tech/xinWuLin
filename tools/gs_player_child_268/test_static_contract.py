#!/usr/bin/env python3
import argparse,copy,sys
from pathlib import Path
sys.dont_write_bytecode=True
import verify_elf as v

def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);p.add_argument('--reader',type=Path,default=v.ROOT/'tools/gs_network/verify_elf.py');a=p.parse_args();m=v.load('reader_test',a.reader);elf=m.Elf(a.elf);count=0
 def rejects(fn):
  nonlocal count
  try:fn()
  except (ValueError,AssertionError):count+=1;return
  raise AssertionError('modified source accepted')
 class Changed:
  def __init__(self,base,at):self.base=base;self.at=at
  def __getattr__(self,n):return getattr(self.base,n)
  def read(self,a,n):
   b=bytearray(self.base.read(a,n))
   if a<=self.at<a+n:b[self.at-a]^=1
   return bytes(b)
 for x in [0xadd259,0xadd25e,0xadd253,0xadd271,0xadd275,0x4d9078,0x4d9082,0x4d9087]:rejects(lambda x=x:v.build(Changed(elf,x),a.elf))
 bad=copy.copy(elf);bad.relocations=copy.deepcopy(elf.relocations);bad.relocations[0x1e8e7d8]['symbol']='UNKNOWN';rejects(lambda:v.build(bad,a.elf))
 print(f'PASS: {count} static rejection cases; changed memset extent/value, saved owner, owner load/store, placement/identity/call and import binding')
if __name__=='__main__':main()
