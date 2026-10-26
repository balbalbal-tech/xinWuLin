#!/usr/bin/env python3
"""Synthetic boundary tests for the new Python reader; never runs embedded Lua."""
import gzip
from pathlib import Path
import tempfile
import unittest
import zlib
from script_bundle import FormatError, Reader, audit, decompress, describe_body, index_directory

def varint(value):
    data = bytearray()
    while value >= 128:
        data.append((value & 127) | 128); value >>= 7
    data.append(value)
    return bytes(data)

def package(entries):
    index, bodies = bytearray(), bytearray()
    for name, body in entries:
        raw = name.encode('utf-8')
        index.extend(bytes([len(raw)]) + raw + varint(len(body)))
        bodies.extend(body)
    return bytes(index) + b'\0' + bytes(bodies)

def deflate(raw):
    obj = zlib.compressobj(wbits=-15)
    return obj.compress(raw) + obj.flush()

class ContainerTests(unittest.TestCase):
    def test_raw_two_entry_offsets_and_hashes(self):
        raw = package([('skills/a.lua', b'abc'), ('skills/中文.lua', b'xy')])
        rows, end = index_directory(raw)
        self.assertEqual([x['length'] for x in rows], [3, 2])
        self.assertEqual(rows[1]['offset'], end + 3)
        self.assertEqual(raw[rows[1]['offset']:], b'xy')
        self.assertEqual(rows[0]['sha256'], 'ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad')
    def test_deflate(self):
        raw = package([('a', b'content')])
        self.assertEqual(decompress(deflate(raw)), (raw, 'deflate'))
    def test_gzip(self):
        raw = package([('a', b'content')])
        self.assertEqual(decompress(gzip.compress(raw, mtime=0)), (raw, 'gzip'))
    def test_uncompressed(self):
        raw = package([('name', b'content')])
        self.assertEqual(decompress(raw), (raw, 'none'))
    def test_empty_index(self):
        self.assertEqual(index_directory(b'\0'), ([], 1))
    def test_zero_length_entry_is_not_invented_data(self):
        rows, end = index_directory(package([('empty.lua', b'')]))
        self.assertEqual(rows[0]['length'], 0)
        self.assertEqual(describe_body(b'')['representation'], 'empty')
    def test_duplicate_names(self):
        with self.assertRaises(FormatError): index_directory(package([('a', b'1'), ('a', b'2')]))
    def test_invalid_utf8_name(self):
        with self.assertRaises(FormatError): index_directory(b'\x01\xff\x00\x00')
    def test_control_in_name(self):
        with self.assertRaises(FormatError): index_directory(b'\x01\n\x00\x00')
    def test_truncated_name(self):
        with self.assertRaises(FormatError): index_directory(b'\x05ab')
    def test_missing_index_terminator(self):
        with self.assertRaises(FormatError): index_directory(b'\x01a\x00')
    def test_truncated_length(self):
        with self.assertRaises(FormatError): index_directory(b'\x01a\x80')
    def test_uint7_max_positive_int(self):
        self.assertEqual(Reader(b'\xff\xff\xff\xff\x07').uint7(), 2147483647)
    def test_uint7_int_overflow(self):
        with self.assertRaises(FormatError): Reader(b'\xff\xff\xff\xff\x08').uint7()
    def test_uint7_continuation_overflow(self):
        with self.assertRaises(FormatError): Reader(b'\x80\x80\x80\x80\x80').uint7()
    def test_uint7_noncanonical(self):
        with self.assertRaises(FormatError): Reader(b'\x80\x00').uint7()
    def test_body_shorter_than_declared(self):
        with self.assertRaises(FormatError): index_directory(b'\x01a\x02\x00x')
    def test_unaccounted_body_tail(self):
        with self.assertRaises(FormatError): index_directory(package([('a', b'1')]) + b'extra')
    def test_cumulative_budget(self):
        with self.assertRaises(FormatError): index_directory(b'\x01a' + varint(17 * 1024 * 1024) + b'\0')
    def test_deflate_tail(self):
        with self.assertRaises(FormatError): decompress(deflate(package([('a', b'x')])) + b'tail')
    def test_gzip_tail(self):
        with self.assertRaises(FormatError): decompress(gzip.compress(package([('a', b'x')])) + b'tail')
    def test_truncated_compression_does_not_pass_directory(self):
        with self.assertRaises(FormatError): index_directory(decompress(deflate(package([('a', b'x')]))[:-2])[0])
    def test_expansion_budget(self):
        with self.assertRaises(FormatError): decompress(deflate(b'x' * 2000), maximum=32)
    def test_raw_budget(self):
        with self.assertRaises(FormatError): decompress(b'not-deflate-data', maximum=3)
    def test_lfs_pointer(self):
        with self.assertRaises(FormatError): decompress(b'version https://git-lfs.github.com/spec/v1\noid sha256:0\nsize 60611\n')
    def test_pathlike_names_are_only_logical_strings(self):
        rows, _ = index_directory(package([('../never-written.lua', b'not executed')]))
        self.assertEqual(rows[0]['name'], '../never-written.lua')
    def test_known_bytecode_signature_is_not_executed(self):
        self.assertEqual(describe_body(b'\x1bLua\x53')['representation'], 'lua-bytecode-signature')
    def test_luajit_signature(self):
        self.assertEqual(describe_body(b'\x1bLJ\x02')['representation'], 'luajit-bytecode-signature')
    def test_unknown_bytes_not_claimed_encryption(self):
        self.assertEqual(describe_body(b'\xff\x00\x80')['representation'], 'binary-unknown-not-declared-encrypted')
    def test_controls_not_plain_lua(self):
        self.assertEqual(describe_body(b'a\0b')['representation'], 'utf8-with-binary-controls-unknown')
    def test_text_not_interpreted(self):
        body = b'function main() error("never call") end'
        self.assertEqual(describe_body(body)['text'], body.decode())
    def test_input_size_guard(self):
        with tempfile.TemporaryDirectory() as tmp:
            path = Path(tmp) / 'input.bin'; path.write_bytes(b'wrong')
            with self.assertRaises(FormatError): audit(path, Path(tmp) / 'out')
            self.assertFalse((Path(tmp) / 'out').exists())
    def test_input_hash_guard(self):
        with tempfile.TemporaryDirectory() as tmp:
            path = Path(tmp) / 'input.bin'; path.write_bytes(b'0' * 60611)
            with self.assertRaises(FormatError): audit(path, Path(tmp) / 'out')
            self.assertFalse((Path(tmp) / 'out').exists())

if __name__ == '__main__':
    unittest.main(verbosity=2)
