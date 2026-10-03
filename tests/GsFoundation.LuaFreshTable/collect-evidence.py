#!/usr/bin/env python3
"""Static bounded ELF reader; no original GS, native function, Lua runtime or script runs."""
from pathlib import Path
import argparse,hashlib,json,struct,subprocess
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args()
elf=Path(a.elf);b=elf.read_bytes();expected='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf';assert hashlib.sha256(b).hexdigest()==expected
ph=struct.unpack_from('<Q',b,32)[0];stride,count=struct.unpack_from('<HH',b,54);segments=[]
for i in range(count):
 t,fl,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*stride)
 if t==1:segments.append((va,off,size))
def read(at,size):
 for va,off,n in segments:
  if va<=at and at-va+size<=n:return b[off+at-va:off+at-va+size]
 raise ValueError(hex(at))
def string(at):
 data=bytearray()
 for i in range(128):
  data+=read(at+i,1)
  if data[-1]==0:return {'address':hex(at),'hex':data.hex(),'ascii':data[:-1].decode('ascii')}
 raise ValueError('unbounded string')
ranges=[
 ('complete fresh table producer',0xf8f6e8,0xf8f79d),
 ('complete node vector helper',0xf8f587,0xf8f6e8),
 ('complete strict power of two helper',0xf8b0a0,0xf8b0c6),
 ('allocator normal and error branches',0xf8b008,0xf8b09d),
 ('error message and transfer boundaries',0xf89a38,0xf89b9d),
 ('receiver allocation and prerequisite root/accounting initialization',0xf8e590,0xf8e753),
 ('initial context first table size16',0xf8e4d1,0xf8e50c),
 ('additional context table size16',0xf86bdc,0xf86c19),
 ('later collector table-chain consumer, not implemented',0xf8a8c6,0xf8a93e),
 ('later table free routine, not implemented',0xf8f79d,0xf8f819)]
rows=[{'label':name,'address':hex(at),'endExclusive':hex(end),'hex':read(at,end-at).hex()} for name,at,end in ranges]
sh=struct.unpack_from('<Q',b,40)[0];stride,count=struct.unpack_from('<HH',b,58);sections=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*stride) for i in range(count)];symbols=[]
for sec in sections:
 if sec[1]!=11:continue
 names=sections[sec[6]];names=b[names[4]:names[4]+names[5]]
 for at in range(sec[4],sec[4]+sec[5],sec[9]):
  n,info,other,index,va,size=struct.unpack_from('<IBBHQQ',b,at);name=names[n:names.find(b'\0',n)].decode('ascii')
  if name in ['_ZdaPv','__libc_realloc','longjmp','fopen','fwrite','fclose','luaO_typenames'] or va in [0xf8f6e8,0xf8f587,0xf8b0a0]:symbols.append({'name':name,'address':hex(va),'size':size})
strings=[string(0x157f842),string(0x157f448)];types=[]
for index in [1,4]:
 address=struct.unpack('<Q',read(0x1c1dc60+index*8,8))[0];types.append({'index':index,'pointerAddress':hex(0x1c1dc60+index*8),**string(address)})
o=Path(a.output_dir);o.mkdir(parents=True,exist_ok=True)
(o/'elf-witness.json').write_text(json.dumps({'elfSha256':expected,'ranges':rows,'dynamicSymbols':symbols,'errorStrings':strings,'typeNames':types},indent=2)+'\n')
asm='# Static bounded instructions. Nearest-symbol labels are not recovered function names.\n'
for name,at,end in ranges:
 if at in [0xf8f6e8,0xf8f587,0xf8b0a0,0xf8b008,0xf89a38,0xf8a8c6]:
  asm+='\n# '+name+'\n'+subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={hex(at)}',f'--stop-address={hex(end)}',str(elf)],text=True).replace(str(elf),'<input>/SO2GameSvrD.decoder-verified.elf')
(o/'selected-instructions.asm').write_text(asm)
print(json.dumps({'ranges':len(rows),'originalBytes':sum(len(bytes.fromhex(r['hex'])) for r in rows),'symbols':len(symbols),'typeNames':len(types),'errorStrings':len(strings)}))
