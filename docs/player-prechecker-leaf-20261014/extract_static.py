#!/usr/bin/env python3
"""Static-only disassembly/hash audit. Never loads or executes the original GS."""
import hashlib,json,pathlib,re,subprocess
root=pathlib.Path(__file__).resolve().parent
elf=pathlib.Path('/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf')
assert hashlib.sha256(elf.read_bytes()).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
(root/'source').mkdir(exist_ok=True)
ranges={'4e22ae':(0x4e22ae,0x4e22e0),'4ba3c7':(0x4ba3c7,0x4ba3d4),'9e6a6a':(0x9e6a6a,0x9e6adc),'7e61e2':(0x7e61e2,0x7e6212),'work_a_callsite':(0x4dc2f0,0x4dc31f),'work_b_callsite':(0x4dc368,0x4dc3aa)}
checks=[]
for name,(start,end) in ranges.items():
 s=subprocess.check_output(['objdump','-d','-M','intel',f'--start-address={start}',f'--stop-address={end}',str(elf)],text=True);(root/'source'/f'{name}.asm').write_text(s)
 seen={}
 for line in s.splitlines():
  m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}(?:\s+|$))+)',line)
  if m:
   for i,b in enumerate(bytes.fromhex(m[2])):seen[int(m[1],16)+i]=b
 assert set(seen)==set(range(start,end)),(name,len(seen),end-start)
 checks.append({'path':f'source/{name}.asm','start':hex(start),'endExclusive':hex(end),'contiguousInstructionBytes':len(seen),'decodedBytesSha256':hashlib.sha256(bytes(seen[a] for a in range(start,end))).hexdigest()})
(root/'ASM_RANGES.json').write_text(json.dumps(checks,indent=2)+'\n')
syms=subprocess.check_output(['readelf','-Ws',str(elf)],text=True);rels=subprocess.check_output(['readelf','-rW',str(elf)],text=True)
(root/'source/GOT_SYMBOLS.txt').write_text('\n'.join(x for x in syms.splitlines() if 'KChatCtrl7ms_instE' in x or 'g_GlobalVariable' in x)+'\n'+ '\n'.join(x for x in rels.splitlines() if '0000000001e8bc38 ' in x or '0000000001e8e4c8 ' in x)+'\n')
print(json.dumps({'ranges':len(checks),'bytes':sum(x['contiguousInstructionBytes'] for x in checks)}))
