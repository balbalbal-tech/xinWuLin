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
ranges=[('complete string identity lookup',0xf8f2c6,0xf8f344),('complete setter; only string-key nil-main or existing identity branches implemented',0xf8f9bc,0xf8fb98),('main-position selector; only source string3 branch admitted',0xf8f0dc,0xf8f1b9),('typed equality; only type mismatch and string3 identity admitted',0xf8b0c6,0xf8b1b5),('caller local key and actual returned value copy',0xf92d15,0xf92d54)]
rows=[];asm=['# Original scoped evidence; nearby symbol+offset labels are not recovered function names.']
for label,start,end in ranges:
 raw=read(start,end-start);rows.append({'label':label,'address':hex(start),'endExclusive':hex(end),'sha256':sha(raw),'hex':raw.hex()});text=subprocess.check_output(['objdump','-d','-Mintel','--start-address='+hex(start),'--stop-address='+hex(end),a.elf],text=True).replace(str(a.elf),'<input>/SO2GameSvrD.decoder-verified.elf');asm+=['\n# '+label,text]
data=[{'label':'typed equality switch','address':'0x157f4bc','hex':read(0x157f4bc,32).hex()},{'label':'main-position switch','address':'0x157f7f8','hex':read(0x157f7f8,32).hex()},{'label':'actual nil singleton','address':'0x157f470','hex':read(0x157f470,16).hex()}]
out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);(out/'elf-witness.json').write_text(json.dumps({'sourceSha256':sha(b),'ranges':rows,'data':data},indent=2)+'\n');(out/'selected-instructions.asm').write_text('\n'.join(asm)+'\n')
