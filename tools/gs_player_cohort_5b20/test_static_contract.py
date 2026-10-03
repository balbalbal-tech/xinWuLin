#!/usr/bin/env python3
import argparse,copy,importlib.util,sys
from pathlib import Path
sys.dont_write_bytecode=True
s=importlib.util.spec_from_file_location('proof',Path(__file__).with_name('verify_elf.py'));p=importlib.util.module_from_spec(s);s.loader.exec_module(p)
def main():
 a=argparse.ArgumentParser();a.add_argument('--elf',required=True,type=Path);args=a.parse_args();elf,functions=p.prepare(args.elf);passed=[]
 def reject(name,profile,entry,site,op):
  f=copy.deepcopy(functions);f[entry][site]=(f[entry][site][0],op)
  try:p.prove(f,p.MEMBERS[profile])
  except (ValueError,KeyError,TypeError):passed.append(name);return
  raise ValueError('accepted mutation '+name)
 reject('5b20 owner argument',0,0x5100ac,0x5100bc,'mov    esi,0x1')
 reject('5b20 unknown padding written',0,0x510110,0x510120,'mov    BYTE PTR [rax+0xf],0x0')
 reject('5b20 required one lost',0,0x510110,0x510128,'mov    BYTE PTR [rax+0xe],0x0')
 reject('5b20 cleanup leaves nonnull owner',0,0x5100de,0x5100ee,'mov    esi,0x1')
 reject('5cd8 root constant',1,0xa6396c,0xa63983,'mov    DWORD PTR [rax+0xc],0x0')
 reject('5cd8 cleanup differs',1,0xa639a2,0xa639b9,'mov    DWORD PTR [rax+0xc],0x0')
 reject('5cf0 vector misplaced',2,0x52f1e4,0x52f1f7,'add    rax,0x158')
 reject('5cf0 nonnull vector',2,0x539a78,0x539a94,'mov    QWORD PTR [rax],0x1')
 reject('5cf0 fresh-reset unknown read',2,0x539292,0x5392a2,'mov    rdx,QWORD PTR [rax+0x18]')
 reject('5cf0 reset does not write end null',2,0x53950e,0x53954c,'mov    QWORD PTR [rax+0x8],0x1')
 reject('5cf0 wrong memset count',2,0x52f1e4,0x52f21a,'mov    edx,0xa1')
 reject('5cf0 GOT slot substituted',2,0x52f1e4,0x52f230,'mov    rdx,QWORD PTR [rip+0x195eea1]')
 reject('5cf0 callback placed in scalar half',2,0x52f1e4,0x52f237,'mov    QWORD PTR [rax+0x8],rdx')
 reject('5cf0 cleanup reads unknown',2,0x539448,0x53945b,'mov    rax,QWORD PTR [rax+0x58]')
 reject('5eb0 fill too long',3,0xdb8ddc,0xdb8e1d,'mov    edx,0x1c')
 reject('5eb0 prefix memset moved',3,0xdb8ddc,0xdb8e33,'add    rax,0x18')
 reject('5eb0 cleanup constant mismatch',3,0xdb8e4c,0xdb8e73,'mov    DWORD PTR [rax+0x44],0x1')
 for member in p.MEMBERS:
  p.v.EXTENT=member[3];expected=p.prove(functions,member)[1]
  for pattern in [0x39,0xbb]:
   seed={i:pattern for i in range(member[3]+16)};c,m=p.v.analyze(functions,member[1],seed);d,after=p.v.analyze(functions,member[2],m)
   p.v.require(m==after,'fresh cleanup values preserved');p.v.require(all(m[i]==expected.get(i,pattern) for i in seed),'unknown incoming byte preserved')
 print('PASS:',len(passed),'static rejection cases; 8 independent-member incoming patterns')
 for name in passed:print('reject:',name)
if __name__=='__main__':main()
