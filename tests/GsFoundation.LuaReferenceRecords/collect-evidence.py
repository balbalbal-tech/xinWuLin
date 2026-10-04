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
ranges=[('complete reference record save and stack pop',0xf86477,0xf86606),('complete negative guard and free-list release',0xf86763,0xf867b2),('three actual initial receiver field stores',0xf8e679,0xf8e6a4),('already recovered growvector normal and error branches',0xf8af60,0xf8b008),('already recovered allocator normal/error boundaries',0xf8b008,0xf8b09d),('actual startup new table then reference mode1',0xf8e548,0xf8e55e),('already recovered actual table-to-stack producer',0xf861af,0xf86223)];rows=[{'label':label,'address':hex(start),'endExclusive':hex(end),'sha256':sha(read(start,end-start)),'hex':read(start,end-start).hex()}for label,start,end in ranges];literal=read(0x157f120,64).split(b'\0',1)[0]+b'\0';assert literal==b'reference table overflow\0';out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);(out/'elf-witness.json').write_text(json.dumps({'elfSha256':expected,'ranges':rows,'errorLiteral':{'address':'0x157f120','hex':literal.hex(),'sha256':sha(literal)}},indent=2)+'\n');asm='# Bounded original evidence. Neighboring symbols do not name these functions.\n'
for label,start,end in ranges:asm+='\n# '+label+'\n'+subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={hex(start)}',f'--stop-address={hex(end)}',str(elf)],text=True).replace(str(elf),'<input>/SO2GameSvrD.decoder-verified.elf')
(out/'selected-instructions.asm').write_text(asm);print(json.dumps({'ranges':len(rows),'originalCodeBytes':sum(len(bytes.fromhex(r['hex']))for r in rows),'literalBytes':len(literal)}))
