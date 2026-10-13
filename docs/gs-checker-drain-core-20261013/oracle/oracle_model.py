"""Independent static-assembly-derived scheduling oracle, not GS emulation.

No production source imports or reads. All slot effects below are explicit test
injections. This model knows nothing about real getters, identities or networks.
"""
import copy
import hashlib
import struct

ELF_SHA256 = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
TEMPLATE = bytes((i * 73 + 19) & 255 for i in range(0x1c0))
BASE_PAIRS = b''.join(struct.pack('<HH', 0x1000 + i, 0x8010 + i) for i in range(5)).hex()
CHANGED_PAIRS = b''.join(struct.pack('<HH', 0x2000 + i, 0x1020 + i) for i in range(5)).hex()
BASE_CACHE = '8877665544332211'
CHANGED_CACHE = 'f0debc9a78563412'


def signed8(raw):
    assert 0 <= raw <= 255
    return raw if raw < 128 else raw - 256


def storage(state):
    raw = bytearray(TEMPLATE)
    struct.pack_into('<i', raw, 0xa0, state['slot'])
    struct.pack_into('<B', raw, 0x1bc, state['count_raw'])
    raw[0xa8:0xb0] = bytes.fromhex(state['cache_marker'])
    raw[0x1a8:0x1bc] = bytes.fromhex(state['pairs_hex'])
    return bytes(raw)


def snapshot(state):
    result = copy.deepcopy(state)
    result['signed_count'] = signed8(state['count_raw'])
    result['storage_sha256'] = hashlib.sha256(storage(state)).hexdigest()
    return result


def state(slot, count_raw):
    return {'slot': slot, 'count_raw': count_raw, 'pairs_hex': BASE_PAIRS, 'cache_marker': BASE_CACHE}


def apply_effects(s, effects):
    for source, target in [('slot_after_return', 'slot'), ('count_raw_after_return', 'count_raw'),
                           ('pairs_hex_after_return', 'pairs_hex'), ('cache_marker_after_return', 'cache_marker')]:
        if source in effects:
            s[target] = effects[source]


def evaluate(before, boundary, new_failure=None):
    """Derived ordered oracle. Exceptions/slot guards are NEW-only when requested."""
    s = copy.deepcopy(before)
    events = []

    def emit(name, **fields):
        events.append(dict(event=name, **fields))

    def throwing(where):
        emit('InjectedNewException', boundary=where, state=snapshot(s))
        return {'events': events, 'state_after': snapshot(s), 'completion': 'new_exception_propagates_without_extra_mutation',
                'gs_exception_equivalence_claim': False}

    if new_failure == 'ReadOwnerLink':
        emit('ReadOwnerLinkEntered')
        return throwing('ReadOwnerLink')
    emit('ReadOwnerLink', value=boundary['owner_link'], state=snapshot(s))
    if boundary['owner_link'] < 0:
        emit('ReturnSkipped', reason='negative_link')
        return {'events': events, 'state_after': snapshot(s), 'completion': 'skipped_negative_link'}
    if new_failure == 'ResolveNpc':
        emit('ResolveNpcEntered')
        return throwing('ResolveNpc')
    emit('ResolveNpc', resolves=boundary['npc_resolves'], npc_identity='test-npc-A' if boundary['npc_resolves'] else None)
    if not boundary['npc_resolves']:
        emit('ReturnSkipped', reason='missing_npc')
        return {'events': events, 'state_after': snapshot(s), 'completion': 'skipped_missing_npc'}
    if new_failure == 'EntrySlotValidation':
        return throwing('EntrySlotValidation')
    selected = s['slot']
    emit('ExecuteSlot', selected_slot=selected, npc_identity='test-npc-A', state=snapshot(s))
    effects = boundary['injected_slot_effects']
    if new_failure == 'ExecuteSlotBeforeWrites':
        return throwing('ExecuteSlotBeforeWrites')
    apply_effects(s, effects)
    if effects.get('direct_send88'):
        emit('InjectedDirectSend88', opcode=0x88, origin='test_boundary_only', state=snapshot(s))
    if new_failure == 'ExecuteSlotAfterWrites':
        return throwing('ExecuteSlotAfterWrites')
    emit('SlotReturned', ignored_raw_return_code=effects.get('raw_slot_return_code', 1), state=snapshot(s))
    if new_failure == 'ReturnedSlotValidation':
        return throwing('ReturnedSlotValidation')
    reloaded = s['slot']
    assert 0 <= reloaded <= 9, 'Source normal-return fixtures restrict slot to the valid table range'
    incremented = reloaded + 1
    s['slot'] = 0 if incremented > 9 else incremented
    emit('AdvanceSlot', read_slot_after_return=reloaded, next_slot=s['slot'], state=snapshot(s))
    count = signed8(s['count_raw'])
    if 1 <= count <= 5:
        emit('Dispatch34', npc_identity='test-npc-A', count=count, route='AOI' if s['slot'] == 1 else 'self',
             active_pairs_hex=s['pairs_hex'][:count * 8], state=snapshot(s))
        if new_failure == 'Dispatch34':
            return throwing('Dispatch34')
        emit('DispatchReturned', ignored_raw_return_code=boundary['dispatch_raw_return_code'], state=snapshot(s))
    # Source reloads count after builder. No source fixture injects alias writes
    # through Dispatch34; that boundary is read-only in the proposed NEW module.
    count = signed8(s['count_raw'])
    if count > 5:
        emit('ReportExcessPending', signed_count=count, state=snapshot(s))
        if new_failure == 'ReportExcessPending':
            return throwing('ReportExcessPending')
        emit('ReportReturned', state=snapshot(s))
    old = s['count_raw']
    s['count_raw'] = 0
    emit('ClearPending', previous_count_raw=old, state=snapshot(s))
    emit('ReturnCompleted')
    return {'events': events, 'state_after': snapshot(s), 'completion': 'completed'}


