#!/usr/bin/env python3
"""Reproduce bounded source evidence from authenticated ELF; never execute it."""
import hashlib,json,re,struct,subprocess,sys
from pathlib import Path
elf,out=map(Path,sys.argv[1:3]);b=elf.read_bytes();sha=lambda b:hashlib.sha256(b).hexdigest()
assert sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
ph=struct.unpack_from('<Q',b,32)[0];sz,n=struct.unpack_from('<HH',b,54)
segments=[struct.unpack_from('<IIQQQQQQ',b,ph+i*sz) for i in range(n)]
def raw(a,z):
 p=next(p for p in segments if p[0]==1 and p[3]<=a<z<=p[3]+p[5]);return b[p[2]+a-p[3]:p[2]+z-p[3]]
fdes=[tuple(int(x,16) for x in pair) for pair in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',subprocess.check_output(['readelf','-wf',str(elf)],text=True))]
groups={'five-seed-producers':[(0x5f70e1,0x5f7122),(0x5f75e2,0x5f76a8),(0x5f7920,0x5f7962)],'initial-field-copies':[(0x5ad56b,0x5ad58e),(0x5adaed,0x5adb17),(0x5ae04a,0x5ae05f)],'initial-ai-dispatch':[(0x5add51,0x5ae04a)],'registry-pointer-read':[(0x4f2eee,0x4f2f19)],'numeric-cell-getter':[(0xf5afd8,0xf5b052),(0xf5b6f0,0xf5b7f3)]}
out.mkdir(parents=True,exist_ok=True);windows=[]
for name,spans in groups.items():
 texts=[]
 for a,z in spans:
  s,e=next((s,e) for s,e in fdes if s<=a<z<=e)
  windows.append(dict(group=name,start=hex(a),endExclusive=hex(z),bytes=z-a,sha256=sha(raw(a,z)),containingFde=dict(start=hex(s),endExclusive=hex(e),sha256=sha(raw(s,e)))))
  t=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(elf)],text=True)
  texts.append(re.sub(r' <[^>]+>','',t).replace(str(elf),'hash-verified-derived-ELF'))
 (out/(name+'.asm')).write_text('\n'.join(texts))
a=0x13876f0;jump=raw(a,a+36);targets=[a+x for x in struct.unpack('<9i',jump)]
assert targets==[0x5adfca,0x5addbe,0x5addf6,0x5ade2e,0x5ade66,0x5ade9e,0x5aded6,0x5adf19,0x5adf51]
dispatch=[]
def call(pc,target):
 v=raw(pc,pc+5);assert v[0]==0xe8 and pc+5+struct.unpack('<i',v[1:])[0]==target
 return dict(pc=hex(pc),target=hex(target),hex=v.hex(),sha256=sha(v))
for selector,index,start,pc in [(1,1,0x5addbe,0x5addd1),(2,5,0x5addf6,0x5ade09),(3,6,0x5ade2e,0x5ade41),(4,4,0x5ade66,0x5ade79),(5,3,0x5ade9e,0x5adeb1),(6,7,0x5aded6,0x5adee9),(7,10,0x5adf19,0x5adf2c),(8,22,0x5adf95,0x5adfa8)]:
 v=raw(start,start+5);assert v==b'\xbe'+struct.pack('<I',index)
 dispatch.append(dict(tableAi=selector,registryIndex=index,argumentPc=hex(start),argumentHex=v.hex(),lookupCall=call(pc,0x4f2eee),afterUnexecutedAllocation=selector==8))
assert raw(0x5adf51,0x5adf56)==b'\xbf\x88\x00\x00\x00'
allocation=call(0x5adf56,0x1355000)
syms=subprocess.check_output(['readelf','-Ws',str(elf)],text=True).splitlines()
allocation['exactAddressSymbols']=[x.strip() for x in syms if re.search(r'0000000001355000\s+217\s+FUNC.*\s_Zn[aw]m$',x)]
assert len(allocation['exactAddressSymbols'])==2
getter=raw(0x1c269b0+0x50,0x1c269b0+0x58);assert struct.unpack('<Q',getter)[0]==0xf5afd8
rels=subprocess.check_output(['readelf','-rW',str(elf)],text=True).splitlines()
rel=next(x for x in rels if x.startswith('0000000001e8e4c8 '));assert 'g_GlobalVariable' in rel
result=dict(sourceRepository='balbalbal-tech/gs',sourceRevision='5988037fa7f800370581c30c23d3b12a37655a9c',derivedElfSha256=sha(b),originalExecuted=False,windows=windows,jumpTable=dict(address=hex(a),bytes=36,hex=jump.hex(),sha256=sha(jump),targets=[dict(tableAi=i,target=hex(t))for i,t in enumerate(targets)]),integerGetterSlot=dict(addressPoint='0x1c269b0',slot='0x50',target='0xf5afd8',hex=getter.hex(),sha256=sha(getter)),globalRegistryRelocation=rel,dispatchEntries=dispatch,allocationBoundary=allocation,registryBaseOffset='0x1308e8',scope='five scalar seeds, conditional copies and address-local initialization dispatch only',unavailable=['template manager load/selection success','actual actor fields and reachability','registry pointers, object allocation and binding ownership','current timers, scheduler and common-loop invocation'])
(out/'native-pins.json').write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps({'status':'PASS','windows':len(windows),'jumpEntries':len(targets),'originalExecuted':False}))
