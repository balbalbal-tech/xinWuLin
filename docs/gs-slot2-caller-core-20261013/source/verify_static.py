#!/usr/bin/env python3
"""Verify frozen slot2 evidence against source bytes; never execute/emulate GS."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess

ROOT = Path(__file__).resolve().parent
SHA = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
RANGES = [
    ('slot2', 0x52ff94, 0x5302f8, 1),
    ('helper532334', 0x532334, 0x53284a, 1),
    ('attribute_getter', 0x4d483a, 0x4d4854, 0),
    ('npc_player_flag', 0x4b9eee, 0x4b9f07, 0),
    ('npc_owner_resolver', 0x5ffb94, 0x5ffbe0, 0),
    ('player_pool_resolver', 0x4d4f3c, 0x4d4f79, 0),
]

def digest(data):
    return hashlib.sha256(data).hexdigest()

def dump(name, value):
    (ROOT / name).write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n')

class Elf:
    def __init__(self, path):
        self.raw = path.read_bytes()
        assert digest(self.raw) == SHA, 'Wrong input ELF'
        assert self.raw[:6] == b'\x7fELF\x02\x01'
        ph = struct.unpack_from('<Q', self.raw, 32)[0]
        size, count = struct.unpack_from('<HH', self.raw, 54)
        self.segments = [struct.unpack_from('<IIQQQQQQ', self.raw, ph + i*size) for i in range(count)]
        sh = struct.unpack_from('<Q', self.raw, 40)[0]
        size, count = struct.unpack_from('<HH', self.raw, 58)
        self.sections = [struct.unpack_from('<IIQQQQIIQQ', self.raw, sh + i*size) for i in range(count)]

    def file_offset(self, va, length):
        for kind, _, offset, base, _, size, _, _ in self.segments:
            if kind == 1 and base <= va and va+length <= base+size:
                return offset + va-base
        raise AssertionError(('Unmapped source', hex(va), length))

    def read(self, va, length):
        off = self.file_offset(va, length)
        return self.raw[off:off+length]

    def data_range(self, va, length, role):
        raw = self.read(va, length)
        return {'role': role, 'va': hex(va), 'bytes': length, 'file_offset': self.file_offset(va, length),
                'source_hex': raw.hex(), 'sha256': digest(raw)}

    def relocation(self, got_va):
        hits = []
        for sec in self.sections:
            if sec[1] != 4:
                continue
            for index in range(sec[5] // sec[9]):
                off = sec[4] + index * sec[9]
                va = sec[3] + index * sec[9]
                target, info, addend = struct.unpack_from('<QQq', self.raw, off)
                if target != got_va:
                    continue
                symidx = info >> 32
                sym = self.sections[sec[6]]
                symva = sym[3] + symidx*sym[9]
                symoff = sym[4] + symidx*sym[9]
                stname, stinfo, stother, stshndx, value, size = struct.unpack_from('<IBBHQQ', self.raw, symoff)
                names = self.sections[sym[6]]
                nameoff, nameva = names[4]+stname, names[3]+stname
                end = self.raw.index(b'\0', nameoff)
                hits.append({'got_va': hex(got_va), 'type': info & 0xffffffff,
                             'symbol_index': symidx, 'symbol_value': hex(value), 'symbol_size': size,
                             'symbol_name': self.raw[nameoff:end].decode(), 'addend': addend,
                             'data': [self.data_range(got_va, 8, 'got_raw_before_relocation'),
                                      self.data_range(va, sec[9], 'rela_entry'),
                                      self.data_range(symva, sym[9], 'dynsym_entry'),
                                      self.data_range(nameva, end-nameoff+1, 'dynsym_name')]})
        assert len(hits) == 1
        return hits[0]

def instructions(asm):
    result = []
    for line in asm.splitlines():
        m = re.match(r'^\s*([0-9a-f]+):\s*\t([0-9a-f ]+)\t(.*)', line)
        if m:
            result.append({'va': hex(int(m[1], 16)), 'source_hex': bytes.fromhex(m[2]).hex(),
                           'instruction': m[3].split(' <')[0]})
    return result

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--elf', required=True, type=Path)
    parser.add_argument('--capture', action='store_true', help='Explicitly replace frozen evidence')
    parser.add_argument('--verify-upstream', action='store_true', help='Also require original provenance paths')
    a = parser.parse_args()
    elf = Elf(a.elf)
    ranges, rows = [], {}
    for name, lo, hi, pad in RANGES:
        path = ROOT / 'asm' / (name + '.asm')
        if a.capture:
            # GNU objdump reads the ELF as data, and never starts its interpreter.
            asm = subprocess.check_output(['objdump', '-d', '-M', 'intel', '--insn-width=16',
                                           f'--start-address={lo}', f'--stop-address={hi}', str(a.elf)], text=True)
            path.write_text(asm)
        asmbytes = path.read_bytes()
        insns = instructions(asmbytes.decode())
        cursor = lo
        for insn in insns:
            va, raw = int(insn['va'], 16), bytes.fromhex(insn['source_hex'])
            assert va == cursor and elf.read(va, len(raw)) == raw
            cursor += len(raw)
            rows[va] = insn
        assert cursor == hi, (name, hex(cursor), hex(hi))
        raw = elf.read(lo, hi-lo)
        ranges.append({'name': name, 'path': path.relative_to(ROOT).as_posix(), 'start': hex(lo),
                       'end_exclusive': hex(hi), 'complete_function': True,
                       'trailing_alignment_bytes': pad, 'bytes': hi-lo,
                       'file_offset': elf.file_offset(lo, hi-lo), 'source_hex': raw.hex(),
                       'source_sha256': digest(raw), 'asm_sha256': digest(asmbytes)})
    calls = [r for va, r in sorted(rows.items()) if 0x52ff94 <= va < 0x5302f8 and r['instruction'].startswith('call ')]
    for row in calls:
        va, raw = int(row['va'], 16), bytes.fromhex(row['source_hex'])
        assert raw[0] == 0xe8 and len(raw) == 5
        row['target'] = hex(va + 5 + struct.unpack('<i', raw[1:])[0])
    assert len(calls) == 26
    assert [r['target'] for r in calls] == ['0x4b9eee', '0x5ffb94'] + ['0x4d483a', '0x4d483a', '0x532334']*8
    table = elf.data_range(0x136d984, 27*4, 'helper532334_relative_switch_table')
    table['selector_base'] = '0x11'
    table['targets'] = [hex(0x136d984 + delta) for delta in struct.unpack('<27i', bytes.fromhex(table['source_hex']))]
    expected = {0x11: 0x53238e, 0x15: 0x53243f, 0x18: 0x5327b1, 0x19: 0x5327c0,
                0x25: 0x5324f0, 0x27: 0x5325a1, 0x29: 0x532652, 0x2b: 0x532703}
    assert table['targets'] == [hex(expected.get(i, 0x5327cf)) for i in range(0x11, 0x2c)]
    relocations = [elf.relocation(0x1e89d50), elf.relocation(0x1e8e4c8)]
    assert [(r['type'], r['symbol_value'], r['addend']) for r in relocations] == [(6, '0x52ff94', 0), (6, '0x1f67ea0', 0)]
    assert relocations[0]['symbol_size'] == 867
    evidence = {'elf_sha256': SHA, 'scope': 'Static source bytes only. No GS execution/emulation or production tests.',
                'ranges': ranges, 'data_ranges': [table], 'relocations': relocations}
    if a.capture:
        dump('EVIDENCE.json', evidence)
        dump('DIRECT_CALLS.json', calls)
    else:
        assert evidence == json.loads((ROOT / 'EVIDENCE.json').read_text())
        assert calls == json.loads((ROOT / 'DIRECT_CALLS.json').read_text())
    contract_path = ROOT / 'CONTRACT.json'
    assert contract_path.is_file(), 'Missing required contract'
    if contract_path.is_file():
        c = json.loads(contract_path.read_text())
        stages = c['stages']
        assert [int(x['attribute_index'], 16) for x in stages] == [1, 14, 16, 17, 31, 30, 33, 32]
        assert [int(x['cache_offset'], 16) for x in stages] == list(range(0xc4, 0xe1, 4))
        for i, stage in enumerate(stages):
            assert rows[int(stage['cache_read_va'], 16)]['instruction'] == f"mov    ebx,DWORD PTR [rax+{stage['cache_offset']}]"
            call3 = calls[2+i*3:5+i*3]
            assert [r['va'] for r in call3] == [stage['compare_getter_call_va'], stage['value_getter_call_va'], stage['helper_call_va']]
            for point, immediate in ((stage['compare_getter_call_va'], stage['attribute_index']),
                                     (stage['value_getter_call_va'], stage['attribute_index']),
                                     (stage['helper_call_va'], stage['selector'])):
                assert rows[int(point,16)-8]['instruction'] == f'mov    esi,{immediate}'
            assert int(stage['helper_target'], 16) == 0x532334
            assert stage['cache_bits'] == 32
            assert int(stage['npc_source_offset'],16) == 0x1c0 + 4*int(stage['attribute_index'],16)
            assert rows[int(stage['comparison_va'],16)]['instruction'] == 'cmp    ebx,eax'
            selector = int(stage['selector'],16)
            dual = selector not in (0x18,0x19)
            assert stage['wire_types'] == [hex(x) for x in ([selector-1,selector] if dual else [selector])]
            assert stage['accepted_normal_counts'] == ([0,1,2] if dual else [0,1,2,3,4])
            assert stage['helper_write_order'] == ('high type16, high value16, count+1, cache32, low type16, low value16, count+1' if dual else 'cache32, type16, value16, count+1')
            helper_call = int(stage['helper_call_va'],16)
            assert rows[helper_call+5]['instruction'] == 'test   eax,eax'
            assert rows[helper_call+7]['instruction'] == 'sete   al'
            assert rows[helper_call+10]['instruction'] == 'test   al,al'
            if i < 7:
                assert stage['helper_failure_exit_va'] == hex(0x5302dd+i*3)
                assert rows[helper_call+12]['instruction'] == f'jne    {0x5302dd+i*3:x}'
            else:
                assert stage['helper_failure_exit_va'] is None
                assert rows[helper_call+12]['instruction'] == 'jmp    5302f0'
        # The retained owner stack slot has stores only, never a later read.
        uses = [r for va,r in sorted(rows.items()) if 0x52ff94 <= va < 0x5302f8 and '[rbp-0x18]' in r['instruction']]
        assert [r['va'] for r in uses] == ['0x52ffb0', '0x52ffd9']
        for va, expected in {0x53234d:'cmp    al,0x4', 0x53234f:'jle    53235b',
                             0x5ffbb3:'je     5ffbd9', 0x4d4f4b:'js     4d4f72',
                             0x4d4f57:'jle    4d4f72', 0x4b9f00:'and    eax,0x200'}.items():
            assert rows[va]['instruction'] == expected
        for va in [0x5323a7,0x532458,0x532509,0x5325ba,0x53266b,0x53271c]:
            assert rows[va]['instruction'] == 'cmp    eax,0x2'
            assert rows[va+3]['instruction'].startswith('jle ')
        for va, offset in [(0x532423,0xc4),(0x5324d4,0xc8),(0x5327b8,0xcc),(0x5327c7,0xd0),
                           (0x532585,0xd4),(0x532636,0xd8),(0x5326e7,0xdc),(0x532798,0xe0)]:
            assert rows[va]['instruction'] == f'mov    DWORD PTR [rax+{hex(offset)}],edx'
    if a.verify_upstream:
        for item in json.loads((ROOT / 'INPUTS.json').read_text()):
            raw = (ROOT.parent / item['path']).read_bytes()
            assert digest(raw) == item['sha256'] and len(raw) == item['bytes']
    print(json.dumps({'result': 'PASS', 'scope': 'Static bytes and selected control-flow/contract anchors only. Complete semantic interpretation is manually reviewed, not automatically proved. No original GS execution/emulation, production implementation tests or SDK.',
                      'elf_sha256': SHA, 'complete_function_ranges': len(ranges),
                      'source_bytes_including_two_alignment_bytes': sum(r['bytes'] for r in ranges),
                      'caller_direct_calls': len(calls), 'getter_calls_in_caller': 16, 'helper_calls_in_caller': 8,
                      'switch_table_entries': len(table['targets']), 'verified_relocations': len(relocations),
                      'verified_upstream_inputs': a.verify_upstream}, indent=2))

if __name__ == '__main__':
    main()
