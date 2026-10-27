#!/usr/bin/env python3
"""Decode Unity worlddb data using declarative schemas extracted from C# readers.

No uploaded code is executed. Unsupported C# statements, duplicate keys, lengths,
row counts, compression tails and unread bytes fail closed. Python standard library.
"""
from __future__ import annotations

import argparse
from dataclasses import dataclass
import hashlib
import json
import math
from pathlib import Path
import re
import struct
import zlib

SOURCE_COMMIT = '10997606fbcb870f23762487239e6a5fa9f7db72'
FORMAT_VERSION = 1
MAX_BLOCK_BYTES = 128 * 1024 * 1024
MAX_ROWS = 1_000_000


class DecodeError(ValueError):
    pass


def sha256(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()


def write_json(path: Path, value) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2, allow_nan=False) + '\n', encoding='utf-8')


class Reader:
    def __init__(self, data: bytes, label='data'):
        self.data = data
        self.pos = 0
        self.label = label

    @property
    def remaining(self):
        return len(self.data) - self.pos

    def take(self, count: int) -> bytes:
        if count < 0 or count > self.remaining:
            raise DecodeError(f'{self.label}@{self.pos}: need {count}, remaining {self.remaining}')
        result = self.data[self.pos:self.pos + count]
        self.pos += count
        return result

    def uint7(self) -> int:
        value = 0
        for shift in range(0, 35, 7):
            byte = self.take(1)[0]
            if shift == 28 and byte > 15:
                raise DecodeError(f'{self.label}: uint7 overflow')
            value |= (byte & 127) << shift
            if byte < 128:
                return value
        raise DecodeError(f'{self.label}: unterminated uint7')

    def eof(self):
        if self.remaining:
            raise DecodeError(f'{self.label}: {self.remaining} unread bytes')

    def primitive(self, typ):
        formats = {'byte': 'B', 'sbyte': 'b', 'short': 'h', 'ushort': 'H',
                   'int': 'i', 'uint': 'I', 'long': 'q', 'ulong': 'Q',
                   'float': 'f', 'double': 'd', 'char': 'B', 'bool': 'B'}
        if typ in ('string', 'byte[]'):
            size = self.uint7()
            if size == 0:
                return None
            data = self.take(size)
            return data.decode('utf-8', errors='strict') if typ == 'string' else list(data)
        if typ not in formats:
            raise DecodeError(f'Unsupported primitive {typ}')
        fmt = formats[typ]
        val = struct.unpack('<' + fmt, self.take(struct.calcsize(fmt)))[0]
        if typ == 'bool':
            return bool(val)
        if typ == 'char':
            return chr(val)
        if isinstance(val, float) and not math.isfinite(val):
            raise DecodeError(f'{self.label}: non-finite {typ}')
        return val


def decompress(data: bytes, label: str) -> tuple[bytes, str]:
    """Utils0 tries raw Deflate, GZip, then uncompressed; require full streams."""
    for name, bits in (('deflate', -15), ('gzip', 31)):
        try:
            obj = zlib.decompressobj(bits)
            raw = obj.decompress(data, MAX_BLOCK_BYTES + 1)
        except zlib.error:
            continue
        if len(raw) > MAX_BLOCK_BYTES or obj.unconsumed_tail:
            raise DecodeError(f'{label}: decompression size limit')
        if not obj.eof:
            # Non-compressed bytes can resemble an incomplete raw stream.
            continue
        if obj.unused_data:
            raise DecodeError(f'{label}: bytes after compressed stream')
        return raw, name
    if len(data) > MAX_BLOCK_BYTES:
        raise DecodeError(f'{label}: raw size limit')
    return data, 'none'


def indexed_blocks(data: bytes, label='worlddb') -> list[dict]:
    """DBMgr.ReadAllDBTableIndex: byte UTF-8 name length, name, uint7 size; zero ends index."""
    reader = Reader(data, label)
    records = []
    seen = set()
    while True:
        size = reader.take(1)[0]
        if not size:
            break
        name = reader.take(size).decode('utf-8', errors='strict')
        if name in seen:
            raise DecodeError(f'{label}: duplicate block {name}')
        seen.add(name)
        length = reader.uint7()
        if not length:
            raise DecodeError(f'{label}: zero-length block {name}')
        records.append({'name': name, 'length': length})
        if len(records) > MAX_ROWS:
            raise DecodeError(f'{label}: index size limit')
    for record in records:
        record['offset'] = reader.pos
        record['data'] = reader.take(record['length'])
    reader.eof()
    return records


