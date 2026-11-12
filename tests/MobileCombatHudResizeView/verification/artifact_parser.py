"""Read-only PE/portable-PDB verifier. See API.md. Never loads managed code.

verify_project(spec, output_root) returns JSON-safe evidence, including failures.
No CLI, subprocesses, imports of assembly loaders, or filesystem writes.
"""
import hashlib
import json
import os
from pathlib import Path
import re
import struct
import uuid
import zlib

SCHEMA = 'client-static-artifact-verification-v1'
SHA256_GUID = '8829d00f-11b8-4213-878b-770e8597ac16'
EMBEDDED_SOURCE_GUID = '0e8a571b-6926-466e-b4ad-8ab04611f5fe'
MAX_FILE_BYTES = 64 * 1024 * 1024
MAX_SOURCE_BYTES = 8 * 1024 * 1024
MODEL = ('rebuild-client-compile-static-20261111/COMPILER-MODEL.json',
         17918, '8b14fa52d1a76796b66472e4be296b2dc19055c338ae1299be052cab0f5c41bb')
REFERENCES = ('rebuild-client-compile-static-20261111/INPUT-AND-TOOL-REFERENCES.json',
              11472, '7808fe978e78e2faf61bd2d20612e1dd9b6e832f5ecd9fd6aaa5cfbf30467791')


class VerificationError(ValueError):
    pass


def require(condition, message):
    if not condition:
        raise VerificationError(message)


def digest(data):
    return hashlib.sha256(data).hexdigest()


def take(data, offset, size):
    require(isinstance(offset, int) and isinstance(size, int) and
            offset >= 0 and size >= 0 and offset + size <= len(data),
            'Truncated/out-of-range binary region: %s + %s of %s' %
            (offset, size, len(data)))
    return data[offset:offset + size]


def number(data, offset, size):
    return int.from_bytes(take(data, offset, size), 'little')


def compressed(data, offset):
    first = number(data, offset, 1)
    if first < 0x80:
        return first, offset + 1
    if first < 0xc0:
        return ((first & 0x3f) << 8) | number(data, offset + 1, 1), offset + 2
    require(first < 0xe0, 'Invalid ECMA-335 compressed integer')
    tail = take(data, offset + 1, 3)
    return ((first & 0x1f) << 24) | int.from_bytes(tail, 'big'), offset + 4


def read_file(path, max_bytes=MAX_FILE_BYTES):
    path = Path(path)
    require(path.is_absolute(), 'File paths must be absolute: ' + str(path))
    for parent in (path, *path.parents):
        require(not parent.is_symlink(), 'Symlink is not accepted: ' + str(parent))
    require(path.is_file(), 'Missing regular file: ' + str(path))
    size = path.stat().st_size
    require(size <= max_bytes, 'File exceeds verification read cap: ' + str(path))
    with path.open('rb') as stream:
        data = stream.read(max_bytes + 1)
    require(len(data) == size and len(data) <= max_bytes,
            'File changed size or exceeded cap while reading: ' + str(path))
    return data


def pin_file(pin, max_bytes=MAX_FILE_BYTES):
    require(isinstance(pin, dict), 'File pin must be an object')
    require(re.fullmatch('[0-9a-f]{64}', pin.get('sha256', '')) is not None,
            'File pin needs lowercase SHA256')
    require(type(pin.get('bytes')) is int and pin['bytes'] >= 0,
            'File pin needs nonnegative integer bytes')
    path = Path(pin['path'])
    data = read_file(path, max_bytes)
    observed = {'path': str(path), 'bytes': len(data), 'sha256': digest(data)}
    require(observed['bytes'] == pin['bytes'] and observed['sha256'] == pin['sha256'],
            'Pinned file mismatch: ' + str(path))
    return data, observed


def streams(data):
    require(take(data, 0, 4) == b'BSJB', 'Not a CLI metadata root')
    version_length = number(data, 12, 4)
    position = (16 + version_length + 3) & ~3
    count = number(data, position + 2, 2)
    position += 4
    result = {}
    regions = []
    require(count <= 64, 'Excessive metadata stream count')
    for _ in range(count):
        offset = number(data, position, 4)
        length = number(data, position + 4, 4)
        position += 8
        end = data.find(b'\0', position, min(len(data), position + 32))
        require(end >= position, 'Invalid metadata stream name')
        name = data[position:end].decode('ascii')
        position = (end + 4) & ~3
        require(name not in result, 'Duplicate metadata stream: ' + name)
        result[name] = take(data, offset, length)
        if length:
            regions.append((offset, offset + length, name))
    last = position
    for start, end, name in sorted(regions):
        require(start >= last, 'Overlapping metadata stream/header: ' + name)
        last = end
    return result


