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
ranges=[('userdata nine-entry caller and following reference boundary',0xf991fb,0xf9929e),('actual negative stack index resolution',0xf84bcc,0xf84c0e),('two-word stack duplication and limit order',0xf85365,0xf853d9),('closure nup wrapper',0xf85b35,0xf85b60),('closure allocation publication and charge',0xf89ce4,0xf89d75),('one-upvalue consume copy and function writes',0xf923ae,0xf924d7),('stack limit failure prefixes',0xf88cca,0xf88d78),('global assignment captured pop',0xf86223,0xf86274),('string C wrapper and push',0xf85a6a,0xf85b35),('global actual value copy layers',0xf92c3d,0xf92d55),('key-placement collision and relocation',0xf8f9bc,0xf8fb90)]
rows=[];asm=['# Fixed original static evidence. Nearby symbol labels are not recovered function names.']
for label,start,end in ranges:
 raw=read(start,end-start);rows.append({'label':label,'address':hex(start),'endExclusive':hex(end),'sha256':sha(raw),'hex':raw.hex()})
 text=subprocess.check_output(['objdump','-d','-Mintel','--start-address='+hex(start),'--stop-address='+hex(end),a.elf],text=True).replace(str(a.elf),'<input>/SO2GameSvrD.decoder-verified.elf');asm+=['\n# '+label,text]
entries=[]
for i in range(35):
 at=0x1c1dd80+i*16;name,fn=struct.unpack('<QQ',read(at,16));raw=string(name);entries.append({'index':i,'recordAddress':hex(at),'nameAddress':hex(name),'name':raw.decode('ascii'),'nameNulHex':(raw+b'\0').hex(),'functionAddress':hex(fn),'recordHex':read(at,16).hex()})
data={'address':'0x1c1dd80','count':35,'recordBytes':16,'sha256':sha(read(0x1c1dd80,560)),'entries':entries}
out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);(out/'elf-witness.json').write_text(json.dumps({'sourceSha256':sha(b),'ranges':rows,'registrationTable':data,'nextWrapperStrings':[{'address':hex(at),'nulHex':(string(at)+b'\0').hex()}for at in [0x15805a0,0x15805a8]],'compatibilityNames':[{'index':i,'recordHex':read(0x1c1dd40+16*i,16).hex(),'nameAddress':hex(struct.unpack('<Q',read(0x1c1dd40+16*i,8))[0]),'nulHex':(string(struct.unpack('<Q',read(0x1c1dd40+16*i,8))[0])+b'\0').hex()}for i in range(4)],'hostRegistrationTable':[{'index':i,'recordAddress':hex(0x1c1e080+16*i),'recordHex':read(0x1c1e080+16*i,16).hex(),'nameAddress':hex(struct.unpack('<Q',read(0x1c1e080+16*i,8))[0]),'nulHex':(string(struct.unpack('<Q',read(0x1c1e080+16*i,8))[0])+b'\0').hex(),'name':string(struct.unpack('<Q',read(0x1c1e080+16*i,8))[0]).decode('ascii'),'functionAddress':hex(struct.unpack('<Q',read(0x1c1e080+16*i+8,8))[0])}for i in range(11)],'userdataRegistrationTable':[{'index':i,'recordAddress':hex(0x1c1e140+16*i),'recordHex':read(0x1c1e140+16*i,16).hex(),'nameAddress':hex(struct.unpack('<Q',read(0x1c1e140+16*i,8))[0]),'nulHex':(string(struct.unpack('<Q',read(0x1c1e140+16*i,8))[0])+b'\0').hex(),'name':string(struct.unpack('<Q',read(0x1c1e140+16*i,8))[0]).decode('ascii'),'functionAddress':hex(struct.unpack('<Q',read(0x1c1e140+16*i+8,8))[0])}for i in range(9)],'inputName':{'pointerAddress':'0x1c1e060','pointerHex':read(0x1c1e060,8).hex(),'address':hex(struct.unpack('<Q',read(0x1c1e060,8))[0]),'nulHex':(string(struct.unpack('<Q',read(0x1c1e060,8))[0])+b'\0').hex()},'jumpTables':[{'address':hex(at),'hex':read(at,32).hex(),'stringType':3,'stringTarget':hex(at+struct.unpack('<i',read(at+12,4))[0])}for at in [0x157f7f8,0x157f4bc]]},indent=2)+'\n');(out/'selected-instructions.asm').write_text('\n'.join(asm)+'\n')
