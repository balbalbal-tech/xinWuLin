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
 reject('root pointer nonnull',0,0x4ffd78,0x4ffd88,'mov    QWORD PTR [rax],0x1')
 reject('vector placement',0,0x4ffd78,0x4ffd93,'add    rax,0x10')
 reject('vector start nonnull',0,0x506b10,0x506b2c,'mov    QWORD PTR [rax],0x1')
 reject('cleanup reads outside proved vector',0,0x4f6622,0x4f6635,'mov    rax,QWORD PTR [rax+0x18]')
 reject('cleanup reaches unknown release',0,0x4f9db8,0x4f9dd1,'jne    4f9dea')
 reject('fresh owner pointer nonnull',1,0x4f247e,0x4f248e,'mov    QWORD PTR [rax+0x10],0x1')
 reject('fresh reset unknown owner field',1,0x53a1a0,0x53a1b0,'mov    rax,QWORD PTR [rax+0x8]')
 reject('fresh reset enters owner/global path',1,0x53a1a0,0x53a1b7,'jne    53a228')
 reject('fresh reset corrupts padding',1,0x53a1a0,0x53a22c,'mov    BYTE PTR [rax+0x9],0x0')
 reject('fresh reset wrong DWORD',1,0x53a1a0,0x53a234,'mov    DWORD PTR [rax],0x1')
 reject('index constructor wrong source vptr',2,0x4f24a4,0x4f24c7,'lea    rdx,[rdx+0x8]')
 reject('index destructor skips base vptr',2,0x4b9c6a,0x4b9c81,'lea    rdx,[rdx+0x8]')
 reject('index destructor reaches native delete',2,0x4f3530,0x4f355a,'mov    eax,0x1')
 reject('list self target wrong',3,0x4b9cfa,0x4b9d26,'lea    rdx,[rax+0x10]')
 reject('list base vptr substituted',3,0x4b9cc6,0x4b9cd2,'mov    rdx,QWORD PTR [rip+0x19d0c17]')
 for member in p.MEMBERS:
  p.v.EXTENT=member[3];e=p.prove(f,member)[1]
  for value in [0x39,0xbb]:
   seed={i:value for i in range(member[3]+16)};c,m=p.v.analyze(f,member[1],seed)
   p.v.require(all(m[i]==e.get(i,value) for i in seed),'incoming unknown bytes kept')
   if member[2] is not None:clean,after=p.v.analyze(f,member[2],m)
   else:clean,after=p.v.analyze(f,0x53a1a0,m)
   p.v.require(all(after[i]==value for i in seed if i not in e),'unknown bytes untouched by cleanup/reset')
 print('PASS:',len(passed),'static negatives and 8 incoming patterns; 5f28 native destructor remains absent')
 for name in passed:print('reject:',name)
if __name__=='__main__':main()