# ECMA-335 tables 0..44 and Portable PDB tables 48..55.
CODES = {
    'TypeDefOrRef': (2, [2, 1, 27]), 'ResolutionScope': (2, [0, 26, 35, 1]),
    'HasConstant': (2, [4, 8, 23]),
    'HasCustomAttribute': (5, [6, 4, 1, 2, 8, 9, 10, 0, 14, 23, 20, 17,
                              26, 27, 32, 35, 38, 39, 40, 42, 44, 43]),
    'HasFieldMarshal': (1, [4, 8]), 'HasDeclSecurity': (2, [2, 6, 32]),
    'MemberRefParent': (3, [2, 1, 26, 6, 27]), 'HasSemantics': (1, [20, 23]),
    'MethodDefOrRef': (1, [6, 10]), 'MemberForwarded': (1, [4, 6]),
    'Implementation': (2, [38, 35, 39]), 'CustomAttributeType': (3, [6, 10]),
    'TypeOrMethodDef': (1, [2, 6]),
    'HasCustomDebugInformation': (5, [6, 4, 1, 2, 8, 9, 10, 0, 14, 23, 20,
                                        17, 26, 27, 32, 35, 38, 39, 40, 42,
                                        44, 43, 48, 50, 51, 52, 53]),
}
FORMATS = {
    0: [2, 's', 'g', 'g', 'g'], 1: ['ResolutionScope', 's', 's'],
    2: [4, 's', 's', 'TypeDefOrRef', 't4', 't6'], 3: ['t4'],
    4: [2, 's', 'b'], 5: ['t6'], 6: [4, 2, 2, 's', 'b', 't8'],
    7: ['t8'], 8: [2, 2, 's'], 9: ['t2', 'TypeDefOrRef'],
    10: ['MemberRefParent', 's', 'b'], 11: [2, 'HasConstant', 'b'],
    12: ['HasCustomAttribute', 'CustomAttributeType', 'b'],
    13: ['HasFieldMarshal', 'b'], 14: [2, 'HasDeclSecurity', 'b'],
    15: [2, 4, 't2'], 16: [4, 't4'], 17: ['b'], 18: ['t2', 't20'],
    19: ['t20'], 20: [2, 's', 'TypeDefOrRef'], 21: ['t2', 't23'],
    22: ['t23'], 23: [2, 's', 'b'], 24: [2, 't6', 'HasSemantics'],
    25: ['t2', 'MethodDefOrRef', 'MethodDefOrRef'], 26: ['s'], 27: ['b'],
    28: [2, 'MemberForwarded', 's', 't26'], 29: [4, 't4'],
    30: [4, 4], 31: [4], 32: [4, 2, 2, 2, 2, 4, 'b', 's', 's'],
    33: [4], 34: [4, 4, 4], 35: [2, 2, 2, 2, 4, 'b', 's', 's', 'b'],
    36: [4, 't35'], 37: [4, 4, 4, 't35'], 38: [4, 's', 'b'],
    39: [4, 4, 's', 's', 'Implementation'], 40: [4, 4, 's', 'Implementation'],
    41: ['t2', 't2'], 42: [2, 2, 'TypeOrMethodDef', 's'],
    43: ['MethodDefOrRef', 'b'], 44: ['t42', 'TypeDefOrRef'],
    48: ['b', 'g', 'b', 'g'], 49: ['t48', 'b'],
    50: ['t6', 't53', 't51', 't52', 4, 4], 51: [2, 2, 's'],
    52: ['s', 'b'], 53: ['t53', 'b'], 54: ['t6', 't6'],
    55: ['HasCustomDebugInformation', 'g', 'b'],
}


