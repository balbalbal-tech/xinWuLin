#!/usr/bin/env python3
"""Static original/dependency verification and independent write-set oracle. No GS execution."""
import argparse
import hashlib
import json
import struct
from pathlib import Path


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--elf', type=Path, required=True)
    p.add_argument('--foundation-repo', type=Path, required=True)
    p.add_argument('--output', type=Path, required=True)
    a = p.parse_args()
    repo = Path(__file__).resolve().parents[2]
    evidence = repo / 'docs/gs-foundation/region-construction/evidence'
    passed = []

    def check(ok, label):
        if not ok: raise AssertionError(label)
        passed.append(label)

    data = a.elf.read_bytes()
    check(len(data) == 26589960 and hashlib.sha256(data).hexdigest() ==
          'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf', 'exact original ELF')
    start = struct.unpack_from('<Q', data, 32)[0]
    size, count = struct.unpack_from('<HH', data, 54)
    segments = [struct.unpack_from('<IIQQQQQQ', data, start + i * size) for i in range(count)]

    def read(address, length):
        for kind, flags, offset, virtual, physical, filesz, memsz, align in segments:
            if kind == 1 and virtual <= address and address + length <= virtual + filesz:
                return data[offset + address - virtual:offset + address - virtual + length]
        raise AssertionError('unmapped original address')

    for row in json.loads((evidence / 'elf-witness.json').read_text())['ranges']:
        blob = bytes.fromhex(row['hex'])
        check(len(blob) == row['length'] and hashlib.sha256(blob).hexdigest() == row['sha256'] and
              read(int(row['address'], 16), len(blob)) == blob, 'original range: ' + row['label'])

    for site in [0x6cdc13, 0x6cdc23, 0x6cdc33, 0x6cdc45, 0x6cdc57, 0x6cdc69]:
        blob = read(site, 5)
        check(blob[0] == 0xe8 and site + 5 + struct.unpack_from('<i', blob, 1)[0] == 0x4b9cfa,
              'constructor list call ' + hex(site))
    memsets = [(0x6cdcd2, 0x128, 0x20), (0x6cdcee, 0x1170, 0x200),
               (0x6cdd0a, 0x1370, 0x200), (0x6cdd26, 0x1570, 0x200),
               (0x6cdd42, 0x1770, 0x800), (0x6cdd6c, 0x970, 0x800),
               (0x6cdd97, 0x1170, 0x200), (0x6cddb3, 0x1370, 0x200),
               (0x6cddcf, 0x1570, 0x200), (0x6cddeb, 0x1770, 0x800)]
    for site, offset, length in memsets:
        prefix = bytes.fromhex('4805') + struct.pack('<I', offset) + b'\xba' + struct.pack('<I', length) + bytes.fromhex('be000000004889c7')
        blob = read(site, 5)
        check(read(site - 19, 19) == prefix and blob[0] == 0xe8 and
              site + 5 + struct.unpack_from('<i', blob, 1)[0] == 0x44b268,
              f'memset exact destination{offset:x} count{length:x} zero at{site:x}')
    writes = [(0x6cdc72, 0, 0xffffffff, 'c700'), (0x6cdc7c, 4, 0xffffffff, 'c74004'),
              (0x6cdc87, 0x1f80, 0, None), (0x6cdc95, 0x1f70, 0, None),
              (0x6cdca3, 0x1f74, 0, None), (0x6cdcb1, 0x1f78, 0, None),
              (0x6cdd4b, 0x1f7c, 0, None), (0x6cddf4, 0x1f7c, 0, None)]
    for site, offset, value, short_prefix in writes:
        prefix = bytes.fromhex(short_prefix) if short_prefix else b'\xc7\x80' + struct.pack('<I', offset)
        blob = prefix + struct.pack('<I', value)
        check(read(site, len(blob)) == blob, f'32-bit scalar write{offset:x} at{site:x}')
    for site, target in [(0x6da949, 0x6cdbfc), (0x6daa6f, 0x6cde00),
                         (0x6daa9b, 0x6cdd74), (0x6d97ca, 0x69b9ec), (0x6d97fd, 0x6ce6a4)]:
        blob = read(site, 5)
        check(blob[0] == 0xe8 and site + 5 + struct.unpack_from('<i', blob, 1)[0] == target,
              f'context call{site:x}->{target:x}')
    for address, expected, label in [(0x6da94e, '4981c7881f0000', 'region array stride'),
                                     (0x69b9f8, '8b80801f0000', 'activation getter offset'),
                                     (0x6d97cf, '85c00f95c0', 'activation nonzero consumer'),
                                     (0x6daabd, '8902', 'region index assigned later'),
                                     (0x6cdd71, 'c9c3', 'constructor ends before separate reset')]:
        blob = bytes.fromhex(expected)
        check(read(address, len(blob)) == blob, label)

    start = struct.unpack_from('<Q', data, 40)[0]
    size, count = struct.unpack_from('<HH', data, 58)
    sections = [struct.unpack_from('<IIQQQQIIQQ', data, start + i * size) for i in range(count)]

    def symbol(section, index):
        strings = sections[section[6]]
        table = data[strings[4]:strings[4] + strings[5]]
        name, info, other, ndx, value, size = struct.unpack_from('<IBBHQQ', data, section[4] + index * section[9])
        return table[name:table.find(b'\0', name)].decode('ascii'), value

    imports = {}
    symbols = {}
    for section in sections:
        if section[1] == 11:
            for index in range(section[5] // section[9]):
                name, value = symbol(section, index); symbols[name] = value
        elif section[1] == 4:
            for offset in range(section[4], section[4] + section[5], section[9]):
                address, info, addend = struct.unpack_from('<QQq', data, offset)
                if info & 0xffffffff == 7: imports[address] = symbol(sections[section[6]], info >> 32)[0]
    plt = read(0x44b268, 6)
    got = 0x44b26e + struct.unpack_from('<i', plt, 2)[0]
    check(plt[:2] == b'\xff\x25' and imports.get(got) == 'memset', 'original memset import identity')
    check(not any(value in {0x6cdbfc, 0x6cdd74, 0x69b9ec} for value in symbols.values()), 'no exact exported constructor reset getter names')
    source_checks = len(passed)
    for row in json.loads((evidence / 'dependency-baseline.json').read_text())['files']:
        check(hashlib.sha256((a.foundation_repo / row['path']).read_bytes()).hexdigest() == row['sha256'], 'unchanged dependency ' + row['path'])
    dependency_checks = len(passed) - source_checks

    def clear_ranges(values, kinds, ranges, kind):
        for offset, length in ranges:
            values[offset:offset + length] = b'\0' * length
            kinds[offset:offset + length] = bytes([kind]) * length

    vectors = json.loads((a.output.parent / 'region-vectors.json').read_text())
    reset_ranges = [(0x1170, 0x200), (0x1370, 0x200), (0x1570, 0x200), (0x1770, 0x800), (0x1f7c, 4)]
    for row in vectors:
        values = bytearray((i * 37 + row['seed']) & 255 for i in range(0x1f88)) if 'seed' in row else bytearray(0x1f88)
        kinds = bytearray([1 if 'seed' in row else 0] * 0x1f88)
        if row['kind'] == 'resetProjection':
            clear_ranges(values, kinds, reset_ranges, 4)
            digest = hashlib.sha256(values).hexdigest()
        else:
            # Independent offset write set, not an import of managed implementation.
            values[:8] = b'\xff' * 8; kinds[:8] = b'\x02' * 8
            kinds[8:0x128] = b'\x03' * 0x120; values[8:0x128] = b'\0' * 0x120
            clear_ranges(values, kinds, [(0x1f80, 4), (0x1f70, 4), (0x1f74, 4), (0x1f78, 4),
                         (0x128, 0x20), (0x1170, 0x200), (0x1370, 0x200), (0x1570, 0x200),
                         (0x1770, 0x800), (0x1f7c, 4), (0x970, 0x800)], 2)
            if row['kind'] == 'freshReset': clear_ranges(values, kinds, reset_ranges, 4)
            output = bytearray()
            for kind, value in zip(kinds, values): output.extend([kind, value])
            digest = hashlib.sha256(output).hexdigest()
        check(digest == row['hash'], 'independent write-set vector ' + row['kind'] + ' ' + str(row.get('seed', '')))

    result = dict(status='PASS', checks=len(passed), originalElfChecks=source_checks,
                  frozenDependencyChecks=dependency_checks, independentVectors=len(vectors), originalGsExecuted=False, passed=passed)
    a.output.write_text(json.dumps(result, indent=2) + '\n')
    print(f'REGION_CONSTRUCTION_ORIGINAL_PASS checks={len(passed)} original={source_checks} dependencies={dependency_checks} vectors={len(vectors)}')


if __name__ == '__main__': main()
