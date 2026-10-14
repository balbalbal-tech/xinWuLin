#!/usr/bin/env python3
"""Verify packaged static evidence; optional --elf reads original bytes only.
Historical absolute paths inside evidence are provenance, never implicit inputs.
No SDK, native GS execution, loading or emulation.
"""
import argparse
import hashlib
import json
import pathlib
import struct

HERE = pathlib.Path(__file__).resolve().parent
ROOT = HERE.parents[1]
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--elf', type=pathlib.Path, help='Optional explicit original ELF for full-file hash, PT_LOAD mapping and exact-range comparison')
args = parser.parse_args()
manifest = json.loads((HERE / 'source-contract-pins.json').read_text())
expected_elf = manifest['elf_sha256']
data = None
segments = []
if args.elf is not None:
    data = args.elf.read_bytes()
    assert hashlib.sha256(data).hexdigest() == expected_elf, 'Original ELF hash mismatch'
    assert data[:6] == b'\x7fELF\x02\x01', 'Expected ELF64 little endian'
    phoff = struct.unpack_from('<Q', data, 32)[0]
    phsize, phcount = struct.unpack_from('<HH', data, 54)
    assert phsize >= 56
    for i in range(phcount):
        kind, flags, off, address, physical, size, memsize, align = struct.unpack_from('<IIQQQQQQ', data, phoff + i * phsize)
        if kind == 1:
            segments.append((off, address, size))

pinned = {}
for pin in manifest['files']:
    relative = pathlib.PurePosixPath(pin['path'])
    assert not relative.is_absolute() and '..' not in relative.parts, 'Nonportable pin path'
    path = (ROOT / relative).resolve()
    assert path.is_relative_to(ROOT.resolve()), 'Pin escapes package'
    raw = path.read_bytes()
    assert hashlib.sha256(raw).hexdigest() == pin['sha256'], path
    assert path not in pinned, 'Duplicate pin'
    pinned[path] = raw

count = 0
for path, raw in pinned.items():
    if path.name != 'EVIDENCE.json':
        continue
    evidence = json.loads(raw)
    assert evidence.get('elf_sha256', evidence.get('elfSha256')) == expected_elf
    for item in evidence['ranges']:
        start = int(item['start'], 16)
        end = int(item.get('end_exclusive', item.get('endExclusive')), 16)
        off = int(item.get('file_offset', item.get('fileOffset')), 16)
        payload = bytes.fromhex(item.get('hex', item.get('rawHex')))
        assert len(payload) == item['size'] == end - start
        assert hashlib.sha256(payload).hexdigest() == item['sha256']
        if 'disassembly' in item:
            assert (path.parent / item['disassembly']).resolve() in pinned, 'Missing packaged disassembly'
        if data is not None:
            assert any(address <= start and end <= address + size and fileoff + start - address == off
                       for fileoff, address, size in segments), 'Source PT_LOAD mapping mismatch'
            assert data[off:off + len(payload)] == payload, 'Source range bytes mismatch'
        count += 1
mode = 'plus explicitly supplied original ELF hash/PT_LOAD/range comparison' if data is not None else 'package-only; original ELF not required or opened'
print(f'PASS {len(pinned)} packaged pins and {count} exact static ranges; {mode}; no SDK or GS behavior execution')
