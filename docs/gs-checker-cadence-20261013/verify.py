#!/usr/bin/env python3
"""Read-only static package/source auditor. Never runs or emulates the GS.
Default mode requires only this directory and Python 3's standard library.
--scan additionally needs a separately supplied matching ELF and GNU objdump.
"""
import argparse
import hashlib
import json
import pathlib
import re
import struct
import subprocess
import sys

ROOT = pathlib.Path(__file__).resolve().parent
SHA = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'

def need(condition, message):
    if not condition:
        raise ValueError(message)

def digest(data):
    return hashlib.sha256(data).hexdigest()

def obj(name):
    return json.loads((ROOT / name).read_text(encoding='utf-8'))

def safe(root, name):
    p = pathlib.PurePosixPath(name)
    need(not p.is_absolute() and '..' not in p.parts, 'Unsafe path: ' + name)
    path = root / name
    need(not path.is_symlink(), 'Symlink is not allowed: ' + name)
    return path

def audit_hash(root, entry):
    raw = safe(root, entry['path']).read_bytes()
    need(len(raw) == entry['size'], 'Size mismatch: ' + entry['path'])
    need(digest(raw) == entry['sha256'], 'SHA256 mismatch: ' + entry['path'])
    return raw

def parse_asm(text):
    """Merge wrapped objdump bytes; preserve actual instruction starts."""
    result = []
    for line in text.splitlines():
        m = re.match(r'\s*([0-9a-f]+):\s*\t([0-9a-f ]+)(?:\t(.*))?$', line)
        if not m:
            continue
        addr, code, mnemonic = int(m[1], 16), bytes.fromhex(m[2]), (m[3] or '').strip()
        if not mnemonic:
            need(result and result[-1][0] + len(result[-1][1]) == addr, 'Broken continuation')
            result[-1][1] += code
        else:
            result.append([addr, code, mnemonic])
    need(bool(result), 'No decoded instructions')
    return result

def byte_map(ins):
    result = {}
    for addr, code, _ in ins:
        for i, b in enumerate(code):
            need(addr+i not in result, 'Duplicate byte in excerpt')
            result[addr+i] = b
    return result

def audit_ranges(mapping, ranges):
    count = 0
    for r in ranges:
        lo, hi = int(r['start'], 16), int(r['end_exclusive'], 16)
        need(hi-lo == r['size'], 'Range size mismatch')
        raw = bytes(mapping[a] for a in range(lo, hi))
        need(digest(raw) == r['source_sha256'], 'Machine-byte range mismatch: ' + r['start'])
        count += len(raw)
    return count

def local_cfg(ins):
    expected = obj('PLAYER_CFG.json')
    lo, hi = int(expected['function'], 16), int(expected['end_exclusive'], 16)
    rows = {a: (b, m) for a, b, m in ins if lo <= a < hi}
    need(len(rows) == expected['instruction_count'], 'Player instruction count mismatch')
    need(len(byte_map(ins)) == hi-lo, 'Player function is not fully covered')
    edges = {}
    for addr, (code, mnem) in rows.items():
        nxt, targets = addr + len(code), []
        if re.match(r'ret\b', mnem):
            pass
        elif re.match(r'j\w+\b', mnem):
            m = re.match(r'(j\w+)\s+([0-9a-f]+)\b', mnem)
            need(m is not None, 'Unresolved intra-function jump')
            t = int(m[2], 16)
            if lo <= t < hi:
                targets.append(t)
            if m[1] != 'jmp' and nxt < hi:
                targets.append(nxt)
        elif nxt < hi:
            targets.append(nxt)
        need(all(t in rows for t in targets), 'CFG edge misses instruction boundary')
        edges[addr] = targets
    seen, todo = set(), [0x4dc7f8]
    while todo:
        n = todo.pop()
        if n not in seen:
            seen.add(n)
            todo.extend(edges[n])
    need(0x4dc7f3 not in seen, 'Checker callsite is revisitable')
    need(rows[0x4dc7f3][0] == bytes.fromhex('e8562f0500'), 'Unexpected checker call')
    return {'instruction_count': len(rows), 'return_reaches_checker_site': False,
            'scope': expected['scope']}

