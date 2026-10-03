"""Tests of our static transcription; never a claim that GS was executed."""
import base64
import json
from pathlib import Path
import unittest
from unittest.mock import patch

from config_reference import KIniFile, KTabFile, atoi_defined, backend_order, ini_hash, loose_attempts

ROOT = Path(__file__).resolve().parent
FIXTURES = {row["path"]: base64.b64decode(row["raw_base64"])
            for row in json.loads((ROOT / "evidence/source-fixtures.json").read_text())["files"]}


class IniTests(unittest.TestCase):
    def test_01_default_main_is_uppercase(self):
        ini = KIniFile(b"Key=7\r\n")
        self.assertEqual(ini.get_integer(b"MAIN", b"Key", 99), (1, 7))
        self.assertEqual(ini.get_integer(b"Main", b"Key", 99), (0, 99))

    def test_02_case_and_slash_are_not_normalized(self):
        ini = KIniFile(b"[X]\nKey=7\nkey=8\na/b=9\na\\b=10")
        for key, expected in [(b"Key", 7), (b"key", 8), (b"a/b", 9), (b"a\\b", 10)]:
            self.assertEqual(ini.get_integer(b"X", key), (1, expected))
        self.assertEqual(ini.get_integer(b"x", b"Key", 99), (0, 99))

    def test_03_first_byte_filter(self):
        ini = KIniFile(b" space=1\n\ttab=1\n;comment=1\n#comment=1\n\x81key=1\n$=2\n.=3\n_=4\n-=5\n0=6")
        for key in (b" space", b"\ttab", b";comment", b"#comment", b"\x81key"):
            self.assertEqual(ini.get_integer(b"MAIN", key, 8), (0, 8))
        for key, v in zip((b"$", b".", b"_", b"-", b"0"), range(2, 7)):
            self.assertEqual(ini.get_integer(b"MAIN", key), (1, v))

    def test_04_duplicate_key_and_section_last_value(self):
        ini = KIniFile(b"[A]\nx=1\nx=2\n[B]\nx=3\n[A]\nx=4")
        self.assertEqual(ini.get_integer(b"A", b"x"), (1, 4))
        self.assertEqual(ini.get_integer(b"B", b"x"), (1, 3))

    def test_05_missing_blank_and_invalid_are_distinct(self):
        ini = KIniFile(b"Blank=\nBad=hello\nNumber= -12tail\nHex=0x10")
        for key, expected in [(b"Absent", (0, 42)), (b"Blank", (1, 0)), (b"Bad", (1, 0)),
                              (b"Number", (1, -12)), (b"Hex", (1, 0))]:
            self.assertEqual(ini.get_integer(b"MAIN", key, 42), expected)

    def test_06_value_and_key_spaces_and_equals_preserved(self):
        ini = KIniFile(b"Key = value = tail ;comment\nQuote=\"text\"")
        self.assertEqual(ini.get_string(b"MAIN", b"Key "), (1, b" value = tail ;comment"))
        self.assertEqual(ini.get_string(b"MAIN", b"Key", b"default"), (0, b"default"))
        self.assertEqual(ini.get_string(b"MAIN", b"Quote"), (1, b'"text"'))

    def test_07_bytes_may_end_halfway_through_gbk(self):
        ini = KIniFile(b"Name=\xc9\xbd\xd0\xdc")
        self.assertEqual(ini.get_string(b"MAIN", b"Name", capacity=4), (1, b"\xc9\xbd\xd0"))
        self.assertEqual(ini.get_string(b"MAIN", b"Name", capacity=1), (1, b""))

    def test_08_default_capacity_rule(self):
        ini = KIniFile(b"Key=1")
        self.assertEqual(ini.get_string(b"MAIN", b"none", b"abcdef", 4), (0, b"abc"))
        self.assertEqual(ini.get_string(b"MAIN", b"none", b"x", 4097), (0, b""))
        self.assertEqual(ini.get_string(b"MAIN", b"Key", b"x", 4097), (1, b"1"))
        self.assertEqual(ini.get_string(b"MAIN", b"none", None), (0, b""))

    def test_09_cr_lf_and_no_final_newline(self):
        ini = KIniFile(b"a=1\rb=2\nc=3\r\nd=4")
        for i, key in enumerate((b"a", b"b", b"c", b"d"), 1):
            self.assertEqual(ini.get_integer(b"MAIN", key), (1, i))

    def test_10_bracketed_section_and_whole_line(self):
        ini = KIniFile(b"[A];tail\nx=7")
        self.assertEqual(ini.get_integer(b"[A];tail", b"x"), (1, 7))
        self.assertEqual(ini.get_integer(b"A", b"x", 99), (0, 99))

    def test_11_31_byte_integer_input(self):
        ini = KIniFile(b"x=" + b" " * 31 + b"9")
        self.assertEqual(ini.get_integer(b"MAIN", b"x", 99), (1, 0))

    def test_12_signed_hash_golden_vectors(self):
        self.assertEqual(ini_hash(b""), 0x12345678)
        self.assertEqual(ini_hash(b"A"), ((-17 * 65) & 0xffffffff) ^ 0x12345678)
        self.assertEqual(ini_hash(b"\xff"), ((-17 * (0xffffffff - 0x8000000b)) & 0xffffffff) ^ 0x12345678)
        self.assertNotEqual(ini_hash(b"Key"), ini_hash(b"key"))

    def test_13_original_non_secret_ini(self):
        ini = KIniFile(FIXTURES["maps/江南区/罗浮山.ini"])
        self.assertEqual(ini.get_integer(b"Main", b"NpcSorts"), (1, 1))
        self.assertEqual(ini.get_integer(b"MAIN", b"NpcSorts", -1), (0, -1))
        self.assertEqual(ini.get_integer(b"NpcSort0", b"Number"), (1, 321))
        self.assertEqual(ini.get_string(b"NpcSort0", b"Name"), (1, b"\xc9\xbd\xd0\xdc"))

    def test_14_original_package_list(self):
        ini = KIniFile(FIXTURES["server_package.ini"])
        self.assertEqual(ini.get_string(b"Package", b"Path"), (1, b"\\data"))
        self.assertEqual(ini.get_string(b"Package", b"4"), (1, b"script_s.pak"))
        self.assertEqual(ini.get_string(b"Package", b"5", None), (0, b""))

    def test_15_new_safety_rejections(self):
        for data in (b"key_without_equals", b"k=x\0y"):
            with self.assertRaises(ValueError): KIniFile(data)
        with self.assertRaises(TypeError): KIniFile("k=x")
        for capacity in (0, -1, True, 999999999):
            with self.assertRaises(ValueError): KIniFile(b"").get_string(b"M", b"k", capacity=capacity)
        with self.assertRaises(ValueError): KIniFile(b"").get_string(b"a" * 64, b"k")
        with self.assertRaises(ValueError): atoi_defined(b"2147483648")
        self.assertEqual(atoi_defined(b"-2147483648"), -2147483648)
        with patch("config_reference.MAX_INPUT", 2):
            with self.assertRaises(ValueError): KIniFile(b"x=1")

    def test_29_hash_collision_uses_original_hash_identity(self):
        self.assertEqual(ini_hash(b"AA"), ini_hash(b"CR"))
        ini = KIniFile(b"AA=1\nCR=2")
        self.assertEqual(ini.get_integer(b"MAIN", b"AA"), (1, 2))
        self.assertEqual(ini.get_integer(b"MAIN", b"CR"), (1, 2))

    def test_30_section_line_is_clipped_to_63_bytes(self):
        section = b"[" + b"x" * 70 + b"]"
        ini = KIniFile(section + b"\nk=9")
        self.assertEqual(ini.get_integer(section[:63], b"k"), (1, 9))


