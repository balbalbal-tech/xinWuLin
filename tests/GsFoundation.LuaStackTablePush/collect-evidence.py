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
ranges=[('complete new-table-to-stack function',0xf861af,0xf86223),('complete capacity/error-prefix helper, no allocator or successful growth',0xf88cca,0xf88d78),('next unclosed error function and actual calls',0xf89a38,0xf89a75),('actual startup ordering',0xf8e518,0xf8e55e),('already implemented stack allocation and initial positions',0xf88c20,0xf88cca),('already implemented fresh table zero request producer',0xf8f6e8,0xf8f79d)]
rows=[{'label':label,'address':hex(start),'endExclusive':hex(end),'sha256':sha(read(start,end-start)),'hex':read(start,end-start).hex()}for label,start,end in ranges];text=read(0x157f3bc,15);assert text==b'stack overflow\0';out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);(out/'elf-witness.json').write_text(json.dumps({'elfSha256':expected,'ranges':rows,'errorLiteral':{'address':'0x157f3bc','hex':text.hex(),'sha256':sha(text)}},indent=2)+'\n');asm='# Bounded original evidence; neighboring symbols are not function names.\n'
for label,start,end in ranges:asm+='\n# '+label+'\n'+subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={hex(start)}',f'--stop-address={hex(end)}',str(elf)],text=True).replace(str(elf),'<input>/SO2GameSvrD.decoder-verified.elf')
(out/'selected-instructions.asm').write_text(asm);print(json.dumps({'ranges':len(rows),'originalCodeBytes':sum(len(bytes.fromhex(r['hex']))for r in rows),'errorLiteralBytes':len(text)}))
