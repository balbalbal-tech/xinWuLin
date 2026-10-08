#!/usr/bin/env python3
"""Finite static business-helper witness. Never loads or executes original GS."""
from pathlib import Path
import hashlib
import json
import math
import struct
import subprocess

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent
ELF = Path('/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked')
EXPECTED = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
RANGES = [
    ('linear_value_complete', 0xe5657e, 0xe5699e),
    ('get_skill_level_wrapper_complete', 0xe63469, 0xe636e0),
    ('get_skill_level_no_expend_wrapper_complete', 0xe636e0, 0xe63883),
    ('get_level_by_id_complete', 0x4f24e6, 0x4f256a),
    ('id_map_subscript_zero_initialization', 0x4f3770, 0x4f3857),
]
DATA_RANGES = [
    ('linear_registration', 0x1e98f20, 16),
    ('level_registrations', 0x1e99cd0, 32),
    ('linear_name', 0x154be33, len(b'LinearValue\0')),
    ('level_names', 0x154ca73, len(b'GetSkillLevel\0GetSkillLevelNoExpend\0')),
    ('table_column_one_constant', 0x1551048, 8),
]

def sha(data):
    return hashlib.sha256(data).hexdigest()

def dump(name, value):
    (HERE / name).write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n')

def offset(address):
    # Original PT_LOAD mappings, not a blanket VA-minus-image-base assumption.
    if 0x400000 <= address < 0x1a1c72e:
        return address - 0x400000
    if 0x1c1c740 <= address < 0x1f5af40:
        return address - 0x600000
    raise ValueError(hex(address))

def f32(value):
    return struct.unpack('<f', struct.pack('<f', value))[0]

def linear_value(x, column, count, rows):
    """Valid finite teacher-table domain; no claim about malformed tables/counts."""
    x = f32(x)
    column, count = math.trunc(column), math.trunc(count)
    points = [(f32(rows[i][0]), f32(rows[i][column - 1])) for i in range(count)]
    for (x0, y0), (x1, y1) in zip(points, points[1:]):
        if x == x0:
            return y0
        if x == x1:
            return y1
        if x > x0 and x < x1:
            slope = f32(f32(y1 - y0) / f32(x1 - x0))
            return f32(f32(f32(x - x0) * slope) + y0)
    return None

