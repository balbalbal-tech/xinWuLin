#!/usr/bin/env python3
import argparse,copy,importlib.util,sys
from pathlib import Path
sys.dont_write_bytecode=True
s=importlib.util.spec_from_file_location('proof',Path(__file__).with_name('verify_elf.py'));p=importlib.util.module_from_spec(s);s.loader.exec_module(p)
def main():
 a=argparse.ArgumentParser();a.add_argument('--elf',required=True,type=Path);args=a.parse_args();elf,funcs=p.prepare(args.elf);baseline={k:p.prove(funcs,k)[1] for k in ['5148','51c8']};passed=[]
 def reject(name,key,change):
  f=copy.deepcopy(funcs);change(f)
  try:p.prove(f,key)
  except (ValueError,TypeError,KeyError):passed.append(name);return
  raise ValueError('accepted mutant '+name)
 def change(entry,site,op):return lambda f:f[entry].__setitem__(site,(f[entry][site][0],op))
 reject('small placement','5148',change(0x54180c,0x54181f,'add    rax,0x20'))
 reject('root constant','5148',change(0x54180c,0x541870,'mov    DWORD PTR [rax+0x40],0x0'))
 reject('tree placement','5148',change(0x54180c,0x54182f,'add    rax,0x50'))
 reject('unknown pointer read','5148',change(0x743df2,0x743e02,'mov    rax,QWORD PTR [rax-0x18]'))
 reject('skip null branch reaches unresolved memset','5148',change(0x743df2,0x743e08,'jne    743e3d'))
 reject('constructor nonnull small pointer','5148',change(0x743c20,0x743c2c,'mov    QWORD PTR [rax],0x1'))
 reject('small cleanup unknown read','5148',change(0x743d86,0x743d96,'mov    rax,QWORD PTR [rax-0x18]'))
 reject('fewer list repetitions','51c8',change(0x80133c,0x801352,'mov    ebx,0x3'))
 reject('wrong list stride','51c8',change(0x80133c,0x801361,'add    r12,0x38'))
 reject('foreign vtable GOT','51c8',change(0x4b9cc6,0x4b9cd2,'mov    rdx,QWORD PTR [rip+0x19d0c17]'))
 reject('wrong symbolic self link','51c8',change(0x4b9cfa,0x4b9d26,'lea    rdx,[rax+0x10]'))
 reject('out of bounds tail store','51c8',change(0x80133c,0x801387,'mov    QWORD PTR [rax+0x100],0x0'))
 reject('cleanup wrong count','51c8',change(0x4f34d2,0x4f34ec,'lea    rbx,[rax+0xc0]'))
 reject('cleanup enters native delete','51c8',change(0x4b9c6a,0x4b9c88,'mov    eax,0x1'))
 # All bytes outside the proved store footprint remain incoming, never implicit zeros.
 for key in ['5148','51c8']:
  extent=0x78 if key=='5148' else 0x100;p.v.EXTENT=extent
  entry=0x54180c if key=='5148' else 0x80133c;cleanup=0x4f3474 if key=='5148' else 0x4f34d2
  for pattern in [0x39,0xbb]:
   original={i:pattern for i in range(extent)};facts,m=p.v.analyze(funcs,entry,original);c,after=p.v.analyze(funcs,cleanup,m)
   p.v.require(after==m,'pattern cleanup');p.v.require(all(m[i]==baseline[key].get(i,pattern) for i in original),'unknown incoming byte preserved')
 print('PASS:',len(passed),'static rejection cases; 4 incoming-pattern cases preserve unknown bytes')
 for x in passed:print('reject:',x)
if __name__=='__main__':main()
