#!/usr/bin/env python3
"""Hash/read/disassemble fixed ELF bytes only. Never execute the original or its imports."""
from pathlib import Path
import hashlib, json, re, struct, subprocess, sys
elf, output = Path(sys.argv[1]), Path(sys.argv[2])
blob = elf.read_bytes()
hash256 = lambda b: hashlib.sha256(b).hexdigest()
assert hash256(blob) == 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
phoff = struct.unpack_from('<Q', blob, 32)[0]
phsize, phcount = struct.unpack_from('<HH', blob, 54)
segments = []
for i in range(phcount):
    kind, flags, offset, va, physical, size, memory, align = struct.unpack_from('<IIQQQQQQ', blob, phoff + i * phsize)
    if kind == 1: segments.append((offset, va, size))
def raw(start, end):
    offset, va, size = next(s for s in segments if s[1] <= start < end <= s[1] + s[2])
    return blob[offset + start - va:offset + end - va]
frames = subprocess.check_output(['readelf', '-wf', str(elf)], text=True)
ranges = [(int(a,16),int(b,16)) for a,b in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',frames)]
relocations = subprocess.check_output(['readelf','-rW',str(elf)],text=True).splitlines()
output.mkdir(parents=True,exist_ok=True)
slices = []
for name,start,end in [
    ('template-slot-producer',0x5f76a8,0x5f77cf),
    ('actor-arguments',0x5ad3f6,0x5ad410),
    ('actor-template-lookup',0x5ad470,0x5ad488),
    ('actor-slot-copy',0x5adbec,0x5add51),
    ('actual-consumer-entry',0xe09e1c,0xe09e77),
    ('selector-leaf',0x58b442,0x58b5d1),
    ('rand-import',0x44bee8,0x44bef8),
    ('caller-class-constructor',0xdfcec0,0xdfcf1a)]:
    data=raw(start,end)
    containing=next(((a,z) for a,z in ranges if a<=start<end<=z),None)
    asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={start}',f'--stop-address={end}',str(elf)],text=True)
    asm=re.sub(r' <[^>]+>','',asm).replace(str(elf),'hash-verified-derived-ELF')
    (output/(name+'.asm')).write_text(asm)
    slices.append({'name':name,'start':hex(start),'endExclusive':hex(end),'bytes':len(data),'sha256':hash256(data),
        'containingFde':None if not containing else {'start':hex(containing[0]),'endExclusive':hex(containing[1]),'sha256':hash256(raw(*containing))}})
assert slices[0]['sha256']=='b3a06741444183632daa8ff510a6e60d312542a9bb6a552581142b970c1590b5'
# Verify the actual direct calls rather than nearest-symbol disassembler labels.
calls=[]
for site,target in [(0x5ad47f,0x5f816a),(0xe09e6f,0x58b442),(0x58b51b,0x44bee8)]:
    b=raw(site,site+5);assert b[0]==0xe8 and site+5+struct.unpack_from('<i',b,1)[0]==target
    calls.append({'address':hex(site),'target':hex(target),'hex':b.hex()})
plt=raw(0x44bee8,0x44bef8);assert plt[:2]==b'\xff\x25' and 0x44beee+struct.unpack_from('<i',plt,2)[0]==0x1e8ee18
randrel=next(r for r in relocations if r.startswith('0000000001e8ee18 '));assert 'rand@GLIBC_2.2.5' in randrel
classrel=next(r for r in relocations if r.startswith('0000000001e8c8c0 '));assert '_ZTV16KActiveAttack2AI' in classrel
npcrel=next(r for r in relocations if r.startswith('0000000001e8cfb0 '));assert 'g_NpcTemplate' in npcrel
vtable=raw(0x1c25b28,0x1c25b30);assert struct.unpack('<Q',vtable)[0]==0xe09e1c
symbols=subprocess.check_output(['nm','-D',str(elf)],text=True).splitlines()
vtable_symbol=next(s for s in symbols if s.startswith('0000000001c25ac0 ') and '_ZTV16KActiveAttack2AI' in s)
pins={'sourceRepository':'balbalbal-tech/gs','sourceRevision':'5988037fa7f800370581c30c23d3b12a37655a9c','derivedElfSha256':hash256(blob),'originalExecuted':False,
 'scope':'four template slots -> conditional signed initial actor assignments -> actual KActiveAttack2AI member call -> explicit-EAX selector leaf only',
 'slices':slices,'directCalls':calls,
 'randImport':{'plt':'0x44bee8','got':'0x1e8ee18','relocation':randrel,'stateOwnerSeedDistribution':'unavailable; not recovered or assumed'},
 'templateGlobal':{'got':'0x1e8cfb0','relocation':npcrel},
 'callerModule':{'dynamicSymbol':vtable_symbol,'constructorVptrRelocation':classrel,'vtableAddressPoint':'0x1c25ad0','objectMemberStorageOffset':'0x30','encodedVirtualMemberPointer':'0x59','vtableSlotOffset':'0x58','memberAddress':'0x1c25b28','target':'0xe09e1c','hex':vtable.hex(),'sha256':hash256(vtable),'scope':'one actual caller context, not universal natural-AI selection'},
 'outOfScope':['template load success and constructor admission','registration callee 0x6b2e4c side effects','later actor-array writes','sibling filtered selector 0x58b5d2','e09e77 onward caller flags/boss overrides/cast gates/command3','RNG state/seed/global ownership/distribution','live actor or AI ownership/admission/execution']}
(output/'native-pins.json').write_text(json.dumps(pins,indent=2)+'\n')
