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
 reject('invented empty-constructor store',0,0xaaa044,0xaaa048,'mov    QWORD PTR [rdi],0x0')
 reject('invented empty-cleanup store',0,0xaaa04e,0xaaa052,'mov    QWORD PTR [rdi],0x0')
 reject('vector start nonnull',1,0x4f9e12,0x4f9e2e,'mov    QWORD PTR [rax],0x1')
 reject('vector end store skipped',1,0x4f9e12,0x4f9e39,'nop')
 reject('vector capacity store out of bounds',1,0x4f9e12,0x4f9e45,'mov    QWORD PTR [rax+0x18],0x0')
 reject('vector cleanup unknown input byte',1,0x4f670c,0x4f671f,'mov    rax,QWORD PTR [rax+0x18]')
 reject('vector cleanup reaches native free',1,0x4f9e6a,0x4f9e83,'jne    4f9e9c')
 reject('first memset too long',2,0x7e6154,0x7e6164,'mov    edx,0x40001')
 reject('first memset skipped',2,0x7e6154,0x7e6171,'nop')
 reject('second memset overlaps unknown padding',2,0x7e6154,0x7e6180,'mov    edx,0x804')
 reject('second memset displaced',2,0x7e6154,0x7e617a,'add    rax,0x40008')
 reject('source flag one changed',2,0x7e6154,0x7e61a1,'mov    BYTE PTR [rax+0x40801],0x0')
 reject('DWORD overwrites unwritten bytes',2,0x7e6154,0x7e61ac,'mov    DWORD PTR [rax+0x40802],0x0')
 reject('late owner null store missing',2,0x7e612a,0x7e6146,'nop')
 reject('repeated flag write skipped',2,0x7e6104,0x7e6120,'nop')
 reject('sparse prefix incorrectly initialized',3,0x51eba8,0x51ebb4,'mov    DWORD PTR [rax],0x0')
 reject('sparse owner pointer truncated',3,0x51eba8,0x51ebc2,'mov    DWORD PTR [rax+0x40010],0x0')
 reject('sparse tail reads unknown prior field',3,0x51eba8,0x51ebbe,'mov    rax,QWORD PTR [rax]')
 for member in p.MEMBERS:
  p.v.EXTENT=member[3];expected=p.prove(f,member)[1]
  for value in [0x39,0xbb]:
   seed={i:value for i in range(member[3]+32)};c,m=p.v.analyze(f,member[1],seed)
   p.v.require(all(m[i]==expected.get(i,value) for i in seed),'incoming untouched bytes preserved')
   if member[2] is not None:
    clean,after=p.v.analyze(f,member[2],m);p.v.require(after==m,'fresh cleanup no stores')
 print('PASS:',len(passed),'static negatives and 8 incoming patterns; large unwritten prefix/tail remain unknown')
 for name in passed:print('reject:',name)
if __name__=='__main__':main()
