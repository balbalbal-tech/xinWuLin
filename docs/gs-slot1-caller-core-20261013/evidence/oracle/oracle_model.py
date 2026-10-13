"""Independent static-derived slot1 oracle. No production imports or GS execution."""
import copy
import hashlib
import struct

SHA = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
TEMPLATE = bytes((i * 37 + 11) & 255 for i in range(448))
CACHE_OFFSETS = {'qword': (0xa8, 8), 'hp': (0xb0, 4), 'mana': (0xb4, 4), 'owner': (0xb8, 4),
                 'combo_high': (0xbc, 1), 'combo_low': (0xbd, 1), 'word40': (0xbe, 2), 'word41': (0xc0, 2)}
SOURCE_INDICES = [2, 15, 4, 3, 23, 68]


def signed(raw, bits):
    raw &= (1 << bits) - 1
    return raw - (1 << bits) if raw & (1 << (bits - 1)) else raw


def quantize(raw):
    n = signed(raw + 11999, 32)
    return ((n * 0x57619f1) >> 40) - (n >> 31)


def h32(raw, mutations=None):
    result = {'raw32_hex': f'{raw & 0xffffffff:08x}'}
    if mutations:
        result['mutations'] = mutations
    return result


def h64(raw, mutations=None):
    result = {'raw64_hex': f'{raw & 0xffffffffffffffff:016x}'}
    if mutations:
        result['mutations'] = mutations
    return result


def initial(count=0, caches=None):
    b = bytearray(TEMPLATE)
    struct.pack_into('<i', b, 0xa0, 1)
    b[0xa8:0xc2] = bytes(0xc2 - 0xa8)
    b[0x1bc] = count
    for i in range(5):
        struct.pack_into('<HH', b, 0x1a8 + 4*i, 0x7000+i, 0x9000+i)
    for name, value in (caches or {}).items():
        off, width = CACHE_OFFSETS[name]
        b[off:off+width] = (value & ((1 << (8*width))-1)).to_bytes(width, 'little')
    return b


def streams(owner_mode='nonplayer'):
    result = {'flags': [h32(0)], 'owner_index': [{'value': 0}], 'pool_count': [{'value': 1}],
              'pool_entry': [{'present': True}], 'qword': [h64(0), h64(0)],
              'attrs': {str(i): [h32(0), h32(0)] for i in SOURCE_INDICES},
              'owner_value': [h32(0), h32(0)]}
    if owner_mode == 'live':
        result['flags'] = [h32(0x200), h32(0x200)]
    elif owner_mode == 'inner_clear':
        result['flags'] = [h32(0x200), h32(0)]
    elif owner_mode == 'null_entry':
        result['flags'] = [h32(0x200), h32(0x200)]
        result['pool_entry'] = [{'present': False}]
    return result


def snapshot(b):
    return {'checker_hex': b.hex(), 'checker_sha256': hashlib.sha256(b).hexdigest(),
            'count': b[0x1bc], 'cache_a8_14c_hex': b[0xa8:0x14c].hex(),
            'pending_pairs_hex': b[0x1a8:0x1bc].hex()}


