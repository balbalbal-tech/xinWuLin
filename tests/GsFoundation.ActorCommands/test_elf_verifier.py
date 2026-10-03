import importlib.util,json,os,tempfile,unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('actor_commands_verifier',ROOT/'tools/gs_actor_commands/verify_elf.py')
v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
if not os.environ.get('GS_ELF'):raise RuntimeError('Set GS_ELF to the approved input')
ELF=Path(os.environ['GS_ELF']);READER=Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
class EvidenceTests(unittest.TestCase):
    def test_deterministic_report(self):
        a=v.build(ELF,READER);self.assertEqual(a,v.build(ELF,READER))
        self.assertEqual(a,(ROOT/'docs/gs-foundation/actor-commands/evidence/actor-command-contract.json').read_text())
    def test_wrong_elf(self):
        with tempfile.TemporaryDirectory(dir=ROOT) as d:
            p=Path(d)/'inert.bytes';p.write_bytes(b'not the approved ELF')
            with self.assertRaisesRegex(ValueError,'unrecognized ELF SHA'):v.build(p,READER)
    def corrupt(self,a):
        old=v.CHECKS[a];v.CHECKS[a]=('90',old[1])
        try:
            with self.assertRaisesRegex(ValueError,'instruction mismatch'):v.build(ELF,READER)
        finally:v.CHECKS[a]=old
    def test_signed_capacity(self):self.corrupt(0x5daa18)
    def test_tail_modulo(self):self.corrupt(0x5daa24)
    def test_slot_stride(self):self.corrupt(0x5daa6f)
    def test_pop_clears_kind_only(self):self.corrupt(0x5daadc)
    def test_clear_retains_slots(self):self.corrupt(0x5dab32)
    def test_head_wrap(self):self.corrupt(0x5dab50)
    def test_six_word_stores(self):self.corrupt(0x5acc3f)
    def test_queued_packet_extra_fields(self):self.corrupt(0x663c62)
    def test_consumer_pops_before_later_validation(self):self.corrupt(0x5af425)
    def test_later_consumer_failure(self):self.corrupt(0x5af499)
    def test_constructor_only_resets(self):
        old=v.CALLS[0x5da9fb];v.CALLS[0x5da9fb]=0
        try:
            with self.assertRaisesRegex(ValueError,'call mismatch'):v.build(ELF,READER)
        finally:v.CALLS[0x5da9fb]=old
    def test_original_handler_symbol(self):
        key=next(iter(v.SYMBOLS));old=v.SYMBOLS[key];v.SYMBOLS[key]=(old[0],old[1]+1)
        try:
            with self.assertRaisesRegex(ValueError,'original handler symbol mismatch'):v.build(ELF,READER)
        finally:v.SYMBOLS[key]=old
    def test_runtime_boundary(self):
        p=json.loads(v.build(ELF,READER))
        self.assertEqual(p['queue']['capacity'],5);self.assertEqual(p['queue']['wordOffsets'],[0,4,8,12,16,20])
        self.assertFalse(p['upperAdmission']['implemented']);self.assertTrue(p['upperAdmission']['preFullCheckMayHaveOpaqueEffects'])
        self.assertTrue(p['consumer']['popDoesNotProveExecution']);self.assertFalse(p['consumer']['schedulingAndBusinessExecutionImplemented'])
        self.assertFalse(p['boundaries']['networkPortOrRawPacketAdapter']);self.assertFalse(p['boundaries']['liveActorOrRuntimeBinding'])
if __name__=='__main__':unittest.main(verbosity=2)