class Metadata:
    def __init__(self, data, portable=False):
        self.streams = streams(data)
        require('#~' in self.streams and '#-' not in self.streams,
                'Only optimized metadata tables are supported')
        self.data = self.streams['#~']
        require(len(self.data) >= 24, 'Truncated table header')
        heaps = self.data[6]
        self.widths = {'s': 4 if heaps & 1 else 2, 'g': 4 if heaps & 2 else 2,
                       'b': 4 if heaps & 4 else 2}
        valid = number(self.data, 8, 8)
        self.counts = {}
        position = 24
        for table in range(64):
            if valid & (1 << table):
                require(table in FORMATS and ((48 <= table <= 55) if portable else table <= 44),
                        'Unsupported metadata table: ' + str(table))
                self.counts[table] = number(self.data, position, 4)
                position += 4
        self.index_counts = dict(self.counts)
        self.external_counts = {}
        if portable:
            info = self.streams.get('#Pdb', b'')
            mask = number(info, 24, 8)
            at = 32
            for table in range(64):
                if mask & (1 << table):
                    require(table <= 44, 'Invalid portable PDB external table')
                    self.external_counts[table] = number(info, at, 4)
                    at += 4
            require(at == len(info), 'Unexpected bytes in #Pdb stream')
            self.index_counts.update(self.external_counts)
        self.offsets = {}
        self.row_sizes = {}
        for table, count in sorted(self.counts.items()):
            size = sum(self.width(field) for field in FORMATS[table])
            self.offsets[table] = position
            self.row_sizes[table] = size
            take(self.data, position, size * count)
            position += size * count
        require(len(self.data) - position <= 4 and not any(self.data[position:]),
                'Unexpected metadata table payload/trailing bytes')

    def width(self, field):
        if isinstance(field, int):
            return field
        if field in self.widths:
            return self.widths[field]
        if field.startswith('t') and field[1:].isdigit():
            return 4 if self.index_counts.get(int(field[1:]), 0) >= 65536 else 2
        bits, targets = CODES[field]
        return 4 if max(self.index_counts.get(t, 0) for t in targets) >= (1 << (16 - bits)) else 2

    def rows(self, table):
        for rid in range(1, self.counts.get(table, 0) + 1):
            position = self.offsets[table] + (rid - 1) * self.row_sizes[table]
            row = []
            for field in FORMATS[table]:
                width = self.width(field)
                row.append(number(self.data, position, width))
                position += width
            yield rid, row

    def string(self, index):
        heap = self.streams.get('#Strings', b'\0')
        require(0 <= index < len(heap), 'String heap index out of range')
        end = heap.find(b'\0', index)
        require(end >= index, 'Unterminated metadata string')
        return heap[index:end].decode('utf-8')

    def blob(self, index):
        heap = self.streams.get('#Blob', b'\0')
        size, start = compressed(heap, index)
        return take(heap, start, size)

    def guid(self, index):
        if index == 0:
            return None
        return str(uuid.UUID(bytes_le=take(self.streams.get('#GUID', b''), (index - 1) * 16, 16)))


