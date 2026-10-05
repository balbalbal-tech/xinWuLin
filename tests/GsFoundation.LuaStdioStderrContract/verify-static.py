#!/usr/bin/env python3
"""Finite static ELF/source/identity model. Never loads native code or opens a stream.

The hypothetical continuation is separate from the pinned, actually tested predecessor.
Unknown-byte tokens express copy provenance, not observed original pointer/padding bits.
"""
import argparse
import copy
import gzip
import hashlib
import itertools
import json
import struct
from pathlib import Path

BASELINE = '68b232d0d005c93694255a197a1f18fbc775165a'
ELF_SHA = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
RANGES = [
    ('stderr-and-following-boundary', 0xf9935c, 0xf993bb),
    ('stdio-wrapper', 0xf97815, 0xf9785c),
    ('userdata-stack-push', 0xf85b60, 0xf85c1c),
    ('external-header-and-lookup', 0xf8eece, 0xf8f065),
    ('userdata-bucket-insert', 0xf8ecb9, 0xf8ed61),
    ('fresh-node-allocation', 0xf8f587, 0xf8f6e8),
    ('count-rehash-and-key-placement', 0xf8f819, 0xf8fb98),
    ('global-capture-and-pop', 0xf86223, 0xf86274),
    ('global-tag-dispatch-and-value-copy', 0xf92c3d, 0xf92d59),
    ('string-key-main-position', 0xf8f0dc, 0xf8f1b9),
    ('string-intern', 0xf8ed61, 0xf8eece),
    ('future-event-registration-not-executed', 0xf9020f, 0xf9035a),
    ('enclosing-library-return-not-reached', 0xf993bb, 0xf993ed),
    ('source-string-hash', 0xf8eacf, 0xf8eb3a),
]
CALLS = [
    (0xf9937b, 0xf97815), (0xf97842, 0xf85b60), (0xf97855, 0xf86223),
    (0xf85bc8, 0xf8efb2), (0xf8f047, 0xf8eece), (0xf8eef7, 0xf8b008),
    (0xf8efa2, 0xf8ecb9), (0xf8ed5a, 0xf8eb3a), (0xf8624c, 0xf8f065),
    (0xf8625e, 0xf92c3d), (0xf92d36, 0xf8f9bc), (0xf8fb7a, 0xf8f87b),
    (0xf8f8a7, 0xf8f819), (0xf8f8e2, 0xf8f587), (0xf8f5da, 0xf8b008),
    (0xf8f97e, 0xf8f9bc), (0xf8f9b5, 0xf8b008), (0xf8fb91, 0xf8f9bc),
    (0xf99393, 0xf85b35), (0xf993af, 0xf9020f),
    (0xf90234, 0xf8fd07), (0xf90248, 0xf8ffac), (0xf90257, 0xf8fd96),
    (0xf993da, 0xf9fb53), (0xf993e6, 0xf991b3),
]
SEED_PATH = 'docs/gs-foundation/lua-stdio-output-aliases/evidence/output-vectors.json.gz'
SEED_RAW_SHA = '938b21af4547851306b2df5b34aed4169ba0e9c6abebb254c1ed24d3ac0c5018'
SEED_RAW_BYTES = 1634595


def sha(data):
    return hashlib.sha256(data).hexdigest()


def stable(value):
    return json.dumps(value, sort_keys=True, separators=(',', ':')).encode()


class Checks:
    def __init__(self):
        self.count = 0

    def __call__(self, condition, label):
        self.count += 1
        if not condition:
            raise AssertionError(label)


