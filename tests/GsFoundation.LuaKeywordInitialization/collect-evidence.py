#!/usr/bin/env python3
from pathlib import Path
import argparse,hashlib,json,struct,subprocess
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args();elf=Path(a.elf);b=elf.read_bytes();sha=lambda x:hashlib.sha256(x).hexdigest();expected='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf';assert sha(b)==expected
ph=struct.unpack_from('<Q',b,32)[0];step,count=struct.unpack_from('<HH',b,54);segments=[]
for i in range(count):
 t,fl,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segments.append((va,off,size))
def read(at,n):
 for va,off,size in segments:
  if va<=at and at-va+n<=size:return b[off+at-va:off+at-va+n]
 raise ValueError(hex(at))
ranges=[('complete original keyword initializer; no exact function symbol',0xf9d5c4,0xf9d620),('bounded caller of strlen then actual intern',0xf8f065,0xf8f099),('startup stack then two buckets then keywords then tag then unclosed f861af',0xf8e518,0xf8e54d)]
rows=[{'label':label,'address':hex(start),'endExclusive':hex(end),'sha256':sha(read(start,end-start)),'hex':read(start,end-start).hex()}for label,start,end in ranges]
words=[]
for i in range(18):
 entry=0x1c1e480+8*i;pointer=struct.unpack('<Q',read(entry,8))[0];raw=bytearray()
 for offset in range(64):
  byte=read(pointer+offset,1);raw+=byte
  if byte==b'\0':break
 else:raise ValueError('No bounded source NUL')
 words.append({'index':i,'entryAddress':hex(entry),'pointerAddress':hex(pointer),'terminatedHex':raw.hex(),'sha256':sha(raw),'field20Dword':(i+3)&255})
raw=read(0x1c1e480,144);table={'address':'0x1c1e480','bytes':144,'sha256':sha(raw),'hex':raw.hex(),'rows':words}
out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);(out/'elf-witness.json').write_text(json.dumps({'elfSha256':expected,'ranges':rows,'pointerTable':table},indent=2)+'\n')
asm='# Bounded original evidence. Nearby symbol+offset labels do not name these functions.\n'
for label,start,end in ranges:
 asm+='\n# '+label+'\n'+subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={hex(start)}',f'--stop-address={hex(end)}',str(elf)],text=True).replace(str(elf),'<input>/SO2GameSvrD.decoder-verified.elf')
(out/'selected-instructions.asm').write_text(asm);print(json.dumps({'ranges':len(rows),'originalCodeBytes':sum(len(bytes.fromhex(r['hex']))for r in rows),'pointerTableBytes':144,'strings':len(words),'stringBytes':sum(len(bytes.fromhex(r['terminatedHex']))for r in words)}))
