#!/usr/bin/env python3
"""Hash and disassemble exact source windows; never execute the original binary."""
import hashlib,json,re,struct,subprocess,sys
from pathlib import Path
elf,out=map(Path,sys.argv[1:3]);b=elf.read_bytes();sha=lambda b:hashlib.sha256(b).hexdigest()
assert sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
ph=struct.unpack_from('<Q',b,32)[0];sz,n=struct.unpack_from('<HH',b,54);segments=[struct.unpack_from('<IIQQQQQQ',b,ph+i*sz) for i in range(n)]
def raw(a,z):
 p=next(p for p in segments if p[0]==1 and p[3]<=a<z<=p[3]+p[5]);return b[p[2]+a-p[3]:p[2]+z-p[3]]
fdes=[tuple(int(x,16)for x in pair)for pair in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',subprocess.check_output(['readelf','-wf',str(elf)],text=True))]
groups={'four-byte-producers':[(0x5f71dd,0x5f72e1)],'movement-kind-gate-copy-and-arguments':[(0x5ad5a2,0x5ad6bd)],'duration-signed-word-stores':[(0x5ae21f,0x5ae264)]}
# Preserve the newly found header48 boundary in evidence; no radius mapping or helper execution.
groups['bodyradius-header-boundary']=[(0x5f7a6e,0x5f7af0),(0x5ae2c4,0x5ae395)]
out.mkdir(parents=True,exist_ok=True);windows=[]
for name,spans in groups.items():
 texts=[]
 for a,z in spans:
  s,e=next((s,e)for s,e in fdes if s<=a<z<=e)
  windows.append(dict(group=name,start=hex(a),endExclusive=hex(z),bytes=z-a,sha256=sha(raw(a,z)),containingFde=dict(start=hex(s),endExclusive=hex(e),sha256=sha(raw(s,e)))))
  t=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(elf)],text=True)
  texts.append(re.sub(r' <[^>]+>','',t).replace(str(elf),'hash-verified-derived-ELF'))
 (out/(name+'.asm')).write_text('\n'.join(texts))
calls=[]
for pc in [0x5ad631,0x5ad65e,0x5ad68c,0x5ad6b8]:
 v=raw(pc,pc+5);assert v[0]==0xe8 and pc+5+struct.unpack('<i',v[1:])[0]==0x60abe0
 calls.append(dict(pc=hex(pc),target='0x60abe0',hex=v.hex(),sha256=sha(v)))
rels=subprocess.check_output(['readelf','-rW',str(elf)],text=True).splitlines();rel=next(x for x in rels if x.startswith('0000000001e8e4c8 '));assert 'g_GlobalVariable' in rel
result=dict(sourceRepository='balbalbal-tech/gs',sourceRevision='5988037fa7f800370581c30c23d3b12a37655a9c',derivedElfSha256=sha(b),originalExecuted=False,windows=windows,attributeCalls=calls,globalRelocation=rel,scope='four default0 BYTE seeds and conditional initial stores/arguments only; header48 non-radius boundary documented',unavailable=['actual actor kind and separately reloaded actor d5 bytes','kind5 global639f0/639f4 values','attribute writer effects and current command speed','time conversion and action/clip animation mapping','header48 helper semantics and actual radius consumer'],parserEvidence='existing source-monster-skill-references/native-evidence.json numeric getter f5afd8/copy f5b6f0; implementation unchanged')
(out/'native-pins.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(dict(status='PASS',windows=len(windows),attributeCalls=len(calls),originalExecuted=False)))
