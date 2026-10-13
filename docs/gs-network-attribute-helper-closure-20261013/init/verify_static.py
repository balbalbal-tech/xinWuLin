#!/usr/bin/env python3
"""Read-only evidence checks. Never execute the audited ELF. No SDK or DB needed."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess

ROOT = Path(__file__).resolve().parent
HEXLINE = re.compile(r'^\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )*[0-9a-f]{2})\s')
BRANCH = re.compile(r'^\s*([0-9a-f]+):\s+([0-9a-f ]+)\s+((?:call|j[a-z]+)\s+([0-9a-f]+))(?:\s|$)')

def sha(data):
    return hashlib.sha256(data).hexdigest()

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--elf', required=True, type=Path, help='Read-only original ELF input')
    parser.add_argument('--skip-global-scan', action='store_true', help='Only verify local bytes; explicitly omit global xref rescan')
    args = parser.parse_args()
    data = args.elf.read_bytes()
    evidence = json.loads((ROOT / 'SOURCE_EVIDENCE.json').read_text())
    refs = json.loads((ROOT / 'global-reference-scan.json').read_text())
    assert data[:6] == b'\x7fELF\x02\x01', 'Expected ELF64 little endian'
    assert sha(data) == evidence['elf_sha256'] == refs['elf_sha256'], 'ELF hash mismatch'
    phoff = struct.unpack_from('<Q', data, 32)[0]
    entsize, count = struct.unpack_from('<HH', data, 54)
    loads = []
    for i in range(count):
        kind, flags, off, va, _, filesz, _, _ = struct.unpack_from('<IIQQQQQQ', data, phoff + i * entsize)
        if kind == 1:
            loads.append((va, off, filesz))
    def source(va, size):
        for base, off, filesz in loads:
            if base <= va and va + size <= base + filesz:
                offset = off + va - base
                return offset, data[offset:offset + size]
        raise AssertionError('Unmapped source ' + hex(va))
    byte_count = 0
    for item in evidence['functions']:
        start = int(item.get('range_start', item['function_va']), 16)
        offset, expected = source(start, item['size'])
        assert offset == int(item['file_offset'], 16)
        assert expected.hex() == item['source_hex'] and sha(expected) == item['source_sha256']
        asm_data = (ROOT / item['asm_file']).read_bytes()
        assert sha(asm_data) == item['asm_sha256'], item['asm_file']
        cursor = start
        for line in asm_data.decode().splitlines():
            match = HEXLINE.match(line)
            if not match:
                continue
            va, raw = int(match[1], 16), bytes.fromhex(match[2])
            assert va == cursor, 'Non-contiguous disassembly in ' + item['asm_file']
            assert source(va, len(raw))[1] == raw
            cursor += len(raw)
        assert cursor == int(item['end_exclusive'], 16)
        byte_count += len(expected)
    for item in evidence['data']:
        offset, raw = source(int(item['va'], 16), item['size'])
        assert offset == int(item['file_offset'], 16)
        assert raw.hex() == item['source_hex'] and sha(raw) == item['source_sha256']
    # GOT file bytes are zero. Slot functions are established by dynamic relocations,
    # not by treating those original GOT bytes as resolved executable addresses.
    slot_targets = [0x5318ce, 0x52fc68, 0x52ff94, 0x5302f8, 0x5305e0,
                    0x530a04, 0x530fb6, 0x53159a, 0x5317c6, 0x5317d4]
    for item in json.loads((ROOT / 'DYNAMIC_SLOT_POINTERS.json').read_text()):
        target, info, addend = struct.unpack('<QQq', source(int(item['relocation_va'], 16), 24)[1])
        assert target == int(item['got_va'], 16) and info & 0xffffffff == 6
        assert info >> 32 == item['symbol_index'] and addend == item['addend'] == 0
        symbol = struct.unpack('<IBBHQQ', source(int(item['symbol_record_va'], 16), 24)[1])
        assert symbol[4] == int(item['symbol_value'], 16) == slot_targets[item['slot']]
        name = item['symbol_name'].encode() + b'\0'
        assert source(int(item['symbol_name_va'], 16), len(name))[1] == name
        assert source(target, 8)[1] == b'\0' * 8
    for target in ['0x52f3a2', '0x52fab2']:
        actual = []
        for line in (ROOT / 'evidence' / (target[2:] + '.asm')).read_text().splitlines():
            match = re.search(r'^\s*([0-9a-f]+):.*?mov\s+(BYTE|WORD|DWORD|QWORD) PTR \[rax\+0x([0-9a-f]+)\],0x([0-9a-f]+)', line)
            if match:
                actual.append({'site': hex(int(match[1], 16)), 'offset': hex(int(match[3], 16)),
                               'width': {'BYTE': 1, 'WORD': 2, 'DWORD': 4, 'QWORD': 8}[match[2]], 'value': int(match[4], 16)})
        assert actual == json.loads((ROOT / 'INIT_STORES.json').read_text())[target]
    # The Notify selector witness is recomputed from the raw signed relative table.
    base = 0x13ab0c0
    assert base + struct.unpack('<i', source(base + 14 * 4, 4)[1])[0] == 0x664f67
    # Pointer constants are scanned in all file-backed PT_LOAD segments, at any alignment.
    for target, item in refs['targets'].items():
        for width, key in [(4, 'embedded_le32_candidates'), (8, 'embedded_le64_candidates')]:
            found = []
            pattern = int(target, 16).to_bytes(width, 'little')
            for va, off, size in loads:
                at = data.find(pattern, off, off + size)
                while at != -1:
                    found.append(hex(va + at - off))
                    at = data.find(pattern, at + 1, off + size)
            assert found == [q['va'] for q in item[key]], (target, key, found)
        # Exact direct-call witnesses include source bytes independently of objdump scan.
        for row in item['exact_entry_direct_branches']:
            match = HEXLINE.match(row['asm'])
            assert match
            va, raw = int(match[1], 16), bytes.fromhex(match[2])
            assert source(va, len(raw))[1] == raw
    result = {'status': 'pass', 'elf_sha256': sha(data), 'local_ranges': len(evidence['functions']), 'local_source_bytes': byte_count, 'data_ranges': len(evidence['data']), 'pointer_candidate_scan': 'pass', 'global_decoded_reference_scan': 'not_run' if args.skip_global_scan else 'pass'}
    if not args.skip_global_scan:
        targets = {int(a, 16): (int(r['function']['end'], 16), r) for a, r in refs['targets'].items()}
        exact = {a: set() for a in targets}
        cross = {a: set() for a in targets}
        inline = set()
        count = 0
        proc = subprocess.Popen(['objdump', '-d', '-M', 'intel', '--insn-width=16', str(args.elf)], stdout=subprocess.PIPE, text=True)
        for line in proc.stdout:
            if re.match(r'^\s*[0-9a-f]+:', line):
                count += 1
            match = BRANCH.match(line)
            if match:
                site, target = int(match[1], 16), int(match[4], 16)
                for a, (end, _) in targets.items():
                    if target == a:
                        exact[a].add(site)
                    elif a < target < end and not a <= site < end:
                        cross[a].add((site, target))
            # Ignore nearest-symbol titles and comments; match complete numeric operands.
            operand = line.split('\t')[-1].split('#')[0].split('<')[0]
            if re.search(r'0x(?:5cf0|5d90|5eac)(?![0-9a-f])', operand):
                line_match = HEXLINE.match(line)
                if line_match:
                    inline.add(int(line_match[1], 16))
        assert proc.wait() == 0, 'objdump failed'
        for a, (_, item) in targets.items():
            assert exact[a] == {int(q['site'], 16) for q in item['exact_entry_direct_branches']}, ('direct references changed', hex(a))
            assert cross[a] == {(int(q['site'], 16), int(q['target'], 16)) for q in item['cross_function_interior_branches']}, ('interior references changed', hex(a))
        assert inline == {int(HEXLINE.match(q)[1], 16) for q in refs['exact_inline_player_checker_offset_operands']}, 'Inline checker offset references changed'
        result['decoded_instruction_lines'] = count
        result['direct_reference_targets'] = len(targets)
        result['exact_inline_checker_address_sites'] = len(inline)
    print(json.dumps(result, indent=2))

if __name__ == '__main__':
    main()