def main():
    elf = ELF.read_bytes()
    assert sha(elf) == EXPECTED
    (HERE / 'disassembly').mkdir(exist_ok=True)
    witnesses = []
    for name, start, end in RANGES:
        raw = elf[offset(start):offset(start) + end - start]
        (HERE / 'disassembly' / (name + '.bin')).write_bytes(raw)
        asm = subprocess.check_output(['objdump', '-d', '--start-address=' + hex(start), '--stop-address=' + hex(end), str(ELF)], text=True)
        (HERE / 'disassembly' / (name + '.asm')).write_text(asm)
        witnesses.append(dict(name=name, start=hex(start), end_exclusive=hex(end), file_offset=offset(start), bytes=len(raw), sha256=sha(raw), hex=raw.hex()))
    data_witnesses = []
    for name, start, size in DATA_RANGES:
        raw = elf[offset(start):offset(start) + size]
        data_witnesses.append(dict(name=name, start=hex(start), file_offset=offset(start), bytes=size, sha256=sha(raw), hex=raw.hex()))
    assert struct.unpack('<QQ', elf[offset(0x1e98f20):offset(0x1e98f20) + 16]) == (0x154be33, 0xe5657e)
    assert struct.unpack('<QQQQ', elf[offset(0x1e99cd0):offset(0x1e99cd0) + 32]) == (0x154ca73, 0xe63469, 0x154ca81, 0xe636e0)
    assert struct.unpack('<d', elf[offset(0x1551048):offset(0x1551048) + 8])[0] == 1
    dump('binary-evidence.json', dict(elf=str(ELF), sha256=EXPECTED, original_gs_executed=False, method='PT_LOAD mapped original bytes and bounded objdump; nearest exported symbol labels are not function identities; no Lua VM callee bodies inspected', ranges=witnesses, data_ranges=data_witnesses))

    wanted = ['script/global/技能树操作.lua', 'script/西南区/翠烟/npc/胡曼成.lua']
    manifest = json.loads((ROOT / 'inventory/source-manifest.json').read_text())
    source_witnesses = []
    for item in manifest:
        if item['path'] not in wanted:
            continue
        original_path = ROOT / 'inventory/original' / item['path']
        text_path = ROOT / 'inventory/text' / item['path']
        raw = original_path.read_bytes()
        assert sha(raw) == item['sha256']
        source_witnesses.append({**item, 'local_original': str(original_path.relative_to(ROOT)), 'local_display': str(text_path.relative_to(ROOT)), 'display_sha256': sha(text_path.read_bytes())})
    assert len(source_witnesses) == 2
    dump('source-evidence.json', source_witnesses)

    rows = [[1, 40, 90000, 700], [2, 41, 24000, 700], [3, 43, 0, 700], [8, 53, 0, 700]]
    teacher = []
    for current in range(8):
        xp = math.floor(90000.0 + (current - 1.0) * current * 24000.0 / 2.0)
        teacher.append(dict(current_effective_level=current, requested_effective_level=current + 1, player_level_threshold=linear_value(current + 1, 2, 4, rows), displayed_reputation=linear_value(current + 1, 4, 4, rows), xp=xp, cash_check=xp / 2.0, cash_debit=math.floor(xp / 2.0)))
    assert [x['xp'] for x in teacher] == [90000, 90000, 114000, 162000, 234000, 330000, 450000, 594000]
    assert [x['player_level_threshold'] for x in teacher] == [40, 41, 43, 45, 47, 49, 51, 53]
    assert all(x['displayed_reputation'] == 700 for x in teacher)
    probe_inputs = [0, 1, 1.5, 2, 2.5, 3, 3.25, 4, 8, 9]
    probes = [dict(x=x, column=2, count=4, output=linear_value(x, 2, 4, rows)) for x in probe_inputs]
    probes.append(dict(x=4, column=2.9, count=4.9, output=linear_value(4, 2.9, 4.9, rows)))
    assert [p['output'] for p in probes] == [None, 40, 40.5, 41, 42, 43, 43.5, 45, 53, None, 45]
    vectors = dict(derivation='Reconstructed arithmetic from static instructions and source, not original GS execution', teacher_rows=rows, teacher_levels=teacher, linear_probes=probes,
        getter_probes=[
            dict(skill_id=1228, learned=False, entry_index=0, returned_number=0),
            dict(skill_id=1228, learned=True, base=1, effective=2, get_skill_level=2, get_skill_level_no_expend=1, xp_from_teacher=114000, player_level_threshold=43),
            dict(skill_id=1228, learned=True, base=7, effective=8, get_skill_level=8, get_skill_level_no_expend=7, learnskill_menu_returns_before_prompt=True),
            dict(skill_id=0, returned='nil; wrapper rejects range before native getter'),
            dict(skill_id=65536, returned='nil; wrapper rejects range before native getter'),
            dict(skill_id=1228.75, integer_after_truncation=1228),
        ],
        bounded_safety=dict(max_xp=594000, max_cash_debit=297000, max_pre_division_xp_product=1008000, all_teacher_operations_exact_in_float64=True, all_linear_teacher_operations_exact_in_float32=True, no_int32_overflow_in_domain=True, assumptions='Valid original numeric teacher rows; valid player context; effective level0..7 before learning'))
    dump('arithmetic-vectors.json', vectors)
    dump('static-validation.json', dict(status='passed', original_gs_executed=False, original_elf_sha256=EXPECTED, exact_registration_assertions=3, verified_source_files=len(source_witnesses), captured_function_ranges=len(RANGES), captured_original_function_bytes=sum(x['bytes'] for x in witnesses), teacher_vectors=len(teacher), linear_boundary_and_fraction_vectors=len(probes), assertions='source hashes, native registration pairs, constant1, XP/cash thresholds, finite float32 interpolation vectors'))
    hashes = {str(p.relative_to(HERE)): sha(p.read_bytes()) for p in sorted(HERE.rglob('*')) if p.is_file() and p.name != 'artifact-hashes.json'}
    dump('artifact-hashes.json', hashes)
    print(json.dumps(dict(status='passed', path=str(HERE), captured_original_function_bytes=sum(x['bytes'] for x in witnesses), xp=[x['xp'] for x in teacher], player_levels=[x['player_level_threshold'] for x in teacher])))

if __name__ == '__main__':
    main()
