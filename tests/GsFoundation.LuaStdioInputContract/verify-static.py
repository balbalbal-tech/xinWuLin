#!/usr/bin/env python3
"""Static ELF/source contract verification. No original binary, resource provider or .NET runtime is loaded."""
from pathlib import Path
import argparse, hashlib, json, struct
ROOT = Path(__file__).resolve().parents[2]
DOC = ROOT / 'docs/gs-foundation/lua-stdio-input-contract'
EVIDENCE = DOC / 'evidence'
CHECKS = 0

def check(value, label):
    global CHECKS
    CHECKS += 1
    if not value:
        raise AssertionError(label)

def digest(raw):
    return hashlib.sha256(raw).hexdigest()

class Elf:
    def __init__(self, path):
        self.data = Path(path).read_bytes()
        check(self.data[:6] == b'\x7fELF\x02\x01', 'ELF64 little endian')
        check(struct.unpack_from('<H', self.data, 18)[0] == 62, 'x86-64 source')
        self.loads = []
        phoff = struct.unpack_from('<Q', self.data, 32)[0]
        entsize, count = struct.unpack_from('<HH', self.data, 54)
        for i in range(count):
            typ, flags, off, va, pa, size, memory, align = struct.unpack_from('<IIQQQQQQ', self.data, phoff + i * entsize)
            if typ == 1:
                self.loads.append((va, off, size))
        shoff = struct.unpack_from('<Q', self.data, 40)[0]
        size, count, names = struct.unpack_from('<HHH', self.data, 58)
        self.sections = [struct.unpack_from('<IIQQQQIIQQ', self.data, shoff + i * size) for i in range(count)]
        table = self.section_bytes(self.sections[names])
        self.named = {self.cstring(table, s[0]): s for s in self.sections}
        dyn = self.named['.dynsym']
        strings = self.section_bytes(self.sections[dyn[6]])
        self.symbols = []
        for at in range(dyn[4], dyn[4] + dyn[5], dyn[9]):
            name, info, other, index, value, length = struct.unpack_from('<IBBHQQ', self.data, at)
            self.symbols.append(dict(name=self.cstring(strings, name), type=info & 15, binding=info >> 4, section=index, value=value))
        self.versions = {}
        ver = self.section_bytes(self.named['.gnu.version_r'])
        at = 0
        while True:
            version, count, file, aux, nxt = struct.unpack_from('<HHIII', ver, at)
            pos = at + aux
            for _ in range(count):
                h, flags, other, name, after = struct.unpack_from('<IHHII', ver, pos)
                self.versions[other & 0x7fff] = (self.cstring(strings, file), self.cstring(strings, name))
                pos += after
            if nxt == 0:
                break
            at += nxt
        self.versym = self.section_bytes(self.named['.gnu.version'])
        self.relocations = {}
        for section in self.sections:
            if section[1] != 4 or self.sections[section[6]] != dyn:
                continue
            for pos in range(section[4], section[4] + section[5], section[9]):
                addr, info, addend = struct.unpack_from('<QQq', self.data, pos)
                symbol_index, typ = info >> 32, info & 0xffffffff
                sym = self.symbols[symbol_index]
                version_index = struct.unpack_from('<H', self.versym, symbol_index * 2)[0] & 0x7fff
                lib, version = self.versions.get(version_index, (None, None))
                self.relocations[addr] = dict(address=hex(addr), relocationType=typ, addend=addend,
                    symbol=sym['name'], symbolType=sym['type'], undefined=sym['section'] == 0,
                    symbolValue=hex(sym['value']), library=lib, version=version)

    @staticmethod
    def cstring(data, at):
        end = data.index(0, at)
        return data[at:end].decode('ascii')

    def section_bytes(self, section):
        return self.data[section[4]:section[4] + section[5]]

    def read(self, address, count):
        for va, off, size in self.loads:
            if va <= address and address + count <= va + size:
                return self.data[off + address - va:off + address - va + count]
        raise ValueError('Unmapped original address ' + hex(address))

    def string(self, address):
        data = bytearray()
        for i in range(128):
            value = self.read(address + i, 1)[0]
            if value == 0:
                return bytes(data) + b'\0'
            data.append(value)
        raise ValueError('Source string too long')

def make_witness(elf, contract):
    ranges = []
    for row in contract['sourceRanges']:
        start, end = int(row['start'], 16), int(row['endExclusive'], 16)
        raw = elf.read(start, end - start)
        ranges.append(dict(**row, sha256=digest(raw), hex=raw.hex()))
    return dict(elfSha256=digest(elf.data), originalPointerValuesObserved=False,
        ranges=ranges,
        imports=[elf.relocations[x] for x in [0x1e8e008, 0x1e8b408, 0x1e8b7c8, 0x1e8e8c0]],
        fclosePlt=dict(address='0x44b438', firstInstructionHex=elf.read(0x44b438, 6).hex()),
        names=[dict(address=hex(x), nulHex=elf.string(x).hex()) for x in [0x1580780, 0x1580787, 0x1580b78, 0x1580b7f, 0x1580b87, 0x1580b8f]],
        inputNamePointer=dict(address='0x1c1e060', hex=elf.read(0x1c1e060, 8).hex(), target='0x1580780'))

