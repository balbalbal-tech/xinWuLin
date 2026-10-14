#!/usr/bin/env python3
"""Source-derived arithmetic/branch oracle only. Never loads or emulates GS.
Does not import or inspect the candidate C# implementation. The expected JSON
was frozen first; this checks independent transcription and trace consistency.
"""
import json
import sys
from pathlib import Path
from verify_frozen import load_frozen, require

ROOT = Path(__file__).resolve().parent
require(len(sys.argv) in (1, 2), 'Usage: check_expected.py [CASES_EXPECTED.json]')
cases = load_frozen(sys.argv[1] if len(sys.argv) == 2 else None)['cases']
results = []
for c in cases:
    x = c['input']; cur = x['cursor']; activation = x['activation']
    entered = x['world_a'] != -1 and x['world_b'] != -1 and activation != 0
    events, updates, trace = [], [], []
    if entered:
        for index, subject in enumerate(x['subjects']):
            chosen = (cur & 1) != 0 and int(cur / 2) == index
            visible = not subject['hidden'] and (
                subject['player'] or subject['action'] not in (5, 6) or
                (subject['corpse_a'] <= 0 and subject['corpse_b'] <= 0))
            if chosen and visible and subject['builder_state'] != 10:
                remaining = 1024 if subject['type'] == 6 else 100
                for receiver in [r for r in x['receivers'] if r['attached']]:
                    if remaining <= 0: break
                    if (receiver['link'] >= 0 and not receiver['flag4']) or receiver['npc_id'] == subject['id']:
                        events.append({'object_id': subject['id'],
                                       'recipient_player_index': receiver['player_index'],
                                       'recipient_link': receiver['link']})
                        trace.append(f"sample:{subject['id']}:{receiver['player_index']}")
                    remaining -= 1
            updates.append(subject['id']); trace.append(f"update:{subject['id']}")
        cur += 1
        if cur >= 2 * len(x['subjects']): cur = 0
        if 1 <= activation <= 18: activation -= 1
    actual = {'cursor_after': cur, 'events': events, 'npc_update_order': updates,
              'region_visited': entered, 'activation_after': activation}
    require(actual == c['expected'], f"Source projection mismatch: {c['id']}: {actual!r} != {c['expected']!r}")
    results.append({'id': c['id'], 'status': 'PASS_SOURCE_DERIVED_PYTHON_ONLY', 'trace': trace})
print(json.dumps({'status': 'PASS_SOURCE_ORACLE_TRANSCRIPTION_ONLY',
                  'count': len(cases), 'results': results,
                  'csharp_implementation_executed': False,
                  'original_gs_executed': False, 'cpu_emulation_used': False}, indent=2))