def evaluate(inp):
    b = bytearray.fromhex(inp['initial_checker_hex'])
    observable, internal, consumed = [], [], {}

    def read(port, index=None, va=None):
        key = f'attr:{index}' if port == 'attr' else port
        ordinal = consumed.get(key, 0)
        array = inp['streams']['attrs'][str(index)] if port == 'attr' else inp['streams'][{
            'flag': 'flags', 'owner_index': 'owner_index', 'pool_count': 'pool_count',
            'pool_entry': 'pool_entry', 'qword': 'qword', 'owner_value': 'owner_value'}[port]]
        assert ordinal < len(array), ('missing scripted source read', port, index, ordinal)
        item = array[ordinal]
        event = {'port': port, 'ordinal': ordinal, 'state_before': snapshot(b), 'source_va': va}
        if index is not None:
            event['index'] = index
        for field in ['raw32_hex', 'raw64_hex', 'value', 'present']:
            if field in item:
                event[field] = item[field]
        if port == 'owner_value':
            event['owner_identity'] = 'test-owner-A'
        if port == 'pool_entry' and item['present']:
            event['owner_identity'] = 'test-owner-A'
        consumed[key] = ordinal + 1
        for mutation in item.get('mutations', []):
            off = int(mutation['offset'], 16)
            raw = bytes.fromhex(mutation['bytes_hex'])
            assert 0xa8 <= off and off + len(raw) <= 0x14c
            b[off:off+len(raw)] = raw
        if item.get('mutations'):
            event['state_after_injected_mutation'] = snapshot(b)
        observable.append(event)
        if 'raw32_hex' in item:
            return int(item['raw32_hex'], 16)
        if 'raw64_hex' in item:
            return int(item['raw64_hex'], 16)
        return item.get('value', item.get('present'))

    def cache(off, width, va, signed_width=False):
        value = int.from_bytes(b[off:off+width], 'little')
        result = signed(value, width*8) if signed_width else value
        internal.append({'kind': 'cache_read', 'observable': False, 'source_va': va,
                         'offset': hex(off), 'width': width, 'raw_hex': f'{value:0{width*2}x}',
                         'interpreted_value': result})
        return result

    def store(off, width, value, kind, va):
        raw = (value & ((1 << (width*8))-1)).to_bytes(width, 'little')
        internal.append({'kind': kind, 'observable': False, 'source_va': va,
                         'offset': hex(off), 'width': width, 'before_bytes_hex': b[off:off+width].hex(),
                         'after_bytes_hex': raw.hex()})
        b[off:off+width] = raw

    def pair(type_, value, va):
        n = b[0x1bc]
        store(0x1a8+4*n, 2, type_, 'pair_type_write', va)
        store(0x1aa+4*n, 2, value, 'pair_value_write', va)
        store(0x1bc, 1, n+1, 'count_write', va)

    def append(selector, value, call_va, qword=False):
        n = b[0x1bc]
        assert n in range(6), 'oracle normal helper domain is0..5'
        width = 3 if qword else (2 if selector in [0x13, 0x17] else 1)
        helper = '0x53326c' if qword else '0x531ff6'
        internal.append({'kind': 'helper_enter', 'observable': False, 'source_va': call_va,
                         'helper': helper, 'selector': hex(selector), 'value_hex': f'{value & ((1 << (64 if qword else 32))-1):0{16 if qword else 8}x}',
                         'incoming_count': n})
        accepted = n <= 4 and (width == 1 or 5-n > width)
        if accepted:
            if qword:
                store(0xa8, 8, value, 'cache_write', '0x5332ca')
                pair(0x0a, value >> 32, '0x5332f0..0x533346')
                pair(0x0e, value >> 16, '0x53336b..0x5333b9')
                pair(0x0f, value, '0x5333ec..0x53342f')
            elif selector in [0x13, 0x17]:
                pair(selector-1, value >> 16, '0x532146..0x53218d' if selector == 0x13 else '0x5321f7..0x53223e')
                store(0xb0 if selector == 0x13 else 0xb4, 4, value, 'cache_write', '0x53219a' if selector == 0x13 else '0x53224b')
                pair(selector, value, '0x5322e5..0x532327')
            else:
                if selector == 0x1a:
                    store(0xb8, 4, value, 'cache_write', '0x53226b')
                elif selector == 0x1b:
                    store(0xbc, 1, value >> 8, 'cache_write', '0x53227f')
                    store(0xbd, 1, value, 'cache_write', '0x53228e')
                else:
                    store(0xbe if selector == 0x40 else 0xc0, 2, value, 'cache_write', '0x53229f' if selector == 0x40 else '0x5322b1')
                pair(selector, value, '0x5322e5..0x532327')
        internal.append({'kind': 'helper_return', 'observable': False, 'helper': helper,
                         'raw_return_code': 1 if accepted else 0, 'state_sha256': hashlib.sha256(b).hexdigest()})
        return accepted

    def done(reason):
        return {'observable_reads': observable, 'source_internal_trace': internal,
                'final_state': snapshot(b), 'stop_reason': reason, 'consumed': consumed}

    if not inp['npc_present']:
        return done('null_npc')
    owner_present = False
    if read('flag', va='0x52fc93/0x4b9efa') & 0x200:
        if read('flag', va='0x5ffba7/0x4b9efa') & 0x200:
            index = read('owner_index', va='0x5ffbb9')
            if index >= 0:
                assert inp['pool_available'], 'null needed pool is NEW-only, excluded from source fixtures'
                count = read('pool_count', va='0x4d4f51')
                if index < count:
                    owner_present = read('pool_entry', index=index, va='0x4d4f6d')
    old = cache(0xa8, 8, '0x52fcb5')
    if old != read('qword', va='0x52fcc0'):
        if not append(0xf, read('qword', va='0x52fcd0'), '0x52fce3', True):
            return done('helper_zero_qword')
    for off, index, selector, load_va, first_va, second_va, call_va in [
        (0xb0, 2, 0x13, '0x52fcf9', '0x52fd11', '0x52fd31', '0x52fd44'),
        (0xb4, 15, 0x17, '0x52fd5a', '0x52fd72', '0x52fd92', '0x52fda5')]:
        old = cache(off, 4, load_va)
        if old != read('attr', index, first_va):
            if not append(selector, read('attr', index, second_va), call_va):
                return done(f'helper_zero_{selector:02x}')
    if owner_present:
        old = cache(0xb8, 4, '0x52fdc2')
        if old != read('owner_value', va='0x52fdcc'):
            if not append(0x1a, read('owner_value', va='0x52fdda'), '0x52fdec'):
                return done('helper_zero_1a')
    q4 = quantize(read('attr', 4, '0x52fe10'))
    q3 = quantize(read('attr', 3, '0x52fe47'))
    old_high = cache(0xbc, 1, '0x52fe70/0x52fe77', True)
    dirty = old_high != q4
    if not dirty:
        dirty = cache(0xbd, 1, '0x52fe83/0x52fe8a', True) != q3
    if dirty:
        packed = ((q4 << 8) + q3) & 0xffffffff
        if not append(0x1b, packed, '0x52fea9'):
            return done('helper_zero_1b')
    for off, index, selector, load_va, first_va, second_va, call_va in [
        (0xbe, 23, 0x40, '0x52febf/0x52fec6', '0x52fedb', '0x52fefb', '0x52ff0e'),
        (0xc0, 68, 0x41, '0x52ff20/0x52ff27', '0x52ff3c', '0x52ff5c', '0x52ff6f')]:
        old = cache(off, 2, load_va, True) & 0xffffffff
        if old != read('attr', index, first_va):
            if not append(selector, read('attr', index, second_va), call_va):
                return done(f'helper_zero_{selector:02x}' + ('_final' if selector == 0x41 else ''))
    return done('completed_no_result_contract')


