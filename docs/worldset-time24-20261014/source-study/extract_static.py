#!/usr/bin/env python3
"""Static-only bounded objdump/readelf extraction. Never invokes the original ELF."""
from pathlib import Path
import hashlib,json,re,struct,subprocess
ROOT=Path(__file__).resolve().parent
ELF=Path('/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf')
EXPECTED='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
data=ELF.read_bytes();assert hashlib.sha256(data).hexdigest()==EXPECTED
phoff=struct.unpack_from('<Q',data,32)[0];ents,count=struct.unpack_from('<HH',data,54)
loads=[]
for i in range(count):
 typ,flags,off,va,pa,fs,ms,align=struct.unpack_from('<IIQQQQQQ',data,phoff+i*ents)
 if typ==1:loads.append(dict(offset=off,address=va,fileSize=fs,memorySize=ms,flags=flags))
def raw(a,b):
 for l in loads:
  if l['address']<=a and b<=l['address']+l['fileSize']:return data[l['offset']+a-l['address']:l['offset']+b-l['address']]
 raise ValueError('range not file-backed')
ranges=[('global_ctor_normal_return',0x4bf77a,0x4bf783),('startup_seed_other_global',0xf628b4,0xf628c6),('worldset_refresh',0x6e8251,0x6e82c5),('worldset_world_call',0x6e82c5,0x6e830b),('core_gate_and_increment',0x67b442,0x67b4d6),('core_message_update_order',0x67b638,0x67b69d),('region_independent_time',0x6ced99,0x6cedfd),('global_ctor_normal_path',0x4bf23c,0x4bf458),('global_ctor_binding',0x4b9ad9,0x4b9b08),('startup_clock_fields',0x4b04e7,0x4b0543),('time_plt',0x44b9d8,0x44b9e8),('localtime_plt',0x44b868,0x44b878),('frame_baseline_reset',0x67df64,0x67dfb8),('world_region_call',0x6d9762,0x6d982c)]
records=[]
for name,a,b in ranges:
 out=subprocess.check_output(['objdump','-d','-Mintel','--insn-width=16',f'--start-address={a:#x}',f'--stop-address={b:#x}',str(ELF)],text=True)
 assert '(bad)' not in out and '.byte' not in out, name
 instructions=[]
 for line in out.splitlines():
  m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)\s*(.*)',line)
  if m:instructions.append((int(m[1],16),bytes.fromhex(m[2])))
 cursor=a
 for addr,chunk in instructions:
  assert addr==cursor,(name,hex(addr),hex(cursor))
  assert raw(addr,addr+len(chunk))==chunk
  cursor+=len(chunk)
 assert cursor==b,(name,hex(cursor),hex(b))
 (ROOT/'source'/f'{name}.asm').write_text(out)
 records.append({'name':name,'start':hex(a),'endExclusive':hex(b),'bytes':b-a,'instructionCount':len(instructions),'machineBytesSha256':hashlib.sha256(raw(a,b)).hexdigest()})
(ROOT/'ASM_RANGES.json').write_text(json.dumps(records,indent=2)+'\n')
for name,args in [('program_headers',['-Wl']),('sections',['-SW'])]:
 (ROOT/'source'/f'{name}.txt').write_text(subprocess.check_output(['readelf',*args,str(ELF)],text=True))
symbols=subprocess.check_output(['readelf','-Ws',str(ELF)],text=True)
(ROOT/'source'/'symbols.txt').write_text('\n'.join(l for l in symbols.splitlines() if any(x in l for x in ['g_GlobalVariable','g_GlobalFunction','g_GlobalValue','tagGLOBAL_VARIABLES']))+'\n')
reloc=subprocess.check_output(['readelf','-Wr',str(ELF)],text=True)
(ROOT/'source'/'relocations.txt').write_text('\n'.join(l for l in reloc.splitlines() if any(x in l for x in ['1e8e4c8','1e8c9e8','1e8eb90','1e8ead8','1f67ec']))+'\n')
fde=subprocess.check_output(['readelf','--debug-dump=frames',str(ELF)],text=True)
(ROOT/'source'/'function_ranges.txt').write_text('\n'.join(l for l in fde.splitlines() if any('pc='+f'{a:016x}' in l for a in [0x4affe1,0x4bf23c,0x67b442,0x6ce6a4,0x6d9762,0x6e7f4e]))+'\n')
address=0x1f67ea0+0x24
l=next(x for x in loads if x['address']<=address and address+4<=x['address']+x['memorySize'])
assert address>=l['address']+l['fileSize']
(ROOT/'ELF_STORAGE.json').write_text(json.dumps({'elfSha256':EXPECTED,'globalSymbol':'g_GlobalVariable','globalBase':hex(0x1f67ea0),'globalObjectSize':hex(0x1a3010),'got':hex(0x1e8e4c8),'fieldAddress':hex(address),'fieldWidth':4,'section':'.bss NOBITS','loadSegment':l,'fileBacked':False,'initialImageZeroFill':True,'liveInitializationOrQualificationClaim':False},indent=2)+'\n')
print(json.dumps({'ranges':len(records),'bytes':sum(x['bytes'] for x in records),'elfSha256':EXPECTED}))