def parse_pe(data, expected_resource_content=None, metadata_callback=None):
    require(take(data, 0, 2) == b'MZ', 'Missing DOS signature')
    pe = number(data, 60, 4)
    require(take(data, pe, 4) == b'PE\0\0', 'Missing PE signature')
    section_count = number(data, pe + 6, 2)
    require(0 < section_count <= 96, 'Invalid PE section count')
    optional = pe + 24
    magic = number(data, optional, 2)
    require(magic in (0x10b, 0x20b), 'Unsupported PE optional header')
    directory = optional + (112 if magic == 0x20b else 96)
    optional_size = number(data, pe + 20, 2)
    require(optional + optional_size >= directory + 15 * 8, 'Missing CLI data directory')
    require(number(data, directory - 4, 4) >= 15, 'PE lacks CLI data directory')
    section_base = optional + optional_size
    sections = []
    for index in range(section_count):
        at = section_base + 40 * index
        take(data, at, 40)
        virtual_size = number(data, at + 8, 4)
        va = number(data, at + 12, 4)
        raw_size = number(data, at + 16, 4)
        raw_pointer = number(data, at + 20, 4)
        take(data, raw_pointer, raw_size)
        sections.append((va, virtual_size, raw_size, raw_pointer))

    def raw(rva, size):
        matches = [(rp + rva - va) for va, vs, rs, rp in sections
                   if va <= rva and rva + size <= va + rs and rva < va + max(vs, rs)]
        require(len(matches) == 1, 'RVA is not uniquely backed by PE bytes: ' + hex(rva))
        take(data, matches[0], size)
        return matches[0]

    cli_size = number(data, directory + 14 * 8 + 4, 4)
    require(cli_size >= 72, 'CLI header too short')
    cli = raw(number(data, directory + 14 * 8, 4), cli_size)
    metadata_size = number(data, cli + 12, 4)
    metadata_at = raw(number(data, cli + 8, 4), metadata_size)
    md = Metadata(take(data, metadata_at, metadata_size))
    require(md.counts.get(0) == 1 and md.counts.get(32) == 1,
            'Expected exactly one Module and Assembly row')
    if metadata_callback is not None: metadata_callback(md)
    module = next(md.rows(0))[1]
    assembly = next(md.rows(32))[1]
    mvid = md.guid(module[2])
    require(mvid is not None and mvid != str(uuid.UUID(int=0)), 'Missing/zero MVID')
    type_rows = dict(md.rows(2))
    nested = {}
    for _, row in md.rows(41):
        child, parent = row
        require(child in type_rows and parent in type_rows and child not in nested,
                'Invalid/duplicate NestedClass row')
        nested[child] = parent

    def type_name(rid, seen=()):
        require(rid not in seen, 'Cyclic NestedClass metadata')
        row = type_rows[rid]
        name = md.string(row[1])
        if rid in nested:
            return type_name(nested[rid], seen + (rid,)) + '+' + name
        namespace = md.string(row[2])
        return namespace + '.' + name if namespace else name

    defined_types = []
    for rid, row in type_rows.items():
        name = type_name(rid)
        if name == '<Module>':
            continue
        defined_types.append({'rid': rid, 'name': name, 'flags': row[0]})
    resources = []
    resource_rva = number(data, cli + 24, 4)
    resource_size = number(data, cli + 28, 4)
    resource_data = take(data, raw(resource_rva, resource_size), resource_size) if resource_size else b''
    resource_names = set()
    for rid, row in md.rows(40):
        offset, flags, name_index, implementation = row
        name = md.string(name_index)
        require(name not in resource_names, 'Duplicate ManifestResource: ' + name)
        resource_names.add(name)
        require(implementation == 0, 'External ManifestResource is not accepted: ' + name)
        size = number(resource_data, offset, 4)
        payload = take(resource_data, offset + 4, size)
        if expected_resource_content is not None:
            require(name in expected_resource_content and payload == expected_resource_content[name],
                    'ManifestResource raw content differs from pinned source bytes: ' + name)
        resources.append({'rid': rid, 'logical_name': name, 'flags': flags,
                          'bytes': len(payload), 'sha256': digest(payload),
                          'embedded': True, 'content_bytes_read': True,
                          'raw_content_compared_to_pinned_file': expected_resource_content is not None})
    codeviews = []
    debug_rva = number(data, directory + 6 * 8, 4)
    debug_size = number(data, directory + 6 * 8 + 4, 4)
    if debug_size:
        require(debug_size % 28 == 0, 'Invalid PE debug directory size')
        debug_at = raw(debug_rva, debug_size)
        for at in range(debug_at, debug_at + debug_size, 28):
            kind = number(data, at + 12, 4)
            if kind != 2:
                continue
            size = number(data, at + 16, 4)
            rva = number(data, at + 20, 4)
            pointer = number(data, at + 24, 4)
            require(rva == 0 or raw(rva, size) == pointer, 'CodeView address/pointer mismatch')
            cv = take(data, pointer, size)
            require(take(cv, 0, 4) == b'RSDS', 'Unsupported CodeView payload')
            path_bytes = cv[24:]
            require(path_bytes.endswith(b'\0') and b'\0' not in path_bytes[:-1],
                    'Invalid CodeView PDB filename')
            codeviews.append({'guid': str(uuid.UUID(bytes_le=take(cv, 4, 16))),
                              'age': number(cv, 20, 4), 'stamp': number(data, at + 4, 4),
                              'pdb_path': path_bytes[:-1].decode('utf-8'),
                              'major_version': number(data, at + 8, 2),
                              'minor_version': number(data, at + 10, 2)})
    refs = []
    for _, row in md.rows(35):
        refs.append({'name': md.string(row[6]), 'version': '.'.join(map(str, row[:4])),
                     'culture': md.string(row[7]), 'flags': row[4],
                     'public_key_or_token': md.blob(row[5]).hex()})
    return {'assembly_name': md.string(assembly[7]),
            'assembly_version': '.'.join(map(str, assembly[1:5])),
            'assembly_culture': md.string(assembly[8]), 'assembly_flags': assembly[5],
            'assembly_public_key': md.blob(assembly[6]).hex(),
            'assembly_hash_algorithm': assembly[0],
            'module_name': md.string(module[1]), 'mvid': mvid,
            'dll_characteristic': bool(number(data, pe + 22, 2) & 0x2000),
            'cli_flags': number(data, cli + 16, 4),
            'entry_point_token_or_rva': number(data, cli + 20, 4),
            'defined_type_count': len(defined_types), 'defined_types': defined_types,
            'method_definition_count': md.counts.get(6, 0),
            'field_definition_count': md.counts.get(4, 0),
            'assembly_references': refs, 'manifest_resource_count': len(resources),
            'manifest_resources': resources, 'codeview': codeviews,
            'metadata_table_rows': {str(k): v for k, v in md.counts.items()}}


