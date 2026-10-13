#!/usr/bin/env python3
'''Capture only named source ranges; original ELF is data, never executed.'''
from pathlib import Path
import hashlib,struct,subprocess,re,json,sqlite3
H=Path(__file__).resolve().parent;R=H.parent;E=R/'gs-sync-static-20261013/SO2GameSvrD.unpacked.elf';b=E.read_bytes()
assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
p=struct.unpack_from('<Q',b,32)[0];e,n=struct.unpack_from('<HH',b,54);loads=[struct.unpack_from('<IIQQQQQQ',b,p+e*i) for i in range(n)]
def at(a,n):
 for t,f,o,v,_,z,m,al in loads:
  if t==1 and v<=a and a+n<=v+z:return b[o+a-v:o+a-v+n]
 raise ValueError(hex(a))
ranges={
'modifier_constructor':(0x6483e4,0x64844a),'global_functions_constructor':(0x4bf784,0x4bf81a),'global_constructor_binding':(0x4b9b08,0x4b9b37),'static_initializer_wrapper':(0x4b9c55,0x4b9c6a),'static_initializer_gate':(0x4b3dbb,0x4b3df6),
'aoi_dispatch':(0x64844a,0x64863a),'region_fanout':(0x6d1478,0x6d16a4),'modifier_dispatch':(0x650380,0x650457),'s2c34_builder':(0x64c262,0x64c3ff),'npc_pool':(0x4bb42e,0x4bb46b),'player_pool':(0x4d4f3c,0x4d4f79),'secondary_pool':(0x4d53e0,0x4d541d),'player_flag4':(0x4d49b8,0x4d49dc),'list_head':(0x4f23a8,0x4f23c2),'list_next':(0x4f230c,0x4f2343),'npc_kind_true':(0x5d74e8,0x5d74f7),'player_kind_true':(0x4f2ede,0x4f2eed),'npc_kind_false':(0x4b9eaa,0x4b9eb9),'modifier_25':(0x64a6a0,0x64a78f),'modifier_6d':(0x64ab20,0x64abab),'sender_binding_prefix':(0x67b1c8,0x67b211)}
manifest=[]
for name,(s,t) in ranges.items():
 a=subprocess.check_output(['objdump','-d','-M','intel',f'--start-address={s}',f'--stop-address={t}',str(E)],text=True);a=re.sub(' <[^>]*>','',a);(H/'asm'/f'{name}.asm').write_text(a)
 manifest.append({'name':name,'path':f'asm/{name}.asm','start':hex(s),'end_exclusive':hex(t),'code_sha256':hashlib.sha256(at(s,t-s)).hexdigest(),'asm_sha256':hashlib.sha256(a.encode()).hexdigest()})
so=struct.unpack_from('<Q',b,40)[0];se,sn=struct.unpack_from('<HH',b,58);secs=[struct.unpack_from('<IIQQQQIIQQ',b,so+se*i) for i in range(sn)]
want={0x1e8c9e8,0x1e8e4c8,0x1e8df68,0x1e8cca8,0x1e8a338};rels=[]
for sec in secs:
 if sec[1]!=4:continue
 sy=secs[sec[6]];ss=secs[sy[6]]
 for o in range(sec[4],sec[4]+sec[5],sec[9] or 24):
  a,i,ad=struct.unpack_from('<QQq',b,o)
  if a not in want:continue
  sym=struct.unpack_from('<IBBHQQ',b,sy[4]+(i>>32)*sy[9]);st=ss[4]+sym[0];name=b[st:b.index(b'\0',st)].decode();rels.append({'got':hex(a),'type':i&0xffffffff,'addend':ad,'symbol_value':hex(sym[4]),'symbol':name})
data=[]
for a,n,name in [(0x1c22560,48,'KNpc_vtable'),(0x1c20ce0,48,'KPlayer_vtable'),(0x1c1c7b8,8,'ctors_global_initializer'),(0x13ad844,4,'sender_registration_type1_jump')]:data.append({'name':name,'va':hex(a),'raw_hex':at(a,n).hex()})
inputs=[]
for path in ['gs-checker-composition-readiness-20261013/REPORT.md','gs-first-world-sync-20261013/asm/64844a.asm','gs-first-world-sync-20261013/asm/6d1478.asm','gs-movement-authority-evidence-20261013/asm/650380.asm','gs-sync-static-20261013/485df4.asm','gs-sync-static-20261013/49b88e.asm','gs-sync-static-20261013/4a6906.asm','gs-sync-static-20261013/4a6c74.asm','gs-sync-static-20261013/send-registration.asm','gs-sync-static-20261013/callback-switch.asm']:
 raw=(R/path).read_bytes();inputs.append({'path':path,'bytes':len(raw),'sha256':hashlib.sha256(raw).hexdigest()})
(H/'EVIDENCE.json').write_text(json.dumps({'elf_path':str(E.relative_to(R)),'elf_sha256':hashlib.sha256(b).hexdigest(),'functions':manifest,'relocations':rels,'data':data,'frozen_inputs':inputs,'scope':'Static disassembly, relocation and read-only xref audit only; no GS execution/emulation, no SDK, no production, no Git/Library/Host'},indent=2)+'\n')
print(len(manifest),'ranges',len(rels),'relocations',len(data),'data witnesses')