def mask_source(source: str) -> str:
    """Preserve offsets while masking comments/string contents for brace scanning."""
    pattern = r'//[^\n]*|/\*[\s\S]*?\*/|@"(?:""|[^"])*"|"(?:\\.|[^"\\])*"|\'(?:\\.|[^\'\\])*\''
    return re.sub(pattern, lambda m: ''.join('\n' if c == '\n' else ' ' for c in m[0]), source)


def block_end(masked: str, start: int) -> int:
    depth = 0
    for pos in range(start, len(masked)):
        if masked[pos] == '{':
            depth += 1
        elif masked[pos] == '}':
            depth -= 1
            if depth == 0:
                return pos
    raise DecodeError('Unclosed C# block')


@dataclass
class Schema:
    name: str
    parent: str | None
    fields: dict
    reads: list
    table: str | None
    driver: str | None
    key: str | None
    source: str
    source_sha256: str


class Schemas:
    def __init__(self, source_root: Path):
        self.root = source_root
        self.classes: dict[str, Schema] = {}
        self.tables: dict[str, Schema] = {}
        self.ambiguous_tables: set[str] = set()
        directory = source_root / 'Assets/Scripts/Assembly-CSharp/Data'
        if not directory.is_dir():
            raise DecodeError(f'Unity Data sources missing: {directory}')
        for path in sorted([*directory.glob('*.cs'), source_root / 'Assets/Scripts/Assembly-CSharp/Core/GameTime.cs']):
            source = path.read_text(encoding='utf-8-sig')
            if 'LoadFromBuffer' in source:
                self._parse_classes(source, mask_source(source), path, '')
        manager = (directory / 'DBMgr.cs').read_text(encoding='utf-8-sig')
        registered = set(re.findall(r'CTableCache<([\w.]+)>', manager))
        for table in sorted(self.ambiguous_tables.copy()):
            choices = [s for s in self.classes.values() if s.table == table and s.name in registered]
            if len(choices) == 1:
                self.tables[table] = choices[0]
                self.ambiguous_tables.remove(table)

    def _parse_classes(self, source, masked, path, prefix):
        class_re = re.compile(r'\b(?:public|internal)\s+(?:(?:abstract|sealed|partial)\s+)*class\s+(\w+)(?:\s*:\s*([^\{]+))?\s*\{')
        pos = 0
        while match := class_re.search(masked, pos):
            start, end = match.end() - 1, block_end(masked, match.end() - 1)
            local, clean = source[start + 1:end], masked[start + 1:end]
            name = prefix + match[1]
            self._parse_classes(local, clean, path, name + '.')
            # Remove nested class bodies before collecting direct members.
            direct = list(clean)
            subpos = 0
            while child := class_re.search(clean, subpos):
                subend = block_end(clean, child.end() - 1)
                direct[child.start():subend + 1] = ' ' * (subend + 1 - child.start())
                subpos = subend + 1
            direct = ''.join(direct)
            parent = match[2].strip().split(',')[0] if match[2] else None
            if parent == 'BinaryHelper.ISerializable':
                parent = None
            fields = {}
            for field in re.finditer(r'\bpublic\s+(?:readonly\s+)?([\w.]+(?:\s*<[^;{}]+?>)?(?:\[\])?)\s+(\w+)\s*(?:=[^;]*)?;', direct):
                typ = re.sub(r'\s+', '', field[1])
                field_name = field[2]
                length = None
                if typ.endswith('[]'):
                    assignment = re.search(r'\b' + re.escape(field_name) + r'\s*=\s*new\s+[\w.]+\[(\d+)\]', direct)
                    if assignment:
                        length = int(assignment[1])
                fields[field_name] = {'type': typ, 'length': length}
            methods = {}
            for method in re.finditer(r'\b(?:void|ulong|string|TableDriverType)\s+(LoadFromBuffer|GetTableName|GetTableKeyValue|GetTableDriverType)\s*\([^)]*\)\s*\{', direct):
                mend = block_end(direct, method.end() - 1)
                methods[method[1]] = local[method.end():mend]
            if 'LoadFromBuffer' in methods:
                reads = []
                # Comments are non-semantic; no eval or C# compilation is used.
                body = re.sub(r'//[^\n]*|/\*[\s\S]*?\*/', '', methods['LoadFromBuffer'])
                for stmt in body.split(';'):
                    stmt = stmt.strip()
                    if not stmt:
                        continue
                    if stmt == 'base.LoadFromBuffer(buffer)':
                        reads.append({'operation': 'base'})
                        continue
                    call = re.fullmatch(r'(BinaryHelper|XBinaryHelper)\.(\w+)(?:<([^>]+)>)?\((?:out\s+)?(\w+),\s*buffer\)', stmt)
                    if not call:
                        raise DecodeError(f'{name}: unsupported load statement: {stmt}')
                    if call[4] not in fields:
                        raise DecodeError(f'{name}: missing field {call[4]}')
                    reads.append({'operation': call[2], 'helper': call[1], 'field': call[4]})
                table = re.search(r'return\s+"([^"]+)"\s*;', methods.get('GetTableName', ''))
                driver = re.search(r'return\s+TableDriverType\.(\w+)\s*;', methods.get('GetTableDriverType', ''))
                key = re.fullmatch(r'\s*return\s+(\w+)\s*;\s*', methods.get('GetTableKeyValue', ''))
                schema = Schema(name, parent, fields, reads, table[1] if table else None,
                                driver[1] if driver else None, key[1] if key else None,
                                str(path.relative_to(self.root)), sha256(path.read_bytes()))
                if name in self.classes:
                    raise DecodeError(f'Duplicate source class {name}')
                self.classes[name] = schema
                if schema.table:
                    if schema.table in self.tables:
                        self.ambiguous_tables.add(schema.table)
                    if not schema.driver or not schema.key:
                        raise DecodeError(f'{name}: unsupported table driver/key')
                    self.tables[schema.table] = schema
            pos = end + 1

    def resolve(self, typ, scope):
        for candidate in (scope.name + '.' + typ, scope.name.rpartition('.')[0] + '.' + typ, typ):
            if candidate in self.classes:
                return self.classes[candidate]
        raise DecodeError(f'{scope.name}: missing schema {typ}')

    def read(self, schema: Schema, reader: Reader) -> dict:
        row = {}
        for call in schema.reads:
            operation = call['operation']
            if operation == 'base':
                if not schema.parent:
                    raise DecodeError(f'{schema.name}: missing base')
                row.update(self.read(self.resolve(schema.parent, schema), reader))
                continue
            field = call['field']
            spec = schema.fields[field]
            typ = spec['type']
            if operation == 'ReadFromBuffer':
                value = reader.primitive(typ)
            elif operation == 'LoadFromBuffer':
                value = self.read(self.resolve(typ, schema), reader)
            elif operation in ('ArrayReadFromBuffer', 'BlockArrayReadFromBuffer'):
                if spec['length'] is None:
                    raise DecodeError(f'{schema.name}.{field}: missing fixed array length')
                value = [self._value(typ[:-2], operation.startswith('Block'), schema, reader) for _ in range(spec['length'])]
            elif operation in ('SequenceReadFromBuffer', 'BlockSequenceReadFromBuffer', 'Sequence2dReadFromBuffer'):
                if not typ.startswith('List<'):
                    raise DecodeError(f'{schema.name}.{field}: unsupported sequence {typ}')
                value = self._sequence(typ[5:-1], operation.startswith('Block'), schema, reader)
            elif operation in ('AssociativeReadFromBuffer', 'BlockAssociativeReadFromBuffer'):
                types = re.fullmatch(r'Dictionary<([^,]+),([^,]+)>', typ)
                if not types:
                    raise DecodeError(f'{schema.name}.{field}: unsupported dictionary {typ}')
                size = self._count(reader)
                value = None if size == 0 else {}
                for _ in range(size):
                    key = reader.primitive(types[1])
                    if key in value:
                        raise DecodeError(f'{schema.name}.{field}: duplicate dictionary key {key}')
                    value[key] = self._value(types[2], operation.startswith('Block'), schema, reader)
            else:
                raise DecodeError(f'{schema.name}: unsupported operation {operation}')
            if field in row:
                raise DecodeError(f'{schema.name}: duplicate load field {field}')
            row[field] = value
        return row

    @staticmethod
    def _count(reader):
        size = reader.uint7()
        if size > MAX_ROWS or size > reader.remaining:
            raise DecodeError(f'{reader.label}: unreasonable element count {size}')
        return size

    def _sequence(self, typ, block, schema, reader):
        size = self._count(reader)
        if not size:
            return None
        if typ.startswith('List<'):
            return [self._sequence(typ[5:-1], block, schema, reader) for _ in range(size)]
        return [self._value(typ, block, schema, reader) for _ in range(size)]

    def _value(self, typ, block, schema, reader):
        return self.read(self.resolve(typ, schema), reader) if block else reader.primitive(typ)

    def catalogue(self):
        return {name: {'class': s.name, 'driver': s.driver, 'key': s.key,
                       'source': s.source, 'sourceSha256': s.source_sha256,
                       'fields': s.fields, 'reads': s.reads}
                for name, s in sorted(self.tables.items())}


