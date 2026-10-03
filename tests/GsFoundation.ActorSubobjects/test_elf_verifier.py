import importlib.util,json,os,tempfile,unittest,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('subobject_verifier',ROOT/'tools/gs_actor_subobjects/verify_elf.py')
v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
if not os.environ.get('GS_ELF'):raise RuntimeError('Set GS_ELF to approved static input')
ELF=Path(os.environ['GS_ELF']);READER=Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
RUNTIME=ROOT/'runtime/gs-foundation/actor-subobjects/static-tests';RUNTIME.mkdir(parents=True,exist_ok=True)
class Tests(unittest.TestCase):
    def test_determinism(self):
        a=v.build(ELF,READER);self.assertEqual(a,v.build(ELF,READER))
        self.assertEqual(a,(ROOT/'docs/gs-foundation/actor-subobjects/evidence/actor-subobjects-contract.json').read_text())
    def test_wrong_elf(self):
        with tempfile.TemporaryDirectory(dir=RUNTIME) as d:
            p=Path(d)/'inert.bytes';p.write_bytes(b'not approved ELF')
            with self.assertRaisesRegex(ValueError,'unrecognized ELF SHA'):v.build(p,READER)
    def corrupt(self,a):
        old=v.CHECKS[a];v.CHECKS[a]=('90',old[1])
        try:
            with self.assertRaisesRegex(ValueError,'instruction mismatch'):v.build(ELF,READER)
        finally:v.CHECKS[a]=old
    def test_owner_exact_seven_stores(self):self.corrupt(0x5e9e54)
    def test_null_owner_wrapper(self):self.corrupt(0x5e9e34)
    def test_two_indices_before_owner(self):self.corrupt(0x5ae3fd)
    def test_self_and_third_index_after_owner(self):self.corrupt(0x5ae414)
    def test_reset_cannot_skip_attributes(self):self.corrupt(0x5a998c)
    def test_prepare_exact_owner_callee(self):self.corrupt(0x5a9869)
    def test_attribute_zero_fill_extent(self):self.corrupt(0x606d84)
    def test_prepare_clears_nontrivial_containers(self):self.corrupt(0x606e51)
    def test_reset_flag_one(self):self.corrupt(0x606eef)
    def test_flag_clear_before_callback(self):self.corrupt(0x606f0d)
    def test_unlink_and_virtual_cleanup(self):self.corrupt(0x606f44)
    def test_attribute_ten_after_fill(self):self.corrupt(0x60707c)
    def test_flag_one_is_not_noop(self):self.corrupt(0x60df75)
    def test_event_attach_already_bound(self):self.corrupt(0xb17248)
    def test_event_cleanup_null_branch(self):self.corrupt(0xb17287)
    def test_event_factory_not_bypassed(self):self.corrupt(0xb172f5)
    def test_full_pure_function_hash(self):
        old=v.FUNCTIONS[0x5e9e48];v.FUNCTIONS[0x5e9e48]=(old[0],'0'*64)
        try:
            with self.assertRaisesRegex(ValueError,'function hash mismatch'):v.build(ELF,READER)
        finally:v.FUNCTIONS[0x5e9e48]=old
    def test_changed_call_target(self):
        old=v.CALL_INVENTORY[0];v.CALL_INVENTORY[0]=(old[0],old[1],old[2],0)
        try:
            with self.assertRaisesRegex(ValueError,'call inventory fingerprint'):v.build(ELF,READER)
        finally:v.CALL_INVENTORY[0]=old
    def test_missing_call_row_rejected(self):
        old=v.CALL_INVENTORY.pop()
        try:
            with self.assertRaisesRegex(ValueError,'call inventory fingerprint'):v.build(ELF,READER)
        finally:v.CALL_INVENTORY.append(old)
    def test_contract_limits(self):
        r=json.loads(v.build(ELF,READER));h=r['ownerHelper'];self.assertEqual(h['lastByteWrittenInclusive'],31)
        self.assertFalse(h['readsOldState']);self.assertFalse(h['dereferencesOwner']);self.assertFalse(h['typeNameEstablished'])
        self.assertEqual([x['width'] for x in h['orderedWrites']],[8,4,4,4,4,4,4])
        self.assertFalse(r['indexSetup']['indexAdmissionChecks']);self.assertFalse(r['indexSetup']['poolMembershipEstablished'])
        self.assertFalse(r['attributeReset']['implemented']);self.assertFalse(r['attributePrepare']['implemented'])
        self.assertTrue(r['attributePrepare']['eventOwnerAttach']['nullArgumentAccepted'])
        self.assertFalse(any(r['boundaries'].values()))
if __name__=='__main__':unittest.main(verbosity=2)