class Elf:
    def __init__(self, path, check):
        self.data = Path(path).read_bytes()
        check(sha(self.data) == ELF_SHA, 'fixed ELF SHA256')
        check(self.data[:6] == b'\x7fELF\x02\x01', 'ELF64 little endian')
        off = struct.unpack_from('<Q', self.data, 32)[0]
        stride, count = struct.unpack_from('<HH', self.data, 54)
        self.segments = []
        for i in range(count):
            kind, _, at, va, _, size, _, _ = struct.unpack_from('<IIQQQQQQ', self.data, off + i * stride)
            if kind == 1:
                self.segments.append((va, at, size))
        off = struct.unpack_from('<Q', self.data, 40)[0]
        stride, count = struct.unpack_from('<HH', self.data, 58)
        self.sections = [struct.unpack_from('<IIQQQQIIQQ', self.data, off + i * stride) for i in range(count)]

    def read(self, address, size):
        for va, at, length in self.segments:
            if va <= address and address - va + size <= length:
                return self.data[at + address - va:at + address - va + size]
        raise ValueError('unmapped address ' + hex(address))

    def imported_variable(self, address):
        found = []
        for section in self.sections:
            if section[1] != 4:  # SHT_RELA
                continue
            symbols = self.sections[section[6]]
            strings = self.sections[symbols[6]]
            for at in range(section[4], section[4] + section[5], section[9]):
                target, info, addend = struct.unpack_from('<QQq', self.data, at)
                if target != address:
                    continue
                symbol = struct.unpack_from('<IBBHQQ', self.data, symbols[4] + (info >> 32) * symbols[9])
                name_at = strings[4] + symbol[0]
                name_end = self.data.index(0, name_at)
                found.append({'address': hex(target), 'relocationType': info & 0xffffffff,
                              'name': self.data[name_at:name_end].decode(), 'symbolSection': symbol[3],
                              'symbolValue': symbol[4], 'addend': addend})
        return found

    def cstring(self, address):
        raw = bytearray()
        for i in range(128):
            byte = self.read(address + i, 1)
            if byte == b'\0':
                return bytes(raw).decode('ascii')
            raw.extend(byte)
        raise ValueError('source name exceeded bounded C string domain')


def string_hash(text):
    value = len(text)
    remaining, step, at, raw = value, (value >> 5) | 1, 0, text.encode('ascii')
    while remaining >= step:
        value = (value ^ ((value << 5) + (value >> 2) + raw[at])) & ((1 << 64) - 1)
        remaining, at = remaining - step, at + 1
    return value


def seed_nodes(vector):
    nodes = []
    for row in vector['graph']:
        i = row['index']
        payload = ('closure:' + str(i)) if row['closure'] else ('string:' + row['str']) if row['str'] else ('userdata:' + row['userdata']) if row['userdata'] else None
        kind = 5 if row['closure'] else 3 if row['str'] else 0 if row['userdata'] else 1
        data, known = [], []
        for j, cell in enumerate(row['bytes']):
            known.append(cell['kind'])
            data.append(cell['value'] if cell['value'] is not None else 'opaque:old:%d:%d' % (i, j))
        nodes.append({'key': row['key'], 'type': kind, 'value': payload,
                      'functionIdentity': row['closure'], 'next': row['next'], 'raw': data, 'known': known})
    return nodes


def fresh_nodes(size):
    nodes = []
    for i in range(size):
        raw = ['opaque:new:%d:%d' % (i, j) for j in range(40)]
        known = [0] * 40
        for offset in (16, 0):  # value type, then key type
            raw[offset:offset + 4] = [1, 0, 0, 0]
            known[offset:offset + 4] = [1] * 4
        raw[32:40] = [0] * 8
        known[32:40] = [2] * 8
        nodes.append({'key': None, 'type': 1, 'value': None, 'functionIdentity': None,
                      'next': None, 'raw': raw, 'known': known})
    return nodes


def key_source(name):
    return {'key': name, 'raw': [3, 0, 0, 0] + ['opaque:local-key:%d' % i for i in range(4)] + ['ref:key:' + name] * 8,
            'known': [1] * 4 + [0] * 4 + [3] * 8}


def link(nodes, index, following, owner):
    nodes[index]['next'] = following
    nodes[index]['raw'][32:40] = [0 if following is None else 'ref:%s:%d' % (owner, following)] * 8
    nodes[index]['known'][32:40] = [2 if following is None else 3] * 8


