#!/usr/bin/env python3
"""Standard-library decoder tests; full input checks are enabled with environment paths."""
import hashlib
import json
import os
from pathlib import Path
import struct
import sys
import unittest
import zlib

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from decode_unity_worlddb import (DecodeError, Reader, Schema, Schemas, decode_table,
                                  decode_worlddb, decompress, indexed_blocks, mask_source)
from decode_unity_runtime_text import decode_scripts, validate_hotfix


def uint7(value):
    result = bytearray()
    while value >= 128:
        result.append((value & 127) | 128)
        value >>= 7
    result.append(value)
    return bytes(result)


def deflate(data):
    compressor = zlib.compressobj(wbits=-15)
    return compressor.compress(data) + compressor.flush()


def pack(entries):
    return b''.join(bytes([len(n.encode())]) + n.encode() + uint7(len(d)) for n, d in entries) + b'\0' + b''.join(d for _, d in entries)


def fixtures():
    schemas = object.__new__(Schemas)
    schema = Schema('Fixture', None, {'id': {'type': 'uint', 'length': None}},
                    [{'operation': 'ReadFromBuffer', 'helper': 'BinaryHelper', 'field': 'id'}],
                    'fixture', 'Hash', 'id', 'fixture.cs', '')
    schemas.classes, schemas.tables, schemas.ambiguous_tables = {'Fixture': schema}, {'fixture': schema}, set()
    return schema, schemas


class ReaderTests(unittest.TestCase):
    def test_uint7_boundaries(self):
        for n in [0, 1, 127, 128, 16383, 16384, 2**32 - 1]:
            reader = Reader(uint7(n))
            self.assertEqual(reader.uint7(), n)
            reader.eof()

    def test_uint7_invalid(self):
        for raw in [b'\x80', b'\xff' * 5, b'\x80' * 6]:
            with self.assertRaises(DecodeError):
                Reader(raw).uint7()

    def test_short_buffer(self):
        with self.assertRaises(DecodeError):
            Reader(b'abc').primitive('uint')

    def test_signed_and_float(self):
        reader = Reader(struct.pack('<ifB', -4, 1.25, 0x7f))
        self.assertEqual(reader.primitive('int'), -4)
        self.assertEqual(reader.primitive('float'), 1.25)
        self.assertTrue(reader.primitive('bool'))

    def test_nulls_and_utf8(self):
        data = '玄慈'.encode()
        reader = Reader(b'\0' + uint7(len(data)) + data + b'\0')
        self.assertIsNone(reader.primitive('string'))
        self.assertEqual(reader.primitive('string'), '玄慈')
        self.assertIsNone(reader.primitive('byte[]'))
        reader.eof()

    def test_bad_utf8(self):
        with self.assertRaises(UnicodeError):
            Reader(b'\x01\xff').primitive('string')

    def test_nonfinite_rejected(self):
        with self.assertRaises(DecodeError):
            Reader(struct.pack('<f', float('nan'))).primitive('float')


class FramingTests(unittest.TestCase):
    def test_deflate_and_gzip(self):
        raw = b'\x01' + struct.pack('<I', 42)
        self.assertEqual(decompress(deflate(raw), 'test'), (raw, 'deflate'))
        c = zlib.compressobj(wbits=31)
        self.assertEqual(decompress(c.compress(raw) + c.flush(), 'test'), (raw, 'gzip'))

    def test_compressed_tail_rejected(self):
        with self.assertRaisesRegex(DecodeError, 'after compressed'):
            decompress(deflate(b'hello') + b'junk', 'test')

    def test_index_duplicate(self):
        with self.assertRaisesRegex(DecodeError, 'duplicate block'):
            indexed_blocks(pack([('x', b'a'), ('x', b'b')]))

    def test_index_too_short_and_tail(self):
        raw = pack([('x', b'ab')])
        for bad in [raw[:-1], raw + b'x', b'\x08short']:
            with self.assertRaises(DecodeError):
                indexed_blocks(bad)

    def test_index_offsets(self):
        raw = pack([('a', b'abc'), ('bb', b'defg')])
        records = indexed_blocks(raw)
        for item in records:
            self.assertEqual(raw[item['offset']:item['offset'] + item['length']], item['data'])

    def test_table_count_and_key(self):
        schema, schemas = fixtures()
        rows, report = decode_table(deflate(b'\x02' + struct.pack('<II', 1, 2)), schema, schemas, 'test')
        self.assertEqual(rows, [{'id': 1}, {'id': 2}])
        self.assertEqual(report['declaredRows'], report['decodedRows'])
        self.assertEqual(report['unreadBytes'], 0)

    def test_table_count_mismatch(self):
        schema, schemas = fixtures()
        for raw in [b'\x01' + struct.pack('<II', 1, 2), b'\x02' + struct.pack('<I', 1)]:
            with self.assertRaises(DecodeError):
                decode_table(deflate(raw), schema, schemas, 'test')

    def test_duplicate_row_key(self):
        schema, schemas = fixtures()
        with self.assertRaisesRegex(DecodeError, 'duplicate row key'):
            decode_table(deflate(b'\x02' + struct.pack('<II', 1, 1)), schema, schemas, 'test')

    def test_opaque_requires_named_opt_in(self):
        _, schemas = fixtures()
        data = pack([('unknown', deflate(b'\x02opaque'))])
        with self.assertRaisesRegex(DecodeError, 'No source schema'):
            decode_worlddb(data, schemas)
        tables, report = decode_worlddb(data, schemas, ['unknown'])
        self.assertEqual(tables, {})
        self.assertFalse(report['tables'][0]['rowBoundariesValidated'])
        self.assertIsNone(report['tables'][0]['decodedRows'])