def inspect_pe_file(path):
    """Return a JSON-safe static PE report; errors never trigger execution."""
    report = {'ok': False, 'errors': [], 'managed_assembly_loaded': False}
    try:
        data = read_file(path)
        report.update(parse_pe(data), path=str(path), bytes=len(data), sha256=digest(data))
        report['ok'] = True
    except Exception as error:
        report['errors'].append({'stage': 'parse_pe', 'type': type(error).__name__, 'message': str(error)})
    return report


def verify_reference(path, assembly_name, implementation_identity=None):
    """Check a reference PE. MVID/type counts need not equal implementation PE."""
    report = inspect_pe_file(path)
    if not report['ok']:
        return report
    try:
        require(report['assembly_name'] == assembly_name, 'Reference Assembly name mismatch')
        require(report['dll_characteristic'] and report['entry_point_token_or_rva'] == 0,
                'Reference PE is not an entry-point-free library')
        require(report['manifest_resource_count'] == 0, 'Reference PE unexpectedly contains resources')
        identity_fields = ['assembly_name', 'assembly_version', 'assembly_culture',
                           'assembly_flags', 'assembly_public_key']
        if implementation_identity is not None:
            require(all(report[key] == implementation_identity[key] for key in identity_fields),
                    'Reference/implementation Assembly identity mismatch')
        report['reference_checks'] = {
            'expected_name_match': True, 'library': True, 'no_manifest_resources': True,
            'implementation_identity_compared': implementation_identity is not None,
            'identity_fields': identity_fields if implementation_identity is not None else [],
            'mvid_rule': 'Reported independently; reference and implementation MVID may differ.',
            'limit': 'Static identity checks do not independently prove complete public API equivalence.'}
    except Exception as error:
        report['ok'] = False
        report['errors'].append({'stage': 'reference_identity', 'type': type(error).__name__, 'message': str(error)})
    return report


def parse_pdb(data):
    md = Metadata(data, portable=True)
    info = md.streams['#Pdb']
    docs = []
    names = set()
    for rid, row in md.rows(48):
        encoded = md.blob(row[0])
        require(len(encoded) > 0 and encoded[0] < 128, 'Invalid PDB document name')
        separator = chr(encoded[0])
        offset = 1
        parts = []
        while offset < len(encoded):
            part, offset = compressed(encoded, offset)
            parts.append(md.blob(part).decode('utf-8'))
        name = separator.join(parts)
        require(name and name not in names and '\0' not in name, 'Empty/duplicate PDB document name')
        names.add(name)
        algorithm = md.guid(row[1])
        checksum = md.blob(row[2])
        require(algorithm == SHA256_GUID and len(checksum) == 32,
                'PDB document is not SHA256: ' + name)
        docs.append({'rid': rid, 'name': name, 'checksum_algorithm': 'SHA256',
                     'checksum_algorithm_guid': algorithm, 'sha256': checksum.hex(),
                     'language_guid': md.guid(row[3])})
    by_rid = {item['rid']: item for item in docs}
    embedded = []
    embedded_ids = set()
    for _, row in md.rows(55):
        parent, kind, value = row
        if md.guid(kind) != EMBEDDED_SOURCE_GUID:
            continue
        rid = parent >> 5
        require(parent & 31 == 22 and rid in by_rid and rid not in embedded_ids,
                'Invalid/duplicate EmbeddedSource parent')
        embedded_ids.add(rid)
        payload = md.blob(value)
        length = struct.unpack('<i', take(payload, 0, 4))[0]
        require(0 <= length <= MAX_SOURCE_BYTES, 'Embedded source size exceeds cap')
        if length == 0:
            source = payload[4:]
            require(len(source) <= MAX_SOURCE_BYTES, 'Embedded source exceeds cap')
        else:
            decoder = zlib.decompressobj(-15)
            source = decoder.decompress(payload[4:], length + 1)
            require(decoder.eof and not decoder.unused_data and not decoder.unconsumed_tail
                    and len(source) == length, 'Invalid EmbeddedSource compression')
        require(digest(source) == by_rid[rid]['sha256'],
                'EmbeddedSource checksum differs from Document: ' + by_rid[rid]['name'])
        embedded.append({'document_rid': rid, 'name': by_rid[rid]['name'],
                         'bytes': len(source), 'sha256': digest(source)})
    return {'guid': str(uuid.UUID(bytes_le=take(info, 0, 16))),
            'stamp': number(info, 16, 4), 'id_hex': take(info, 0, 20).hex(),
            'entry_point_token': number(info, 20, 4),
            'document_count': len(docs), 'documents': docs,
            'embedded_sources': embedded,
            'external_table_rows': {str(k): v for k, v in md.external_counts.items()}}