def place(nodes, free, source, owner, check):
    main = string_hash(source['key']) & (len(nodes) - 1)
    current, visited = main, []
    while current is not None:
        check(current not in visited, 'acyclic actual chain')
        visited.append(current)
        if nodes[current]['key'] == source['key']:
            return current, free, {'main': main, 'branch': 'hit', 'visited': visited, 'moves': []}
        current = nodes[current]['next']
    at, branch, moves = main, 'nil', []
    if nodes[main]['key'] is not None:
        check(nodes[free]['key'] is None, 'firstfree is same-owner empty key slot')
        home = string_hash(nodes[main]['key']) & (len(nodes) - 1)
        if main > free and home != main:
            predecessor = home
            seen = set()
            while nodes[predecessor]['next'] != main:
                check(predecessor not in seen and nodes[predecessor]['next'] is not None, 'real predecessor search')
                seen.add(predecessor)
                predecessor = nodes[predecessor]['next']
            moved = copy.deepcopy(nodes[main])
            link(nodes, predecessor, free, owner)  # f8faae, before the five words
            for offset in range(0, 40, 8):
                nodes[free]['raw'][offset:offset + 8] = nodes[main]['raw'][offset:offset + 8]
                nodes[free]['known'][offset:offset + 8] = nodes[main]['known'][offset:offset + 8]
            for field in ('key', 'type', 'value', 'functionIdentity', 'next'):
                nodes[free][field] = nodes[main][field]
            check(nodes[free] == moved, 'all five words and actual typed identity move')
            link(nodes, main, None, owner)  # f8fae4 clears ONLY next
            check(nodes[main]['value'] == moved['value'], 'old main value survives next clear')
            moves = [{'from': main, 'to': free, 'predecessor': predecessor, 'key': moved['key'],
                      'type': moved['type'], 'value': moved['value'], 'wordOrder': [0, 8, 16, 24, 32]}]
            branch = 'relocation'
        else:
            link(nodes, free, nodes[main]['next'], owner)
            link(nodes, main, free, owner)
            at, branch = free, 'chain'
    nodes[at]['raw'][0:16] = source['raw'][0:16]
    nodes[at]['known'][0:16] = source['known'][0:16]
    nodes[at]['key'] = source['key']
    scan = []
    while nodes[free]['key'] is not None:
        scan.append(free)
        if free == 0:
            break
        free -= 1
    return at, free, {'main': main, 'branch': branch, 'visited': visited, 'moves': moves, 'firstfreeOccupiedScan': scan}


def node_projection(nodes):
    return [{'index': i, 'key': n['key'], 'type': n['type'], 'value': n['value'],
             'functionIdentity': n['functionIdentity'], 'next': n['next'],
             'knownness': ''.join(map(str, n['known'])), 'rawProvenanceSha256': sha(stable(n['raw']))}
            for i, n in enumerate(nodes)]


