"""Synthetic guard tests. No original game data or build is required."""
from pathlib import Path
import hashlib
import importlib.util
import json
import tempfile
import unittest

spec = importlib.util.spec_from_file_location("recovery_verify", Path(__file__).with_name("verify-inputs.py"))
verify = importlib.util.module_from_spec(spec)
spec.loader.exec_module(verify)


class VerifierTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name) / "source"
        self.root.mkdir()
        self.data = b"synthetic\x00bytes\xff\n"
        (self.root / "input.bin").write_bytes(self.data)
        self.row = {"path": "input.bin", "bytes": len(self.data), "gitBlob": verify.git_blob(self.data),
                    "sha256": hashlib.sha256(self.data).hexdigest()}

    def test_exact_identity_and_no_mutation(self):
        self.assertEqual(verify.verify_rows(self.root, [self.row]), 1)
        self.assertEqual((self.root / "input.bin").read_bytes(), self.data)

    def test_same_length_bit_flip(self):
        (self.root / "input.bin").write_bytes(b"X" + self.data[1:])
        with self.assertRaises(ValueError):
            verify.verify_rows(self.root, [self.row])

    def test_wrong_length(self):
        with self.assertRaises(ValueError):
            verify.verify_rows(self.root, [{**self.row, "bytes": len(self.data) + 1}])

    def test_wrong_sha256(self):
        with self.assertRaises(ValueError):
            verify.verify_rows(self.root, [{**self.row, "sha256": "0" * 64}])

    def test_wrong_git_oid(self):
        with self.assertRaises(ValueError):
            verify.verify_rows(self.root, [{**self.row, "gitBlob": "0" * 40}])

    def test_missing_file(self):
        with self.assertRaises(FileNotFoundError):
            verify.verify_rows(self.root, [{**self.row, "path": "missing.bin"}])

    def test_duplicate_rows(self):
        with self.assertRaises(ValueError):
            verify.validate_rows([self.row, self.row])

    def test_path_guards(self):
        for name in ["", "/absolute", "../escape", "a/../escape", "./file", "a//b", "a\\b", "C:/file", "a\0b"]:
            with self.subTest(name=name), self.assertRaises(ValueError):
                verify.under(self.root, name)

    def test_symlink_escape(self):
        outside = self.root.parent / "outside"
        outside.write_bytes(self.data)
        (self.root / "link").symlink_to(outside)
        with self.assertRaises(ValueError):
            verify.under(self.root, "link")

    def test_duplicate_json_keys(self):
        path = self.root / "duplicate.json"
        path.write_text('{"key": 1, "key": 2}')
        with self.assertRaises(ValueError):
            verify.load_json(path)

    def test_invalid_hash_or_size(self):
        for replacement in [{"bytes": -1}, {"bytes": True}, {"gitBlob": "G" * 40}, {"sha256": "a" * 63}]:
            with self.subTest(replacement=replacement), self.assertRaises(ValueError):
                verify.validate_rows([{**self.row, **replacement}])

    def test_output_guards(self):
        for output in [self.root, self.root / "new", self.root.parent]:
            with self.subTest(output=output), self.assertRaises(ValueError):
                verify.new_output(output, [self.root])

    def test_separate_new_output_is_not_created(self):
        output = self.root.parent / "output"
        self.assertEqual(verify.new_output(output, [self.root]), output)
        self.assertFalse(output.exists())

    def test_json_round_trip(self):
        path = self.root / "metadata.json"
        path.write_text(json.dumps([self.row]))
        self.assertEqual(verify.load_json(path), [self.row])


if __name__ == "__main__":
    unittest.main(verbosity=2)