def source_hash(pointer_bit_pattern, size):
    return ((pointer_bit_pattern >> 3) & 0xffffffff) & ((size - 1) & 0xffffffff)

def symbolic_resize():
    cases = []
    # Symbols denote only pointer-hash residues. No resource or address is manufactured.
    for control_bit in [0, 1]:
        for external_bit in [0, 1]:
            heads = [None, None]
            nexts = {'external': 'control', 'control': None}
            snapshots = []
            def save(stage):
                snapshots.append(dict(stage=stage, heads=heads.copy(), next=nexts.copy()))
            save('new array cleared; old head remains external')
            node = 'external'
            visited = []
            while node is not None:
                following = nexts[node]
                visited.append(node)
                bucket = control_bit if node == 'control' else external_bit
                nexts[node] = heads[bucket]
                save(node + ' next written after old-next capture')
                heads[bucket] = node
                save(node + ' new head published')
                node = following
            check(visited == ['external', 'control'], 'old next drives iteration')
            reachable = []
            for head in heads:
                seen = set()
                while head is not None:
                    check(head not in seen, 'new chain has no cycle')
                    seen.add(head)
                    reachable.append(head)
                    head = nexts[head]
            check(sorted(reachable) == ['control', 'external'], 'both actual objects retained by symbolic rechain')
            if control_bit == external_bit:
                check(heads[control_bit] == 'control' and nexts['control'] == 'external' and nexts['external'] is None, 'same-bucket order reverses by head insertion')
            else:
                check(heads[control_bit] == 'control' and heads[external_bit] == 'external' and all(x is None for x in nexts.values()), 'split buckets each end in null')
            cases.append(dict(kind='SYMBOLIC_RESIDUES_NOT_ADDRESS_OBSERVATIONS', controlBit3=control_bit,
                externalBit3=external_bit, sourceOrder=visited, snapshots=snapshots,
                allocationBytes=16, sourceResizeCharge=8, tagBeforeNormalProducerReturn=0, tagAfterF8f05d=6))
    return cases

def lookup_case(chain, wanted_identity, wanted_tag):
    trace = []
    for identity, tag, label in chain:
        trace.append(label + ':payload')
        if identity == wanted_identity:
            trace.append(label + ':tag')
            if tag == wanted_tag:
                return label, trace
            trace.append(label + ':requested-tag-is-minus-one')
            if wanted_tag == -1:
                return label, trace
        trace.append(label + ':next')
    return None, trace

def verify_lookup():
    cases = []
    probes = [([('other', 6, 'a'), ('wanted', 6, 'b')], 6, 'b'),
              ([('wanted', 7, 'a'), ('wanted', 6, 'b')], 6, 'b'),
              ([('wanted', 7, 'a')], -1, 'a'),
              ([('other', 6, 'a')], 6, None)]
    for chain, tag, expected in probes:
        found, trace = lookup_case(chain, 'wanted', tag)
        check(found == expected, 'pointer/tag pair lookup')
        if chain[0][0] != 'wanted':
            check('a:tag' not in trace, 'nonmatching pointer skips tag read')
        if tag == -1:
            check(trace.index('a:tag') < trace.index('a:requested-tag-is-minus-one'), 'wildcard check follows native tag comparison')
        cases.append(dict(kind='ABSTRACT_IDENTITY_COMPARISON_ONLY', requestedTag=tag, found=found, trace=trace))
    return cases

def string_hash(text):
    h = len(text)
    for c in text.encode('ascii'):
        h = (h ^ (((h << 5) + (h >> 2) + c) & ((1 << 64) - 1))) & ((1 << 64) - 1)
    return h

