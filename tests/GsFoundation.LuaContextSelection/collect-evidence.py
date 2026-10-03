#!/usr/bin/env python3
"""Read the fixed original ELF and render bounded instructions; never execute original code."""
from pathlib import Path
import argparse, hashlib, json, struct, subprocess
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args()
elf=Path(a.elf);b=elf.read_bytes();expected='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
assert hashlib.sha256(b).hexdigest()==expected
ph=struct.unpack_from('<Q',b,32)[0];stride,count=struct.unpack_from('<HH',b,54);segments=[]
for i in range(count):
 kind,flags,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*stride)
 if kind==1:segments.append((va,off,size))
def read(at,size):
 for va,off,n in segments:
  if va<=at and at-va+size<=n:return b[off+at-va:off+at-va+size]
 raise ValueError(hex(at))
ranges=[
 ('complete selection leaf',0xf86ce1,0xf86d37),
 ('adjacent current selection getter, not implemented here',0xf86ccd,0xf86ce1),
 ('initializer context allocation and final two-word stores',0xf8e3bf,0xf8e50c),
 ('context creation producer, transitive allocation remains unclosed',0xf86a67,0xf86ccd),
 ('KLua producer call sequence and restore',0xf65093,0xf650ef),
 ('buffer wrapper saves and restores around an unimplemented loader',0xf652c2,0xf6536d),
 ('string wrapper saves and restores around exported lua_dostring',0xf6536e,0xf653ef),
 ('separate tag table allocator',0xf8fef3,0xf8ffac),
 ('separate registry membership tree',0xf6841c,0xf68482)]
rows=[{'label':name,'address':hex(at),'endExclusive':hex(end),'hex':read(at,end-at).hex()} for name,at,end in ranges]
sh=struct.unpack_from('<Q',b,40)[0];stride,count=struct.unpack_from('<HH',b,58);sections=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*stride) for i in range(count)];symbols=[]
for section in sections:
 if section[1]!=11:continue
 names=sections[section[6]];names=b[names[4]:names[4]+names[5]]
 for at in range(section[4],section[4]+section[5],section[9]):
  n,info,other,index,va,size=struct.unpack_from('<IBBHQQ',b,at);name=names[n:names.find(b'\0',n)].decode('ascii')
  if name in ['_ZTV4KLua','lua_dostring','lua_settraphook'] or va==0xf86ce1:symbols.append({'name':name,'address':hex(va),'size':size})
output=Path(a.output_dir);output.mkdir(parents=True,exist_ok=True)
(output/'elf-witness.json').write_text(json.dumps({'elfSha256':expected,'ranges':rows,'dynamicSymbols':symbols},indent=2)+'\n')
asm='# Bounded static disassembly. Nearest symbol+offset is NOT a recovered function name.\n'
for name,at,end in ranges:
 if at in [0xf86ce1,0xf86ccd,0xf65093,0xf8e3bf]:
  asm+='\n# '+name+'\n'+subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={hex(at)}',f'--stop-address={hex(end)}',str(elf)],text=True).replace(str(elf),'<input>/SO2GameSvrD.decoder-verified.elf')
(output/'selected-instructions.asm').write_text(asm)
print(json.dumps({'ranges':len(rows),'originalBytes':sum(len(bytes.fromhex(r['hex'])) for r in rows),'symbols':len(symbols)}))
