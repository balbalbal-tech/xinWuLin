"""Small adversarial fixtures plus exact pinned package regression checks."""
import hashlib
import os
from pathlib import Path
import random
import struct
import unittest
import zlib

from gs_pak import (Entry, MAX_ENTRY, PakArchive, PakError,
                    canonical_archive_path, decompress_method2, filename_hash)


class Bits:
    """Test-only literal/control writer, independently describes bit layout."""
    def __init__(self):
        self.data = bytearray()
        self.left = 0
        self.control = 0

    def bit(self, value):
        if self.left == 0:
            self.control = len(self.data)
            self.data.append(0)
            self.left = 8
        self.left -= 1
        self.data[self.control] |= value << self.left

    def byte(self, value):
        self.data.append(value)

    def prefix(self, value):
        digits = bin(value)[3:]
        for i, digit in enumerate(digits):
            self.bit(int(digit))
            self.bit(int(i == len(digits) - 1))

    def end(self):
        self.bit(0)
        self.prefix(0x1000002)
        self.byte(255)
        return bytes(self.data)


def literal_stream(data):
    bits = Bits()
    for byte in data:
        bits.bit(1)
        bits.byte(byte)
    return bits.end()


def fixture(entries):
    """entries = [(id, payload, decoded length, method)]"""
    payload = bytearray()
    directory = bytearray()
    for file_id, data, size, method in entries:
        directory.extend(struct.pack("<4I", file_id, 32 + len(payload), size, method | len(data)))
        payload.extend(data)
    return struct.pack("<4s7I", b"KAPK", len(entries), 32 + len(payload), 32,
                       zlib.crc32(directory), 0, 0, 0) + payload + directory


class HashTests(unittest.TestCase):
    def test_source_path_ids(self):
        self.assertEqual(filename_hash(b"\\maps\\map_list.ini"), 0x27E6088C)
        self.assertEqual(filename_hash("\\maps\\江南区\\泉州.wor".encode("gbk")), 0xEF51E1BC)
        self.assertEqual(filename_hash(b"/MAPS/MAP_LIST.INI"), 0x27E6088C)
        # Signed byte is observable independently of the Chinese path witness.
        self.assertEqual(filename_hash(b"\x80"), ((-(0xFFFFFF80 - 0x8000000B) * 17) & 0xFFFFFFFF) ^ 0x12345678)

    def test_path_guards(self):
        for value in [b"", b"a\0b", b"x" * 260]:
            with self.subTest(value=value[:10]), self.assertRaises(PakError):
                filename_hash(value)
        for value in [b"relative/file", b"/a/../b", b"/a/./b", b"/a//b", b"//a", b"/a/"]:
            with self.subTest(value=value), self.assertRaises(PakError):
                canonical_archive_path(value)


class BitstreamTests(unittest.TestCase):
    def test_literals_and_refills(self):
        for data in [b"", b"a", b"01234567", bytes(range(256)), b"hello" * 103]:
            with self.subTest(size=len(data)):
                self.assertEqual(decompress_method2(literal_stream(data), len(data)), data)

    def test_backreference_and_reuse(self):
        bits = Bits()
        bits.bit(1); bits.byte(ord("A"))
        bits.bit(0); bits.prefix(3); bits.byte(0)  # offset 1
        bits.bit(0); bits.bit(1)  # length 2
        bits.bit(0); bits.prefix(2)  # reuse previous offset
        bits.bit(0); bits.bit(1)
        self.assertEqual(decompress_method2(bits.end(), 5), b"AAAAA")

    def test_length_extension(self):
        bits = Bits()
        bits.bit(1); bits.byte(ord("B"))
        bits.bit(0); bits.prefix(3); bits.byte(0)
        bits.bit(0); bits.bit(0); bits.prefix(2)  # 2 + 2 + 1 = 5
        self.assertEqual(decompress_method2(bits.end(), 6), b"BBBBBB")

    def test_every_truncation(self):
        good = literal_stream(bytes(range(40)))
        for n in range(len(good)):
            with self.subTest(cut=n), self.assertRaises(PakError):
                decompress_method2(good[:n], 40)

    def test_length_and_trailing_guards(self):
        good = literal_stream(b"ABC")
        for data, size in [(good, 2), (good, 4), (good + b"\0", 3), (good, MAX_ENTRY + 1), (good, -1)]:
            with self.subTest(size=size, length=len(data)), self.assertRaises(PakError):
                decompress_method2(data, size)

    def test_invalid_backreference(self):
        bits = Bits()
        bits.bit(0); bits.prefix(3); bits.byte(0); bits.bit(0); bits.bit(1)
        with self.assertRaisesRegex(PakError, "before start"):
            decompress_method2(bits.end(), 2)

    def test_bounded_random_malformed(self):
        randomizer = random.Random(92893)
        for _ in range(300):
            data = randomizer.randbytes(randomizer.randrange(0, 40))
            try:
                result = decompress_method2(data, 64)
            except PakError:
                continue
            self.assertEqual(len(result), 64)