def normalized_path(value):
    require(isinstance(value, str) and value and '\0' not in value, 'Invalid path string')
    value = value.replace('\\', '/')
    require('..' not in value.split('/'), 'Parent traversal is not accepted: ' + value)
    return '/'.join(part for part in value.split('/') if part not in ('', '.'))


def match_documents(documents, files):
    """Match exact paths first, then unique trailing components/name AND hash."""
    matched = set()
    results = []
    normalized = [(normalized_path(item['path']), item) for item in files]
    for document in documents:
        name = normalized_path(document['name'])
        exact = [item for path, item in normalized if path == name]
        if exact:
            require(len(exact) == 1 and exact[0]['sha256'] == document['sha256'],
                    'Exact document path has duplicate identity/checksum mismatch: ' + document['name'])
            candidates = exact
            method = 'exact_normalized_path_and_sha256'
            suffix = name
        else:
            docparts = name.split('/')
            scored = []
            for path, item in normalized:
                if item['sha256'] != document['sha256']:
                    continue
                parts = path.split('/')
                score = 0
                for left, right in zip(reversed(docparts), reversed(parts)):
                    if left != right:
                        break
                    score += 1
                if score:
                    scored.append((score, item))
            require(scored, 'PDB document has no actual source name/suffix + SHA256 match: ' + document['name'])
            best = max(score for score, item in scored)
            candidates = [item for score, item in scored if score == best]
            require(len(candidates) == 1,
                    'Ambiguous PDB source suffix/name + SHA256 match: ' + document['name'])
            method = 'unique_longest_suffix_and_sha256' if best > 1 else 'unique_basename_and_sha256'
            suffix = '/'.join(docparts[-best:])
        item = candidates[0]
        matched.add(item['path'])
        results.append(dict(document, matched_path=item['path'], source_kind=item['kind'],
                            matching_method=method, matched_suffix=suffix,
                            actual_bytes=item['bytes'], actual_sha256=item['sha256']))
    return results, sorted(item['path'] for item in files if item['path'] not in matched)


def generated_files(directory):
    directory = Path(directory)
    require(directory.is_absolute(), 'Generated directory must be absolute')
    require(not directory.is_symlink(), 'Generated directory is a symlink')
    files = []
    if not directory.exists():
        return files
    require(directory.is_dir(), 'Generated path is not a directory')
    for parent, dirs, names in os.walk(directory, followlinks=False):
        for name in dirs:
            require(not (Path(parent) / name).is_symlink(), 'Generated directory contains symlink')
        for name in sorted(names):
            path = Path(parent) / name
            data = read_file(path, MAX_SOURCE_BYTES)
            files.append({'path': str(path), 'relative_path': path.relative_to(directory).as_posix(),
                          'bytes': len(data), 'sha256': digest(data), 'kind': 'generator_output'})
    return sorted(files, key=lambda item: item['path'])


def validate_argv(argv, files, resources, pe_path, pdb_path, generated_dir, reference_path):
    require(isinstance(argv, list) and argv and all(isinstance(t, str) for t in argv),
            'argv_evidence must contain a nonempty JSON string array')
    require(not any(t.startswith('@') for t in argv), 'Response-file argv is not accepted; retain expanded actual argv')
    require(not any('\0' in t for t in argv), 'NUL in argv')
    paths = [item['path'] for item in files]
    actual = [t for t in argv if t.lower().endswith('.cs') and not re.match(r'^[-/][a-zA-Z]+:', t)]
    require(len(actual) == len(set(actual)) and sorted(actual) == sorted(paths),
            'Expanded argv C# sources differ from frozen + support source pins')
    options = {}
    for token in argv:
        match = re.match(r'^[-/]([a-zA-Z]+):(.*)$', token)
        if match:
            options.setdefault(match[1].lower(), []).append(match[2])
    require([v.lower() for v in options.get('checksumalgorithm', [])] == ['sha256'],
            'Expected exactly one /checksumalgorithm:SHA256')
    require([v.lower() for v in options.get('target', [])] == ['library'],
            'Expected exactly one /target:library')
    require([v.lower() for v in options.get('debug', [])] == ['portable'],
            'Expected exactly one /debug:portable')
    for option, expected in [('out', str(pe_path)), ('pdb', str(pdb_path)),
                             ('generatedfilesout', str(generated_dir)), ('refout', str(reference_path))]:
        require(options.get(option) == [expected], 'argv /' + option + ' does not match actual artifact location')
    actual_resources = []
    for value in options.get('resource', []) + options.get('res', []):
        parts = value.split(',')
        require(len(parts) in (2, 3) and (len(parts) == 2 or parts[2].lower() == 'public'),
                'Resources must have explicit logical names and public visibility')
        actual_resources.append((parts[0], parts[1]))
    expected_resources = [(item['path'], item['logical_name']) for item in resources]
    require(sorted(actual_resources) == sorted(expected_resources), 'argv resources do not match exact resource pins')
    require(not any(k in options for k in ('linkresource', 'linkres')), 'Linked resources not permitted')
    return {'source_argument_count': len(actual), 'source_arguments_match_pins': True,
            'resource_argument_count': len(actual_resources), 'resource_arguments_match_pins': True,
            'checksum_algorithm': 'SHA256', 'output_options_match': True,
            'evidence_limit': 'Pinned parent-supplied argv record; this parser does not observe process execution.'}


