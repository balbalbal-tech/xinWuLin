#!/usr/bin/env python3
"""Negative symbolic-model contracts and preserved incoming unknown bytes."""
import argparse,copy,importlib.util,sys
from pathlib import Path
sys.dont_write_bytecode=True
s=importlib.util.spec_from_file_location('proof',Path(__file__).with_name('verify_elf.py'));v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);a=p.parse_args();elf=v.load('reader',v.ROOT/'tools/gs_network/verify_elf.py').Elf(a.elf);funcs={start:v.decode(elf,a.elf,start,end) for start,end in v.RANGES.items()}
ctor,memory=v.analyze(funcs,0x761718);cleanup,after=v.analyze(funcs,0x76185c,memory);checks=0
mutations=[
 ('small_count',0x761718,0x761746,'41bc17000000','mov    r12d,0x17'),
 ('record_count',0x761718,0x7617db,'bbb6030000','mov    ebx,0x3b6'),
 ('small_stride',0x761718,0x761756,'4983c514','add    r13,0x14'),
 ('record_stride',0x761718,0x7617ea,'4983c418','add    r12,0x18'),
 ('write_unknown_record_prefix',0x776d26,0x776d32,'c74000ffffffff','mov    DWORD PTR [rax+0x0],0xffffffff'),
 ('record_sentinel_zero',0x776d26,0x776d32,'c7401000000000','mov    DWORD PTR [rax+0x10],0x0'),
 ('skip_tail_constructor',0x761718,0x76180a,'0f1f440000','nop'),
 ('neighbor_root_write',0x761718,0x76181e,'c780f44c000000000000','mov    DWORD PTR [rax+0x4cf4],0x0'),
 ('tree_self_target',0x4fcc78,0x4fcc9b,'488d500c','lea    rdx,[rax+0xc]'),
 ('cleanup_stride',0x76185c,0x7618ef,'4883eb30','sub    rbx,0x30'),
]
for name,entry,site,h,op in mutations:
 f=copy.deepcopy(funcs);f[entry][site]=(h,op)
 try:
  c,m=v.analyze(f,0x761718);d,end=v.analyze(f,0x76185c,m)
  v.require(c==ctor and d==cleanup and m==memory and end==after,'semantic contract changed')
 except ValueError:checks+=1;print('PASS negative model:',name)
 else:raise AssertionError('mutation accepted: '+name)
for name,offset,poison in [('tail_nonnull',0x4ce0,1),('small_nonnull',0x50,1),('tree_nonnull',0x28,1),('tail_unknown',0x4ce0,None),('small_unknown',0x50,None),('tree_unknown',0x28,None)]:
 m=copy.deepcopy(memory)
 if poison is None:del m[offset]
 else:
  for i in range(8):m[offset+i]=(poison>>(8*i))&255
 try:v.analyze(funcs,0x76185c,m)
 except ValueError:checks+=1;print('PASS negative fresh precondition:',name)
 else:raise AssertionError('nonfresh/unknown cleanup accepted: '+name)
for seed in (0x25,0xd3):
 prior={i:(i+seed)%256 for i in range(v.EXTENT)};c,m=v.analyze(funcs,0x761718,prior)
 v.require(c==ctor,'incoming byte affects construction');v.require(all(m[i]==prior[i] for i in prior if i not in memory),'unwritten source bytes changed');v.require(all(m[i]==memory[i] for i in memory),'proved source values differ')
 print('PASS: arbitrary incoming pattern preserves every unwritten byte, seed',seed)
print(f'PASS: {checks} static negative cases and 2 incoming-byte preservation checks; original code never executed')
