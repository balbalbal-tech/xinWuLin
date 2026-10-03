#!/usr/bin/env python3
from pathlib import Path
import argparse,hashlib,json,struct,subprocess
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args();elf=Path(a.elf);b=elf.read_bytes();expected='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf';assert hashlib.sha256(b).hexdigest()==expected
ph=struct.unpack_from('<Q',b,32)[0];step,count=struct.unpack_from('<HH',b,54);segments=[]
for i in range(count):
 t,fl,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segments.append((va,off,size))
def read(at,n):
 for va,off,size in segments:
  if va<=at and at-va+n<=size:return b[off+at-va:off+at-va+n]
 raise ValueError(hex(at))
ranges=[('complete two-bucket initializer',0xf8e994,0xf8ea56),('original numeric and null-pointer prerequisites',0xf8e5d0,0xf8e620),('same receiver accounting initialization',0xf8e6a4,0xf8e6b3),('actual stack bucket keyword tag call order',0xf8e4ed,0xf8e541),('first unresolved eighteen-keyword producer',0xf9d5c4,0xf9d620),('keyword string wrapper and unresolved intern call',0xf8f065,0xf8f099),('string lookup consumer of first bucket',0xf8ed76,0xf8edc0),('pointer and tag lookup consumer of second bucket',0xf8efb2,0xf8f003),('already-audited allocator',0xf8b008,0xf8b09d),('adjacent original release is not NEW Dispose',0xf8ea56,0xf8eacf)]
rows=[{'label':label,'address':hex(start),'endExclusive':hex(end),'hex':read(start,end-start).hex()}for label,start,end in ranges]
out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);(out/'elf-witness.json').write_text(json.dumps({'elfSha256':expected,'ranges':rows},indent=2)+'\n')
asm='# Bounded original evidence. Nearby symbol+offset labels are not original function names.\n'
for label,start,end in ranges:
 asm+='\n# '+label+'\n'+subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={hex(start)}',f'--stop-address={hex(end)}',str(elf)],text=True).replace(str(elf),'<input>/SO2GameSvrD.decoder-verified.elf')
(out/'selected-instructions.asm').write_text(asm);print(json.dumps({'ranges':len(rows),'originalBytes':sum(len(bytes.fromhex(r['hex']))for r in rows)}))
