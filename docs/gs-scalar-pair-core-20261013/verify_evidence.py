#!/usr/bin/env python3
"""Read-only six-helper byte/table/oracle witness verifier. Does not run GS.
Without --elf checks archived byte consistency only; --elf also pins original bytes.
"""
import argparse, csv, hashlib, json, pathlib, re, struct
P = argparse.ArgumentParser(description=__doc__)
P.add_argument('--elf', type=pathlib.Path)
A = P.parse_args()
R = pathlib.Path(__file__).resolve().parent
M = json.loads((R / 'SOURCE_MAP.json').read_text())
def require(ok, detail):
    if not ok: raise ValueError(detail)
def sha(raw): return hashlib.sha256(raw).hexdigest()
def norm(text): return ' '.join(text.split())
elf = A.elf.read_bytes() if A.elf else None
if elf is not None:
    require(sha(elf) == M['original_elf_sha256'], 'ELF identity differs')
    require(elf[:6] == b'\x7fELF\x02\x01', 'Expected little-endian ELF64')
    ph = struct.unpack_from('<Q', elf, 32)[0]
    size, count = struct.unpack_from('<HH', elf, 54)
    segments = [struct.unpack_from('<IIQQQQQQ', elf, ph+i*size) for i in range(count)]
def read(va, length):
    for typ, flags, off, lo, physical, filesz, memsz, align in segments:
        if typ == 1 and lo <= va and va+length <= lo+filesz:
            return elf[off+va-lo:off+va-lo+length]
    raise ValueError(f'VA outside file-backed LOAD segments: {va:x}')
rows, byte_count = {}, 0
for fn in M['functions']:
    path = R / fn['file']; raw = path.read_bytes()
    require(sha(raw) == fn['asm_sha256'], f'asm digest: {path.name}')
    chunks = []
    for line in raw.decode().splitlines():
        m = re.match(r'\s*([0-9a-f]+):\s*\t([0-9a-f ]+)\t(.*)', line)
        if not m: continue
        va, data, instruction = int(m[1],16), bytes.fromhex(m[2]), m[3].split(' <')[0]
        require(va not in rows, f'duplicate instruction address: {va:x}')
        rows[va] = norm(instruction)
        chunks.append((va,data))
        if elf is not None: require(read(va,len(data)) == data, f'ELF instruction bytes: {va:x}')
    require(chunks[0][0] == int(fn['start'],16), 'start coverage')
    require(chunks[-1][0]+len(chunks[-1][1]) == int(fn['end_exclusive'],16), 'end coverage')
    require(all(v+len(x) == w for (v,x),(w,y) in zip(chunks,chunks[1:])), 'continuous coverage')
    body = b''.join(data for _,data in chunks)
    require(len(body) == fn['bytes'] and sha(body) == fn['source_sha256'], 'source byte digest')
    byte_count += len(body)
contracts = {fn['function']: fn for fn in M['contracts']}
case_map, table_entries, witnesses = {}, 0, 0
for table in M['switch_tables']:
    raw = bytes.fromhex(table['source_hex']); va = int(table['table_va'],16)
    require(len(raw) == 4*table['count'] and sha(raw) == table['source_sha256'], 'table digest/length')
    if elf is not None: require(read(va,len(raw)) == raw, 'ELF switch table bytes')
    entries = [{'selector': hex(int(table['selector_base'],16)+i), 'target': hex(va+delta),
                'default': va+delta == int(table['default_target'],16)}
               for i,delta in enumerate(struct.unpack('<'+'i'*table['count'],raw))]
    require(entries == table['entries'], 'all relative switch targets')
    cases = contracts[table['function']]['cases']
    require({e['selector']:e['target'] for e in entries if not e['default']} == {c['selector']:c['target'] for c in cases}, 'valid cases/default closure')
    for c in cases:
        case_map[(int(table['function'],16),int(c['selector'],16))] = c
        for w in c['witnesses']:
            require(norm(w['instruction']) in rows[int(w['va'],16)], f'case witness: {w}')
            witnesses += 1
    table_entries += len(entries)
for w in M['entry_witnesses']:
    require(norm(w['instruction']) in rows[int(w['va'],16)], f'entry witness: {w}')
    witnesses += 1
# This validates the independently entered TSV against archived contracts and asm.
# It never reads the C# implementation mapping and does not generate test goldens.
oracle_path = R.parents[1] / 'tests/GsScalarPairAttributeHelpers/oracle.tsv'
oracles = list(csv.DictReader(oracle_path.open(), delimiter='\t'))
require(len(oracles) == 59, '59 oracle rows')
seen = set(); oracle_witnesses = 0
for o in oracles:
    key = (int(o['function'],16),int(o['selector'],16)); require(key not in seen, 'duplicate oracle key'); seen.add(key)
    c = case_map[key]; writes = c['cache_writes']
    require(int(o['cache_offset'],16) == int(writes[0]['offset'],16), 'oracle original cache offset')
    kind = 'split8' if len(writes) == 2 else {16:'u16',32:'u32',64:'s32to64'}[writes[0]['width_bits']]
    require(o['cache_kind'] == kind, 'oracle cache width/kind')
    require([int(x,16) for x in o['ordered_types'].split(',')] == [int(x['type'],16) for x in c['pairs']], 'oracle ordered types')
    require(o['cache_bytes'] == {'u16':'efcd','u32':'efcdab89','s32to64':'efcdab89ffffffff','split8':'cdef'}[kind], 'oracle literal cache bytes')
    types = [int(x['type'],16) for x in c['pairs']]
    expected = b''.join(struct.pack('<HH',typ,0x89ab if len(types)==2 and i==0 else 0xcdef) for i,typ in enumerate(types))
    require(bytes.fromhex(o['pair_bytes']) == expected, 'oracle literal pair bytes')
    for cell in [o['cache_witness'],o['order_witness']]:
        for witness in cell.split('; '):
            va, instruction = witness.split(': ',1)
            require(norm(instruction) in rows[int(va,16)], f'oracle witness: {witness}')
            oracle_witnesses += 1
require(seen == set(case_map), 'oracle completeness')
print(json.dumps({'result':'PASS','mode':'original ELF plus archive' if elf is not None else 'archive consistency only',
  'function_ranges':len(M['functions']),'source_bytes':byte_count,'switch_entries':table_entries,
  'valid_cases':len(case_map),'source_witnesses':witnesses,'oracle_witnesses':oracle_witnesses,
  'GS_executed':False}, indent=2))