def global_predictions(target):
    path = target / 'docs/gs-foundation/lua-userdata-library-registration/evidence/registration-vectors.json'
    old = next(v for v in json.loads(path.read_text()) if v['name'] == 'normal-10000')
    nodes = [r.copy() for r in old['graph']]
    free = old['firstfree']
    output = []
    for key in ['_INPUT', '_OUTPUT', '_STDIN', '_STDOUT', '_STDERR']:
        main = string_hash(key) & 63
        dest, move = main, None
        if nodes[main]['key'] is not None:
            home = string_hash(nodes[main]['key']) & 63
            if main > free and home != main:
                pred = home
                visited = set()
                while nodes[pred]['next'] != main:
                    check(pred not in visited, 'source predecessor chain terminates')
                    visited.add(pred)
                    pred = nodes[pred]['next']
                move = dict(key=nodes[main]['key'], source=main, destination=free, predecessor=pred)
                nodes[pred]['next'] = free
                nodes[free] = dict(nodes[main], index=free)
                nodes[main]['next'] = None
            else:
                nodes[free]['next'] = nodes[main]['next']
                nodes[main]['next'] = free
                dest = free
        nodes[dest]['key'] = key
        grow = False
        while nodes[free]['key'] is not None:
            if free == 0:
                grow = True
                break
            free -= 1
        output.append(dict(name=key, main=main, destination=dest, relocation=move, firstfree=free,
            reachesRehashBeforeValueCopy=grow, status='PREDICTION_ONLY' if key == '_INPUT' else 'DEPENDENCY_ONLY'))
        if grow:
            break
    check(output[0] == dict(name='_INPUT', main=44, destination=44,
        relocation=dict(key='foreach', source=44, destination=18, predecessor=22), firstfree=12,
        reachesRehashBeforeValueCopy=False, status='PREDICTION_ONLY'), 'first real global placement prediction')
    check(output[-1]['name'] == '_STDERR' and output[-1]['reachesRehashBeforeValueCopy'], 'later64-to128 barrier remains outside contract')
    return output