class SchemaTests(unittest.TestCase):
    def test_nested_block_and_array(self):
        _, schemas = fixtures()
        flags = Schema('Outer.Flags', None, {'yes': {'type': 'bool', 'length': None}},
                       [{'operation': 'ReadFromBuffer', 'field': 'yes'}], None, None, None, '', '')
        outer = Schema('Outer', None, {'flags': {'type': 'Flags', 'length': None},
                                     'values': {'type': 'uint[]', 'length': 2}},
                       [{'operation': 'LoadFromBuffer', 'field': 'flags'},
                        {'operation': 'ArrayReadFromBuffer', 'field': 'values'}], None, None, None, '', '')
        schemas.classes.update({'Outer': outer, 'Outer.Flags': flags})
        self.assertEqual(schemas.read(outer, Reader(b'\x01' + struct.pack('<II', 7, 8))),
                         {'flags': {'yes': True}, 'values': [7, 8]})

    def test_sequence_null_not_empty(self):
        _, schemas = fixtures()
        seq = Schema('Seq', None, {'values': {'type': 'List<uint>', 'length': None}},
                     [{'operation': 'SequenceReadFromBuffer', 'field': 'values'}], None, None, None, '', '')
        self.assertEqual(schemas.read(seq, Reader(b'\0')), {'values': None})
        self.assertEqual(schemas.read(seq, Reader(b'\x02' + struct.pack('<II', 8, 9))), {'values': [8, 9]})

    def test_mask_comments_strings(self):
        text = 'class C { string x = "} //"; /* { */ void F() { } }'
        masked = mask_source(text)
        self.assertEqual(len(masked), len(text))
        self.assertEqual(masked.count('{'), 2)
        self.assertEqual(masked.count('}'), 2)


class RuntimeTextTests(unittest.TestCase):
    def test_scripts_are_data(self):
        script = b'os.execute("MUST NEVER RUN")\r\n'
        files, report = decode_scripts(deflate(pack([('skills/test.lua', script)])))
        self.assertEqual(files['skills/test.lua'], script.decode())
        self.assertFalse(report['executed'])
        self.assertEqual(report['fileCount'], 1)

    def test_script_path_traversal(self):
        for name in ['../x.lua', '/x.lua', 'a/../x.lua', 'a\\x.lua', 'a//x.lua']:
            with self.assertRaises(DecodeError):
                decode_scripts(deflate(pack([(name, b'a')])) )

    def test_hotfix_checksum(self):
        payload = b'abc'
        manifest = f'test.bin,{hashlib.md5(payload).hexdigest()},3,111\r\n'.encode()
        self.assertEqual(validate_hotfix(manifest, {'test.bin': payload})[0]['status'], 'verified')
        self.assertEqual(validate_hotfix(manifest, {})[0]['status'], 'not_supplied')
        with self.assertRaises(DecodeError):
            validate_hotfix(manifest, {'test.bin': b'bad'})


@unittest.skipUnless(os.environ.get('UNITY_SOURCE_ROOT') and os.environ.get('UNITY_RUNTIME_DB'),
                     'set UNITY_SOURCE_ROOT and UNITY_RUNTIME_DB to verify original inputs')
class OriginalInputTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.schemas = Schemas(Path(os.environ['UNITY_SOURCE_ROOT']))
        cls.data = Path(os.environ['UNITY_RUNTIME_DB'], 'worlddb.bin').read_bytes()
        cls.tables, cls.report = decode_worlddb(cls.data, cls.schemas, ['auto_shitu_quest'])

    def test_exact_provenance(self):
        self.assertEqual(hashlib.sha256(self.data).hexdigest(), '53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7')
        self.assertEqual(self.report['tableCount'], 197)
        self.assertEqual(self.report['schemaValidatedTableCount'], 196)
        self.assertEqual(self.report['totalDecodedRows'], 270298)
        self.assertEqual(self.report['opaqueTableCount'], 1)

    def test_deterministic(self):
        tables, report = decode_worlddb(self.data, self.schemas, ['auto_shitu_quest'])
        self.assertEqual(tables, self.tables)
        self.assertEqual(report, self.report)

    def test_script_and_text(self):
        from decode_unity_runtime_text import decode_runtime
        scripts, texts, report = decode_runtime(Path(os.environ['UNITY_RUNTIME_DB']), self.schemas)
        self.assertEqual(len(scripts), 907)
        self.assertEqual(len(texts), 38)
        self.assertEqual(report['script']['decodedBytes'], 640739)
        self.assertEqual(report['text']['decodedBytes'], 3728)


if __name__ == '__main__':
    unittest.main()
