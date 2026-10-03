#!/usr/bin/env python3
import copy,importlib.util,json,os,sys,unittest
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('prefix_verify',ROOT/'tools/gs_npc_creation_prefix/verify_elf.py');v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
class ContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.elf=Path(os.environ['GS_ELF']);cls.dep=Path(os.environ.get('GS_DEPENDENCY_ROOT',str(ROOT)));cls.e,cls.f=v.load(cls.elf,cls.dep)
    def bad(self,pc,op):
        f=copy.deepcopy(self.f)
        for rows in f.values():
            for row in rows:
                if row[0]==pc:row[2]=op
        with self.assertRaises(ValueError):v.prove(f)
    def test_01_full_contract_and_dependencies(self):self.assertEqual(v.build(self.elf,self.dep),json.loads((ROOT/'docs/gs-foundation/npc-creation-prefix/evidence/prefix-contract.json').read_text()))
    def test_02_nonzero_prefix_call_order(self):self.assertEqual(v.prove(self.f)['nonzeroIndexOrder'],[0x4caaa6,0x4caab2,0x4caac2,0x4caace,0x4caaeb,0x4caaf3,0x4cab1a])
    def test_03_separate_exact_fixed_path_owners(self):
        p=v.build(self.elf,self.dep)['fixedNpcOwnerRelations'];self.assertEqual(p['receiverRelativeToGlobal']+p['registryRelativeToReceiver'],p['registryRelativeToGlobal']);self.assertEqual(p['registryRelativeToGlobal'],0x12a8a8);self.assertEqual(p['poolRelativeToGlobal'],0x12a9e8);self.assertEqual(p['counterRelativeToGlobal'],0x12ef0c)
    def test_04_reject_player_pool_substitution(self):self.bad(0x4caa1b,'mov rax,QWORD PTR [rax+0x12a9e0]')
    def test_05_reject_fake_allocated_root(self):self.bad(0x4d5267,'mov QWORD PTR [rax],0x0')
    def test_06_reject_missing_pool_out_pointer(self):self.bad(0x4caa26,'mov esi,0x0')
    def test_07_reject_inverted_full_branch(self):self.bad(0x4caa38,'je 4caa9a')
    def test_08_reject_full_diagnostic_skip(self):self.bad(0x4caa49,'call 4d527c')
    def test_09_reject_counter_before_index_call(self):self.bad(0x4caaa6,'call 4cbb32')
    def test_10_reject_root_identity_skip(self):self.bad(0x4caac2,'call 4b9eca')
    def test_11_reject_shadow_key_read(self):self.bad(0x4caace,'call 4d48bc')
    def test_12_reject_registry_offset_conflation(self):self.bad(0x4caada,'lea rdx,[rax+0x12a8a8]')
    def test_13_reject_template_before_mapping(self):self.bad(0x4caaeb,'call 5ad3f6')
    def test_14_reject_missing_caller_index_overwrite(self):self.bad(0x4caaf3,'mov DWORD PTR [rax],0x0')
    def test_15_reject_minus_one_flag_change(self):self.bad(0x4caaf5,'cmp DWORD PTR [rbp-0x3c],0x0')
    def test_16_reject_wrong_template_kind_argument(self):self.bad(0x4cab0b,'mov ecx,DWORD PTR [rbp+0x18]')
    def test_17_reject_default_zero_seed(self):self.bad(0x4b0945,'mov DWORD PTR [rax+0x12ef0c],0x0')
    def test_18_reject_pool_word14_as_identity(self):self.bad(0x4b3b7d,'mov DWORD PTR [rax+0x14],edx')
    def test_19_reject_wrong_skip_mask(self):self.bad(0x4b3b93,'and eax,0x7fe')
    def test_20_reject_conditional_second_store_skip(self):self.bad(0x4b3b9a,'je 4b3bb9')
    def test_21_reject_template_failure_fake_local_release(self):self.bad(0x4cab7d,'call 4d5000')
    def test_22_reject_cleanup_without_registry_erase(self):self.bad(0x4ca4e7,'call 5a998c')
    def test_23_reject_cleanup_without_reset(self):self.bad(0x4ca4f3,'call 4d5000')
    def test_24_reject_cleanup_flag_change(self):self.bad(0x4cab73,'mov edx,0x1')
    def test_25_reject_receiver_changed_in_wrapper(self):self.bad(0x4cb2da,'mov rdi,rbx')
    def test_26_reject_GOT_owner_substitution(self):
        with self.assertRaises(ValueError):v.got_symbol(self.e,0x4cbb3e,'g_GlobalVariable')
    def test_27_whole_global_initializer_is_unclosed(self):
        p=v.build(self.elf,self.dep)['sourceSeed'];self.assertFalse(p['wholeInitializerClosed']);self.assertEqual(p['value'],10000);self.assertEqual(p['opaqueGlobalArgumentCallSite'],0x4b013a)
if __name__=='__main__':unittest.main(verbosity=2)