def verify_project(spec, output_root):
    """Return evidence without writing files or raising ordinary parse failures."""
    report = {'schema': SCHEMA, 'ok': False, 'errors': [],
              'scope': 'Static file identity only; no managed load, execution, gameplay, or full build acceptance.',
              'pdb_coverage_rule': 'Every actual Document must match actual pinned/source-generator bytes. '
                                   'No Document is required for every input; argv and input pins establish the supplied source set.'}
    def stage(label, action):
        try:
            value = action()
            report[label] = value
            return value
        except Exception as error:
            report['errors'].append({'stage': label, 'type': type(error).__name__, 'message': str(error)})
            return None
    try:
        require(isinstance(spec, dict), 'spec must be an object')
        name = spec['assembly_name']
        require(isinstance(name, str) and re.fullmatch('[A-Za-z0-9_.]+', name), 'Invalid assembly_name')
        report['assembly_name_expected'] = name
        root = Path(output_root)
        require(root.is_absolute(), 'output_root must be absolute')
        def output_path(key, default):
            path = Path(spec.get(key, default))
            if not path.is_absolute():
                path = root / path
            require(path == path.resolve() and path.is_relative_to(root.resolve()),
                    'Artifact must be canonical and contained in output_root: ' + str(path))
            return path
        pe_path = output_path('pe', 'output/%s/%s.dll' % (name, name))
        pdb_path = output_path('pdb', 'output/%s/%s.pdb' % (name, name))
        gen_dir = output_path('generated_dir', 'generated/' + name)
        reference_path = output_path('reference_pe', 'ref/' + name + '.dll')
        workspace = Path(__file__).resolve().parents[2]
        model_pins = []
        for relative, size, sha in (MODEL, REFERENCES):
            data, observed = pin_file({'path': str(workspace / relative), 'bytes': size, 'sha256': sha})
            model_pins.append(observed)
            if relative == MODEL[0]:
                model = json.loads(data)
        report['model_pins'] = model_pins
        projects = [p for p in model['projects'] if p['assembly_name'] == name]
        require(len(projects) == 1, 'Assembly is not one of the four frozen production projects')
        project = projects[0]
        sources = spec['sources']
        support = spec['support_sources']
        resources = spec['resources']
        require(isinstance(sources, list) and len(sources) == project['map_quest_compile_count'],
                'Frozen production source count differs from model')
        require(isinstance(support, list) and len(support) == len(project['compiler_generated_support']),
                'support_sources must contain the three reconstructed support input pins')
        require(isinstance(resources, list), 'resources must be a list')
        require(len(resources) == project['embedded_resource_count'], 'Resource count differs from model')
        expected_resources = {r['logical_name']: (r['sha256'], r['bytes']) for r in model['resources']
                              if r['project'] == project['project']}
        given_resources = {r['logical_name']: (r['sha256'], r['bytes']) for r in resources}
        require(len(given_resources) == len(resources) and given_resources == expected_resources,
                'Resource names/content pins differ from exact production model')
        report['model_counts'] = {'production_sources': len(sources), 'support_sources': len(support),
                                  'resources': len(resources)}
    except Exception as error:
        report['errors'].append({'stage': 'spec_and_model', 'type': type(error).__name__, 'message': str(error)})
        return report

    def inputs():
        result = []
        seen = set()
        for kind, items in [('frozen_source', sources), ('support_source', support)]:
            for pin in items:
                _, item = pin_file(pin, MAX_SOURCE_BYTES)
                require(item['path'].lower().endswith('.cs'), 'Source input is not a .cs file')
                require(item['path'] not in seen, 'Duplicate pinned source: ' + item['path'])
                seen.add(item['path'])
                result.append(dict(item, kind=kind))
        for pin in resources:
            pin_file(pin)
        return result
    files = stage('input_sources', inputs)
    stage('input_manifest', lambda: pin_file(spec['input_manifest'])[1])
    def argv_check():
        raw_argv, pin = pin_file(spec['argv_evidence'])
        require(files is not None, 'Source pin validation failed')
        return dict(validate_argv(json.loads(raw_argv), files, resources, pe_path, pdb_path, gen_dir, reference_path), file=pin)
    stage('compiler_argv', argv_check)
    generated = stage('generated_files', lambda: generated_files(gen_dir))
    def diagnostics():
        evidence = spec['generator_diagnostics']
        # Round-trip enforces JSON safety, finite numbers and detaches caller objects.
        supplied = json.loads(json.dumps(evidence, allow_nan=False))
        verified_pins = []
        def visit(value):
            if isinstance(value, dict):
                if {'path', 'sha256', 'bytes'} <= value.keys():
                    verified_pins.append(pin_file(value)[1])
                for item in value.values():
                    visit(item)
            elif isinstance(value, list):
                for item in value:
                    visit(item)
        visit(supplied)
        return {'origin': 'parent-supplied, not independently inferred by verifier',
                'evidence': supplied, 'verified_file_pins': verified_pins, 'interpretation': 'A discovered generator need not emit a file. '
                'File inventory is actual output; diagnostic/running claims need the supplied evidence.'}
    stage('generator_diagnostics', diagnostics)
    def pe_check():
        data = read_file(pe_path)
        contents = {pin['logical_name']: pin_file(pin)[0] for pin in resources}
        identity = parse_pe(data, expected_resource_content=contents)
        return dict(identity, path=str(pe_path), bytes=len(data), sha256=digest(data))
    pe = stage('pe', pe_check)
    def pdb_check():
        data = read_file(pdb_path)
        identity = parse_pdb(data)
        return dict(identity, path=str(pdb_path), bytes=len(data), sha256=digest(data))
    pdb = stage('pdb', pdb_check)
    reference = stage('reference_pe', lambda: verify_reference(reference_path, name, pe))
    if reference is not None and not reference['ok']:
        report['errors'].extend(dict(error, stage='reference_pe/' + error['stage'])
                                for error in reference['errors'])
    if pe is not None:
        def assembly_check():
            require(pe['assembly_name'] == name, 'PE Assembly name mismatch')
            require(pe['dll_characteristic'] and pe['entry_point_token_or_rva'] == 0,
                    'PE is not an entry-point-free library')
            observed = {r['logical_name']: (r['sha256'], r['bytes']) for r in pe['manifest_resources']}
            require(observed == expected_resources and all(r['flags'] == 1 for r in pe['manifest_resources']),
                    'Actual public ManifestResource names/count/content bytes differ from production pins')
            return {'assembly_name_match': True, 'library': True, 'resource_names_count_bytes_sha256_match': True,
                    'raw_resource_contents_equal_pinned_files': True,
                    'source_identity_resources_added': False}
        stage('assembly_and_resources', assembly_check)
    if pe is not None and pdb is not None:
        def link_check():
            require(len(pe['codeview']) == 1, 'Expected one CodeView record')
            cv = pe['codeview'][0]
            require(cv['guid'] == pdb['guid'] and cv['stamp'] == pdb['stamp'] and cv['age'] == 1,
                    'CodeView GUID/stamp/age does not match portable PDB identifier')
            require(cv['minor_version'] == 0x504d, 'CodeView does not identify a portable PDB')
            require(pdb['entry_point_token'] == 0, 'Library PDB has an entry point')
            for table, count in pdb['external_table_rows'].items():
                require(pe['metadata_table_rows'].get(table, 0) == count,
                        'PDB external table row count differs from PE: ' + table)
            return {'codeview_portable_pdb_identifier_match': True,
                    'external_table_counts_match': True, 'managed_assembly_loaded': False}
        stage('pe_pdb_identity', link_check)
    if pdb is not None and files is not None and generated is not None:
        def document_check():
            all_files = files + generated
            require(len({i['path'] for i in all_files}) == len(all_files), 'Generated and input paths overlap')
            mapped, missing = match_documents(pdb['documents'], all_files)
            return {'documents': mapped, 'verified_document_count': len(mapped),
                    'files_without_pdb_document': missing,
                    'absence_is_failure': False,
                    'coverage_limit': 'Interfaces, global usings, attributes and other non-emitting files may have no Document row.'}
        stage('source_document_mapping', document_check)
    report['ok'] = not report['errors']
    return report
