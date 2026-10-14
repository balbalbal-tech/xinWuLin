#!/usr/bin/env python3
"""Negative checks of the frozen source-derived oracle, not C# mutation tests.
Each deliberately wrong rule must disagree with an independently frozen case.
No GS executable, CPU emulator, SDK or candidate source is read or executed.
"""
from pathlib import Path
import json
import sys
from verify_frozen import load_frozen, require

root = Path(__file__).resolve().parent
require(len(sys.argv) in (1, 2), 'Usage: negative_oracle_checks.py [CASES_EXPECTED.json]')
cases = {c['id']: c for c in load_frozen(sys.argv[1] if len(sys.argv) == 2 else None)['cases']}


def projection(c, mutation):
    x = c['input']; cursor = x['cursor']; activation = x['activation']
    if mutation == 'reset_cursor_at_ready': cursor = 0
    entered = (x['world_a'] >= 0 and x['world_b'] >= 0 if mutation == 'all_negative_worlds_invalid'
               else x['world_a'] != -1 and x['world_b'] != -1) and activation != 0
    events = []; updates = []; trace = []
    if entered:
        for i, s in enumerate(x['subjects']):
            candidate = mutation == 'every_tick_full_snapshot' or ((cursor & 1) and cursor // 2 == i)
            visible = not s['hidden'] and (s['player'] or s['action'] not in (5, 6) or
                                           (s['corpse_a'] <= 0 and s['corpse_b'] <= 0))
            if mutation == 'update_before_sample': trace.append(('update', s['id']))
            if candidate and visible and s['builder_state'] != 10:
                budget = 1024 if s['type'] == 6 and mutation != 'type6_budget100' else 100
                for r in x['receivers']:
                    if not r['attached']: continue
                    if budget <= 0: break
                    ordinary = r['link'] >= 0 and not r['flag4']
                    gate = ordinary or (mutation != 'exclude_self_exception' and r['npc_id'] == s['id'])
                    if gate:
                        events.append({'object_id': s['id'], 'recipient_player_index': r['player_index'],
                                       'recipient_link': r['link']})
                        trace.append(('sample', s['id']))
                    if mutation != 'budget_only_success' or gate: budget -= 1
            if not (mutation == 'skip_hidden_npc_update' and s['hidden']): updates.append(s['id'])
            if mutation != 'update_before_sample': trace.append(('update', s['id']))
        cursor += 1
        limit = len(x['subjects']) if mutation == 'cursor_wrap_at_N' else 2 * len(x['subjects'])
        if cursor >= limit: cursor = 0
        if 1 <= activation <= (19 if mutation == 'decrement_activation19' else 18): activation -= 1
    result = {'cursor_after': cursor, 'events': events, 'npc_update_order': updates,
              'region_visited': bool(entered), 'activation_after': activation}
    order_ok = all(trace.index(('sample', item['object_id'])) < trace.index(('update', item['object_id']))
                   for item in events)
    return result, order_ok


matrix = [
    ('every_tick_full_snapshot', 'C00_even_initial_no_sample'),
    ('reset_cursor_at_ready', 'C01_odd_select_first'),
    ('all_negative_worlds_invalid', 'C23_world_minus2_not_minus1_enters'),
    ('budget_only_success', 'C19_filtered_nodes_consume_budget100'),
    ('exclude_self_exception', 'C16_negative_link_self_still_intent'),
    ('type6_budget100', 'C20_type6_budget1024'),
    ('update_before_sample', 'C01_odd_select_first'),
    ('skip_hidden_npc_update', 'C09_hidden_candidate_no_replacement'),
    ('cursor_wrap_at_N', 'C01_odd_select_first'),
    ('decrement_activation19', 'C00_even_initial_no_sample'),
]
results = []
for mutation, case_id in matrix:
    actual, order_ok = projection(cases[case_id], mutation)
    detected = actual != cases[case_id]['expected'] or not order_ok
    require(detected, f'Deliberate bad source rule was not detected: {mutation}/{case_id}')
    results.append({'deliberate_wrong_rule': mutation, 'case_id': case_id,
                    'status': 'REJECTED_BY_FROZEN_SOURCE_ORACLE'})
print(json.dumps({'status': 'PASS_NEGATIVE_ORACLE_DISCRIMINATION_ONLY', 'mutants_rejected': len(results),
                  'results': results, 'csharp_implementation_mutated_or_executed': False,
                  'original_gs_executed': False, 'cpu_emulation_used': False}, indent=2))