def case(name, slot, count, *, link=7, npc=True, effects=None, dispatch_return=1, category='normal_slot_count_matrix', failure=None):
    before = state(slot, count)
    boundary = {'owner_link': link, 'npc_resolves': npc, 'injected_slot_effects': effects or {},
                'dispatch_raw_return_code': dispatch_return, 'all_slot_effects_are_test_injections': True}
    return {'id': name, 'category': category,
            'equivalence_scope': 'NEW policy only; original C++ exception or corrupt-slot safety is not claimed' if failure else
              ('tick branch ordering only; corrupt count never enters a real append helper' if category == 'signed_count_branches' else
               ('tick reload/control-flow proof with explicit injected slot mutation; no claim original slots do this' if category == 'slot_reread' else
                'tick control flow with explicitly injected boundaries; no real getter/caller/network equivalence')),
            'state_before': before, 'boundary_input': boundary,
            **({'new_failure_injection': failure} if failure else {}),
            'expected': evaluate(before, boundary, failure)}


def build_source_cases():
    result = []
    for slot in range(10):
        for count in range(6):
            result.append(case(f'slot_{slot}_count_{count}', slot, count))
            result.append(case(f'negative_link_slot_{slot}_count_{count}', slot, count, link=-1, category='negative_link_matrix'))
            result.append(case(f'missing_npc_slot_{slot}_count_{count}', slot, count, npc=False, category='missing_npc_matrix'))
    for raw in [6, 127, 128, 255]:
        result.append(case(f'signed_raw_{raw}', 8, raw, category='signed_count_branches'))
        result.append(case(f'negative_link_signed_raw_{raw}', 8, raw, link=-2147483648, category='signed_count_branches'))
        result.append(case(f'missing_npc_signed_raw_{raw}', 8, raw, npc=False, category='signed_count_branches'))
    for slot in range(10):
        result.append(case(f'reread_selected_{slot}_returned_{(slot+3)%10}', slot, 2,
                           effects={'slot_after_return': (slot+3)%10}, category='slot_reread'))
    result.append(case('reread_selected_0_returned_9_self', 0, 2, effects={'slot_after_return': 9}, category='slot_reread'))
    result.append(case('reread_selected_9_returned_0_aoi', 9, 2, effects={'slot_after_return': 0}, category='slot_reread'))
    for count in range(6):
        result.append(case(f'executor_produces_count_{count}', 2, 0,
                           effects={'count_raw_after_return': count, 'pairs_hex_after_return': CHANGED_PAIRS,
                                    'cache_marker_after_return': CHANGED_CACHE}, category='injected_slot_state_writes'))
    for raw_return in [-1, 0, 1, 37]:
        result.append(case(f'ignored_slot_return_{raw_return}', 5, 3,
                           effects={'raw_slot_return_code': raw_return}, category='ignored_slot_result'))
        for slot in [0, 9]:
            result.append(case(f'ignored_dispatch_return_{raw_return}_slot_{slot}', slot, 3,
                               dispatch_return=raw_return, category='ignored_dispatch_result'))
    for count in [0, 5]:
        result.append(case(f'slot7_direct88_then_generic_drain_count_{count}', 7, count,
                           effects={'direct_send88': True, 'cache_marker_after_return': CHANGED_CACHE},
                           category='slot7_direct_send_order'))
    result.append(case('link_zero_is_eligible', 9, 3, link=0, category='link_boundary'))
    result.append(case('max_positive_link_is_eligible', 0, 3, link=2147483647, category='link_boundary'))
    for invalid_slot in [-1, 10, 2147483647]:
        result.append(case(f'negative_link_preserves_unindexed_slot_{invalid_slot}', invalid_slot, 3,
                           link=-1, category='early_gate_precedes_slot_access'))
        result.append(case(f'missing_npc_preserves_unindexed_slot_{invalid_slot}', invalid_slot, 3,
                           npc=False, category='early_gate_precedes_slot_access'))
    return result


