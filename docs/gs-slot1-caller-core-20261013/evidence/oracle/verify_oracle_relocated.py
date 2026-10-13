#!/usr/bin/env python3
"""Read-only validation of independent slot1 fixtures and source provenance."""
import argparse
import collections
import hashlib
import json
from pathlib import Path
import struct
import subprocess
import sys

sys.dont_write_bytecode = True
from oracle_model import SHA, CACHE_OFFSETS, document, signed, quantize

ROOT = Path(__file__).resolve().parent


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--elf', required=True, type=Path)
    p.add_argument('--input-root', required=True, type=Path)
    p.add_argument('--fixtures', required=True, type=Path)
    args = p.parse_args()
    # This subprocess runs only our static ELF reader, never the original ELF.
    checked = subprocess.run([sys.executable, str(ROOT.parent / 'verify_static.py'), '--elf', str(args.elf), '--input-root', str(args.input_root)],
                             check=True, capture_output=True, text=True)
    source_result = json.loads(checked.stdout)
    goldens = json.loads((ROOT.parent / 'ARITHMETIC_GOLDENS.json').read_text())
    fixture = json.loads(args.fixtures.read_text())
    assert fixture == document(goldens), 'Fixture no longer matches independent source-derived generator'
    cases = fixture['scenarios']
    indexed = {c['id']: c for c in cases}
    assert len(indexed) == len(cases)
    categories = collections.Counter(c['category'] for c in cases)
    matrix = [c for c in cases if c['category'] == 'individual_field_capacity_matrix']
    assert len(matrix) == 42
    for field in ['qword', 'hp', 'mana', 'owner', 'combo', 'word40', 'word41']:
        for n in range(6):
            c = indexed[f'only_{field}_dirty_count{n}']
            attempts = [e for e in c['expected']['source_internal_trace'] if e['kind'] == 'helper_enter']
            returns = [e for e in c['expected']['source_internal_trace'] if e['kind'] == 'helper_return']
            assert len(attempts) == len(returns) == 1
            width = 3 if field == 'qword' else 2 if field in ['hp', 'mana'] else 1
            accepted = n <= 4 and (width == 1 or 5-n > width)
            assert returns[0]['raw_return_code'] == int(accepted)
            assert c['expected']['final_state']['count'] == n + (width if accepted else 0)
    for c in cases:
        initial = bytes.fromhex(c['input']['initial_checker_hex'])
        final = bytes.fromhex(c['expected']['final_state']['checker_hex'])
        assert len(initial) == len(final) == 448
        assert hashlib.sha256(final).hexdigest() == c['expected']['final_state']['checker_sha256']
        # Only exact slot1 caches/pairs/count may differ; scheduler slot, owner
        # pointer and all other checker bytes are outside this caller's writes.
        allowed = set(range(0xa8, 0xc2)) | set(range(0x1a8, 0x1bd))
        assert all(i in allowed or a == b for i, (a, b) in enumerate(zip(initial, final)))
        if not c['input']['npc_present']:
            assert not c['expected']['observable_reads'] and initial == final
        actual_counts = collections.Counter()
        for e in c['expected']['observable_reads']:
            key = f"attr:{e['index']}" if e['port'] == 'attr' else e['port']
            assert e['ordinal'] == actual_counts[key]
            actual_counts[key] += 1
            if e.get('state_after_injected_mutation'):
                assert c['category'] == 'explicit_cache_order_probe'
            for key_state in ['state_before', 'state_after_injected_mutation']:
                if key_state in e:
                    state = e[key_state]
                    raw = bytes.fromhex(state['checker_hex'])
                    assert hashlib.sha256(raw).hexdigest() == state['checker_sha256']
                    assert state['count'] == raw[0x1bc]
                    assert state['cache_a8_14c_hex'] == raw[0xa8:0x14c].hex()
                    assert state['pending_pairs_hex'] == raw[0x1a8:0x1bc].hex()
        assert dict(actual_counts) == c['expected']['consumed']
        # Internal labels are not dynamic callback observations.
        assert all(e['observable'] is False for e in c['expected']['source_internal_trace'])
    # Literal independently calculated witnesses: do not merely re-invoke the
    # generator for critical pair/width/reload cases.
    hp = indexed['only_hp_dirty_count0']['expected']
    final = bytes.fromhex(hp['final_state']['checker_hex'])
    assert struct.unpack_from('<I', final, 0xb0)[0] == 2
    assert final[0x1bc] == 2
    assert final[0x1a8:0x1b0].hex() == '1200000013000200'
    assert [(e['port'], e.get('index')) for e in hp['observable_reads']] == [
        ('flag', None), ('qword', None), ('attr', 2), ('attr', 2), ('attr', 15),
        ('attr', 4), ('attr', 3), ('attr', 23), ('attr', 68)]
    qw = bytes.fromhex(indexed['qword_ffffffffffffffff']['expected']['final_state']['checker_hex'])
    assert qw[0xa8:0xb0] == bytes.fromhex('ffffffffffffffff')
    assert qw[0x1a8:0x1b4].hex() == '0a00ffff0e00ffff0f00ffff'
    combo = bytes.fromhex(indexed['combo_recurrence_golden2']['expected']['final_state']['checker_hex'])
    assert combo[0xbc:0xbe].hex() == '00ff'
    assert combo[0x1a8:0x1ac].hex() == '1b00ff00' and combo[0x1bc] == 1
    for field, selector in [('word40', 0x40), ('word41', 0x41)]:
        for row in goldens['word_cache_types40_41']:
            c = indexed[f"{field}_stable_recurrence_{row['getter_raw32_hex']}"]
            final = bytes.fromhex(c['expected']['final_state']['checker_hex'])
            assert final[0x1bc] == int(row['same_getter_repeats'])
            if row['same_getter_repeats']:
                assert struct.unpack_from('<HH', final, 0x1a8) == (selector, int(row['cache_after_append_raw16_hex'], 16))
    rejected = indexed['qword_three_then_hp_strict_reject']['expected']
    assert rejected['final_state']['count'] == 3 and rejected['consumed'] == {'flag': 1, 'qword': 2, 'attr:2': 2}
    for field in ['qword', 'hp', 'mana', 'owner', 'word40', 'word41']:
        c = indexed[f'probe_{field}_cache_captured_before_read']
        assert any(e['kind'] == 'helper_enter' for e in c['expected']['source_internal_trace'])
    for name in ['probe_combo_high_cache_read_after_sources', 'probe_combo_low_cache_read_after_sources']:
        assert not any(e['kind'] == 'helper_enter' for e in indexed[name]['expected']['source_internal_trace'])
    print(json.dumps({'result': 'PASS', 'source_only': True, 'original_gs_executed_or_emulated': False,
                      'new_slot1_production_read_or_imported': False, 'source_elf_sha256': SHA,
                      'source_ranges': source_result['source_ranges'], 'source_bytes': source_result['source_bytes'],
                      'source_instruction_anchors': source_result['instruction_anchors'],
                      'source_cases': len(cases), 'normal_domain_injected_source_cases': len(cases)-categories['explicit_cache_order_probe'],
                      'explicit_alias_order_probes_not_native_concurrency': categories['explicit_cache_order_probe'],
                      'actual_port_event_expectations': sum(len(c['expected']['observable_reads']) for c in cases),
                      'categories': dict(categories)}, indent=2))


if __name__ == '__main__':
    main()
