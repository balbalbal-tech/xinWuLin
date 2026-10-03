#!/usr/bin/env python3
"""Negative tests against this self-written static checker; never execute the GS."""
import argparse,copy,importlib.util,sys
from pathlib import Path
sys.dont_write_bytecode=True

def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m

def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);p.add_argument('--reader',type=Path,required=True);a=p.parse_args()
 v=load('verify',Path(__file__).with_name('verify_elf.py'));m=load('reader',a.reader);elf=m.Elf(a.elf)
 good=v.build(elf,a.elf)
 assert good['normal']['initialPhaseCallCount']==61 and good['normal']['laterPhaseCallCount']==29
 assert len(good['unwind']['calls'])==53
 checks=0
 class MutatedBytes:
  def __init__(self,base,address):self.base=base;self.address=address
  def __getattr__(self,n):return getattr(self.base,n)
  def read(self,va,length):
   b=bytearray(self.base.read(va,length))
   if va<=self.address<va+length:b[self.address-va]^=1
   return bytes(b)
 def rejects(fn):
  nonlocal checks
  try:fn()
  except (ValueError,AssertionError):checks+=1;return
  raise AssertionError('static verifier accepted mutation')
 for va in [0x4f2cf0,0x4f2d1c,0x4bbc3e,0x4d90bd,0x1c20e10,0x1365b50]:
  rejects(lambda va=va:v.build(MutatedBytes(elf,va),a.elf))
 bad=copy.copy(elf);bad.relocations=copy.deepcopy(elf.relocations);bad.relocations[0x1e8d9e0]['symbol']='UNPROVEN'
 rejects(lambda:v.build(bad,a.elf))
 rows=v.decode(elf,a.elf,0x4f2ce2,0x4f2d43);rows[3]['operation']='call 0'
 rejects(lambda:v.inventory(elf,rows))
 print(f'PASS: {checks} static rejection cases: modified leaf constants, stride, real call, RTTI/base/name, wrong vtable symbol, unclosed call')
if __name__=='__main__':main()
