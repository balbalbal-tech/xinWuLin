#!/usr/bin/env python3
from pathlib import Path
import argparse,json,hashlib,struct,subprocess
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args();b=Path(a.elf).read_bytes();sha=lambda x:hashlib.sha256(x).hexdigest();assert sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf';ph=struct.unpack_from('<Q',b,32)[0];step,count=struct.unpack_from('<HH',b,54);seg=[]
for i in range(count):
 t,fl,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:seg.append((va,off,size))
def read(at,n):
 for va,off,size in seg:
  if va<=at and at-va+n<=size:return b[off+at-va:off+at-va+n]
 raise ValueError('Unmapped ELF address')
ranges=[('original receiver allocation, cold stores and normal/error tail',0xf8e590,0xf8e773),('protected wrapper with original unexecuted setjmp/error path',0xf89b9d,0xf89ce4),('complete fixed initializer',0xf8e38b,0xf8e590),('stack-limit restore leaf, audit only',0xf88d78,0xf88dd9),('global setter capture and final pop',0xf86223,0xf86274),('context lookup; startup zero and source-null dependency branch only',0xf9287c,0xf92aa2),('value tag selector; original nil1 branch only',0xf900d8,0xf90115),('global write; initial null-tag branch only',0xf92c3d,0xf92e23)]
rows=[];asm=['# Original scoped evidence; nearby symbol+offset labels are not recovered function names.']
for label,start,end in ranges:
 raw=read(start,end-start);rows.append({'label':label,'address':hex(start),'endExclusive':hex(end),'sha256':sha(raw),'hex':raw.hex()});text=subprocess.check_output(['objdump','-d','-Mintel','--start-address='+hex(start),'--stop-address='+hex(end),a.elf],text=True).replace(str(a.elf),'<input>/SO2GameSvrD.decoder-verified.elf');asm+=['\n# '+label,text]
data=[{'label':'actual nil singleton','address':'0x157f470','hex':read(0x157f470,16).hex()},{'label':'fixed global name including NUL','address':'0x157f7e8','hex':read(0x157f7e8,14).hex()}]
out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);(out/'elf-witness.json').write_text(json.dumps({'sourceSha256':sha(b),'ranges':rows,'data':data},indent=2)+'\n');(out/'selected-instructions.asm').write_text('\n'.join(asm)+'\n')
