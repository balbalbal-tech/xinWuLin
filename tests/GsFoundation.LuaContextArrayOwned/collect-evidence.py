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
ranges=[('complete producer and its three normal calls',0xf86a67,0xf86ccd),('initial array clearing and first context',0xf8e3bf,0xf8e50c),('allocator including null/free/error branches',0xf8b008,0xf8b09d),('KLua distinct output locations',0xf65093,0xf650ef),('outer current-zero before protected initialization',0xf8e717,0xf8e73c),('closed fresh table normal body',0xf8f6e8,0xf8f79d)]
rows=[{'label':name,'address':hex(start),'endExclusive':hex(end),'hex':read(start,end-start).hex()} for name,start,end in ranges]
out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);(out/'elf-witness.json').write_text(json.dumps({'elfSha256':expected,'ranges':rows},indent=2)+'\n')
asm='# Static selected instructions. Address-qualified names do not infer C++ symbols.\n'
for name,start,end in ranges:
 if start in [0xf86a67,0xf8e3bf,0xf8b008,0xf65093,0xf8e717]:asm+='\n# '+name+'\n'+subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={hex(start)}',f'--stop-address={hex(end)}',str(elf)],text=True).replace(str(elf),'<input>/SO2GameSvrD.decoder-verified.elf')
(out/'selected-instructions.asm').write_text(asm);print(json.dumps({'ranges':len(rows),'originalBytes':sum(len(bytes.fromhex(r['hex'])) for r in rows)}))
