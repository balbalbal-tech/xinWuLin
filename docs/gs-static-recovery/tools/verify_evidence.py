#!/usr/bin/env python3
"""Verify this Git-sized evidence package; optional ELF is read as data only."""
import argparse
import hashlib
import json
from pathlib import Path, PurePosixPath
import struct


def main():
    root = Path(__file__).resolve().parents[1]
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--elf', type=Path)
    args = parser.parse_args()
    count = 0
    for line in (root / 'SHA256SUMS').read_text().splitlines():
        expected, relative = line.split('  ', 1)
        name = PurePosixPath(relative)
        if name.is_absolute() or '..' in name.parts:
            raise ValueError('Unsafe manifest path')
        data = (root / relative).read_bytes()
        if hashlib.sha256(data).hexdigest() != expected:
            raise ValueError('Changed package file: ' + relative)
        if data.startswith(b'\x7fELF') or relative.endswith(('.zip', '.sqlite', '.pyc')):
            raise ValueError('Excluded file type found: ' + relative)
        count += 1
    print(f'{count} package checksums verified')
    if args.elf is None:
        print('Optional fresh ELF witness checks not requested')
        return
    data = args.elf.read_bytes()
    witness = json.loads((root / 'evidence/subskill-byte-witness.json').read_text())
    if hashlib.sha256(data).hexdigest() != witness['derived_sha256']:
        raise ValueError('Wrong derived ELF fingerprint')
    for fragment in witness['fragments']:
        start = int(fragment['address'], 16) - 0x400000
        expected = bytes.fromhex(fragment['hex'])
        if data[start:start + len(expected)] != expected:
            raise ValueError('Changed instruction witness at ' + fragment['address'])
    for record in witness['level_names'].values():
        start = int(record['address'], 16) - 0x400000
        if data[start:data.index(b'\0', start)].decode() != record['name']:
            raise ValueError('Changed level parameter name')
    table = witness['vtable']
    words = struct.unpack_from('<9Q', data, int(table['address'], 16) - 0x600000)
    if [hex(value) for value in words] != table['words']:
        raise ValueError('Changed KSkill vtable')
    print(f"{len(witness['fragments'])} instruction witnesses, 4 names and KSkill vtable verified")


if __name__ == '__main__':
    main()
