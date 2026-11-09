"""Conditional source-column initial-write proof; never an equip/level permission."""
import argparse
import hashlib
import json
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parents[2]
BASE = Path('docs/item-configuration/native-base-scalar-initial-write')
CLOSURE = Path('docs/item-configuration/native-restrictions')


def sha(data):
    return hashlib.sha256(data).hexdigest()


def require(value, label):
    if not value:
        raise ValueError(label)


def machine_bytes(text):
    result = {}
    for line in text.splitlines():
        match = re.match(r'^\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}(?:\s+|$))+)', line)
        if not match:
            continue
        address = int(match[1], 16)
        for offset, byte in enumerate(bytes.fromhex(match[2])):
            at = address + offset
            require(at not in result or result[at] == byte, 'conflicting_disassembly_byte')
            result[at] = byte
    return result


def region(memory, start, end):
    require(start < end and all(at in memory for at in range(start, end)), 'incomplete_disassembly')
    return bytes(memory[at] for at in range(start, end))


def verify_function(memory, pin):
    raw = region(memory, int(pin['start'], 16), int(pin['endExclusive'], 16))
    require(len(raw) == pin['bytes'] and sha(raw) == pin['sha256'], 'function_identity')
    return pin


def initial_write(raw):
    # Observed empty or canonical signed Int32 only, not general native atoi.
    if raw == '':
        parsed, value = None, 0
    else:
        require(re.fullmatch(r'0|-?[1-9][0-9]*', raw) is not None, 'unsupported_numeric_spelling')
        parsed = value = int(raw)
        require(-(2**31) <= value < 2**31, 'unsupported_numeric_range')
    return {'raw': raw, 'parsedInt32': parsed, 'getterInt32': value, 'initialUnsigned16Bits': value & 0xffff}


def verify(root):
    pins = json.loads((root / BASE / 'BASE_SCALAR_INITIAL_WRITE_PINS.json').read_bytes())
    closure = json.loads((root / CLOSURE / 'CLOSURE_PINS.json').read_bytes())
    require(pins['derivedElfSha256'] == closure['derivedElfSha256'], 'same_original_binary')
    loader = machine_bytes((root / BASE / 'producer-disassembly.txt').read_text())
    constructor = machine_bytes((root / BASE / 'constructor-disassembly.txt').read_text())
    helpers = machine_bytes((root / CLOSURE / 'closure-disassembly.txt').read_text())
    functions = []
    for start, memory in [('0x78a288', loader), ('0x77aea6', constructor)]:
        functions.append(verify_function(memory, next(p for p in pins['functions'] if p['start'] == start)))
    for start in ['0x792988', '0x792a30', '0x78c5c2', '0xf5afd8', '0xf5b6f0']:
        functions.append(verify_function(helpers, next(p for p in closure['functions'] if p['start'] == start)))
    # Exact operands, not merely nearby symbol names or matching source headers.
    instructions = [(loader, 0x78b852, '4883c250', 'integer getter vtable slot +0x50'),
                    (loader, 0x78b866, '4881c2d0000000', 'template destination +0xd0'),
                    (loader, 0x78b870, 'b900000000', 'caller default zero'),
                    (loader, 0x78b875, 'ba0f000000', 'one-based column 15'),
                    (loader, 0x78b87d, 'ffd3', 'getter invocation'),
                    (constructor, 0x77b66d, '8b4590', 'read template local -0x70'),
                    (constructor, 0x77b679, '6689908c000000', 'store low16 bits to item +0x8c')]
    windows = []
    for memory, address, expected, meaning in instructions:
        raw = bytes.fromhex(expected)
        require(region(memory, address, address + len(raw)) == raw, 'instruction_operand_identity')
        windows.append({'address': hex(address), 'bytes': expected, 'meaning': meaning})
    # Reconcile the already recovered complete loader writer inventory for D0..D3.
    writer_audit = pins['loaderStaticWriterAudit']
    later_getters = [w for w in writer_audit['getterOutputWrites'] if int(w['callVa'], 16) > 0x78b87d and w['destinationRelativeToTemplate'] < 0xd4 and w['destinationRelativeToTemplate'] + w['maximumWriteBytes'] > 0xd0]
    later_direct = [w for w in writer_audit['directTemplateWrites'] if int(w['instructionVa'], 16) > 0x78b87d and w['templateOffset'] < 0xd4 and w['templateOffset'] + w['widthBytes'] > 0xd0]
    require(not later_getters and not later_direct, 'later_loader_d0_overwrite')
    resource = root / 'server-business/Online/CombatTestItems/Resources'
    catalog = json.loads((resource / 'catalog.json').read_bytes())
    domains = {'weapon': set(range(15)), 'cloth': {100, 109}, 'cap': {103, 108}, 'shoe': {101, 110}, 'ring': {102}}
    tables, blanks = [], []
    for family, details in domains.items():
        source = 'original/settings/item/' + family + '.txt'
        origin = next(x for x in catalog['files'] if x['path'] == source)
        raw = (resource / source).read_bytes()
        require(len(raw) == origin['bytes'] and sha(raw) == origin['sha256'], 'original_table_identity')
        require(hashlib.sha1(f'blob {len(raw)}\0'.encode() + raw).hexdigest() == origin['gitBlob'], 'original_git_blob')
        lines = raw.split(b'\n')
        require(lines[-1] == b'', 'source_final_newline')
        headers = lines[0].removesuffix(b'\r').decode('gb18030').split('\t')
        require(headers[14] == '要求等级', 'column15_header')
        projections, empty = [], 0
        for number, line in enumerate(lines[1:-1], 2):
            line = line.removesuffix(b'\r')
            cells = line.decode('gb18030', errors='strict').split('\t')
            if len(cells) != 30 or cells[1] != '0':
                continue
            require(cells[2].isdigit() and int(cells[2]) in details, 'untraced_detail_domain')
            value = initial_write(cells[14])
            entry = {'line': number, 'key': '/'.join(cells[1:4]), 'rawRowSha256': sha(line), **value}
            projections.append(entry)
            if cells[14] == '':
                empty += 1
                blanks.append({'family': family, 'name': cells[0], **entry})
        encoded = json.dumps(projections, ensure_ascii=False, separators=(',', ':')).encode()
        tables.append({'family': family, 'sourceUrl': origin['sourceUrl'], 'sourceSha256': origin['sha256'],
                       'rows': len(projections), 'emptyLevelRows': empty, 'allProjectionSha256': sha(encoded)})
    return {'schema': 'equipment-column15-conditional-initial-write-v1', 'originalExecuted': False,
            'runtimeAdmissionChanged': False, 'derivedElfSha256': pins['derivedElfSha256'],
            'verifiedFunctions': functions, 'instructionWindows': windows,
            'loaderD0LaterWritesInExistingCompleteInventory': {'getterWrites': later_getters, 'directWrites': later_direct},
            'precondition': 'Authenticated source declaration is selected and follows the already traced genre0 family branch; no duplicate winner is inferred.',
            'result': 'Column15 getter default or canonical Int32 reaches template+D0 and conditional item+8C low16 initial bits.',
            'blocker': 'Later family-helper preservation and native actor-level/CanEquip consumption are unproven; do not substitute zero for missing RequiredLevel in current runtime readers.',
            'tables': tables, 'emptyLevelRows': len(blanks), 'blankLevelEvidence': blanks}


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('root', type=Path, nargs='?', default=ROOT)
    args = parser.parse_args()
    print(json.dumps(verify(args.root.resolve()), ensure_ascii=False, indent=2))
