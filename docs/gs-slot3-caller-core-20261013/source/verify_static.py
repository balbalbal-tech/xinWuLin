#!/usr/bin/env python3
"""Verify frozen slot3 evidence against source bytes; never execute/emulate GS."""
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
    ('slot3', 0x5302f8, 0x5305e0, 1),
    ('helper53284a', 0x53284a, 0x5329b2, 1),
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
    parser.add_argument('--verify-upstream', action='store_true')
    a = parser.parse_args()
    elf = Elf(a.elf)
    ranges, rows = [], {}
    for name, lo, hi, pad in RANGES:
        path = ROOT / 'asm' / (name + '.asm')
        if a.capture:
            asm = subprocess.check_output(['objdump', '-d', '-M', 'intel', '--insn-width=16',
                                           f'--start-address={lo}', f'--stop-address={hi}', str(a.elf)], text=True)
            path.write_text(asm)
        asmbytes = path.read_bytes()
        insns = instructions(asmbytes.decode())
        cursor = lo
        for insn in insns:
            va, raw = int(insn['va'], 16), bytes.fromhex(insn['source_hex'])
            assert va == cursor and elf.read(va, len(raw)) == raw, (name, hex(va))
            cursor += len(raw)
            rows[va] = insn
        assert cursor == hi, (name, hex(cursor), hex(hi))
        raw = elf.read(lo, hi-lo)
        ranges.append({'name': name, 'path': path.relative_to(ROOT).as_posix(), 'start': hex(lo),
                       'end_exclusive': hex(hi), 'complete_function': True,
                       'trailing_alignment_bytes': pad, 'bytes': hi-lo,
                       'file_offset': elf.file_offset(lo, hi-lo), 'source_hex': raw.hex(),
                       'source_sha256': digest(raw), 'asm_sha256': digest(asmbytes)})
    calls = [r.copy() for va, r in sorted(rows.items()) if 0x5302f8 <= va < 0x5305e0 and r['instruction'].startswith('call ')]
    for row in calls:
        va, raw = int(row['va'], 16), bytes.fromhex(row['source_hex'])
        assert raw[0] == 0xe8 and len(raw) == 5
        row['target'] = hex(va + 5 + struct.unpack('<i', raw[1:])[0])
    assert len(calls) == 16
    assert [r['target'] for r in calls] == ['0x4b9eee', '0x5ffb94'] + ['0x53284a']*5 + ['0x4d483a', '0x4d483a', '0x53284a']*3
    table = elf.data_range(0x136d9f0, 13*4, 'helper53284a_relative_switch_table')
    table['selector_base'] = '0x2f'
    table['targets'] = [hex(0x136d9f0 + delta) for delta in struct.unpack('<13i', bytes.fromhex(table['source_hex']))]
    expected = {0x2f:0x5328a4,0x30:0x5328b9,0x31:0x5328cb,0x32:0x5328dd,0x33:0x5328ef,0x39:0x532901,0x3a:0x532913,0x3b:0x532925}
    assert table['targets'] == [hex(expected.get(i, 0x532937)) for i in range(0x2f, 0x3c)]
    relocations = [elf.relocation(0x1e8b0a8), elf.relocation(0x1e8e4c8)]
    assert [(r['type'], r['symbol_value'], r['addend']) for r in relocations] == [(6, '0x5302f8', 0), (6, '0x1f67ea0', 0)]
    assert relocations[0]['symbol_size'] == 743
    assert relocations[0]['symbol_name'] == '_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc'
    # Independently validate reset writes, not just an imported assertion.
    reset = json.loads((ROOT/'RESET_REFERENCES.json').read_text())
    assert len(reset) == 16
    resets = []
    for s in reset:
        va, offset = int(s['site'],16), int(s['offset'],16)
        assert s['width']==2 and s['value']==0
        raw = b'\x66\xc7\x80'+struct.pack('<I',offset)+b'\x00\x00'
        assert elf.read(va,len(raw)) == raw
        resets.append(elf.data_range(va,len(raw),f"reset{ s['function'] }_store{ s['offset'] }"))
    ctor=elf.data_range(0x52f27c,0x1b,'constructor_slot3_pointer_and_zero_adjustment')
    assert elf.read(0x52f280,7)==bytes.fromhex('488b1521be9501')
    assert 0x52f287+struct.unpack('<i',elf.read(0x52f283,4))[0]==0x1e8b0a8
    assert elf.read(0x52f287,4)==bytes.fromhex('48895030')
    assert elf.read(0x52f28f,8)==bytes.fromhex('48c7403800000000')
    evidence = {'elf_sha256': SHA, 'scope':'Read-only static source bytes; never execute/emulate GS.',
                'ranges':ranges,'data_ranges':[table,ctor]+resets,'relocations':relocations}
    c=json.loads((ROOT/'CONTRACT.json').read_text())
    stages=c['stages']
    assert [x['selector'] for x in stages]==[hex(x) for x in [0x2f,0x30,0x31,0x32,0x33,0x39,0x3a,0x3b]]
    assert [x['npc_source_offset'] for x in stages]==[hex(x) for x in [0x1814,0x1818,0x181c,0x1820,0x1822,0x268,0x280,0x400]]
    assert [x['source_bits'] for x in stages]==[32,16,32,16,16,32,32,32]
    assert [x['cache_offset'] for x in stages]==[hex(x) for x in range(0xe4,0xf4,2)]
    for i,s in enumerate(stages):
        assert s['cache_bits']==16 and s['comparison_bits']==s['source_bits']
        assert s['source_kind']==('direct_npc_field' if i<5 else 'attribute_getter32')
        assert s['getter_target']==(None if i<5 else '0x4d483a')
        assert s['helper_target']=='0x53284a'
        assert s['value_transform']==('signextend16(second source word) to raw32' if s['source_bits']==16 else 'second raw32 unchanged')
        word=s['source_bits']==16
        cr,fr,sr,cmp,h=[int(s[k],16) for k in ['cache_read_va','comparison_source_read_or_call_va','value_source_reread_or_call_va','comparison_va','helper_call_va']]
        assert rows[cr]['instruction']==f"movzx  {'edx' if word else 'eax'},WORD PTR [rax+{s['cache_offset']}]"
        if word:
            assert rows[cmp]['instruction']=='cmp    dx,ax'
            assert rows[fr]['instruction']==rows[sr]['instruction']==f"movzx  eax,WORD PTR [rax+{s['npc_source_offset']}]"
            assert rows[sr+7]['instruction']=='movsx  edx,ax'
            assert s['cache_sign_extend_va'] is None
        else:
            reg='ebx' if i>=5 else 'edx'
            assert rows[int(s['cache_sign_extend_va'],16)]['instruction']==f'movsx  {reg},ax'
            assert rows[cmp]['instruction']==f'cmp    {reg},eax'
            if i<5:
                assert rows[fr]['instruction']==f"mov    eax,DWORD PTR [rax+{s['npc_source_offset']}]"
                assert rows[sr]['instruction']==f"mov    edx,DWORD PTR [rax+{s['npc_source_offset']}]"
            else:
                for va in (fr,sr):
                    assert rows[va]['instruction']=='call   4d483a'
                    assert rows[va-8]['instruction']==f"mov    esi,{s['attribute_index']}"
                    assert rows[va-14]['instruction']=='add    rax,0x1c0'
                assert rows[sr+5]['instruction']=='mov    edx,eax'
                assert int(s['npc_source_offset'],16)==0x1c0+4*int(s['attribute_index'],16)
        equal_branch=cmp+(3 if word else 2) if i<5 else cmp+7
        next_stage=stages[i+1]['cache_read_va'] if i<7 else None
        expected_next=int(next_stage,16)-4 if next_stage else 0x5305d8
        assert rows[equal_branch]['instruction']==f'je     {expected_next:x}'
        assert rows[h]['instruction']=='call   53284a'
        assert rows[h-8]['instruction']==f"mov    esi,{s['selector']}"
        assert rows[h+5]['instruction']=='test   eax,eax'
        assert rows[h+7]['instruction']=='sete   al'
        assert rows[h+10]['instruction']=='test   al,al'
        assert rows[h+12]['instruction']==(f"jne    {int(s['helper_failure_exit_va'],16):x}" if i<7 else 'jmp    5305d8')
        assert s['wire_types']==[s['selector']]
        assert s['accepted_normal_counts']==[0,1,2,3,4]
        assert rows[int(c['helper']['cache_store_vas'][i],16)]['instruction']==f"mov    WORD PTR [rax+{s['cache_offset']}],dx"
    uses=[r['va'] for va,r in sorted(rows.items()) if 0x5302f8<=va<0x5305e0 and '[rbp-0x18]' in r['instruction']]
    assert uses==['0x530314','0x53033d']
    anchors={0x530309:'cmp    QWORD PTR [rbp-0x30],0x0',0x53030e:'je     5305d8',0x530323:'call   4b9eee',0x53032f:'je     530341',0x530338:'call   5ffb94',0x5305de:'ret',
             0x532863:'cmp    al,0x4',0x532865:'jle    532871',0x532874:'sub    eax,0x2f',0x532877:'cmp    eax,0xc',0x53287a:'ja     532937',0x532937:'mov    eax,0x0',0x532962:'mov    WORD PTR [rax+rcx*2+0x8],dx',0x53298d:'mov    WORD PTR [rax+rcx*2+0x8],dx',0x5329a4:'mov    BYTE PTR [rax+0x1bc],dl',0x5329aa:'mov    eax,0x1',
             0x5ffba7:'call   4b9eee',0x5ffbb3:'je     5ffbd9',0x5ffbb9:'mov    edx,DWORD PTR [rax+0x13c]',0x5ffbc6:'mov    rax,QWORD PTR [rax+0x12a9e0]',0x5ffbd2:'call   4d4f3c',0x4d4f4b:'js     4d4f72',0x4d4f51:'mov    eax,DWORD PTR [rax+0x8]',0x4d4f57:'jle    4d4f72',0x4d4f5d:'mov    rax,QWORD PTR [rax]',0x4d4f6d:'mov    rax,QWORD PTR [rax]',0x4b9efa:'mov    eax,DWORD PTR [rax+0x138]',0x4b9f00:'and    eax,0x200',0x4d484c:'movsxd rdx,edx',0x4d484f:'mov    eax,DWORD PTR [rax+rdx*4]'}
    for va,expected in anchors.items(): assert rows[va]['instruction']==expected,(hex(va),rows[va],expected)
    anchor_rows=[rows[va] for va in sorted(anchors)]
    for filename,value in [('EVIDENCE.json',evidence),('DIRECT_CALLS.json',calls),('SOURCE_ANCHORS.json',anchor_rows)]:
        if a.capture: dump(filename,value)
        else: assert value==json.loads((ROOT/filename).read_text()),filename
    goldens=json.loads((ROOT/'WIDTH_GOLDENS.json').read_text())
    assert len(goldens)==65
    for v in goldens:
        st=stages[v['stage']-1]; raw=int(v['stable_source'],16); lo=raw&0xffff
        sx=lo if lo<0x8000 else lo-0x10000
        assert v['cache_after_success']==hex(lo) and v['wire_value']==hex(lo) and v['wire_type']==st['selector']
        assert v['repeat_on_next_visit_after_harness_drain']==(st['source_bits']==32 and (sx&0xffffffff)!=raw)
        assert v['next_compare_cache32']==(hex(sx&0xffffffff) if st['source_bits']==32 else None)
    if a.verify_upstream:
        for item in json.loads((ROOT/'INPUTS.json').read_text()):
            raw=(ROOT.parent/item['path']).read_bytes()
            assert digest(raw)==item['sha256'] and len(raw)==item['bytes'],item['path']
    print(json.dumps({'result':'PASS','scope':'Full captured function bytes, direct E8 calls, contract/selected control-flow anchors,13-entry switch, dynsym/relocations,16 reset stores and constructor slot association. Manual semantic interpretation is not automatically proved. No original ELF execution/emulation, SDK or production tests.',
        'elf_sha256':SHA,'complete_function_ranges':len(ranges),'source_bytes_including_two_padding_bytes':sum(r['bytes'] for r in ranges),'caller_direct_calls':len(calls),'getter_calls_in_caller':6,'helper_calls_in_caller':8,'direct_field_source_read_instructions':10,'switch_entries':13,'relocations':2,'reset_stores':16,'verify_upstream':a.verify_upstream},indent=2))

if __name__=='__main__': main()
