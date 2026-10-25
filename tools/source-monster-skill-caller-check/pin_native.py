#!/usr/bin/env python3
"""Static fixed-window source pins; original executable/imports are never run."""
import hashlib,json,re,struct,subprocess,sys
from pathlib import Path
elf,out=Path(sys.argv[1]),Path(sys.argv[2]);b=elf.read_bytes();sha=lambda x:hashlib.sha256(x).hexdigest()
assert sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
ph=struct.unpack_from('<Q',b,32)[0];sz,n=struct.unpack_from('<HH',b,54);segments=[]
for i in range(n):
 k,f,o,v,p,s,m,a=struct.unpack_from('<IIQQQQQQ',b,ph+i*sz)
 if k==1:segments.append((o,v,s))
def raw(a,z):
 o,v,s=next(t for t in segments if t[1]<=a<z<=t[1]+t[2]);return b[o+a-v:o+z-v]
fdes=[(int(a,16),int(z,16))for a,z in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',subprocess.check_output(['readelf','-wf',str(elf)],text=True))]
def fn(a):return a,next(z for s,z in fdes if s==a)
groups={
 'caller-continuation':[fn(0xe09e1c)],
 'member-dispatch':[(0xe09052,0xe0909a),(0xe09319,0xe0955d)],
 'held-callback':[fn(0x58b392),fn(0x4d4a8a)],
 'actor-getters':[fn(a)for a in [0x4d48e2,0x4d483a,0x4d48ce,0x4d4906,0x4d48bc,0x4b9eca,0x56d63c,0x56d652]],
 'current-skill-setter':[fn(a)for a in [0x5c115e,0x56d5ee,0x4f24e6]],
 'range-return':[fn(0x56d66a),fn(0x6ab57e)],
 'selected-skill-lookup':[(0x6c0140,0x6c0170),(0x6c047f,0x6c0686),fn(0x5d7476)],
 'skill-class-and-getters':[(0x69c01c,0x69c049),fn(0x6b13e4),fn(0x6b1400),fn(0x6aa77e)],
 'master-field-seeds':[(0x6a5ac0,0x6a5b5d),(0x6a6200,0x6a6301)],
 'named-integer-getter':[fn(0xf5ae5c),fn(0xf5b6f0)],
 'caller-class-constructor':[(0xdfcec0,0xdfcf1a)]}
out.mkdir(parents=True,exist_ok=True);pins=[]
for name,windows in groups.items():
 texts=[]
 for a,z in windows:
  c=next((s,e)for s,e in fdes if s<=a<z<=e)
  pins.append(dict(group=name,start=hex(a),endExclusive=hex(z),bytes=z-a,sha256=sha(raw(a,z)),containingFde=dict(start=hex(c[0]),endExclusive=hex(c[1]),sha256=sha(raw(*c)))))
  asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(elf)],text=True)
  texts.append(re.sub(r' <[^>]+>','',asm).replace(str(elf),'hash-verified-derived-ELF'))
 (out/(name+'.asm')).write_text('\n'.join(texts))
vt=[]
for name,point,offset,target in [('KActiveAttack2AI',0x1c25ad0,0x10,0xe09052),('KActiveAttack2AI',0x1c25ad0,0x58,0xe09e1c),('KSkill',0x1c228b0,0x10,0x6b13e4),('KSkill',0x1c228b0,0x18,0x6b1400),('KSkill',0x1c228b0,0x20,0x6ab57e),('KSkill',0x1c228b0,0x28,0x6aa77e),('KTabFile',0x1c269b0,0x48,0xf5ae5c)]:
 v=raw(point+offset,point+offset+8);assert struct.unpack('<Q',v)[0]==target
 vt.append(dict(name=name,addressPoint=hex(point),offset=hex(offset),target=hex(target),hex=v.hex(),sha256=sha(v)))
rels=subprocess.check_output(['readelf','-rW',str(elf)],text=True).splitlines();relocations=[]
for address,symbol in [(0x1e89dd0,'g_SuperBoss'),(0x1e8d920,'g_SkillManager'),(0x1e8df68,'g_SubWorldSet'),(0x1e8e4c8,'g_GlobalVariable'),(0x1e8dfc8,'_ZTV6KSkill'),(0x1e8c8e8,'_ZTV8KTabFile'),(0x1e8c8c0,'_ZTV16KActiveAttack2AI')]:
 rel=next(s for s in rels if s.startswith(f'{address:016x} '));assert symbol in rel;relocations.append(rel)
literals=[]
for address,text in [(0x13b4170,'Type'),(0x13b4330,'ValidObject'),(0x13b433c,'UseRange')]:
 v=raw(address,address+len(text)+1);assert v==text.encode()+b'\0';literals.append(dict(address=hex(address),text=text,hex=v.hex(),sha256=sha(v)))
result=dict(sourceRepository='balbalbal-tech/gs',sourceRevision='5988037fa7f800370581c30c23d3b12a37655a9c',derivedElfSha256=sha(b),originalExecuted=False,
 scope='exact e09e1c continuation, local encoded-member dispatch gate, concrete getter/seed/lookup paths only',windows=pins,vtableSlots=vt,relocations=relocations,literals=literals,
 unavailable=['common-loop invocation and current AI/actor/target ownership','upstream e09052 target-resolution chain','actual clock/current fields and inter-call mutations','g_SuperBoss override and registration effects','manager maps/cache/object initialization and level scripts','actor ledger cc214e','command3 callee behavior and execution'],
 caution='return1 can occur with null skill or rejected type; selected range and current range lookup pairs can differ; no live AI restored')
(out/'native-pins.json').write_text(json.dumps(result,indent=2)+'\n')
