import importlib.util,json,os,tempfile,unittest,sys
sys.dont_write_bytecode=True
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('actor_pool_verifier',ROOT/'tools/gs_actor_pool/verify_elf.py')
v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
if not os.environ.get('GS_ELF'):raise RuntimeError('Set GS_ELF to approved static input')
ELF=Path(os.environ['GS_ELF']);READER=Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
RUNTIME=ROOT/'runtime/gs-foundation/actor-pool/static-tests';RUNTIME.mkdir(parents=True,exist_ok=True)
class Tests(unittest.TestCase):
    def test_determinism_and_frozen_artifact(self):
        a=v.build(ELF,READER);self.assertEqual(a,v.build(ELF,READER))
        self.assertEqual(a,(ROOT/'docs/gs-foundation/actor-pool/evidence/actor-pool-contract.json').read_text())
    def test_bad_elf(self):
        with tempfile.TemporaryDirectory(dir=RUNTIME) as d:
            p=Path(d)/'inert.bytes';p.write_bytes(b'not ELF')
            with self.assertRaisesRegex(ValueError,'unrecognized ELF SHA'):v.build(p,READER)
    def corrupt(self,a):
        old=v.CHECKS[a];v.CHECKS[a]=('90',old[1])
        try:
            with self.assertRaisesRegex(ValueError,'instruction mismatch'):v.build(ELF,READER)
        finally:v.CHECKS[a]=old
    def test_player_1800_300(self):self.corrupt(0x4b073c)
    def test_npc_configured_div10(self):self.corrupt(0x4b0894)
    def test_floor_quotient(self):self.corrupt(0x4babce)
    def test_block_reserved_zero(self):self.corrupt(0x4bc7e0)
    def test_npc_object_stride(self):self.corrupt(0x4bc8fb)
    def test_existing_blocks_first(self):self.corrupt(0x4d5fc7)
    def test_deferred_construction(self):self.corrupt(0x4d6069)
    def test_raw_lookup_not_membership(self):self.corrupt(0x4bb439)
    def test_release_membership(self):self.corrupt(0x4d5078)
    def test_identity_wrap_skip(self):self.corrupt(0x4b3b6d)
    def test_player_npc_shared_identity(self):self.corrupt(0x4cb404)
    def test_distinct_index_association(self):self.corrupt(0x4cb452)
    def test_reset_before_release(self):self.corrupt(0x5a9adf)
    def test_delayed_equal_not_cleanup(self):self.corrupt(0x6dcfe0)
    def test_native_call_target(self):
        old=v.CALLS[0x4d602a];v.CALLS[0x4d602a]=0
        try:
            with self.assertRaisesRegex(ValueError,'call mismatch'):v.build(ELF,READER)
        finally:v.CALLS[0x4d602a]=old
    def test_complete_allocator_hash(self):
        a=0x4d60ca;old=v.FUNCTIONS[a];v.FUNCTIONS[a]=(old[0],'0'*64)
        try:
            with self.assertRaisesRegex(ValueError,'function hash mismatch'):v.build(ELF,READER)
        finally:v.FUNCTIONS[a]=old
    def test_boundaries(self):
        r=json.loads(v.build(ELF,READER));self.assertEqual(r['pool']['playerUsableIndices'],1794)
        self.assertFalse(r['pool']['managedMissingBlockConsumesSlot']);self.assertFalse(r['pool']['managedMissingBlockConsumesIdentity'])
        self.assertFalse(r['identity']['skipsZero']);self.assertFalse(r['identity']['globallyUniqueClaim'])
        self.assertTrue(r['identity']['playerCopiesAssociatedNpcIdentity']);self.assertFalse(r['creation']['implemented'])
        self.assertFalse(r['cleanup']['implemented']);self.assertTrue(r['cleanup']['equalityDoesNotProveCleanupExecuted'])
        self.assertFalse(r['boundaries']['networkOrAuthenticationBinding']);self.assertFalse(r['boundaries']['heartbeatBinding'])
if __name__=='__main__':unittest.main(verbosity=2)
