#!/usr/bin/env python3
"""Static source-byte and derived numeric checks only. Never execute/emulate GS."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import struct

ROOT = Path(__file__).resolve().parent


def signed(value, bits):
    value &= (1 << bits) - 1
    return value - (1 << bits) if value & (1 << (bits - 1)) else value


def trunc_div(n, d):
    return n // d if n >= 0 else -((-n) // d)


def source_quantization(raw):
    n = signed(raw + 11999, 32)
    return ((n * 0x57619f1) >> 40) - (n >> 31)


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--elf', required=True, type=Path)
    p.add_argument('--input-root', required=True, type=Path, help='Read-only root containing the frozen readiness upstream documents')
    a = p.parse_args()
    binary = a.elf.read_bytes()
    evidence = json.loads((ROOT / 'EVIDENCE.json').read_text())
    assert hashlib.sha256(binary).hexdigest() == evidence['elf_sha256']
    ph = struct.unpack_from('<Q', binary, 32)[0]
    es, nn = struct.unpack_from('<HH', binary, 54)
    segments = [struct.unpack_from('<IIQQQQQQ', binary, ph + i * es) for i in range(nn)]

    def read(va, length):
        for kind, _, offset, base, _, size, _, _ in segments:
            if kind == 1 and base <= va and va + length <= base + size:
                return binary[offset + va - base:offset + va - base + length]
        raise AssertionError(('not file-backed', hex(va), length))

    rows = {}
    source_bytes = 0
    for entry in evidence['ranges']:
        path = ROOT / entry['path']
        asm = path.read_bytes()
        assert hashlib.sha256(asm).hexdigest() == entry['asm_sha256']
        lo, hi = int(entry['start'], 16), int(entry['end_exclusive'], 16)
        assert entry['bytes'] == hi - lo
        assert hashlib.sha256(read(lo, hi-lo)).hexdigest() == entry['source_sha256']
        cursor = lo
        for line in asm.decode().splitlines():
            m = re.match(r'^\s*([0-9a-f]+):\s*\t([0-9a-f ]+)\t(.*)', line)
            if not m:
                continue
            va, raw = int(m[1], 16), bytes.fromhex(m[2])
            assert va == cursor and read(va, len(raw)) == raw
            cursor += len(raw)
            rows[va] = {'va': hex(va), 'source_hex': raw.hex(), 'instruction': m[3].split(' <')[0]}
        assert cursor == hi
        source_bytes += hi-lo
    anchors = json.loads((ROOT / 'SOURCE_ANCHORS.json').read_text())
    for entry in anchors:
        assert rows[int(entry['va'], 16)] == entry
    actual_calls = [rows[va] for va in sorted(rows) if 0x52fc68 <= va < 0x52ff94 and rows[va]['instruction'].startswith('call ')]
    assert actual_calls == json.loads((ROOT / 'DIRECT_CALLS.json').read_text())
    assert len(actual_calls) == 19
    targets = []
    for call in actual_calls:
        va, raw = int(call['va'], 16), bytes.fromhex(call['source_hex'])
        assert raw[0] == 0xe8 and len(raw) == 5
        targets.append(va + 5 + struct.unpack('<i', raw[1:])[0])
    assert targets.count(0x4d483a) == 10 and targets.count(0x531ff6) == 6
    assert targets.count(0x53326c) == targets.count(0x4b9eee) == targets.count(0x5ffb94) == 1
    table = json.loads((ROOT / 'HELPER531FF6_TABLE.json').read_text())
    base, count = int(table['table_va'], 16), table['entry_count']
    raw = read(base, count * 4)
    assert raw.hex() == table['source_hex']
    target_table = [base + x for x in struct.unpack('<' + 'i' * count, raw)]
    assert [hex(x) for x in target_table] == table['targets']
    for selector, target in {0x13: 0x532105, 0x17: 0x5321b6, 0x1a: 0x532264,
                             0x1b: 0x532273, 0x40: 0x532296, 0x41: 0x5322a8}.items():
        assert target_table[selector - 0xf] == target
    for item in json.loads((ROOT / 'INPUTS.json').read_text()):
        raw = (a.input_root / item['path']).read_bytes()
        assert len(raw) == item['bytes'] and hashlib.sha256(raw).hexdigest() == item['sha256']

    # The exact magic-division proof constants cover all signed32 n. This is
    # mathematics derived from source, not original code execution/emulation.
    assert 0x57619f1 * 12000 == (1 << 40) + 224
    assert 224 * (1 << 31) < (1 << 40)
    goldens = json.loads((ROOT / 'ARITHMETIC_GOLDENS.json').read_text())
    for row in goldens['quantization']:
        raw = int(row['input_raw32_hex'], 16)
        n = signed(raw + 11999, 32)
        assert n == row['after_wrapping_plus11999']
        assert source_quantization(raw) == row['source_fixed_point_result'] == row['division_form_result'] == trunc_div(n, 12000)
    for row in goldens['combined_type1b']:
        q4, q3 = source_quantization(row['attr4_signed32']), source_quantization(row['attr3_signed32'])
        packed = ((q4 << 8) + q3) & 0xffffffff
        assert q4 == row['q4'] and q3 == row['q3']
        assert f'{packed:08x}' == row['packed_raw32_hex']
        assert f'{packed & 0xffff:04x}' == row['wire_value16_hex']
        high, low = (packed >> 8) & 255, packed & 255
        assert high == row['cache_bc_raw8'] and low == row['cache_bd_raw8']
        assert signed(high, 8) == row['cache_bc_signed8'] and signed(low, 8) == row['cache_bd_signed8']
        assert (signed(high, 8) != q4 or signed(low, 8) != q3) == row['next_visit_same_values_differ']
    for row in goldens['word_cache_types40_41']:
        raw = int(row['getter_raw32_hex'], 16)
        cached = signed(raw, 16) & 0xffffffff
        assert f'{raw & 0xffff:04x}' == row['cache_after_append_raw16_hex']
        assert f'{cached:08x}' == row['sign_extended_cache_raw32_hex']
        assert (raw != cached) == row['same_getter_repeats']
    recurrence_checks = 0
    for q4 in range(-130, 131):
        for q3 in range(-258, 259):
            packed = ((q4 << 8) + q3) & 0xffffffff
            converges = signed(packed >> 8, 8) == q4 and signed(packed, 8) == q3
            assert converges == (-128 <= q4 <= 127 and 0 <= q3 <= 127)
            recurrence_checks += 1
    print(json.dumps({'result': 'PASS', 'scope': 'Static source bytes, complete caller calls/helper table and derived numeric proof/goldens. No production caller tests, original GS execution/emulation or SDK.',
                      'elf_sha256': evidence['elf_sha256'], 'source_ranges': len(evidence['ranges']),
                      'source_bytes': source_bytes, 'instruction_anchors': len(anchors),
                      'slot1_direct_calls': len(actual_calls), 'helper_table_entries': count,
                      'numeric_goldens': sum(len(v) for k, v in goldens.items() if isinstance(v, list)),
                      'derived_recurrence_grid_checks': recurrence_checks}, indent=2))


if __name__ == '__main__':
    main()
