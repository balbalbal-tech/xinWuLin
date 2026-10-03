#!/usr/bin/env python3
"""Static original byte/symbol verification and independent synthetic list model. No GS execution."""
import argparse
import hashlib
import json
import struct
from pathlib import Path


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--elf', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    repo = Path(__file__).resolve().parents[2]
    evidence = repo / 'docs/gs-foundation/intrusive-lists/evidence'
    passed = []

    def check(ok, label):
        if not ok:
            raise AssertionError(label)
        passed.append(label)

    data = args.elf.read_bytes()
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

    # All normal calls in the eleven implemented function bodies are these five edges.
    for site, target in [(0x4b9d0d, 0x4b9cc6), (0x4b9d1d, 0x4b9cc6),
                         (0x4f23bb, 0x4f230c), (0x4d4832, 0x4d4770), (0xf5e265, 0xf5e1b6),
                         (0x60648a, 0x4b9cfa), (0x60649c, 0x4b9cfa), (0x6064c0, 0x4b9cfa),
                         (0x6cdc13, 0x4b9cfa), (0x6cdc23, 0x4b9cfa), (0x6cdc33, 0x4b9cfa),
                         (0x6cdc45, 0x4b9cfa), (0x6cdc57, 0x4b9cfa), (0x6cdc69, 0x4b9cfa),
                         (0x6cf07d, 0x4d4810), (0x6cf09d, 0x4d4810),
                         (0x6cf130, 0x4f2344), (0x6cf142, 0x6d85ac), (0x606f8c, 0x4f2344)]:
        blob = read(site, 5)
        check(blob[0] == 0xe8 and site + 5 + struct.unpack_from('<i', blob, 1)[0] == target,
              f'original direct call {site:x}->{target:x}')
    for address, blob, label in [
        (0x4b9ce4, '48c7400800000000', 'ctor next null'),
        (0x4b9cf0, '48c7401000000000', 'ctor previous null'),
        (0x4b9d2e, '48895008', 'head next store'),
        (0x4b9d3a, '48895028', 'tail previous store'),
        (0x4f2329, '488b4008', 'next outward link test'),
        (0xf5e1d3, '488b4010', 'previous outward link test'),
        (0x4d4798, '4885c0488b45f8', 'discarded TEST has no branch'),
        (0x4d47a7, '48895010', 'before candidate previous first'),
        (0x4d47b3, '48895008', 'before candidate next second'),
        (0x4d47c3, '48895008', 'before predecessor next third'),
        (0x4d47cf, '48895010', 'before anchor previous fourth'),
        (0xf5e216, '48895010', 'after candidate previous first'),
        (0xf5e226, '48895008', 'after candidate next second'),
        (0xf5e236, '48895010', 'after successor previous third'),
        (0xf5e242, '48895008', 'after anchor next fourth'),
        (0x4f2369, '48895008', 'unlink predecessor next first'),
        (0x4f238a, '48895010', 'unlink successor previous second'),
        (0x4f2392, '48c7401000000000', 'unlink previous null third'),
        (0x4f239e, '48c7400800000000', 'unlink next null fourth'),
        (0x606fad, 'ffd0', 'excluded later virtual destructor')]:
        expected = bytes.fromhex(blob)
        check(read(address, len(expected)) == expected, label)

    start = struct.unpack_from('<Q', data, 40)[0]
    size, count = struct.unpack_from('<HH', data, 58)
    sections = [struct.unpack_from('<IIQQQQIIQQ', data, start + i * size) for i in range(count)]

    def symbol(section, index):
        strings = sections[section[6]]
        table = data[strings[4]:strings[4] + strings[5]]
        name, info, other, ndx, value, symbol_size = struct.unpack_from('<IBBHQQ', data, section[4] + index * section[9])
        return table[name:table.find(b'\0', name)].decode('ascii'), value, symbol_size

    names = {}
    relocations = {}
    for section in sections:
        if section[1] == 11:
            for index in range(section[5] // section[9]):
                name, value, symbol_size = symbol(section, index)
                names[name] = (value, symbol_size)
        elif section[1] == 4:
            for offset in range(section[4], section[4] + section[5], section[9]):
                address, info, addend = struct.unpack_from('<QQq', data, offset)
                relocations[address] = (info & 0xffffffff, symbol(sections[section[6]], info >> 32)[0], addend)
    check(names.get('_ZTV5KNode') == (0x1c20bc0, 32), 'KNode exact dynamic vtable symbol')
    check(relocations.get(0x1e8a8e8) == (6, '_ZTV5KNode', 0), 'KNode GLOB_DAT relocation')
    check(read(0x4b9cd2, 7)[:3] == b'\x48\x8b\x15' and
          0x4b9cd9 + struct.unpack('<i', read(0x4b9cd5, 4))[0] == 0x1e8a8e8 and
          read(0x4b9cd9, 4) == bytes.fromhex('488d5210'), 'ctor symbol address point plus16')
    entries = {0x4b9cc6, 0x4b9cfa, 0x4f230c, 0x4f2344, 0x4f23a8, 0x4d4770,
               0x4d47dc, 0x4d4810, 0xf5e1b6, 0xf5e1ee, 0xf5e24e}
    check(not any(value in entries for value, size in names.values()), 'no exact exported method name for these entries')
    source_checks = len(passed)

    lists = [[], [], []]
    vectors = json.loads((args.output.parent / 'list-vectors.json').read_text())
    for row in vectors:
        op, node, selected, anchor = row['op'], row['id'], row['selected'], row['anchor']
        if op == 'unlink':
            owners = [lst for lst in lists if node in lst]
            check(len(owners) == 1, 'synthetic unlink owner ' + str(row['step']))
            owners[0].remove(node)
        else:
            check(all(node not in lst for lst in lists), 'synthetic detached candidate ' + str(row['step']))
            lst = lists[selected]
            if op == 'append': lst.append(node)
            elif op == 'prepend': lst.insert(0, node)
            elif op in ('before', 'after'): lst.insert(lst.index(anchor) + (op == 'after'), node)
            else: raise AssertionError('unknown synthetic op')
        check(lists == row['lists'], 'independent order ' + str(row['step']))
        expected = [[-1, -1, 0] for _ in range(32)]
        for lst in lists:
            for i, node in enumerate(lst):
                expected[node] = [lst[i + 1] if i + 1 < len(lst) else -1, lst[i - 1] if i else -1, 1]
        check(expected == row['links'], 'independent sentinel suppression ' + str(row['step']))

    result = dict(status='PASS', checks=len(passed), originalElfChecks=source_checks,
                  independentSequenceSteps=len(vectors), originalGsExecuted=False, passed=passed)
    args.output.write_text(json.dumps(result, indent=2) + '\n')
    print(f'INTRUSIVE_LISTS_ORIGINAL_PASS checks={len(passed)} original={source_checks} sequenceSteps={len(vectors)}')


if __name__ == '__main__':
    main()