def rehash_projection(vector, check):
    old = seed_nodes(vector)
    at, free, trigger = place(old, 2, key_source('_STDERR'), 'old', check)
    check(at == 2 and free == 0 and old[2]['type'] == 1, 'pending key remains nil at exhausted old slot2')
    used = sum(n['type'] != 1 for n in old)
    check(used == 63 and used >= 64 - 64 // 4, 'source count selects 128')
    old_snapshot = copy.deepcopy(old)
    nodes, free, rows = fresh_nodes(128), 127, []
    for index, source in enumerate(old):
        if source['type'] == 1:
            rows.append({'oldIndex': index, 'key': source['key'], 'skippedNil': True})
            continue
        before = free
        at, free, receipt = place(nodes, free, source, 'new', check)
        check(not (free == 0 and nodes[0]['key'] is not None), 'no nested rehash')
        before_ref = copy.deepcopy(nodes[at]['raw'][24:32])
        before_identity = nodes[at]['value']
        before_reference_kinds = nodes[at]['known'][24:32].copy()
        next_before = copy.deepcopy(nodes[at]['raw'][32:40])
        nodes[at]['raw'][16:24] = source['raw'][16:24]
        nodes[at]['known'][16:24] = source['known'][16:24]
        nodes[at]['type'] = source['type']  # f8f98b already written if later reference fails
        check(nodes[at]['value'] == before_identity and nodes[at]['raw'][24:32] == before_ref,
              'value-word failure prefix retains previous payload reference')
        nodes[at]['raw'][24:32] = source['raw'][24:32]
        nodes[at]['known'][24:32] = source['known'][24:32]
        nodes[at]['value'] = source['value']
        nodes[at]['functionIdentity'] = source['functionIdentity']
        check(nodes[at]['raw'][32:40] == next_before, 'old next is never copied during reinsertion')
        check(nodes[at]['raw'][16:32] == source['raw'][16:32] and nodes[at]['known'][16:32] == source['known'][16:32],
              'two actual old value words including padding knownness')
        rows.append({'oldIndex': index, 'key': source['key'], 'type': source['type'], 'value': source['value'],
                     'destination': at, 'firstfreeBefore': before, 'firstfreeAfter': free,
                     'wordOnlyPrefix': {'type': source['type'], 'previousPayloadReference': before_identity,
                                        'payloadKnownness': ''.join(map(str, before_reference_kinds)),
                                        'payloadRawProvenanceSha256': sha(stable(before_ref)),
                                        'oldValueWordKnownness': ''.join(map(str, source['known'][16:24]))}, **receipt})
    check(old == old_snapshot, 'all old nodes and views remain readable until explicit old release')
    before_retry = node_projection(nodes)
    at, free, retry = place(nodes, free, key_source('_STDERR'), 'new', check)
    check(at == 58 and nodes[at]['type'] == 1, 'post-release source retry places key in actual new slot58')
    nodes[at]['type'], nodes[at]['value'], nodes[at]['functionIdentity'] = 0, 'userdata:error', None
    nodes[at]['raw'][16:24] = [0] * 4 + ['opaque:stack-value:%d' % i for i in range(4)]
    nodes[at]['known'][16:24] = [1] * 4 + [0] * 4
    nodes[at]['raw'][24:32] = ['ref:userdata:error'] * 8
    nodes[at]['known'][24:32] = [3] * 8
    check(free == 112 and sum(n['type'] != 1 for n in nodes) == 64, 'final64 values and firstfree112')
    # Follow actual links from every key's main position. No dictionary is used to rebuild the table.
    for i, n in enumerate(nodes):
        expected = [1] * 4 + [0] * 4 + ([3] * 8 if n['key'] else [0] * 8)
        expected += [1] * 4 + [0] * 4 + ([3] * 8 if n['type'] != 1 else [0] * 8)
        expected += [3 if n['next'] is not None else 2] * 8
        for j in range(40):
            check(n['known'][j] == expected[j], 'final byte knownness %d/%d' % (i, j))
        if n['key'] is None:
            continue
        cursor, seen = string_hash(n['key']) & 127, set()
        while nodes[cursor]['key'] != n['key']:
            check(cursor not in seen and nodes[cursor]['next'] is not None, 'final reachable chain')
            seen.add(cursor)
            cursor = nodes[cursor]['next']
        check(cursor == i, 'final same-Nodes position identity')
    for source in old:
        if source['type'] == 1:
            continue
        destination = next(n for n in nodes if n['key'] == source['key'])
        check(destination['raw'][:32] == source['raw'][:32] and destination['known'][:32] == source['known'][:32],
              'old key/value words, opaque padding, and reference identity survive all later moves')
    return {'oldTrigger': trigger, 'oldAfterKeyBeforeRehash': node_projection(old), 'used': used, 'threshold': 48,
            'oldSize': 64, 'newSize': 128, 'rows': rows, 'beforeRetry': before_retry,
            'retry': {'destination': at, 'firstfreeAfter': free, **retry}, 'finalNodes': node_projection(nodes),
            'sourceCounter': {'before': 171335, 'externalBody': 37, 'keyString': 44, 'nodeNet': 2560, 'after': 173976},
            'finalState': {'userdataCount': 4, 'userdataBuckets': 4, 'stringCount': 83, 'stringBuckets': 128,
                           'closureCount': 60, 'globalClosureValues': 58, 'globalStringValues': 1,
                           'globalUserdataValues': 5, 'top': 1, 'firstfree': 112, 'returnAddress': '0xf99380'}}


def bucket_cases(check):
    result = []
    for c, i, o, e in itertools.product(range(4), repeat=4):
        residue = {'control': c, 'input': i, 'output': o, 'error': e}
        old, current = [[], []], [[], [], [], []]
        for name in ('input', 'control', 'output'):
            old[residue[name] & 1].insert(0, name)
        for chain in old:
            for name in chain:
                current[residue[name]].insert(0, name)
        visited = list(current[e])  # Distinct error witness: payload mismatches, so no tag read
        after = copy.deepcopy(current)
        after[e].insert(0, 'error')
        check(sum(map(len, after)) == 4 and 4 <= len(after), 'count equals size; no userdata resize')
        check(all(residue[name] == b for b, chain in enumerate(after) for name in chain), 'exact pointer-hash bucket')
        result.append({'residues': [c, i, o, e], 'before': current, 'missPayloadComparisons': visited,
                       'tagReadsOnDistinctMiss': [], 'after': after, 'resize': False})
    return result


def positive_lookup_cases(check):
    cases = []
    for c, i, o in itertools.product(range(4), repeat=3):
        residues = {'control': c, 'input': i, 'output': o}
        before, current = [[], []], [[], [], [], []]
        for name in ('input', 'control', 'output'):
            before[residues[name] & 1].insert(0, name)
        for chain in before:
            for name in chain:
                current[residues[name]].insert(0, name)
        for wanted in ('input', 'output'):
            trace = []
            for name in current[residues[wanted]]:
                trace.append([name, 'payload'])
                if name == wanted:
                    trace.append([name, 'tag6'])
                    break
            check(trace[-1] == [wanted, 'tag6'], 'positive lookup returns existing actual header')
            cases.append({'residues': [c, i, o], 'stderrIdentity': wanted, 'trace': trace,
                          'userdataCount': 3, 'sourceBodyCharge': 0, 'rewriteTag': False, 'resize': False})
    return cases


def verify(elf_path, foundation, root, check):
    evidence = root / 'docs/gs-foundation/lua-stdio-stderr-contract/evidence'
    contract = json.loads((root / 'docs/gs-foundation/lua-stdio-stderr-contract/contract.json').read_text())
    check(contract['baselineCommit'] == BASELINE and contract['entry'] == '0xf9935c' and contract['stopBefore'] == '0xf99380', 'fixed scope and baseline')
    elf = Elf(elf_path, check)
    witness = json.loads((evidence / 'elf-witness.json').read_text())
    check([(r['label'], int(r['start'], 16), int(r['endExclusive'], 16)) for r in witness['ranges']] == RANGES, 'exact range list')
    for row, (_, start, end) in zip(witness['ranges'], RANGES):
        raw = elf.read(start, end - start)
        check(raw.hex() == row['hex'] and sha(raw) == row['sha256'], 'exact source range ' + row['label'])
    check([(int(r['address'], 16), int(r['target'], 16)) for r in witness['calls']] == CALLS, 'exact relative-call list')
    for row, (at, target) in zip(witness['calls'], CALLS):
        raw = elf.read(at, 5)
        check(raw[0] == 0xe8 and at + 5 + struct.unpack('<i', raw[1:])[0] == target and raw.hex() == row['hex'], 'relative call ' + hex(at))
    raw = elf.read(0xf9935c, 7)
    check(raw[:3] == b'\x48\x8b\x05' and 0xf99363 + struct.unpack('<i', raw[3:])[0] == 0x1e8b7c8 and elf.read(0xf99363, 3) == b'\x48\x8b\x10', 'GOT -> stderr variable -> FILE value')
    imports = elf.imported_variable(0x1e8b7c8)
    check(imports == [{'address': '0x1e8b7c8', 'relocationType': 6, 'name': 'stderr', 'symbolSection': 0, 'symbolValue': 0, 'addend': 0}], 'undefined stderr GLOB_DAT identity, no runtime pointer')
    check(imports == witness['stderrRelocation'], 'recorded relocation')
    check([int(r['address'], 16) for r in witness['data']] == [0x1580b87, 0x1580b8f, 0x157f7f8], 'fixed literal/jump data witnesses')
    for row in witness['data']:
        check(elf.read(int(row['address'], 16), len(row['hex']) // 2).hex() == row['hex'], 'data bytes ' + row['address'])
    check(elf.read(0x1580b87, 8) == b'_STDERR\0' and elf.read(0x1580b8f, 3) == b'gc\0', 'literal bytes and next event name')
    check(0x157f7f8 + struct.unpack('<i', elf.read(0x157f7f8 + 3 * 4, 4))[0] == 0xf8f13d, 'tag3 string-key jump target')
    pins = json.loads((evidence / 'baseline-sources.json').read_text())
    check(pins['baselineCommit'] == BASELINE and len(pins['files']) == 25, 'source pins baseline and exact25 inputs')
    for row in pins['files']:
        raw = (foundation / row['path']).read_bytes()
        blob = hashlib.sha1(b'blob ' + str(len(raw)).encode() + b'\0' + raw).hexdigest()
        check(len(raw) == row['bytes'] and sha(raw) == row['sha256'] and blob == row['blob'], 'source pin ' + row['path'])
    check(contract['proposedSharedBefore'] == pins['proposedSharedBefore'] and len(pins['proposedSharedBefore']) == 6, 'six exact prospective shared pins')
    check(all(row in pins['files'] for row in pins['proposedSharedBefore']), 'shared bytes have actual full source pins')
    raw = gzip.decompress((foundation / SEED_PATH).read_bytes())
    check(len(raw) == SEED_RAW_BYTES and sha(raw) == SEED_RAW_SHA, 'published gzip decodes to exact tested predecessor bytes')
    vectors = json.loads(raw)
    check(len(vectors) == 8, 'all actual published predecessor vectors')
    for vector in vectors:
        check(vector['b0'] == 171335 and vector['count'] == 3 and vector['size'] == 4 and vector['strings'] == 82 and vector['top'] == 1, 'accepted starting counters')
        for actual, first in zip(vector['graph'], vectors[0]['graph']):
            check(actual == first, 'same full predecessor nodes for all real pin residues')
    keyword_addresses = struct.unpack('<18Q', elf.read(0x1c1e480, 18 * 8))
    keywords = [elf.cstring(at) for at in keyword_addresses]
    names = {n['key'] for n in vectors[0]['graph'] if n['key'] is not None}
    names.update(keywords)
    names.update(n['str'] for n in vectors[0]['graph'] if n['str'] is not None)
    check(len(names) == 82 and '_STDERR' not in names, 'complete prior82 interned names: a genuinely new key')
    corpus = json.loads((evidence / 'prior-string-corpus.json').read_text())
    check(corpus == {'keywordPointerTable': '0x1c1e480', 'keywordTableHex': elf.read(0x1c1e480, 144).hex(),
                     'keywords': [{'address': hex(at), 'text': text, 'hex': (text.encode() + b'\0').hex()} for at, text in zip(keyword_addresses, keywords)],
                     'allPriorStrings': sorted(names)}, 'ELF keyword bytes and all prior interned strings')
    projection = rehash_projection(vectors[0], check)
    recorded = json.loads((evidence / 'global-rehash-projection.json').read_text())
    check(projection == recorded, 'entire source model matches recorded projection')
    for key, value in projection['finalState'].items():
        if key == 'returnAddress':
            check(contract['stopBefore'] == value, 'contract wrapper stop')
        else:
            check(contract['normalProjection'][key] == value, 'contract final field ' + key)
    check(contract['normalProjection']['sourceB0ForRecordedRaw10000Fixture'] == 171335 + 37 + 44 + 40 * (128 - 64), 'source B0 arithmetic')
    budget = contract['trackedBackingProposal']
    check(budget['globalOldTotal'] == 64 * (80 + 4 * 8 + 4) == 7424, 'old real backing and reference/link slot budget')
    check(budget['globalNewTotal'] == 128 * (80 + 4 * 8 + 4) == 14848, 'new real backing and reference/link slot budget')
    check(budget['globalDualBlockPeak'] == budget['globalOldTotal'] + budget['globalNewTotal'] == 22272, 'simultaneous block budget')
    check(budget['receiverNetAdditionalAtSuccess'] == 88 + 8 + 88 + 14848 - 7424 == 7608, 'finite receiver net budget')
    check(budget['receiverPeakAdditionalBeforeOldRelease'] == 88 + 8 + 88 + 14848 == 15032, 'finite receiver peak budget')
    check(budget['projectedReceiverFinal'] == vectors[0]['backing'] + 7608 and budget['projectedReceiverPeak'] == vectors[0]['backing'] + 15032, 'projection starts at actual prior tracked backing')
    relocations = [(r['oldIndex'], m['key'], m['from'], m['to'], m['predecessor'], m['type']) for r in projection['rows'] for m in r.get('moves', [])]
    check(relocations == [(58, 'date', 122, 117, 11, 5), (60, 'flush', 124, 116, 105, 5), (61, 'settagmethod', 125, 114, 6, 5)], 'only three actually required closure relocations')
    check([(r['oldIndex'], r['destination']) for r in projection['rows'] if r.get('type') in (0, 3)] == [(7, 70), (8, 105), (12, 17), (44, 108), (57, 75)], 'five exact mixed-reference copy destinations')
    cases = bucket_cases(check)
    check(cases == json.loads((evidence / 'symbolic-bucket-cases.json').read_text())['cases'], 'all256 symbolic residue cases')
    hits = positive_lookup_cases(check)
    check(hits == json.loads((evidence / 'symbolic-bucket-cases.json').read_text())['sourcePossibleAliasHits'], '128 source-possible alias hits; distinctness is a NEW fixture condition')
    # Existing APIs actually reject this new domain. Keep public old entry behavior in any later implementation.
    source = (foundation / 'server/GS/LuaFreshTable/Recovered_TableRehash.cs').read_text()
    check('old.Count != 32' in source and 'if (type != 5' in source, 'current rehash is still fixed32 closure-only')
    source = (foundation / 'server/GS/LuaFreshTable/New_TemporaryInputOwner.cs').read_text()
    check('!receiver.NewTagMutationUnavailable' in source, 'public resource liveness rejects pending table mutation')
    source = (foundation / 'server/GS/LuaFreshTable/Recovered_UserdataClosure.cs').read_text()
    check('Recovered_UserdataEntriesAt1c1e140.Identity(index)' in source, 'old userdata-upvalue producer remains fixed nine identities')
    return {'status': 'STDIO_STDERR_STATIC_CONTRACT_PASS', 'checks': check.count,
            'baselineCommit': BASELINE, 'sourcePins': len(pins['files']), 'prospectiveSharedFiles': 6,
            'sourceRanges': len(RANGES), 'sourceRangeBytes': sum(e-s for _, s, e in RANGES),
            'relativeCalls': len(CALLS), 'symbolicResidueCases': len(cases), 'oldNodeRows': 64, 'newNodeRows': 128,
            'sourcePossibleAliasHits': len(hits),
            'copiedValues': 63, 'skippedOldIndices': [2], 'closureRelocations': 3,
            'projectionSha256': sha(stable(projection)), 'bucketModelSha256': sha(stable(cases)),
            'runtimeContinuationExecuted': False, 'resourceOpened': False, 'dotnetRun': False,
            'originalNativeExecution': False, 'originalFilePointerObserved': False}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--elf', required=True)
    parser.add_argument('--foundation', required=True)
    parser.add_argument('--output', required=True)
    args = parser.parse_args()
    foundation, output = Path(args.foundation).resolve(), Path(args.output).resolve()
    if output == foundation or foundation in output.parents:
        raise ValueError('Output must be outside the read-only foundation tree')
    result = verify(args.elf, foundation, Path(__file__).resolve().parents[2], Checks())
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(result, indent=2) + '\n')
    print(json.dumps(result))


if __name__ == '__main__':
    main()
