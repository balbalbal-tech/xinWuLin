#!/usr/bin/env python3
"""Read fixed, hashed ELF bytes only; never execute the original. Writes bounded disassembly/pins."""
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
    if kind == 1:
        segments.append((offset, va, size))
def raw(start, end):
    offset, va, size = next(s for s in segments if s[1] <= start < end <= s[1] + s[2])
    return blob[offset + start - va:offset + end - va]
frames = subprocess.check_output(['readelf', '-wf', str(elf)], text=True)
ranges = [(int(a, 16), int(b, 16)) for a, b in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)', frames)]
relocations = subprocess.check_output(['readelf', '-rW', str(elf)], text=True).splitlines()
output.mkdir(parents=True, exist_ok=True)
functions = []
for start in (0xf5a394, 0xf5a8ac, 0xf5a90c, 0xf5a89a, 0xf5add4, 0xf5afd8, 0xf5b6f0):
    end = next(z for a, z in ranges if a == start)
    data = raw(start, end)
    asm = subprocess.check_output(['objdump', '-d', '-Mintel', f'--start-address={start}', f'--stop-address={end}', str(elf)], text=True)
    asm = re.sub(r' <[^>]+>', '', asm).replace(str(elf), 'hash-verified-derived-ELF')
    (output / f'{start:x}.asm').write_text(asm)
    functions.append({'start': hex(start), 'endExclusive': hex(end), 'bytes': len(data), 'sha256': hash256(data)})
slots = []
for offset, target in ((0x28, 0xf5a89a), (0x38, 0xf5add4), (0x50, 0xf5afd8)):
    address = 0x1c269b0 + offset
    data = raw(address, address + 8)
    assert struct.unpack('<Q', data)[0] == target
    slots.append({'slotOffset': hex(offset), 'slotAddress': hex(address), 'target': hex(target), 'hex': data.hex(), 'sha256': hash256(data)})
vtable_relocation = next(r for r in relocations if r.startswith('0000000001e8c8e8 '))
assert '_ZTV8KTabFile' in vtable_relocation and '0000000001c269a0 ' in vtable_relocation
imports = []
for name, start, got in (('atoi', 0x44b298, 0x1e8e7f0), ('strncpy', 0x44b008, 0x1e8e6a8), ('memcpy', 0x44bfc8, 0x1e8ee88)):
    data = raw(start, start + 16)
    assert data[:2] == b'\xff\x25' and start + 6 + struct.unpack_from('<i', data, 2)[0] == got
    relocation = next(r for r in relocations if r.startswith(f'{got:016x} '))
    assert f'{name}@GLIBC_2.2.5' in relocation
    imports.append({'name': name, 'pltAddress': hex(start), 'gotAddress': hex(got), 'pltHex': data.hex(), 'sha256': hash256(data), 'relocation': relocation})
empty_literal = raw(0x13ef177, 0x13ef178)
assert empty_literal == b'\0'
existing_chain = []
for start in (0xf5a0d4, 0xf5a37e, 0xf5bdd8, 0xf5a27a, 0x4bab46):
    end = next(z for a, z in ranges if a == start)
    data = raw(start, end)
    existing_chain.append({'start': hex(start), 'endExclusive': hex(end), 'sha256': hash256(data)})
pins = {'sourceRepository': 'balbalbal-tech/gs', 'sourceRevision': '5988037fa7f800370581c30c23d3b12a37655a9c', 'derivedElfSha256': hash256(blob), 'originalExecuted': False, 'scope': 'fixed getter/parser/loader-prelude evidence only; no insertion or dispatch tracing', 'vtable': {'addressPoint': '0x1c269b0', 'relocation': vtable_relocation, 'slots': slots}, 'functions': functions, 'existingFactoryChain': existing_chain, 'imports': imports, 'emptyNameDefault': {'address': '0x13ef177', 'hex': empty_literal.hex(), 'sha256': hash256(empty_literal)}, 'priorLoaderEvidence': ['docs/source-monster-drop-item-reference/native-initializer/evidence.json', 'docs/source-monster-drop-item-reference/native-initializer/loader-open-key.asm', 'docs/source-monster-drop-item-reference/native-initializer/loader-map.asm'], 'precondition': 'exact pinned untransformed table bytes parsed successfully; f5a394 optional transformation and actual load success remain unclaimed'}
(output / 'native-pins.json').write_text(json.dumps(pins, indent=2) + '\n')