def decode_table(data, schema, schemas, label):
    raw, compression = decompress(data, label)
    reader = Reader(raw, label)
    count = reader.uint7()
    if count > MAX_ROWS:
        raise DecodeError(f'{label}: row limit')
    rows, keys = [], set()
    for ordinal in range(count):
        start = reader.pos
        try:
            row = schemas.read(schema, reader)
        except (DecodeError, UnicodeError) as error:
            raise DecodeError(f'{label} row {ordinal} offset {start}: {error}') from error
        if reader.pos == start:
            raise DecodeError(f'{label}: zero-byte row')
        if schema.driver in ('Hash', 'Sort'):
            if schema.key not in row:
                raise DecodeError(f'{label}: missing key field {schema.key}')
            key = row[schema.key]
            if key in keys:
                raise DecodeError(f'{label}: duplicate row key {key}')
            keys.add(key)
        elif schema.driver != 'Plain':
            raise DecodeError(f'{label}: unsupported driver {schema.driver}')
        rows.append(row)
    reader.eof()
    return rows, {'compression': compression, 'decodedBytes': len(raw),
                  'decodedSha256': sha256(raw), 'declaredRows': count, 'decodedRows': len(rows),
                  'duplicateKeys': 0, 'unreadBytes': 0}


def decode_worlddb(data: bytes, schemas: Schemas, allow_opaque=()):
    tables, catalogue = {}, []
    for record in indexed_blocks(data):
        name = record['name']
        if name in schemas.ambiguous_tables:
            raise DecodeError(f'Ambiguous source schemas for {name}')
        if name not in schemas.tables:
            if name not in allow_opaque:
                raise DecodeError(f'No source schema for {name}')
            raw, compression = decompress(record['data'], name)
            header = Reader(raw, name)
            count = header.uint7()
            catalogue.append({'name': name, 'status': 'opaque_missing_source_schema',
                              'offset': record['offset'], 'storedBytes': record['length'],
                              'storedSha256': sha256(record['data']), 'compression': compression,
                              'decodedBytes': len(raw), 'decodedSha256': sha256(raw),
                              'declaredRows': count, 'decodedRows': None, 'duplicateKeys': None,
                              'rowBoundariesValidated': False, 'payloadHex': raw.hex()})
            continue
        schema = schemas.tables[name]
        rows, validation = decode_table(record['data'], schema, schemas, name)
        tables[name] = rows
        catalogue.append({'name': name, 'status': 'schema_validated', 'rowBoundariesValidated': True, 'sourceClass': schema.name, 'source': schema.source,
                          'sourceSha256': schema.source_sha256, 'driver': schema.driver,
                          'keyField': schema.key, 'offset': record['offset'],
                          'storedBytes': record['length'], 'storedSha256': sha256(record['data']),
                          **validation})
    report = {'formatVersion': FORMAT_VERSION, 'sourceCommit': SOURCE_COMMIT,
              'input': {'name': 'worlddb.bin', 'bytes': len(data), 'sha256': sha256(data)},
              'tableCount': len(catalogue), 'schemaValidatedTableCount': len(tables),
              'opaqueTableCount': len(catalogue) - len(tables),
              'totalDeclaredRows': sum(t['declaredRows'] for t in catalogue),
              'totalDecodedRows': sum(len(t) for t in tables.values()),
              'unreadBytes': 0, 'tables': catalogue}
    return tables, report


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--source-root', type=Path, required=True)
    parser.add_argument('--worlddb', type=Path, required=True)
    parser.add_argument('--catalogue', type=Path, required=True)
    parser.add_argument('--schemas', type=Path)
    parser.add_argument('--allow-opaque', action='append', default=[], help='Explicit named missing-schema block to preserve as opaque, never decode')
    parser.add_argument('--tables-dir', type=Path, help='Optional full raw tables; normally keep outside Git')
    args = parser.parse_args()
    schemas = Schemas(args.source_root)
    tables, catalogue = decode_worlddb(args.worlddb.read_bytes(), schemas, args.allow_opaque)
    write_json(args.catalogue, catalogue)
    if args.schemas:
        write_json(args.schemas, schemas.catalogue())
    if args.tables_dir:
        for name, rows in tables.items():
            if not re.fullmatch(r'[a-zA-Z0-9_]+', name):
                raise DecodeError(f'Unsafe table name {name}')
            write_json(args.tables_dir / (name + '.json'), rows)
    print(f"Framed {catalogue['tableCount']} blocks; validated {catalogue['schemaValidatedTableCount']} tables / {catalogue['totalDecodedRows']} rows; opaque {catalogue['opaqueTableCount']} tables")


if __name__ == '__main__':
    main()
