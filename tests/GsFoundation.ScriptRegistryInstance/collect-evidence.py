#!/usr/bin/env python3
"""Read-only ELF collector. No original code is executed; objdump only renders selected instructions."""
from pathlib import Path
import argparse,hashlib,json,struct,subprocess
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args();elf=Path(a.elf);b=elf.read_bytes();expected='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf';assert hashlib.sha256(b).hexdigest()==expected
ph=struct.unpack_from('<Q',b,32)[0];n,count=struct.unpack_from('<HH',b,54);segs=[]
for i in range(count):
 t,flags,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*n)
 if t==1:segs.append((va,off,size))
def read(at,size):
 for va,off,n in segs:
  if va<=at and at-va+size<=n:return b[off+at-va:off+at-va+size]
 raise ValueError(hex(at))
# Complete pure lookup closure plus bounded normal producer/lifetime boundaries, not the VM call graph.
ranges=[
('startup reset re-create and binding before discovery',0x4aff4f,0x4affa4),('global receiver constructor argument',0x4b9b66,0x4b9b7a),('sort wrapper constructor',0x6f58c4,0x6f58eb),('host allocation wrapper',0x6f5906,0x6f596b),
('host constructor',0xf67e58,0xf67eec),('host state initialization',0xf67f46,0xf67fe7),('registration producer',0xf68186,0xf682ef),
('KLua allocation',0xf651e4,0xf65240),('KLua constructor',0xf65000,0xf65139),('KLua reset',0xf67678,0xf676e5),('KLua reference insertion',0xf67d0c,0xf67d59),('load flag and name setter',0xf68748,0xf68785),
('membership wrapper',0x6f654c,0x6f658d),('membership query',0xf6841c,0xf68482),('producer boolean wrapper',0x6f60f2,0x6f613c),('lazy load path',0xf68302,0xf683ea),
('host release',0xf67fe8,0xf680ed),('KLua destructor chain',0xf6513a,0xf651e4),('replacement registration',0xf684a0,0xf68564),
('state allocation first boundary',0xf8e590,0xf8e5c4),('protected initializer call',0xf8e717,0xf8e753),('stack-size interpretation and extra state fields',0xf8e38b,0xf8e409),
('reference context growth and allocation',0xf86a67,0xf86ccd),('runtime row allocator matching upstream newtag',0xf8fef3,0xf8ffac),('runtime row clear matching tag entry',0xf8fdda,0xf8fe40),('reference selection leaf',0xf86ce1,0xf86d37),('adjusted stack argument consumption',0xf8e50c,0xf8e51d),('extra context table allocation boundary',0xf8f6e8,0xf8f71c),('reference clear admission',0xf86d37,0xf86d66),
('actual allocator/error boundary',0xf8b008,0xf8b09d),('three exported hook setters',0xf870de,0xf8716e),
('query map end wrapper',0xf68942,0xf6895c),('query iterator inequality',0xf6895c,0xf6897e),('query find wrapper',0xf689d6,0xf689fb),('query tree root',0xf68bc2,0xf68bd4),
('query end iterator',0xf68c00,0xf68c2c),('query exact find',0xf68cba,0xf68d70),('query iterator equality',0xf68dc6,0xf68de8),('query iterator constructor/end pointer',0xf68ffc,0xf69028),
('query lower bound and final key',0xf6905e,0xf6911c),('query left right fields',0xf68f52,0xf68f76),('query key helpers',0xf6975a,0xf697aa),('query key address',0xf69bc4,0xf69bd6),('query unsigned comparator',0x45d3a8,0x45d3cb),('original path hash',0xf5680b,0xf568b7)]
rows=[{'label':name,'address':hex(at),'endExclusive':hex(end),'hex':read(at,end-at).hex()} for name,at,end in ranges]
strings=[]
for at in [0x157f080,0x157fcf9,0x15805a0,0x15805a8,0x157f99b]:
 data=bytearray()
 for n in range(100):
  v=read(at+n,1);data+=v
  if v==b'\0':break
 strings.append({'address':hex(at),'hex':data.hex(),'ascii':data[:-1].decode('ascii')})
sh=struct.unpack_from('<Q',b,40)[0];n,count=struct.unpack_from('<HH',b,58);sections=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*n) for i in range(count)];namesWanted={'g_LuaScript','_ZN11KSortScriptD1Ev','_ZTV4KLua','lua_dofile','lua_dostring','lua_setcallhook','lua_setlinehook','lua_settraphook','luaO_nilobject','luaO_typenames','_Znam','_ZdaPv','__libc_realloc'};symbols=[]
for sec in sections:
 if sec[1]!=11:continue
 st=sections[sec[6]];text=b[st[4]:st[4]+st[5]]
 for off in range(sec[4],sec[4]+sec[5],sec[9]):
  name,info,other,ndx,va,size=struct.unpack_from('<IBBHQQ',b,off);end=text.find(b'\0',name);name=text[name:end].decode('ascii')
  if name in namesWanted:symbols.append({'name':name,'address':hex(va),'size':size})
slots=[{'slot':hex(slot),'target':hex(struct.unpack('<Q',read(0x1c26ef0+slot,8))[0])} for slot in [0,8,0x10,0x20,0x48,0x50]]
output=Path(a.output_dir);output.mkdir(parents=True,exist_ok=True);(output/'elf-witness.json').write_text(json.dumps({'elfSha256':expected,'ranges':rows,'strings':strings,'dynamicSymbols':sorted(symbols,key=lambda x:x['name']),'KLuaVtableAddressPoint':'0x1c26ef0','slots':slots},indent=2)+'\n')
selected={0x4b9b66,0x6f58c4,0xf67f46,0xf68186,0xf65000,0xf67678,0x6f654c,0xf6841c,0xf8e38b,0xf870de}
disassembly='# Static original selected instructions. Nearest symbol plus offset is not a recovered method name.\n'
for name,at,end in ranges:
 if at in selected:disassembly+='\n# '+name+'\n'+subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={hex(at)}',f'--stop-address={hex(end)}',str(elf)],text=True).replace(str(elf),'<input>/SO2GameSvrD.decoder-verified.elf')
(output/'selected-instructions.asm').write_text(disassembly)
print(json.dumps({'ranges':len(rows),'originalBytes':sum(len(bytes.fromhex(x['hex'])) for x in rows),'symbols':len(symbols),'strings':len(strings),'slots':len(slots)}))
