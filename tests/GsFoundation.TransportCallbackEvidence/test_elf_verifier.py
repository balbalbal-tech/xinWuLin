import importlib.util
import json
import os
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location('callback_verifier', ROOT / 'tools/gs_transport_callbacks/verify_elf.py')
v = importlib.util.module_from_spec(spec)
spec.loader.exec_module(v)
if not os.environ.get('GS_ELF'):
    raise RuntimeError('Set GS_ELF to the approved local ELF data file')
ELF = Path(os.environ['GS_ELF'])
PARSER = Path(os.environ.get('GS_NETWORK_VERIFIER', ROOT / 'tools/gs_network/verify_elf.py'))


class CallbackEvidenceTests(unittest.TestCase):
    def test_deterministic_report(self):
        actual = v.build(ELF, PARSER)
        self.assertEqual(actual, v.build(ELF, PARSER))
        self.assertEqual(actual, (ROOT / 'docs/gs-foundation/transport-callback-contract/evidence/callback-contract.json').read_text())

    def test_wrong_input_hash(self):
        with tempfile.TemporaryDirectory(dir=ROOT) as d:
            p = Path(d) / 'inert-input.bytes'
            p.write_bytes(b'not an approved ELF')
            with self.assertRaisesRegex(ValueError, 'unrecognized ELF SHA'):
                v.build(p, PARSER)

    def corrupt_instruction(self, address, new_bytes):
        old = v.CHECKS[address]
        v.CHECKS[address] = (new_bytes, old[1])
        try:
            with self.assertRaisesRegex(ValueError, 'instruction mismatch'):
                v.build(ELF, PARSER)
        finally:
            v.CHECKS[address] = old

    def test_decoder_missing_call_is_not_replaced(self):
        self.corrupt_instruction(0x4ad155, '488b45e84889ce4889c7e800000000c9c3')

    def test_identify_null_guard(self): self.corrupt_instruction(0x4ad3c4, '90')
    def test_identify_mismatch_before_state_write(self): self.corrupt_instruction(0x4ad412, '90')
    def test_arithmetic_coefficient_bytes(self): self.corrupt_instruction(0x4ad42d, '69c001000000')
    def test_precall_identify_snapshot_selection(self): self.corrupt_instruction(0x4ab10f, '90')
    def test_failure_restores_both_states(self): self.corrupt_instruction(0x4ab20b, '90')
    def test_setup_state_copy(self): self.corrupt_instruction(0x4aa377, '90')

    def test_original_symbol_extent_and_hash(self):
        name = '_Z13KSG_DecodeBufmPhPj'
        old = v.SYMBOLS[name]
        v.SYMBOLS[name] = (old[0], old[1], '0' * 64)
        try:
            with self.assertRaisesRegex(ValueError, 'bounded callback code hash mismatch'):
                v.build(ELF, PARSER)
        finally:
            v.SYMBOLS[name] = old

    def test_relocation_rejects_invented_decoder(self):
        old = v.BINDINGS[0x1e8e3f8]
        v.BINDINGS[0x1e8e3f8] = 'invented_always_success_decoder'
        try:
            with self.assertRaisesRegex(ValueError, 'callback relocation mismatch'):
                v.build(ELF, PARSER)
        finally:
            v.BINDINGS[0x1e8e3f8] = old

    def test_unimplemented_security_boundary_preserved(self):
        report = json.loads(v.build(ELF, PARSER))
        self.assertFalse(report['verifyIdentifyContract']['identityAuthenticationEstablished'])
        self.assertFalse(report['decodeBufContract']['nestedDecodeCallInPinnedBody'])
        self.assertFalse(report['decodeBufContract']['payloadReadOrWriteInPinnedBody'])
        self.assertEqual(report['recvStateContract']['identifySuccessConvention'], 'zero')
        self.assertEqual(report['recvStateContract']['decodeSuccessConvention'], 'nonzero low32')
        self.assertFalse(report['recvStateContract']['failureRewindsReceiveCursor'])
        self.assertEqual(report['setupStateBoundary']['handshakeImplementationStatus'], 'UNSUPPORTED')
        self.assertFalse(report['boundaries']['callbacksImplemented'])
        self.assertFalse(report['boundaries']['realKeysPasswordsTokensCollected'])
        self.assertTrue(report['boundaries']['allManagedEnvelopeOutputsRemainUnverified'])


if __name__ == '__main__':
    unittest.main(verbosity=2)
