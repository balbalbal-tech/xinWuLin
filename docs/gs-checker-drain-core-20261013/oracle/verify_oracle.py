#!/usr/bin/env python3
"""Verify independent oracle source bytes and coverage. Never execute/emulate GS."""
import argparse
import collections
import hashlib
import json
from pathlib import Path
import struct
import sys

sys.dont_write_bytecode = True
from oracle_model import (ELF_SHA256, build_source_cases, build_new_cases, document,
                          evaluate, state, storage, signed8)

ROOT = Path(__file__).resolve().parent


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--elf', required=True, type=Path)
    args = parser.parse_args()
    binary = args.elf.read_bytes()
    assert hashlib.sha256(binary).hexdigest() == ELF_SHA256
    ph = struct.unpack_from('<Q', binary, 32)[0]
    es, count = struct.unpack_from('<HH', binary, 54)
    segments = [struct.unpack_from('<IIQQQQQQ', binary, ph + i * es) for i in range(count)]

    def read(va, size):
        for kind, _, offset, base, _, length, _, _ in segments:
            if kind == 1 and base <= va and va + size <= base + length:
                return binary[offset + va - base:offset + va - base + size]
        raise AssertionError(('unmapped source', hex(va), size))

    evidence = json.loads((ROOT.parent / 'EVIDENCE.json').read_text())
    bytes_checked = 0
    for entry in evidence['ranges']:
        lo, hi = int(entry['start'], 16), int(entry['end_exclusive'], 16)
        assert hashlib.sha256(read(lo, hi - lo)).hexdigest() == entry['source_sha256']
        bytes_checked += hi - lo
    anchors = json.loads((ROOT / 'SOURCE_ANCHORS.json').read_text())
    assert anchors['source_elf_sha256'] == ELF_SHA256
    for anchor in anchors['anchors']:
        source = bytes.fromhex(anchor['source_hex'])
        assert read(int(anchor['va'], 16), len(source)) == source
    normal = json.loads((ROOT / 'scenarios.json').read_text())
    new = json.loads((ROOT / 'new_exception_boundary_cases.json').read_text())
    assert normal == document(build_source_cases()), 'Normal-return fixture differs from independent derived model'
    assert new == document(build_new_cases(), True), 'NEW-only fixture differs from its stated policy model'
    cases = normal['scenarios']
    by_id = {x['id']: x for x in cases}
    assert len(by_id) == len(cases)
    categories = collections.Counter(x['category'] for x in cases)
    for category in ['normal_slot_count_matrix', 'negative_link_matrix', 'missing_npc_matrix']:
        selected = [x for x in cases if x['category'] == category]
        assert {(x['state_before']['slot'], x['state_before']['count_raw']) for x in selected} == {
            (slot, count) for slot in range(10) for count in range(6)}
    for case in cases:
        before, result = case['state_before'], case['expected']
        events = result['events']
        names = [e['event'] for e in events]
        if result['completion'].startswith('skipped'):
            assert storage(result['state_after']) == storage(before)
            assert not {'ExecuteSlot', 'AdvanceSlot', 'Dispatch34', 'ClearPending'} & set(names)
            if result['completion'] == 'skipped_negative_link':
                assert 'ResolveNpc' not in names
            continue
        assert names.count('ExecuteSlot') == names.count('AdvanceSlot') == names.count('ClearPending') == 1
        assert names.index('SlotReturned') < names.index('AdvanceSlot') < names.index('ClearPending')
        previous = next(e['state'] for e in reversed(events[:names.index('ClearPending')]) if 'state' in e)
        final = result['state_after']
        assert final['slot'] == previous['slot'] and final['pairs_hex'] == previous['pairs_hex']
        assert final['cache_marker'] == previous['cache_marker'] and final['count_raw'] == 0
        after_only_clear = bytearray(storage(previous))
        after_only_clear[0x1bc] = 0
        assert bytes(after_only_clear) == storage(final)
        if 'Dispatch34' in names:
            assert names.index('AdvanceSlot') < names.index('Dispatch34') < names.index('DispatchReturned') < names.index('ClearPending')
            dispatch = next(e for e in events if e['event'] == 'Dispatch34')
            assert 1 <= dispatch['count'] <= 5
            assert dispatch['state']['count_raw'] == dispatch['count']
            assert dispatch['active_pairs_hex'] == dispatch['state']['pairs_hex'][:8 * dispatch['count']]
            assert dispatch['route'] == ('AOI' if dispatch['state']['slot'] == 1 else 'self')
    # Exhaustive signed-byte branch properties use a no-append injected slot8;
    # this does not assert corrupt counts are safe in real append helpers.
    for raw in range(256):
        result = evaluate(state(8, raw), {'owner_link': 7, 'npc_resolves': True,
                                        'injected_slot_effects': {}, 'dispatch_raw_return_code': 0})
        events = [e['event'] for e in result['events']]
        assert ('Dispatch34' in events) == (1 <= signed8(raw) <= 5)
        assert ('ReportExcessPending' in events) == (signed8(raw) > 5)
        assert result['state_after']['count_raw'] == 0
    for slot in [0, 9]:
        finals = [by_id[f'ignored_dispatch_return_{code}_slot_{slot}']['expected']['state_after'] for code in [-1, 0, 1, 37]]
        assert all(f == finals[0] for f in finals)
    assert by_id['reread_selected_0_returned_9_self']['expected']['state_after']['slot'] == 0
    assert by_id['reread_selected_9_returned_0_aoi']['expected']['state_after']['slot'] == 1
    relation = by_id['slot7_direct88_then_generic_drain_count_5']['expected']['events']
    names = [e['event'] for e in relation]
    assert names.index('InjectedDirectSend88') < names.index('SlotReturned') < names.index('AdvanceSlot') < names.index('Dispatch34')
    for case in new['scenarios']:
        result = case['expected']
        assert result['gs_exception_equivalence_claim'] is False
        assert result['events'][-1]['event'] == 'InjectedNewException'
        assert not any(e['event'] == 'ClearPending' for e in result['events'])
    print(json.dumps({'result': 'PASS', 'original_gs_executed_or_emulated': False,
                      'production_code_read_or_imported': False,
                      'source_elf_sha256': ELF_SHA256, 'source_ranges': len(evidence['ranges']),
                      'source_bytes_checked': bytes_checked, 'source_instruction_anchors': len(anchors['anchors']),
                      'normal_return_scenarios': len(cases), 'new_policy_only_scenarios': len(new['scenarios']),
                      'signed_byte_derived_branch_checks': 256, 'categories': dict(categories)}, indent=2))


if __name__ == '__main__':
    main()
