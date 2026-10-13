#!/usr/bin/env python3
"""Read-only witnesses for a specific ELF. Never executes/loads the old server."""
import argparse
import hashlib
import json
from pathlib import Path
import struct


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--elf', required=True, type=Path)
    args = parser.parse_args()
    root = Path(__file__).resolve().parent
    manifest = json.loads((root / 'gs-world-sync-phase2.manifest.json').read_text())
    contracts = json.loads((root / 'gs-world-sync-phase2.contracts.json').read_text())
    data = args.elf.read_bytes()
    assert hashlib.sha256(data).hexdigest() == manifest['source']['unpackedElfSha256'], 'Wrong ELF'
    assert data[:6] == b'\x7fELF\x02\x01', 'Expected ELF64 little endian'
    phoff = struct.unpack_from('<Q', data, 32)[0]
    phsize, phnum = struct.unpack_from('<HH', data, 54)

    def read_va(address, length):
        for index in range(phnum):
            kind, _, offset, vaddr, _, filesz, _, _ = struct.unpack_from('<IIQQQQQQ', data, phoff + index * phsize)
            if kind == 1 and vaddr <= address and address + length <= vaddr + filesz:
                start = offset + address - vaddr
                return data[start:start + length]
        raise ValueError(f'Unmapped file-backed VA {address:#x}')

    for entry in manifest['functions']:
        start, end = int(entry['start'], 16), int(entry['endExclusive'], 16)
        assert hashlib.sha256(read_va(start, end - start)).hexdigest() == entry['codeSha256'], entry['start']
    for address, expected in manifest['byteWitnesses'].items():
        expected = bytes.fromhex(expected)
        assert read_va(int(address, 16), len(expected)) == expected, address
    for entry in manifest['dataTables']:
        assert hashlib.sha256(read_va(int(entry['address'], 16), entry['size'])).hexdigest() == entry['sha256'], entry['address']
    assert contracts['sourceSha256'] == manifest['source']['unpackedElfSha256']
    # Decode table indirections rather than treating nearby symbol labels as names.
    for command in contracts['movement']['commandIds']:
        base = int(contracts['movement']['commandJumpTable'], 16)
        target = base + struct.unpack('<i', read_va(base + 4 * command, 4))[0]
        assert target == 0x5ae4cc, (command, hex(target))
    base = int(contracts['movement']['actionTable'], 16)
    pointer, adjustment = struct.unpack('<QQ', read_va(base + 16, 16))
    assert (pointer, adjustment) == (0x5bcb1e, 0)
    # Check complete field coverage including explicitly unknown bytes.
    for msg in contracts['messages']:
        if msg['direction'] != 'S2C':
            continue
        variants = msg.get('lengthVariants', [{'length': msg.get('fixedLength')}])
        for variant in variants:
            length = variant['length']
            fields = [f for f in msg['fields'] if not f.get('condition') or length == 31]
            covered = set()
            for field in fields:
                positions = set(range(field['offset'], field['offset'] + field['size']))
                assert not covered & positions, (msg['id'], 'overlap')
                covered |= positions
            holes = {i for lo, hi in msg['unwrittenRanges'] for i in range(lo, hi + 1)}
            assert not covered & holes, msg['id']
            assert covered | holes == set(range(length)), (msg['id'], length)
    assert contracts['clock']['defaultTargetTicksPerSecond'] == 18
    assert read_va(0x4b000c, 10) == bytes.fromhex('c78008ef120012000000')
    print(f"PASS: ELF identity, {len(manifest['functions'])} function hashes, {len(manifest['byteWitnesses'])} instruction witnesses, 2 tables, S2C field coverage. Static only.")


if __name__ == '__main__':
    main()
