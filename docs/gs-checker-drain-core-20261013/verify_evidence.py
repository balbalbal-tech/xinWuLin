#!/usr/bin/env python3
"""Read-only packaged source-byte checks for checker scheduler. Never execute/emulate GS."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import struct

ROOT = Path(__file__).resolve().parent


def sha(data):
    return hashlib.sha256(data).hexdigest()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--elf', required=True, type=Path)
    args = parser.parse_args()
    data = args.elf.read_bytes()
    evidence = json.loads((ROOT / 'EVIDENCE.json').read_text())
    assert sha(data) == evidence['elf_sha256']
    assert data[:6] == b'\x7fELF\x02\x01'
    ph = struct.unpack_from('<Q', data, 32)[0]
    es, num = struct.unpack_from('<HH', data, 54)
    segments = [struct.unpack_from('<IIQQQQQQ', data, ph + i * es) for i in range(num)]

    def read(va, n):
        for kind, _, offset, base, _, size, _, _ in segments:
            if kind == 1 and base <= va and va + n <= base + size:
                return data[offset + va - base:offset + va - base + n]
        raise AssertionError(('VA not file-backed', hex(va), n))

    rows = {}
    total = 0
    for item in evidence['ranges']:
        path = ROOT / item['path']
        raw = path.read_bytes()
        assert sha(raw) == item['asm_sha256'], path
        lo, hi = int(item['start'], 16), int(item['end_exclusive'], 16)
        assert item['bytes'] == hi - lo
        assert sha(read(lo, hi - lo)) == item['source_sha256']
        cursor = lo
        for line in raw.decode().splitlines():
            match = re.match(r'^\s*([0-9a-f]+):\s*\t([0-9a-f ]+)\t(.*)', line)
            if not match:
                continue
            address = int(match[1], 16)
            code = bytes.fromhex(match[2])
            assert address == cursor, (path, hex(address), hex(cursor))
            assert read(address, len(code)) == code
            cursor += len(code)
            rows[address] = match[3].split(' <')[0]
        assert cursor == hi, (path, hex(cursor), hex(hi))
        total += hi - lo

    witnesses = {
        0x52f766: 'DWORD PTR [rax+0x2fc]',
        0x52f76e: 'js     52f95b',
        0x52f798: 'call   4bb42e',
        0x52f7a6: 'je     52f95c',
        0x52f7c8: 'je     52f882',
        0x52f880: 'call   rax',
        0x52f886: 'DWORD PTR [rax+0xa0]',
        0x52f893: 'DWORD PTR [rax+0xa0],edx',
        0x52f8a3: 'cmp    eax,0x9',
        0x52f8a6: 'jle    52f8b6',
        0x52f8ac: 'DWORD PTR [rax+0xa0],0x0',
        0x52f8c3: 'jle    52f922',
        0x52f8d2: 'jg     52f922',
        0x52f8de: 'cmp    eax,0x1',
        0x52f91d: 'call   64c262',
        0x52f92f: 'jle    52f94e',
        0x52f949: 'call   f6029c',
        0x52f952: 'BYTE PTR [rax+0x1bc],0x0',
        0x64c37d: 'call   64844a',
        0x64c39a: 'je     64c3f5',
        0x64c3b4: 'je     64c3f5',
        0x64c3c2: 'je     64c3f5',
        0x64c3dc: 'call   5ffb94',
        0x64c3f3: 'call   rbx',
        0x64c3f5: 'add    rsp,0xf8',
        0x4a6cf6: 'call   rax',
        0x4a6cff: 'je     4a6d48',
        0x4a6d21: 'call   rax',
        0x4a6d26: 'cmp    DWORD PTR [rbp-0x4],0x1',
        0x4a6d2a: 'jne    4a6d48',
        0x4a6d33: 'call   4a6d4e',
        0x4d484c: 'movsxd rdx,edx',
        0x4d484f: 'DWORD PTR [rax+rdx*4]',
        0x4bb43d: 'js     4bb464',
        0x4bb449: 'jle    4bb464',
        0x4d4f4b: 'js     4d4f72',
        0x4d4f57: 'jle    4d4f72',
        0x5ffbd2: 'call   4d4f3c',
        0x4b9f00: 'and    eax,0x200',
        0x5316f4: 'DWORD PTR [rax+0x80],edx',
        0x531772: 'call   rax',
        0x5317d3: 'ret',
    }
    for va, expected in witnesses.items():
        assert expected in rows[va], (hex(va), expected, rows.get(va))
    contract = json.loads((ROOT / 'CONTRACT.json').read_text())
    assert contract['normal_domain']['slots'] == list(range(10))
    assert contract['normal_domain']['pending_counts'] == list(range(6))
    assert [s['pending_drain_route'] for s in contract['slots']] == ['AOI'] + ['self'] * 9
    assert contract['pending_clear']['requires_dispatch_success'] is False
    assert contract['pending_clear']['normal_return_required'] is True
    print(json.dumps({
        'result': 'PASS',
        'scope': 'Read-only source bytes, contiguous disassembly and branch witnesses; no GS execution/emulation or production implementation tests.',
        'source_elf_sha256': evidence['elf_sha256'],
        'ranges': len(evidence['ranges']),
        'bytes_verified': total,
        'instruction_rows': len(rows),
        'branch_and_operation_witnesses': len(witnesses),
    }, indent=2))


if __name__ == '__main__':
    main()