class ContainerTests(unittest.TestCase):
    def test_stored_and_compressed(self):
        archive = PakArchive(fixture([(1, b"ABC", 3, 0), (2, literal_stream(b"DEF"), 3, 0x20000000)]))
        self.assertEqual([archive.extract(e) for e in archive.entries], [b"ABC", b"DEF"])
        with self.assertRaises(PakError):
            archive.extract(Entry(9, 32, 3, 3))

    def test_fragmented(self):
        first, second = b"AB", literal_stream(b"CDE")
        table = 8 + len(first) + len(second)
        payload = (struct.pack("<2I", 2, table) + first + second +
                   struct.pack("<3I", 8, 2, 2) + struct.pack("<3I", 10, 3, 0x20000000 | len(second)))
        archive = PakArchive(fixture([(1, payload, 5, 0x10000000)]))
        self.assertEqual(archive.extract(archive.entries[0]), b"ABCDE")
        for loc, value in [(0, 65537), (4, 0), (table, 7), (table + 4, 99),
                           (table + 8, 0x10000002), (table + 12, table)]:
            broken = bytearray(payload)
            struct.pack_into("<I", broken, loc, value)
            archive = PakArchive(fixture([(1, broken, 5, 0x10000000)]))
            with self.subTest(loc=loc), self.assertRaises(PakError):
                archive.extract(archive.entries[0])

    def test_container_guards(self):
        valid = fixture([(1, b"abc", 3, 0), (2, b"def", 3, 0)])
        for cut in [0, 31, 32, len(valid) - 1]:
            with self.subTest(cut=cut), self.assertRaises(PakError):
                PakArchive(valid[:cut])
        for loc, value in [(0, 0), (4, 0), (4, 1000001), (8, 31), (12, 0),
                           (16, 0),
                           (38 + 4, 31), (38 + 8, MAX_ENTRY + 1), (38 + 12, 0x08000003),
                           (38 + 12, 0x40000003), (38 + 12, 2), (54, 1), (54 + 4, 32)]:
            broken = bytearray(valid)
            struct.pack_into("<I", broken, loc, value)
            if loc >= 38:  # Reach the actual directory guard, beyond CRC validation.
                struct.pack_into("<I", broken, 16, zlib.crc32(broken[38:]))
            with self.subTest(loc=loc, value=value), self.assertRaises(PakError):
                PakArchive(broken)
        with self.assertRaises(PakError):
            PakArchive(valid + b"\0")

    def test_aggregate_output_bound(self):
        data = fixture([(i, b"\0", MAX_ENTRY, 0x20000000) for i in range(17)])
        with self.assertRaisesRegex(PakError, "aggregate"):
            PakArchive(data)


class PinnedPackageTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.packages = Path(os.environ.get("GS_PAK_INPUTS", Path(__file__).resolve().parents[2] / "inputs/gs-packages"))
        if not (cls.packages / "maps_s.pak").is_file():
            raise unittest.SkipTest("original GS packages unavailable; synthetic guards still run")

    def test_pinned_archives(self):
        for name, sha, count in [
            ("maps_s.pak", "97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585", 56068),
            ("settings_s.pak", "3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0", 1517)]:
            archive = PakArchive.open(self.packages / name)
            self.assertEqual(hashlib.sha256(archive.data).hexdigest(), sha)
            self.assertEqual(len(archive.entries), count)

    def test_original_quanzhou_and_map_list(self):
        archive = PakArchive.open(self.packages / "maps_s.pak")
        wor = archive.extract(archive.lookup("\\maps\\江南区\\泉州.wor".encode("gbk")))
        self.assertEqual(hashlib.sha256(wor).hexdigest(), "565cd4b73513dd9c9f60a1b069072d42768c375b9da65906031576445cde53a3")
        self.assertIn(b"rect=76,85,105,102\r\n", wor)
        mapping = archive.extract(archive.lookup(b"\\maps\\map_list.ini"))
        self.assertEqual(hashlib.sha256(mapping).hexdigest(), "53ff19c4d9e53b53772abd77a3536a19e7301f09ee50d46457ca71ab202e0495")
        self.assertIn("100=江南区\\泉州\r\n".encode("gbk"), mapping)

    def test_both_real_fragmented_members(self):
        archive = PakArchive.open(self.packages / "maps_s.pak")
        fragments = [e for e in archive.entries if e.method == 0x10000000]
        self.assertEqual([e.file_id for e in fragments], [0x074C47B2, 0x92AE8725])
        for entry in fragments:
            self.assertEqual(len(archive.extract(entry)), entry.decoded_size)


if __name__ == "__main__":
    unittest.main()
