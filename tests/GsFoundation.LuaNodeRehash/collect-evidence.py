#!/usr/bin/env python3
from pathlib import Path
import argparse,hashlib,json,struct,subprocess
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args();b=Path(a.elf).read_bytes();sha=lambda v:hashlib.sha256(v).hexdigest();assert sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf';ph=struct.unpack_from('<Q',b,32)[0];step,count=struct.unpack_from('<HH',b,54);segs=[]
for i in range(count):
 t,fl,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segs.append((va,off,size))
def read(at,n):
 for va,off,size in segs:
  if va<=at and at-va+n<=size:return b[off+at-va:off+at-va+n]
 raise ValueError('unmapped ELF address')
def string(at):
 raw=bytearray()
 for i in range(128):
  c=read(at+i,1)[0]
  if c==0:return bytes(raw)
  raw.append(c)
 raise ValueError('static string exceeds source audit limit')
ranges=[('node-array exact allocation and publication',0xf8f587,0xf8f6e8),('count nonnil values and rehash iteration',0xf8f819,0xf8f9bc),('allocation and source free wrapper',0xf8b008,0xf8b09d),('same-node main-position dispatch',0xf8f0dc,0xf8f1b9),('actual string chain lookup',0xf8f2c6,0xf8f344),('source typed-key equality',0xf8b0c6,0xf8b1b5),('host post-cold call order',0xf67f46,0xf67fe7),('base opening wrapper',0xf96bd0,0xf96c28),('actual registration loop',0xf9fb53,0xf9fbc1),('context lookup and signed auxiliary branch',0xf929ba,0xf92aa2),('nil/function tag selector',0xf900d8,0xf90115),('global capture and final pop',0xf86223,0xf86274),('global lookup and null-method write branches',0xf92c3d,0xf92d59),('setter through collision/firstfree boundary',0xf8f9bc,0xf8fb98)]
rows=[];asm=['# Fixed original static evidence. Nearby symbol labels are not recovered function names.']
for label,start,end in ranges:
 raw=read(start,end-start);rows.append({'label':label,'address':hex(start),'endExclusive':hex(end),'sha256':sha(raw),'hex':raw.hex()})
 text=subprocess.check_output(['objdump','-d','-Mintel','--start-address='+hex(start),'--stop-address='+hex(end),a.elf],text=True).replace(str(a.elf),'<input>/SO2GameSvrD.decoder-verified.elf');asm+=['\n# '+label,text]
entries=[]
for i in range(35):
 at=0x1c1dd80+i*16;name,fn=struct.unpack('<QQ',read(at,16));raw=string(name);entries.append({'index':i,'recordAddress':hex(at),'nameAddress':hex(name),'name':raw.decode('ascii'),'nameNulHex':(raw+b'\0').hex(),'functionAddress':hex(fn),'recordHex':read(at,16).hex()})
data={'address':'0x1c1dd80','count':35,'recordBytes':16,'sha256':sha(read(0x1c1dd80,560)),'entries':entries}
out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);(out/'elf-witness.json').write_text(json.dumps({'sourceSha256':sha(b),'ranges':rows,'registrationTable':data,'nextWrapperStrings':[{'address':hex(at),'nulHex':(string(at)+b'\0').hex()}for at in [0x15805a0,0x15805a8]],'jumpTables':[{'address':hex(at),'hex':read(at,32).hex(),'stringType':3,'stringTarget':hex(at+struct.unpack('<i',read(at+12,4))[0])}for at in [0x157f7f8,0x157f4bc]]},indent=2)+'\n');(out/'selected-instructions.asm').write_text('\n'.join(asm)+'\n')