def build_new_cases():
    result = [
        case('new_read_link_throw', 2, 3, category='NEW_exception_policy', failure='ReadOwnerLink'),
        case('new_resolve_npc_throw', 2, 3, category='NEW_exception_policy', failure='ResolveNpc'),
        case('new_executor_throw_before_writes', 2, 3, category='NEW_exception_policy', failure='ExecuteSlotBeforeWrites'),
        case('new_executor_throw_after_writes', 2, 3,
             effects={'slot_after_return': 4, 'count_raw_after_return': 5,
                      'pairs_hex_after_return': CHANGED_PAIRS, 'cache_marker_after_return': CHANGED_CACHE},
             category='NEW_exception_policy', failure='ExecuteSlotAfterWrites'),
        case('new_dispatch_throw_preserves_count_after_advance', 0, 3,
             category='NEW_exception_policy', failure='Dispatch34'),
        case('new_logger_throw_preserves_invalid_positive_count_after_advance', 8, 6,
             category='NEW_exception_policy', failure='ReportExcessPending'),
    ]
    for invalid in [-1, 10]:
        result.append(case(f'new_entry_slot_guard_{invalid}', invalid, 3,
                           category='NEW_slot_guard', failure='EntrySlotValidation'))
        result.append(case(f'new_returned_slot_guard_{invalid}', 2, 3,
                           effects={'slot_after_return': invalid}, category='NEW_slot_guard', failure='ReturnedSlotValidation'))
    return result


def document(cases, new_only=False):
    return {'schema_version': 1, 'source_elf_sha256': ELF_SHA256,
            'provenance': 'Derived solely from matching ELF/asm and prior source reports before reading production C#. No GS execution/emulation.',
            'scope': 'NEW managed boundary policy, not original exception/invalid-slot equivalence' if new_only else 'Static source-derived normal-return control-flow oracle with injected test boundaries',
            'storage_template_hex': TEMPLATE.hex(),
            'storage_overlay_offsets': {'slot_i32le': '0xa0', 'cache_marker_8bytes': '0xa8', 'pairs_20bytes': '0x1a8', 'count_u8_raw': '0x1bc'},
            'event_vocabulary': sorted({e['event'] for c in cases for e in c['expected']['events']}),
            'scenarios': cases}