class TabTests(unittest.TestCase):
    def test_16_one_based_and_three_statuses(self):
        tab = KTabFile(b"A\tB\r\nx\t\r\n")
        self.assertEqual(tab.get_string(1, 1), (1, b"A"))
        self.assertEqual(tab.get_string(2, 2, b"D"), (-1, b"D"))
        for row, col in [(0, 1), (1, 0), (-1, 1), (3, 1), (1, 3)]:
            self.assertEqual(tab.get_string(row, col, b"D"), (0, b"D"))

    def test_17_empty_lines_are_rows(self):
        tab = KTabFile(b"A\tB\r\n\r\nx\ty\r\n")
        self.assertEqual((tab.row_count, tab.column_count), (3, 2))
        self.assertEqual(tab.get_string(2, 2, b"D"), (-1, b"D"))
        self.assertEqual(tab.get_string(3, 1), (1, b"x"))

    def test_18_short_rows_are_dense_empty_cells(self):
        tab = KTabFile(b"A\nx\ty\tz\n")
        self.assertEqual(tab.column_count, 3)
        self.assertEqual(tab.get_string(1, 3, b"D"), (-1, b"D"))

    def test_19_eof_tab_is_not_a_new_cell(self):
        for data, expected in [(b"", (0, 0)), (b"a", (1, 1)), (b"a\t", (1, 1)),
                               (b"a\t\n", (1, 2)), (b"\n", (1, 1)), (b"\r\n", (1, 1)),
                               (b"a\tb\nc\td", (2, 2)), (b"a\n\rb", (3, 1))]:
            with self.subTest(data=data):
                tab = KTabFile(data)
                self.assertEqual((tab.row_count, tab.column_count), expected)

    def test_20_no_quotes_comments_or_whitespace_normalization(self):
        tab = KTabFile(b'A\tB\n;comment\t"x\ty"\n x \t y ')
        self.assertEqual(tab.column_count, 3)
        self.assertEqual(tab.get_string(2, 2), (1, b'"x'))
        self.assertEqual(tab.get_string(3, 1), (1, b" x "))

    def test_21_name_lookup_first_match_and_case_sensitive(self):
        tab = KTabFile(b"ID\tValue\nname\t1\nname\t2")
        self.assertEqual(tab.find_row(b"name"), 2)
        self.assertEqual(tab.find_row(b"ID"), 1)
        self.assertEqual(tab.find_row(b"NAME"), -1)
        self.assertEqual(tab.find_column(b"Value"), 2)
        self.assertEqual(tab.find_column(b"value"), -1)

    def test_22_name_lookup_uses_127_data_bytes(self):
        tab = KTabFile(b"x" * 128 + b"\n")
        self.assertEqual(tab.find_row(b"x" * 127), 1)
        self.assertEqual(tab.find_row(b"x" * 128), -1)

    def test_23_byte_truncation_and_invalid_encoding_preserved(self):
        tab = KTabFile(b"A\n\xc9\xbd\xff")
        self.assertEqual(tab.get_string(2, 1, capacity=2), (1, b"\xc9"))
        self.assertEqual(tab.get_string(2, 1), (1, b"\xc9\xbd\xff"))

    def test_24_original_collection_table(self):
        tab = KTabFile(FIXTURES["settings/task/collection/npc.txt"])
        self.assertEqual((tab.row_count, tab.column_count), (7, 4))
        self.assertEqual(tab.find_row(b"1002"), 5)
        self.assertEqual(tab.find_column(b"MapID"), 4)
        self.assertEqual(tab.get_string(5, 4), (1, b"100"))

    def test_25_original_blank_table_row(self):
        tab = KTabFile(FIXTURES["settings/task/killer/killer_mode.txt"])
        self.assertEqual((tab.row_count, tab.column_count), (38, 3))
        self.assertEqual(tab.get_string(2, 1, b"empty"), (-1, b"empty"))
        self.assertEqual(tab.get_string(3, 2), (1, b"1000"))

    def test_26_new_safety_rejections(self):
        with self.assertRaises(TypeError): KTabFile("x")
        with self.assertRaises(ValueError): KTabFile(b"x\0y")
        with self.assertRaises(ValueError): KTabFile(b"x").get_string(1, 1, capacity=0)
        with patch("config_reference.MAX_CELLS", 2):
            with self.assertRaises(ValueError): KTabFile(b"a\nb\tc")


class BackendTests(unittest.TestCase):
    def test_27_startup_loose_then_pack_and_override(self):
        self.assertEqual(backend_order(0), ("KAloneFile", "KPackFile"))
        self.assertEqual(backend_order(1), ("KPackFile", "KAloneFile"))
        self.assertEqual(backend_order(1, 1, 0), ("KAloneFile",))
        self.assertEqual(backend_order(1, 0, 1), ("KAloneFile",))

    def test_28_loose_ascii_retry_preserves_high_bytes(self):
        self.assertEqual(loose_attempts(b"Root\\A\xc9\xbd.INI"),
                         (b"Root/A\xc9\xbd.INI", b"root/a\xc9\xbd.ini"))


if __name__ == "__main__":
    unittest.main(verbosity=2)
