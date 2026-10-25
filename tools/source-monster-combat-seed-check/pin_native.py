#!/usr/bin/env python3
"""Static fixed-window evidence only. Never executes the original ELF."""
import hashlib,json,re,struct,subprocess,sys
from pathlib import Path
elf,out=map(Path,sys.argv[1:3]);blob=elf.read_bytes();sha=lambda b:hashlib.sha256(b).hexdigest()
assert sha(blob)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
ph=struct.unpack_from('<Q',blob,32)[0];sz,n=struct.unpack_from('<HH',blob,54)
segments=[struct.unpack_from('<IIQQQQQQ',blob,ph+i*sz) for i in range(n)]
def raw(a,z):
 p=next(p for p in segments if p[0]==1 and p[3]<=a<z<=p[3]+p[5]);return blob[p[2]+a-p[3]:p[2]+z-p[3]]
fdes=[tuple(int(x,16) for x in pair) for pair in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',subprocess.check_output(['readelf','-wf',str(elf)],text=True))]
groups={'scalar-producers':[(0x5f71a4,0x5f71dd),(0x5f786f,0x5f78a8),(0x5f74da,0x5f75e2)],'level-kind-gate-and-word-store':[(0x5ad5a2,0x5ad5f7)],'health-branch-and-call-arguments':[(0x5ad711,0x5ad7cb)],'defense-signed-call-arguments':[(0x5ad7cb,0x5ad87e)]}
out.mkdir(parents=True,exist_ok=True);windows=[]
for name,spans in groups.items():
 text=[]
 for a,z in spans:
  s,e=next((s,e) for s,e in fdes if s<=a<z<=e)
  windows.append(dict(group=name,start=hex(a),endExclusive=hex(z),sha256=sha(raw(a,z)),bytes=z-a,containingFde=dict(start=hex(s),endExclusive=hex(e),sha256=sha(raw(s,e)))))
  dis=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(elf)],text=True)
  text.append(re.sub(r' <[^>]+>','',dis).replace(str(elf),'hash-verified-derived-ELF'))
 (out/(name+'.asm')).write_text('\n'.join(text))
calls=[]
for pc in [0x5ad74e,0x5ad774,0x5ad7a5,0x5ad7c6,0x5ad7ee,0x5ad816,0x5ad851,0x5ad879]:
 v=raw(pc,pc+5);assert v[0]==0xe8;target=pc+5+struct.unpack('<i',v[1:])[0];assert target==0x60abe0
 calls.append(dict(pc=hex(pc),target=hex(target),hex=v.hex(),sha256=sha(v)))
result=dict(sourceRepository='balbalbal-tech/gs',sourceRevision='5988037fa7f800370581c30c23d3b12a37655a9c',derivedElfSha256=sha(blob),originalExecuted=False,windows=windows,attributeCalls=calls,scope='HP/level/four-defense exact producers and conditional constructor operands only',unavailable=['native template selection and actual template rereads','actor kind15c gating and initialization reachability','60abe0 attribute side effects/results','current health/level/defense, modifiers, scaling and damage'],parserEvidence='existing source-monster-skill-references/native-evidence.json pins numeric getter f5afd8/copy f5b6f0; implementation reused unchanged')
(out/'native-pins.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(dict(status='PASS',windows=len(windows),directAttributeCalls=len(calls),originalExecuted=False)))