class Elf:
    def __init__(self, path):
        self.path = pathlib.Path(path).resolve()
        self.b = self.path.read_bytes()
        need(digest(self.b) == SHA, 'Wrong ELF SHA256; no scanning attempted')
        need(self.b[:6] == b'\x7fELF\x02\x01', 'Expected little-endian ELF64')
        self.loads = []
        off = struct.unpack_from('<Q', self.b, 32)[0]
        ents, num = struct.unpack_from('<HH', self.b, 54)
        for i in range(num):
            t, flags, o, v, _, z, _, _ = struct.unpack_from('<IIQQQQQQ', self.b, off+i*ents)
            if t == 1:
                self.loads.append((v, o, z, flags))
    def read(self, va, size):
        for base, off, length, _ in self.loads:
            if base <= va and va+size <= base+length:
                return self.b[off+va-base:off+va-base+size]
        raise ValueError('VA outside file-backed PT_LOAD: ' + hex(va))
    def scan(self, expected):
        # Historical function boundaries are frozen in the small reference index;
        # no fresh function-boundary recovery or large SQLite dependency is claimed.
        limits = {int(lo, 16): int(hi, 16) for lo, hi in expected['function_ranges'].items()}
        found = {t: [] for t in limits}
        inside = {t: [] for t in limits}
        proc = subprocess.Popen(['objdump', '-d', '-M', 'intel', '--insn-width=16', str(self.path)],
                                stdout=subprocess.PIPE, text=True)
        inst = 0
        for line in proc.stdout:
            f = line.split('\t')
            if len(f) < 3 or not re.fullmatch(r'\s*[0-9a-f]+:', f[0]):
                continue
            inst += 1
            site = int(f[0].strip()[:-1], 16)
            m = re.match(r'(call|j\w+)\s+([0-9a-f]+)\b', f[2])
            if not m:
                continue
            target = int(m[2], 16)
            if target in found:
                found[target].append({'site': hex(site), 'kind': m[1], 'bytes': f[1].strip()})
            for lo, hi in limits.items():
                if lo < target < hi and not lo <= site < hi:
                    inside[lo].append({'site': hex(site), 'target': hex(target), 'kind': m[1], 'bytes': f[1].strip()})
        need(proc.wait() == 0, 'objdump failed')
        pointers = {}
        for t in limits:
            rows = []
            for width, fmt in [(4, '<I'), (8, '<Q')]:
                pattern = struct.pack(fmt, t)
                for va, off, size, flags in self.loads:
                    pos = self.b.find(pattern, off, off+size)
                    while pos != -1:
                        rows.append({'width': width, 'va': hex(va+pos-off), 'file_offset': hex(pos), 'segment_flags': flags})
                        pos = self.b.find(pattern, pos+1, off+size)
            pointers[hex(t)] = rows
        b = self.b
        shoff = struct.unpack_from('<Q', b, 40)[0]
        shent, shnum = struct.unpack_from('<HH', b, 58)
        sections = [struct.unpack_from('<IIQQQQIIQQ', b, shoff+i*shent) for i in range(shnum)]
        relocations = []
        for sec in sections:
            if sec[1] != 4:
                continue
            symbols = sections[sec[6]]
            strings = sections[symbols[6]]
            for off in range(sec[4], sec[4]+sec[5], sec[9]):
                destination, info, addend = struct.unpack_from('<QQq', b, off)
                index = info >> 32
                name, _, _, _, value, _ = struct.unpack_from('<IBBHQQ', b, symbols[4]+index*symbols[9])
                if value in limits or addend in limits:
                    p = strings[4]+name
                    relocations.append({'destination': hex(destination), 'type': info & 0xffffffff,
                                        'symbol': b[p:b.index(b'\0', p)].decode(), 'symbol_value': hex(value), 'addend': addend})
        result = {'status': 'pass', 'decoded_lines': inst, 'function_ranges': expected['function_ranges'],
                  'direct_entry_branches': {hex(t): r for t, r in found.items()},
                  'cross_function_interior_branches': {hex(t): r for t, r in inside.items()},
                  'absolute_address_candidates': pointers, 'matching_relocations': relocations,
                  'scope': expected['scope']}
        need(result == expected, 'Global static reference scan differs from frozen result')
        return {'status': 'PASS_STATIC_ONLY', 'decoded_lines': inst,
                'function_ranges_source': 'Frozen historical small table; not newly inferred',
                'dynamic_indirect_exclusion_proven': False}

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--elf', help='Separately available matching unpacked ELF; read-only')
    parser.add_argument('--scan', action='store_true', help='Stream full objdump scan; requires --elf')
    parser.add_argument('--source-root', type=pathlib.Path, help='Optional original evidence workspace for historical file hashes')
    options = parser.parse_args()
    need(not options.scan or options.elf, '--scan requires --elf')
    manifest = obj('FILE_MANIFEST.json')
    expected = {f['path'] for f in manifest['files']} | {'FILE_MANIFEST.json'}
    all_files = {str(p.relative_to(ROOT)) for p in ROOT.rglob('*') if p.is_file()}
    need(all_files == expected, 'Package contains missing or unexpected files')
    need(not any(p.is_symlink() for p in ROOT.rglob('*')), 'Package contains a symlink')
    for entry in manifest['files']:
        raw = audit_hash(ROOT, entry)
        need(len(raw) <= 4*1024*1024, 'Text file exceeds 4 MiB')
        raw.decode('utf-8')
    matrix = obj('SOURCE_CASE_MATRIX.json')
    need(matrix['status'] == 'NOT_RUN' and len(matrix['cases']) == 26, 'Source case status/count changed')
    need(all(c['status'] == 'NOT_RUN' for c in matrix['cases']), 'A source case was mislabeled as run')
    deps, evidence = obj('DEPENDENCIES.json'), obj('EVIDENCE_INDEX.json')
    historical = {d['path']: d for d in deps}
    merged, player = {}, None
    total = 0
    for row in evidence:
        d = historical[row['historical_source']]
        need(row['historical_file_sha256'] == d['sha256'] and row['source_ranges'] == d['source_ranges'], 'Broken evidence provenance')
        ins = parse_asm((ROOT/row['path']).read_text())
        total += audit_ranges(byte_map(ins), row['source_ranges'])
        for a, code, mnemonic in ins:
            if a in merged:
                need(merged[a][0] == code, 'Conflicting overlapping instruction')
            merged[a] = (code, mnemonic)
        if row['path'] == 'asm/4dc0c2.asm':
            player = ins
    need(player is not None, 'Missing complete Player excerpt')
    cfg = local_cfg(player)
    instruction_witnesses = 0
    for group in obj('INSTRUCTION_REFERENCES.json'):
        for item in group['instructions']:
            a = int(item['address'], 16)
            need(a in merged, 'Instruction witness missing from package')
            need(merged[a][0].hex() == item['bytes'] and merged[a][1] == item['instruction'],
                 'Instruction witness mismatch: ' + item['address'])
            specific = {v: (b, m) for v, b, m in parse_asm((ROOT/item['evidence']).read_text())}
            need(a in specific and specific[a] == merged[a], 'Instruction witness file mismatch')
            instruction_witnesses += 1
    references = obj('GLOBAL_CALL_REFERENCES.json')
    covered = 0
    for target, calls in references['direct_entry_branches'].items():
        for call in calls:
            va, code = int(call['site'], 16), bytes.fromhex(call['bytes'])
            need(call['kind'] == 'call' and len(code) == 5 and code[0] == 0xe8, 'Unexpected direct call encoding')
            need(va+5+int.from_bytes(code[1:], 'little', signed=True) == int(target, 16), 'Bad rel32 target')
            if va in merged:
                need(merged[va][0] == code, 'Direct reference differs from packaged bytes')
                covered += 1
    # This audits listed references; absence of additional references needs full ELF.
    for call in obj('CONTRACT.json')['callchain']:
        a, t = int(call['site'], 16), int(call['target'], 16)
        need(a in merged and re.match(r'call\s+'+format(t, 'x')+r'\b', merged[a][1]), 'Missing chain instruction')
    result = {'status': 'PASS_STATIC_ONLY', 'portable_manifest_entries_verified': len(manifest['files']),
              'portable_asm_files': len(evidence), 'portable_machine_bytes_with_overlap': total,
              'player_cfg': cfg, 'listed_direct_calls_covered_by_asm': covered,
              'instruction_witnesses_verified': instruction_witnesses,
              'source_case_count': 26, 'source_case_status': 'NOT_RUN',
              'historical_source_file_hashes': 'NOT_REQUESTED',
              'elf_byte_ranges': 'NOT_RERUN_WITHOUT_ELF',
              'global_reference_scan': 'NOT_RERUN_WITHOUT_ELF_AND_SCAN',
              'gs_executed': False, 'cpu_emulation_used': False, 'sdk_used': False}
    if options.source_root:
        root = options.source_root.resolve()
        for d in deps:
            audit_hash(root, d)
        identity = obj('PROVENANCE.json')['native_gs']['identity_document']
        identity_raw = (root/identity['historical_path']).read_bytes()
        need(digest(identity_raw) == identity['sha256'], 'Source identity document changed')
        fragment = identity['portable_excerpt']
        identity_part = b''.join(identity_raw.splitlines(keepends=True)[fragment['start_line']-1:fragment['end_line_inclusive']])
        need(digest(identity_part) == fragment['fragment_sha256'], 'Source identity fragment hash mismatch')
        need(identity_part in (ROOT/fragment['path']).read_bytes(), 'Source identity excerpt mismatch')
        prior = root / obj('PROVENANCE.json')['original_cadence_directory']
        for d in obj('HISTORICAL_MANIFEST.json')['files']:
            audit_hash(prior, d)
        need(digest((prior/'MANIFEST.json').read_bytes()) == obj('PROVENANCE.json')['historical_manifest_sha256'], 'Original manifest changed')
        for chain in obj('SOURCE_CHAIN_HASHES.json'):
            ins = parse_asm((root/chain['source_file']).read_text())
            audit_ranges(byte_map(ins), [chain])
        for c in obj('COMPARISON_INDEX.json'):
            lines = (root/c['historical_source']).read_bytes().splitlines(keepends=True)
            for fragment in c['fragments']:
                raw = b''.join(lines[fragment['start_line']-1:fragment['end_line_inclusive']])
                need(len(raw) == fragment['size'] and digest(raw) == fragment['sha256'], 'Comparison source fragment mismatch')
                need(raw.decode() in (ROOT/c['path']).read_text(), 'Comparison excerpt differs from source')
        result['historical_source_file_hashes'] = {'dependencies': len(deps), 'original_manifest_files': 15, 'source_chain_ranges': 9, 'status': 'PASS_STATIC_ONLY'}
    if options.elf:
        elf = Elf(options.elf)
        # Independently decode the complete Player function from the supplied ELF.
        raw_player = subprocess.check_output(['objdump', '-d', '-M', 'intel', '--insn-width=16',
            '--start-address=0x4dc0c2', '--stop-address=0x4dcea7', str(elf.path)], text=True)
        actual_player = parse_asm(raw_player)
        canonical = lambda rows: [(a, b, re.sub(r'\s*<[^>]*>', '', m)) for a, b, m in rows]
        need(canonical(actual_player) == canonical(player), 'Player excerpt differs from fresh ELF disassembly')
        need(local_cfg(actual_player) == cfg, 'Fresh ELF Player CFG differs from portable proof')
        n = size = 0
        for d in deps:
            for r in d.get('source_ranges', []):
                need(int(r['end_exclusive'], 16)-int(r['start'], 16) == r['size'], 'Malformed historical range')
                need(digest(elf.read(int(r['start'], 16), r['size'])) == r['source_sha256'], 'Original ELF byte-range mismatch')
                n += 1
                size += r['size']
        result['elf_byte_ranges'] = {'status': 'PASS_STATIC_ONLY', 'sha256': SHA, 'ranges': n, 'bytes_with_overlap': size}
        if options.scan:
            result['global_reference_scan'] = elf.scan(references)
    print(json.dumps(result, indent=2))

if __name__ == '__main__':
    try:
        main()
    except (OSError, ValueError, KeyError, UnicodeError, subprocess.SubprocessError) as error:
        print('STATIC AUDIT FAILED: ' + str(error), file=sys.stderr)
        sys.exit(1)