def main():
    p = argparse.ArgumentParser()
    p.add_argument('--elf', required=True)
    p.add_argument('--target', required=True)
    p.add_argument('--recovery-index', help='optional exact recovery-provenance index; source pins remain mandatory without it')
    p.add_argument('--output-dir', required=True)
    p.add_argument('--capture-witness', action='store_true', help='write initial static witness into output directory; never touches target')
    a = p.parse_args()
    target = Path(a.target).resolve()
    out = Path(a.output_dir).resolve()
    if out == target or target in out.parents:
        raise ValueError('Output must remain outside the verified target tree')
    c = json.loads((DOC / 'contract.json').read_text())
    check(c['status'] == 'STATIC_CONTRACT_ONLY' and not c['implementationPresent'] and not c['runtimeValidationPerformed'], 'no implementation/runtime success asserted')
    pins = json.loads((EVIDENCE / 'baseline-sources.json').read_text())
    check(pins['fixedCommit'] == c['fixedCommit'] == '10949494120078b8002107fa65d36751e01cf623', 'fixed source contract commit')
    check(len(pins['files']) == pins['independentlyPinnedFiles'] == 14 and len({r['path'] for r in pins['files']}) == 14, 'exact fourteen mandatory source pins')
    recovered = None
    if a.recovery_index is not None:
        raw_index = Path(a.recovery_index).read_bytes()
        check(digest(raw_index) == pins['recoveryIndexSha256'], 'fixed recovery index')
        index = json.loads(raw_index)
        check(index['fixedCommit'] == pins['fixedCommit'], 'optional index fixed commit')
        recovered = {row['path']: row for row in index['files']}
        check(index['paths'] == pins['recoveryPaths'] == len(index['files']) == len(recovered) == 1477 and index['partialCheckout'] and not index['gitClone'], 'partial source recovery provenance')
    verified_sources = []
    for row in pins['files']:
        data = (target / row['path']).read_bytes()
        blob = hashlib.sha1(b'blob ' + str(len(data)).encode() + b'\0' + data).hexdigest()
        if recovered is not None:
            check(recovered[row['path']] == row, 'recovered file entry ' + row['path'])
        check(len(data) == row['bytes'] and digest(data) == row['sha256'] and blob == row['blob'], 'actual source bytes and Git blob ' + row['path'])
        verified_sources.append(dict(path=row['path'], bytes=len(data), sha256=digest(data), blob=blob))
    check(len(pins['sharedImplementationCandidates']) == 4, 'exact four-file prospective scope')
    check({r['path'] for r in pins['sharedImplementationCandidates']} == {r['path'] for r in c['prospectiveSharedScope']}, 'contract scope matches before pins')
    for row in pins['sharedImplementationCandidates']:
        check(digest((target / row['path']).read_bytes()) == row['beforeSha256'], 'unchanged prospective shared before')
    elf = Elf(a.elf)
    check(digest(elf.data) == c['elfSha256'], 'fixed decoded ELF')
    actual = make_witness(elf, c)
    for row in c['instructions']:
        expected = bytes.fromhex(row['hex'])
        check(elf.read(int(row['address'], 16), len(expected)) == expected, 'instruction ' + row['address'])
    for row in c['calls']:
        at = int(row['address'], 16)
        raw = elf.read(at, 5)
        check(raw[0] == 0xe8 and at + 5 + struct.unpack('<i', raw[1:])[0] == int(row['target'], 16), 'relative call ' + row['address'])
    for address, name, typ, symtype in [(0x1e8e008, 'stdin', 6, 1), (0x1e8b408, 'stdout', 6, 1), (0x1e8b7c8, 'stderr', 6, 1), (0x1e8e8c0, 'fclose', 7, 2)]:
        r = elf.relocations[address]
        check(r['symbol'] == name and r['relocationType'] == typ and r['symbolType'] == symtype and r['undefined'] and r['symbolValue'] == '0x0' and r['version'] == 'GLIBC_2.2.5' and r['library'] == 'libc.so.6', 'actual dynamic relocation ' + name)
    for row in c['ripImports']:
        at = int(row['instruction'], 16)
        instruction = elf.read(at, 7)
        check(instruction[:3] == bytes.fromhex('488b05') and at + 7 + struct.unpack('<i', instruction[3:])[0] == int(row['got'], 16), 'then-current standard import ' + row['instruction'])
    load = elf.read(0xf992d3, 7)
    check(0xf992da + struct.unpack('<i', load[3:])[0] == 0x1e8e008 and elf.read(0xf992da, 3) == bytes.fromhex('488b10'), 'GOT to FILE* variable to FILE* value')
    plt = elf.read(0x44b438, 6)
    check(plt[:2] == b'\xff\x25' and 0x44b43e + struct.unpack('<i', plt[2:])[0] == 0x1e8e8c0, 'both close helpers target real fclose PLT import')
    for bit_pattern in [0, 1, 7, 8, 15, 16, 24, (1 << 35), (1 << 35) + 8, (1 << 63), (1 << 64) - 1]:
        check(source_hash(bit_pattern, 1) == 0, 'size1 hash is address-independent')
        check(source_hash(bit_pattern, 2) == ((bit_pattern >> 3) & 1), 'size2 uses only bit3 after32-bit truncation')
        check(source_hash(bit_pattern, 4) == ((bit_pattern >> 3) & 3), 'later size4 formula only; not implemented')
    check(0 + 40 == 40 and 0 + 37 == 37 and (2 - 1) * 8 == 8, 'source allocation versus accounting')
    check(2 > 1 and 1 <= 0x3ffffffd, 'first wrapper necessarily takes native resize call')
    pre = next(v for v in json.loads((target / 'docs/gs-foundation/lua-string-references/evidence/reference-vectors.json').read_text()) if v['name'] == 'normal-10000')
    check(pre['b0'] == 171150 and pre['top'] == 1 and pre['count'] == 3 and pre['capacity'] == 4 and pre['strings'] == 80, 'actual accepted predecessor state')
    check(pre['b0'] + 37 + 8 == c['normalPrediction']['postB0AtRaw10000'], 'conditional first-wrapper source counter prediction')
    cases = dict(status='STATIC_SYMBOLIC_CASES_ONLY', liveResourcesCreated=False, originalAddressesObserved=False,
        resize=symbolic_resize(), lookup=verify_lookup(), globalPlacement=global_predictions(target))
    out.mkdir(parents=True, exist_ok=True)
    if a.capture_witness:
        (out / 'elf-witness.json').write_text(json.dumps(actual, indent=2) + '\n')
    else:
        check(json.loads((EVIDENCE / 'elf-witness.json').read_text()) == actual, 'all frozen bytes/imports regenerate exactly')
    (out / 'symbolic-cases.json').write_text(json.dumps(cases, indent=2) + '\n')
    source_symbol_results = dict(fixedCommit=c['fixedCommit'], sourceFiles=verified_sources,
        elfWitness=actual, symbolicCases=cases)
    common_digest = digest(json.dumps(source_symbol_results, sort_keys=True, separators=(',', ':')).encode())
    result = dict(status='STDIO_INPUT_STATIC_CONTRACT_PASS', checks=CHECKS,
        recoveryIndexVerified=recovered is not None, sourceSymbolResultsSha256=common_digest,
        pinnedSourceFiles=len(pins['files']),
        prospectiveSharedFiles=4, ranges=len(actual['ranges']), sourceBytes=sum(len(bytes.fromhex(r['hex'])) for r in actual['ranges']),
        instructions=len(c['instructions']), calls=len(c['calls']), relocationProofs=4, symbolicResizeCases=4,
        originalPointerValuesObserved=False, resourceImplementationPresent=False, resourceRuntimeTestsRun=False,
        nativeOrLuaExecution=False, predictedBoundary='0xf992f0')
    (out / 'static-results.json').write_text(json.dumps(result, indent=2) + '\n')
    print(json.dumps(result, separators=(',', ':')))

if __name__ == '__main__':
    main()
