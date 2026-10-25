#!/usr/bin/env python3
"""Static exact-byte lifecycle producer/store/default proof. Never executes the original."""
import hashlib,json,re,struct,subprocess,sys
from pathlib import Path
elf,out=map(Path,sys.argv[1:3]);b=elf.read_bytes();sha=lambda b:hashlib.sha256(b).hexdigest();assert sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
ph=struct.unpack_from('<Q',b,32)[0];size,n=struct.unpack_from('<HH',b,54);segments=[struct.unpack_from('<IIQQQQQQ',b,ph+i*size)for i in range(n)]
def raw(a,z):
 p=next(p for p in segments if p[0]==1 and p[3]<=a<z<=p[3]+p[5]);return b[p[2]+a-p[3]:p[2]+z-p[3]]
fdes=[tuple(int(x,16)for x in pair)for pair in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',subprocess.check_output(['readelf','-wf',str(elf)],text=True))]
groups={'dword-producers-default0-default1':[(0x5f72e1,0x5f731a),(0x5f7a2d,0x5f7a6e)],'conditional-initial-dword-stores':[(0x5adb17,0x5adb28),(0x5ad58e,0x5ad5b5)],'empty-cell-versus-atoi-default-branch':[(0xf5afd8,0xf5b052),(0xf5b774,0xf5b7f3)]};out.mkdir(parents=True,exist_ok=True);windows=[]
for name,spans in groups.items():
 texts=[]
 for a,z in spans:
  s,e=next((s,e)for s,e in fdes if s<=a<z<=e);windows.append(dict(group=name,start=hex(a),endExclusive=hex(z),sha256=sha(raw(a,z)),containingFde=dict(start=hex(s),endExclusive=hex(e),sha256=sha(raw(s,e)))))
  t=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(elf)],text=True);texts.append(re.sub(r' <[^>]+>','',t).replace(str(elf),'hash-verified-derived-ELF'))
 (out/(name+'.asm')).write_text('\n'.join(texts))
# The exact default immediates, column numbers, DWORD stores and shared getter slot.
checks={0x5f730b:'b900000000ba0a000000',0x5f7a53:'b901000000ba2e000000',0x5f7a68:'898530fbffff',0x5adb22:'8990c0180000',0x5ad59c:'8990d0140000',0xf5b786:'b8ffffffff',0xf5b7ec:'b801000000',0xf5b046:'8910'}
for pc,expected in checks.items():assert raw(pc,pc+len(expected)//2).hex()==expected
assert struct.unpack('<Q',raw(0x1c269b0+0x50,0x1c269b0+0x58))[0]==0xf5afd8
result=dict(sourceRepository='balbalbal-tech/gs',sourceRevision='5988037fa7f800370581c30c23d3b12a37655a9c',derivedElfSha256=sha(b),originalExecuted=False,windows=windows,exactInstructions=[dict(pc=hex(pc),hex=v)for pc,v in checks.items()],getterVtableAddressPoint='0x1c269b0',getterSlot='0x50',getter='0xf5afd8',facts=['column10 default0 direct getter output template DWORD54; actor DWORD18c0','column46 default1 temporary DWORD copied into templatef0; actor DWORD14d0 before actor-kind5 branch','copy stored cell length0 returns -1; successful nonempty copy returns1; integer getter uses atoi only for return1 else supplied default','present 54-cell authored rows only: exact empty cell default, nonempty whitespace/nonnumeric atoi0 within existing int32 subset'],unavailable=['native loading or constructor reachability','actual actor values and lifecycle state','regeneration behavior/amount and Boolean classification','respawn scheduling, clocks and time conversion'])
(out/'native-pins.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(dict(status='PASS',windows=len(windows),exactInstructionChecks=len(checks),originalExecuted=False)))
