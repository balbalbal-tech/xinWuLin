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
 reject('owner null missing',0,0x4e8970,0x4e8980,'nop')
 reject('memset exceeds exact interval',0,0x4e8970,0x4e898c,'mov    edx,0x38')
 reject('memset skipped',0,0x4e8970,0x4e8999,'nop')
 reject('function identity missing',0,0x4e8970,0x4e89a9,'nop')
 reject('function GOT provenance changed',0,0x4e8970,0x4e89bc,'mov    rdx,QWORD PTR [rip+0x0]')
 reject('repeated scalar zero omitted',0,0x4e8970,0x4e89b0,'nop')
 reject('empty destructor given object store',0,0x4f2e02,0x4f2e06,'mov    QWORD PTR [rdi],0x0')
 reject('first tree prefix invented',1,0x4f9ec4,0x4f9ee3,'mov    DWORD PTR [rax],0x0')
 reject('first tree nonnull root',1,0x4f9ec4,0x4f9eee,'mov    QWORD PTR [rax+0x10],0x1')
 reject('first tree wrong self link',1,0x4fcfd6,0x4fcff9,'lea    rdx,[rax+0x10]')
 reject('first tree cleanup reads unknown',1,0x4f6870,0x4f687c,'mov    rax,QWORD PTR [rax]')
 reject('first tree cleanup enters nonfresh branch',1,0x4f6806,0x4f686b,'je     4f6818')
 reject('second tree padding invented',2,0x4f967a,0x4f9699,'mov    DWORD PTR [rax+0xc],0x0')
 reject('second tree count changed',2,0x4f967a,0x4f96c8,'mov    QWORD PTR [rax+0x28],0x1')
 reject('second tree wrong self link',2,0x4fcac4,0x4fcaf7,'lea    rdx,[rax+0x10]')
 reject('last DWORD missing',2,0x4f2db6,0x4f2dd2,'nop')
 reject('last DWORD expands footprint',2,0x4f2db6,0x4f2dd2,'mov    QWORD PTR [rax+0x30],0x0')
 reject('second tree cleanup reads unknown',2,0x4f5e14,0x4f5e20,'mov    rax,QWORD PTR [rax]')
 for member in p.MEMBERS:
  p.v.EXTENT=member[3];expected=p.prove(f,member)[1]
  for value in [0x39,0xbb]:
   seed={i:value for i in range(member[3]+32)};c,m=p.v.analyze(f,member[1],seed);p.v.require(all(m[i]==expected.get(i,value) for i in seed),'incoming unknown bytes preserved')
   clean,after=p.v.analyze(f,member[2],m);p.v.require(after==m,'fresh cleanup zero stores')
 print('PASS:',len(passed),'static negatives and 6 incoming patterns; no preceding config boundary bypass')
 for name in passed:print('reject:',name)
if __name__=='__main__':main()
