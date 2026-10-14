#!/usr/bin/env python3
"""Static-only source extraction and mathematical identity audit; never executes GS."""
import hashlib,json,pathlib,re,subprocess
root=pathlib.Path(__file__).resolve().parent
elf=pathlib.Path('/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf')
assert hashlib.sha256(elf.read_bytes()).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
(root/'source').mkdir(exist_ok=True)
ranges={'4e4864':(0x4e4864,0x4e48fc),'4e3452':(0x4e3452,0x4e34a6),'4d48e2':(0x4d48e2,0x4d4906),'4bb42e':(0x4bb42e,0x4bb46b),'4cddf6':(0x4cddf6,0x4cde1e),'caller_counter_context':(0x4dc3a0,0x4dc46b)}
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
def s16(x):
 x&=65535
 return x-65536 if x&32768 else x
def source_quotient(n):
 product=(n*0x6667)&0xffffffff
 hi16=(product>>16)&0xffff
 q=s16(hi16)>>1
 sign=n>>15
 return s16(q-sign)
bad=[n for n in range(-32768,32768) if source_quotient(n)!=(abs(n)//5)*(-1 if n<0 else 1)]
assert not bad
examples=[{'signed16':n,'quotient':source_quotient(n)} for n in [-32768,-32767,-11,-10,-9,-6,-5,-4,-1,0,1,4,5,6,9,10,32767]]
(root/'ARITHMETIC_AUDIT.json').write_text(json.dumps({'scope':'Pure finite integer-expression comparison, not binary execution, emulator, game runtime or SDK test.','domainCount':65536,'mismatches':len(bad),'identity':'decoded multiply/shift/sign-correction equals signed16 / 5, truncated toward zero','examples':examples},indent=2)+'\n')
print(json.dumps({'ranges':len(checks),'bytes':sum(x['contiguousInstructionBytes'] for x in checks),'integerDomainCases':65536,'mismatches':len(bad)}))
