#!/usr/bin/env python3
import argparse,copy,importlib.util,sys
from pathlib import Path
sys.dont_write_bytecode=True
s=importlib.util.spec_from_file_location('proof',Path(__file__).with_name('verify_elf.py'));p=importlib.util.module_from_spec(s);s.loader.exec_module(p)
def main():
 a=argparse.ArgumentParser();a.add_argument('--elf',required=True,type=Path);args=a.parse_args();elf,f=p.prepare(args.elf);passed=[]
 def reject(name,index,entry,site,op):
  m=copy.deepcopy(f);m[entry][site]=(m[entry][site][0],op)
  try:p.prove(m,p.MEMBERS[index])
  except (ValueError,KeyError,TypeError):passed.append(name);return
  raise ValueError('accepted mutant '+name)
 reject('event constructor wrong vptr',0,0x4f3598,0x4f35bb,'lea    rdx,[rdx+0x8]')
 reject('index constructor wrong DWORD',0,0x4f24a4,0x4f24d2,'mov    DWORD PTR [rax+0x18],0x1')
 reject('event constructor skips base child',0,0x4f3598,0x4f35ab,'nop')
 reject('event cleanup skips own vptr',0,0x4f35c4,0x4f35df,'nop')
 reject('base cleanup wrong vptr',0,0x4b9c6a,0x4b9c81,'lea    rdx,[rdx+0x8]')
 reject('event cleanup enters native free',0,0x4f35c4,0x4f35ee,'mov    eax,0x1')
 reject('517080 unknown parameter',1,0x517060,0x517070,'nop')
 reject('517080 nonnull parameter',1,0x517060,0x517070,'mov    esi,0x1')
 reject('517080 wrong 8c9f constant',1,0x517080,0x517109,'mov    DWORD PTR [rax+0x3c],0x0')
 reject('517080 missing last default',1,0x517080,0x51714b,'nop')
 reject('list self target wrong',2,0x4b9cfa,0x4b9d26,'lea    rdx,[rax+0x10]')
 reject('list base vptr substituted',2,0x4b9cc6,0x4b9cd2,'mov    rdx,QWORD PTR [rip+0x19d0c17]')
 reject('life memset overwrites neighbour',3,0x6845b8,0x6845cc,'mov    edx,0x381')
 reject('recipe memset overwrites padding',3,0x4f2770,0x4f2784,'mov    edx,0x408')
 reject('recipe child misplaced',3,0x4f283c,0x4f2871,'add    rax,0x388')
 reject('repeated data reset skipped',3,0x4f283c,0x4f2886,'nop')
 reject('owner null store skipped',3,0x4f27b6,0x4f27d2,'nop')
 reject('recipe native delete taken',3,0x4f2714,0x4f2732,'mov    eax,0x1')
 reject('life cleanup data-reset substituted',3,0x4f268c,0x4f26a7,'mov    QWORD PTR [rax+0x8],rdx')
 for member in p.MEMBERS:
  p.v.EXTENT=member[3];expected=p.prove(f,member)[1]
  for value in [0x39,0xbb]:
   seed={i:value for i in range(member[3]+32)};c,m=p.v.analyze(f,member[1],seed)
   p.v.require(all(m[i]==expected.get(i,value) for i in seed),'incoming untouched bytes preserved')
   if member[2] is not None:
    clean,after=p.v.analyze(f,member[2],m);p.v.require(all(after[i]==value for i in seed if i not in expected),'cleanup preserves unknown padding and tail')
 print('PASS:',len(passed),'static negatives and 8 incoming patterns; 5fd0 native destructor remains unproved')
 for name in passed:print('reject:',name)
if __name__=='__main__':main()
