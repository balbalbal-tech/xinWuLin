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
ranges=[('complete initial context array and slot0 producer block',0xf8e3bf,0xf8e50c),('actual root50 null field store',0xf8e650,0xf8e65c),('actual b0 initial accounting field store',0xf8e6a4,0xf8e6b3),('intervening receiver stores contain no omitted call',0xf8e650,0xf8e6b3),('reused actual fresh table header producer',0xf8f6e8,0xf8f79d),('reused actual node allocation and initialization',0xf8f587,0xf8f6e8),('reused allocator normal and error boundary',0xf8b008,0xf8b09d),('original normal receiver allocation and null check',0xf8e590,0xf8e5c4)];rows=[{'label':label,'address':hex(start),'endExclusive':hex(end),'sha256':sha(read(start,end-start)),'hex':read(start,end-start).hex()}for label,start,end in ranges];literals=[]
out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);(out/'elf-witness.json').write_text(json.dumps({'elfSha256':expected,'ranges':rows,'literals':literals},indent=2)+'\n');asm='# Bounded original evidence. Neighboring symbols do not name these functions.\n'
for label,start,end in ranges:asm+='\n# '+label+'\n'+subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={hex(start)}',f'--stop-address={hex(end)}',str(elf)],text=True).replace(str(elf),'<input>/SO2GameSvrD.decoder-verified.elf')
(out/'selected-instructions.asm').write_text(asm);print(json.dumps({'ranges':len(rows),'originalCodeBytes':sum(len(bytes.fromhex(r['hex']))for r in rows),'literalBytes':sum(len(bytes.fromhex(r['hex']))for r in literals)}))
