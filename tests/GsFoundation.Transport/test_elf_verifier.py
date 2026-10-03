import importlib.util
import os
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location('envelope_verifier', ROOT / 'tools/gs_envelope/verify_elf.py')
v = importlib.util.module_from_spec(spec)
spec.loader.exec_module(v)
if not os.environ.get('GS_ELF'):
    raise RuntimeError('Set GS_ELF to the approved local ELF data file')
ELF = Path(os.environ['GS_ELF'])
PARSER = Path(os.environ.get('GS_NETWORK_VERIFIER', ROOT / 'tools/gs_network/verify_elf.py'))


class EvidenceTests(unittest.TestCase):
    def test_deterministic_report(self):
        report = v.build(ELF, PARSER)
        self.assertEqual(report, v.build(ELF, PARSER))
        self.assertEqual(report, (ROOT / 'docs/gs-foundation/envelope/evidence/envelope-evidence.json').read_text())

    def test_wrong_input_hash(self):
        with tempfile.TemporaryDirectory(dir=ROOT) as d:
            p = Path(d) / 'inert.bytes'
            p.write_bytes(b'not the approved ELF')
            with self.assertRaisesRegex(ValueError, 'unrecognized ELF SHA'):
                v.build(p, PARSER)

    def mutate_check(self, address, code):
        old = v.CHECKS[address]
        v.CHECKS[address] = (code, old[1])
        try:
            with self.assertRaisesRegex(ValueError, 'instruction mismatch'):
                v.build(ELF, PARSER)
        finally:
            v.CHECKS[address] = old

    def test_identify_position_width4(self): self.mutate_check(0x4ab065, '488b45d04883c005')
    def test_identify_position_width2(self): self.mutate_check(0x4ab06f, '488b45d84883c003')
    def test_header_availability_branch(self): self.mutate_check(0x4aacb3, '90')
    def test_unsigned_capacity_check(self): self.mutate_check(0x4aada4, '90')
    def test_header_cursor_commit(self): self.mutate_check(0x4aafa3, '90')
    def test_payload_cursor_commit(self): self.mutate_check(0x4ab032, '90')

    def test_recv_slot(self):
        old = v.RECV_SLOT
        v.RECV_SLOT = 0
        try:
            with self.assertRaisesRegex(ValueError, 'receive vtable slot mismatch'):
                v.build(ELF, PARSER)
        finally:
            v.RECV_SLOT = old

    def test_copy_call(self):
        old = v.CALLS[0x4ab017]
        v.CALLS[0x4ab017] = 0
        try:
            with self.assertRaisesRegex(ValueError, 'call mismatch'):
                v.build(ELF, PARSER)
        finally:
            v.CALLS[0x4ab017] = old


if __name__ == '__main__':
    unittest.main(verbosity=2)
