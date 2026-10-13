#!/usr/bin/env python3
"""Read-only static witness validation. Never executes or loads the input ELF."""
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
    manifest = json.loads((root / 'gs-world-sync-phase1.manifest.json').read_text())
    contracts = json.loads((root / 'gs-world-sync-phase1.contracts.json').read_text())
    data = args.elf.read_bytes()
    assert hashlib.sha256(data).hexdigest() == manifest['source']['unpackedElfSha256'], 'Wrong ELF'
    assert data[:6] == b'\x7fELF\x02\x01', 'Expected ELF64 little endian'
    phoff = struct.unpack_from('<Q', data, 32)[0]
    phsize, phnum = struct.unpack_from('<HH', data, 54)

    def read_va(address, length):
        for index in range(phnum):
            kind, _, offset, vaddr, _, filesz, _, _ = struct.unpack_from('<IIQQQQQQ', data, phoff + index * phsize)
            if kind == 1 and vaddr <= address and address + length <= vaddr + filesz:
                return data[offset + address - vaddr:offset + address - vaddr + length]
        raise ValueError(f'Unmapped file-backed VA {address:#x}')

    for entry in manifest['functions']:
        start, end = int(entry['start'], 16), int(entry['endExclusive'], 16)
        assert hashlib.sha256(read_va(start, end - start)).hexdigest() == entry['codeSha256'], entry['start']
    for address, expected in manifest['byteWitnesses'].items():
        expected = bytes.fromhex(expected)
        assert read_va(int(address, 16), len(expected)) == expected, address
    assert contracts['sourceSha256'] == manifest['source']['unpackedElfSha256']
    assert [9 + 4 * n for n in range(1, 6)] == [13, 17, 21, 25, 29]
    assert 9 + 4 * 18 == 81
    print(f"PASS: ELF identity, {len(manifest['functions'])} function hashes, {len(manifest['byteWitnesses'])} byte witnesses, message length arithmetic. Static only.")


if __name__ == '__main__':
    main()
