#!/usr/bin/env python3
"""Fail-closed coverage/identity gate. Pins are code constants, not a manifest.
Changing CASES_EXPECTED and FREEZE together cannot satisfy this gate. Explicit
exceptions are intentional: all checks remain enabled under Python -O.
"""
from pathlib import Path
import hashlib
import json
import sys

FROZEN_SHA256 = '4e4986666c43f59ad8b32d5bec07b72a7b0cbc1e76ed9be4e03fe19fcda59c16'
CASE_IDS = (
    'C00_even_initial_no_sample',
    'C01_odd_select_first',
    'C02_even_middle_no_sample',
    'C03_last_select_self_then_wrap',
    'C04_worldA_minus1_skip',
    'C05_worldB_minus1_skip',
    'C06_inactive_skip',
    'C07_tail_activation18_decay',
    'C08_tail_activation1_decay',
    'C09_hidden_candidate_no_replacement',
    'C10_dead_with_positive_counter_suppress',
    'C11_dead_zero_counters_allowed',
    'C12_player_bypasses_corpse_filter',
    'C13_builder_state10_suppress',
    'C14_unattached_no_recipient',
    'C15_negative_link_nonself_filtered',
    'C16_negative_link_self_still_intent',
    'C17_flag4_nonself_filtered',
    'C18_flag4_self_still_intent',
    'C19_filtered_nodes_consume_budget100',
    'C20_type6_budget1024',
    'C21_empty_main_chain_tail_zero',
    'C22_repeat_same_frame_no_dedup',
    'C23_world_minus2_not_minus1_enters',
)


def require(condition, message):
    if not condition:
        raise ValueError(message)


def load_frozen(path=None):
    path = Path(path) if path else Path(__file__).with_name('CASES_EXPECTED.json')
    raw = path.read_bytes()
    require(hashlib.sha256(raw).hexdigest() == FROZEN_SHA256,
            'Frozen source fixture SHA256 mismatch; manifest cannot override code pin')
    document = json.loads(raw)
    rows = document.get('cases')
    require(isinstance(rows, list) and len(rows) == 24, 'Exactly24 frozen source cases are required')
    require(tuple(row.get('id') for row in rows) == CASE_IDS,
            'Frozen source IDs/order must match the complete24-case sequence')
    require(all(row.get('status') == 'SOURCE_DERIVED_NOT_GS_RUN' for row in rows),
            'Source-case provenance status changed')
    freeze = json.loads(path.with_name('FREEZE.json').read_text())
    require(freeze.get('sha256') == FROZEN_SHA256 and freeze.get('cases') == 24,
            'FREEZE metadata disagrees with immutable code pins')
    return document


if __name__ == '__main__':
    require(len(sys.argv) in (1, 2), 'Usage: verify_frozen.py [CASES_EXPECTED.json]')
    load_frozen(sys.argv[1] if len(sys.argv) == 2 else None)
    print(json.dumps({'status': 'PASS_HARD_PINNED_SOURCE_COVERAGE', 'cases': 24,
                      'sha256': FROZEN_SHA256, 'python_optimized': not __debug__}))
