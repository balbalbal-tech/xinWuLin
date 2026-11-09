import gzip
import importlib.util
from pathlib import Path
import unittest
from unittest.mock import patch

spec = importlib.util.spec_from_file_location('audit', Path(__file__).with_name('audit.py'))
audit = importlib.util.module_from_spec(spec)
spec.loader.exec_module(audit)
ROOT = Path(__file__).resolve().parents[2]


class AuditTests(unittest.TestCase):
    def test_identity(self):
        self.assertEqual(audit.verified(b'abc', 3, audit.sha(b'abc'), 'identity'), b'abc')
        for data, size, digest in ((b'abd', 3, audit.sha(b'abc')), (b'abc', 2, audit.sha(b'abc'))):
            with self.assertRaisesRegex(ValueError, 'identity'):
                audit.verified(data, size, digest, 'identity')

    def test_expansion_exact_and_rejection(self):
        raw = b'audit sample'
        packed = gzip.compress(raw)
        self.assertEqual(audit.expand(packed, len(raw), audit.sha(raw)), raw)
        for size in (len(raw) - 1, len(raw) + 1):
            with self.assertRaisesRegex(ValueError, 'expanded_identity'):
                audit.expand(packed, size, audit.sha(raw))
        for size in (0, audit.MAX_EXPANDED + 1):
            with self.assertRaisesRegex(ValueError, 'expanded_budget'):
                audit.expand(packed, size, audit.sha(raw))

    def test_repository_closure(self):
        report = audit.audit(ROOT)
        self.assertEqual(report['configuredDirectoryDefinitions'], 87)
        self.assertEqual(len(report['families']), 5)
        self.assertEqual(sum(r['configuredDirectoryRows'] for r in report['families']), 87)
        self.assertGreater(report['verifiedPhysicalRows'], 10000)
        self.assertTrue(all(r['sourceUrl'].startswith('https://github.com/balbalbal-tech/gs/blob/') for r in report['families']))

    def test_corrupt_repository_inputs(self):
        cases = [('config/item-configuration/chunks/part-000.bin', 'part_identity'),
                 ('server-business/Online/CombatTestItems/Resources/configured-equipment-definitions-1.v1.json', 'directory_chunk_identity'),
                 ('server-business/Online/CombatTestItems/Resources/original/settings/item/weapon.txt', 'original_table_identity')]
        original = Path.read_bytes
        for suffix, error in cases:
            with self.subTest(suffix=suffix):
                hits = []
                def corrupted(path):
                    data = original(path)
                    if path == ROOT / suffix:
                        hits.append(path)
                        return bytes([data[0] ^ 1]) + data[1:]
                    return data
                with patch.object(Path, 'read_bytes', corrupted), self.assertRaisesRegex(ValueError, error):
                    audit.audit(ROOT)
                self.assertEqual(len(hits), 1)


if __name__ == '__main__':
    unittest.main()
