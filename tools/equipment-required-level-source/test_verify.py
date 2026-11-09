import importlib.util
from pathlib import Path
import unittest
from unittest.mock import patch

spec = importlib.util.spec_from_file_location('verify', Path(__file__).with_name('verify.py'))
v = importlib.util.module_from_spec(spec)
spec.loader.exec_module(v)


class LevelEvidenceTests(unittest.TestCase):
    def test_empty_vs_authored_zero_and_narrowing(self):
        blank, zero = v.initial_write(''), v.initial_write('0')
        self.assertIsNone(blank['parsedInt32'])
        self.assertEqual(zero['parsedInt32'], 0)
        self.assertEqual(blank['getterInt32'], 0)
        for raw, bits in [('0', 0), ('65535', 65535), ('65536', 0), ('-1', 65535), ('2147483647', 65535), ('-2147483648', 0)]:
            self.assertEqual(v.initial_write(raw)['initialUnsigned16Bits'], bits)

    def test_no_implicit_numeric_expansion(self):
        for raw in [' ', '+1', '01', '-0', '1x', '１', '2147483648', '-2147483649', '\x00']:
            with self.subTest(raw=raw), self.assertRaises(ValueError):
                v.initial_write(raw)

    def test_archived_instruction_bytes(self):
        memory = v.machine_bytes('  100: 66 89 90 8c 00 00 00 mov WORD PTR [rax+0x8c],dx\n  107: 90 nop')
        self.assertEqual(v.region(memory, 0x100, 0x108).hex(), '6689908c00000090')
        with self.assertRaisesRegex(ValueError, 'incomplete_disassembly'):
            v.region(memory, 0x100, 0x109)
        with self.assertRaisesRegex(ValueError, 'conflicting_disassembly_byte'):
            v.machine_bytes('  100: 90 nop\n  100: 91 xchg')
        pin = {'start': '0x100', 'endExclusive': '0x108', 'bytes': 8, 'sha256': v.sha(v.region(memory, 0x100, 0x108))}
        v.verify_function(memory, pin)
        memory[0x103] ^= 1
        with self.assertRaisesRegex(ValueError, 'function_identity'):
            v.verify_function(memory, pin)

    def test_real_source_proof(self):
        report = v.verify(v.ROOT)
        self.assertEqual(report['emptyLevelRows'], 843)
        self.assertEqual([(t['family'], t['emptyLevelRows']) for t in report['tables']], [('weapon', 0), ('cloth', 357), ('cap', 276), ('shoe', 210), ('ring', 0)])
        self.assertEqual(len(report['verifiedFunctions']), 7)
        self.assertTrue(all(e['raw'] == '' and e['parsedInt32'] is None and e['initialUnsigned16Bits'] == 0 for e in report['blankLevelEvidence']))
        self.assertFalse(report['runtimeAdmissionChanged'])

    def test_changed_original_table_rejected(self):
        original = Path.read_bytes
        target = v.ROOT / 'server-business/Online/CombatTestItems/Resources/original/settings/item/cloth.txt'
        hits = []
        def changed(path):
            data = original(path)
            if path == target:
                hits.append(path)
                return bytes([data[0] ^ 1]) + data[1:]
            return data
        with patch.object(Path, 'read_bytes', changed), self.assertRaisesRegex(ValueError, 'original_table_identity'):
            v.verify(v.ROOT)
        self.assertEqual(len(hits), 1)


if __name__ == '__main__':
    unittest.main()
