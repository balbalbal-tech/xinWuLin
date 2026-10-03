#!/usr/bin/env python3
import argparse,copy,importlib.util,sys
from pathlib import Path
sys.dont_write_bytecode=True
sp=importlib.util.spec_from_file_location('proof',Path(__file__).with_name('verify_elf.py'));p=importlib.util.module_from_spec(sp);sp.loader.exec_module(p)
def main():
 a=argparse.ArgumentParser();a.add_argument('--elf',required=True,type=Path);args=a.parse_args();elf,functions=p.prepare(args.elf);passed=[]
 def reject(name,entry,site,op,success=True):
  f=copy.deepcopy(functions);f[entry][site]=(f[entry][site][0],op)
  try:p.prove(f,success)
  except (ValueError,TypeError,KeyError):passed.append(name);return
  raise ValueError('accepted mutant '+name)
 reject('wrong child placement',0x868254,0x868264,'add    rax,0x10')
 reject('wrong requested record count',0x870704,0x870723,'mov    esi,0x29')
 reject('unknown initial capacity read',0xf60fc2,0xf60fd5,'mov    eax,DWORD PTR [rax+0x10]')
 reject('wrong allocation byte multiplier',0xf60fc2,0xf60fff,'shl    rax,0x2')
 reject('capacity written elsewhere',0xf60fc2,0xf61028,'mov    DWORD PTR [rax+0xc],edx')
 reject('wrong index initial value',0xf60fc2,0xf6102b,'mov    DWORD PTR [rbp-0x4],0x1')
 reject('second DWORD alias first',0xf60fc2,0xf61066,'mov    DWORD PTR [rdx],eax')
 reject('write past backing',0xf60fc2,0xf61066,'mov    DWORD PTR [rdx+0x8],eax')
 reject('wrong index stride',0xf60fc2,0xf61041,'shl    rdx,0x2')
 reject('wrong root null value',0x868254,0x868274,'mov    QWORD PTR [rax],0x1')
 reject('skip null allocation branch',0xf60fc2,0xf6101f,'jne    f6107e',False)
 reject('fresh release unknown pointer read',0xf60f78,0xf60f88,'mov    rax,QWORD PTR [rax+0x10]')
 reject('release does not zero pointer',0xf60f78,0xf60fa3,'mov    QWORD PTR [rax],0x1')
 reject('release does not zero capacity',0xf60f78,0xf60fae,'mov    DWORD PTR [rax+0x8],0x1')
 reject('null release enters native boundary',0xf60f78,0xf60f8e,'jne    f60fc0',False)
 # A broad surrounding incoming-memory pattern is not implied zero by the narrow object profile.
 for outcome in [True,False]:
  for pattern in [0x39,0xbb]:
   seed={i:pattern for i in range(64)};facts,m,b=p.analyze(functions,0x868254,outcome,seed);c,after,_=p.analyze(functions,0x86827e,outcome,m,b)
   p.require(all(m[i]==pattern and after[i]==pattern for i in range(24,64)),'tail bytes preserved')
 print('PASS:',len(passed),'static rejection cases; 4 source-success/null incoming-tail patterns')
 for name in passed:print('reject:',name)
if __name__=='__main__':main()
