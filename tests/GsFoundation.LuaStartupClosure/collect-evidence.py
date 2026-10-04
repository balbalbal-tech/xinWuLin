#!/usr/bin/env python3
from pathlib import Path
import argparse,hashlib,json,struct,subprocess
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args();elf=Path(a.elf);b=elf.read_bytes();sha=lambda x:hashlib.sha256(x).hexdigest();expected='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf';assert sha(b)==expected;ph=struct.unpack_from('<Q',b,32)[0];step,count=struct.unpack_from('<HH',b,54);segments=[]
for i in range(count):
 t,fl,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segments.append((va,off,size))
def read(at,n):
 for va,off,size in segments:
  if va<=at and at-va+n<=size:return b[off+at-va:off+at-va+n]
 raise ValueError(hex(at))
ranges=[('complete startup wrapper stores no executed callback',0xf85b35,0xf85b60),('closure wrapper assigns function and kind after push returns',0xf92498,0xf924d7),('actual closure capture and stack producer',0xf923ae,0xf92498),('complete closure allocation and chain publication',0xf89ce4,0xf89d75),('actual root48 null producer',0xf8e644,0xf8e650),('actual startup fixed identity and following global write',0xf8e55e,0xf8e589),('unexecuted diagnostic function body',0xf8e328,0xf8e38b),('already recovered full-stack error prefix',0xf88cca,0xf88d78),('already recovered allocator normal/error boundaries',0xf8b008,0xf8b09d),('actual outer protected invocation call',0xf8e725,0xf8e753),('actual protected function with setjmp and indirect call',0xf89b9d,0xf89ce4)];rows=[{'label':label,'address':hex(start),'endExclusive':hex(end),'sha256':sha(read(start,end-start)),'hex':read(start,end-start).hex()}for label,start,end in ranges];literals=[]
for address in [0x157f7d0,0x157f7dd,0x157f7e8]:
 literal=read(address,80).split(b'\0',1)[0]+b'\0';literals.append({'address':hex(address),'hex':literal.hex(),'sha256':sha(literal)})
out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);(out/'elf-witness.json').write_text(json.dumps({'elfSha256':expected,'ranges':rows,'literals':literals},indent=2)+'\n');asm='# Bounded original evidence. Neighboring symbols do not name these functions.\n'
for label,start,end in ranges:asm+='\n# '+label+'\n'+subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={hex(start)}',f'--stop-address={hex(end)}',str(elf)],text=True).replace(str(elf),'<input>/SO2GameSvrD.decoder-verified.elf')
(out/'selected-instructions.asm').write_text(asm);print(json.dumps({'ranges':len(rows),'originalCodeBytes':sum(len(bytes.fromhex(r['hex']))for r in rows),'literalBytes':sum(len(bytes.fromhex(r['hex']))for r in literals)}))