def case(name, category='normal', *, count=0, caches=None, owner='nonplayer', npc=True, pool=True, overrides=None, probe=False):
    s = streams(owner)
    for port, value in (overrides or {}).items():
        if port.startswith('attr:'):
            s['attrs'][port.split(':')[1]] = value
        else:
            s[port] = value
    inp = {'initial_checker_hex': initial(count, caches).hex(), 'npc_present': npc,
           'pool_available': pool, 'streams': s}
    return {'id': name, 'category': category,
            'source_equivalence_scope': 'source_order_probe_outside_normal_alias_domain; explicit callback cache mutations only' if probe else
              'static source normal-domain caller with injected raw sources; no real identity/getter/network integration',
            'input': inp, 'expected': evaluate(inp)}


def field_override(field, first, second=None):
    second = first if second is None else second
    if field == 'qword':
        return {'qword': [h64(first), h64(second)]}
    if field == 'owner':
        return {'owner_value': [h32(first), h32(second)]}
    if field == 'combo':
        return {'attr:4': [h32(first)], 'attr:3': [h32(0)]}
    index = {'hp': 2, 'mana': 15, 'word40': 23, 'word41': 68}[field]
    return {f'attr:{index}': [h32(first), h32(second)]}


def build_cases(goldens):
    result = []
    for n in range(6):
        result.append(case(f'null_npc_count{n}', 'null_npc', count=n, npc=False, pool=False))
        for owner in ['nonplayer', 'inner_clear', 'null_entry', 'live']:
            result.append(case(f'all_equal_{owner}_count{n}', 'all_equal_owner_and_count', count=n, owner=owner,
                               pool=owner not in ['nonplayer', 'inner_clear']))
    result.append(case('nonplayer_nonzero_unrelated_flag_bits', 'flag_mask', overrides={'flags': [h32(0xfffffdff)]}, pool=False))
    for index, pool_count, present in [(-1, 1, True), (-2147483648, 1, True), (0, 0, True), (1, 1, True),
                                      (0, -1, True), (2147483647, 2147483647, True), (0, 1, False), (0, 1, True),
                                      (1, 2, True), (0, -2147483648, True)]:
        result.append(case(f'pool_index{index}_count{pool_count}_present{present}', 'owner_pool_signed_bounds', owner='live',
                           pool=index >= 0, overrides={'owner_index': [{'value': index}], 'pool_count': [{'value': pool_count}],
                                                     'pool_entry': [{'present': present}]}))
    fields = ['qword', 'hp', 'mana', 'owner', 'combo', 'word40', 'word41']
    for field in fields:
        for n in range(6):
            result.append(case(f'only_{field}_dirty_count{n}', 'individual_field_capacity_matrix', count=n,
                               owner='live' if field == 'owner' else 'nonplayer', overrides=field_override(field, 1, 2)))
    for field in [x for x in fields if x != 'combo']:
        result.append(case(f'{field}_second_read_returns_old_cache', 'conditional_reread',
                           owner='live' if field == 'owner' else 'nonplayer', overrides=field_override(field, 1, 0)))
        result.append(case(f'{field}_equal_first_no_second_read', 'conditional_reread',
                           owner='live' if field == 'owner' else 'nonplayer', overrides=field_override(field, 0, 1)))
    for value in [0x80000000, 0x7fffffff, 0xffffffff, 0x12345678]:
        for field in ['hp', 'mana']:
            result.append(case(f'{field}_raw_{value:08x}', 'full_dword_bits', overrides=field_override(field, value)))
    for value in [0xffffffffffffffff, 0xabcd123456789abc]:
        result.append(case(f'qword_{value:016x}', 'qword_full_cache_lower48_wire', overrides=field_override('qword', value)))
    result.append(case('qword_high16_only_change', 'qword_full_cache_lower48_wire', caches={'qword': 0x0000123456789abc},
                       overrides=field_override('qword', 0xabcd123456789abc)))
    result.append(case('owner_high16_only_change', 'owner_full32_cache_low16_wire', owner='live', caches={'owner': 0x00010001},
                       overrides=field_override('owner', 0x00020001)))
    for field in ['word40', 'word41']:
        for row in goldens['word_cache_types40_41']:
            value = int(row['getter_raw32_hex'], 16)
            result.append(case(f'{field}_stable_recurrence_{value:08x}', 'signed_word_cache_recurrence',
                               caches={field: value & 0xffff}, overrides=field_override(field, value)))
    for row in goldens['quantization']:
        raw = int(row['input_raw32_hex'], 16)
        for index in [4, 3]:
            result.append(case(f'quant_attr{index}_{raw:08x}', 'quantization_arithmetic_goldens', overrides={f'attr:{index}': [h32(raw)]}))
    for i, row in enumerate(goldens['combined_type1b']):
        result.append(case(f'combo_recurrence_golden{i}', 'signed_byte_addition_recurrence',
                           caches={'combo_high': row['cache_bc_raw8'], 'combo_low': row['cache_bd_raw8']},
                           overrides={'attr:4': [h32(row['attr4_signed32'])], 'attr:3': [h32(row['attr3_signed32'])]}))
    result.append(case('qword_three_then_hp_strict_reject', 'multi_field_capacity',
                       overrides=dict(field_override('qword', 1), **field_override('hp', 1))))
    result.append(case('hp_mana_owner_fill5_then_combo_reject', 'multi_field_capacity', owner='live',
                       overrides={**field_override('hp', 1), **field_override('mana', 1), **field_override('owner', 1), **field_override('combo', 1)}))
    result.append(case('hp_mana_fill4_word40_fill5_word41_reject', 'multi_field_capacity',
                       overrides={**field_override('hp', 1), **field_override('mana', 1), **field_override('word40', 1), **field_override('word41', 1)}))
    result.append(case('owner_fills_count5_later_equal_still_read', 'multi_field_capacity', count=4, owner='live',
                       overrides=field_override('owner', 1)))
    # Explicit cache-alias probes distinguish source load timing. They are not
    # ordinary concurrent/native-GS scenarios and never claim that source reads
    # themselves modify checker storage in production.
    for field in [x for x in fields if x != 'combo']:
        off, width = CACHE_OFFSETS[field]
        mutation = [{'offset': hex(off), 'bytes_hex': (1).to_bytes(width, 'little').hex()}]
        override = field_override(field, 1)
        entry = next(iter(override.values()))
        entry[0]['mutations'] = mutation
        result.append(case(f'probe_{field}_cache_captured_before_read', 'explicit_cache_order_probe',
                           owner='live' if field == 'owner' else 'nonplayer', overrides=override, probe=True))
    result.append(case('probe_combo_high_cache_read_after_sources', 'explicit_cache_order_probe', probe=True,
                       overrides={'attr:4': [h32(1, [{'offset': '0xbc', 'bytes_hex': '01'}])]}))
    result.append(case('probe_combo_low_cache_read_after_sources', 'explicit_cache_order_probe', probe=True,
                       overrides={'attr:3': [h32(1, [{'offset': '0xbd', 'bytes_hex': '01'}])]}))
    return result


def document(goldens):
    return {'schema_version': 1, 'source_elf_sha256': SHA, 'storage_template_hex': TEMPLATE.hex(),
            'provenance': 'Generated from matching ELF/asm and numeric proof before reading new slot1 production source; no GS execution/emulation.',
            'scenarios': build_cases(goldens)}
