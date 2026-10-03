#!/usr/bin/env python3
import argparse,copy,importlib.util,sys
from pathlib import Path
sys.dont_write_bytecode=True
s=importlib.util.spec_from_file_location('proof',Path(__file__).with_name('verify_elf.py'));m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);a=p.parse_args();v,elf,functions=m.prepare(a.elf);base,mem=v.analyze(functions,0x4f3438);clean,after=v.analyze(functions,0x4f3456,mem);count=0
for name,entry,site,h,op in [
 ('placement',0x4f3438,0x4f3448,'4883c010','add    rax,0x10'),
 ('color_value',0x4f9c5e,0x4f9c7d,'c7400801000000','mov    DWORD PTR [rax+0x8],0x1'),
 ('clear_unknown_prefix',0x4f9c5e,0x4f9c7d,'c7400000000000','mov    DWORD PTR [rax+0x0],0x0'),
 ('root_not_null',0x4f9c5e,0x4f9c88,'48c7401001000000','mov    QWORD PTR [rax+0x10],0x1'),
 ('left_self_identity',0x4fce44,0x4fce67,'488d500c','lea    rdx,[rax+0xc]'),
 ('cleanup_placement',0x4f3456,0x4f3466,'4883c010','add    rax,0x10'),
 ('read_unknown_padding',0x4f65f6,0x4f6602,'488b400c','mov    rax,QWORD PTR [rax+0xc]'),
 ('force_nonempty_cleanup',0x4f658c,0x4f65f1,'ebab','jmp    4f659e'),
]:
 f=copy.deepcopy(functions);f[entry][site]=(h,op)
 try:
  c,b=v.analyze(f,0x4f3438);d,end=v.analyze(f,0x4f3456,b);v.require(c==base and b==mem and d==clean and end==after,'source semantic contract changed')
 except ValueError:count+=1;print('PASS negative model:',name)
 else:raise AssertionError('accepted mutation: '+name)
for name,value in [('unknown',None),('nonnull',1)]:
 b=copy.deepcopy(mem)
 if value is None:del b[0x28]
 else:b[0x28]=value
 try:v.analyze(functions,0x4f3456,b)
 except ValueError:count+=1;print('PASS negative fresh precondition:',name)
 else:raise AssertionError('accepted bad cleanup state')
for seed in (0x39,0xbb):
 incoming={i:(seed+i)%256 for i in range(0x48)};c,b=v.analyze(functions,0x4f3438,incoming);v.require(c==base and all(b[i]==incoming[i] for i in incoming if i not in mem),'unwritten bytes not preserved');print('PASS incoming-byte preservation:',seed)
print(f'PASS: {count} static negative cases and 2 incoming-byte preservation patterns')
