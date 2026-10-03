#!/usr/bin/env python3
import copy,importlib.util,json,os,sys,unittest
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('registry_verify',ROOT/'tools/gs_identity_registry/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
class ContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.elf=Path(os.environ['GS_ELF']);cls.dep=Path(os.environ.get('GS_DEPENDENCY_ROOT',str(ROOT)));cls.e,cls.f=v.load(cls.elf,cls.dep)
    def changed(self,pc,op):
        f=copy.deepcopy(self.f)
        for rows in f.values():
            for row in rows:
                if row[0]==pc:row[2]=op;return f
        raise AssertionError('missing instruction')
    def bad_witness(self,pc,op):
        with self.assertRaises(ValueError):v.prove_witnesses(self.changed(pc,op))
    def bad_ctor(self,pc,op):
        with self.assertRaises(ValueError):v.normal_constructor_writes(self.changed(pc,op))
    def test_01_full_static_contract_and_all_dependencies(self):
        actual=v.build(self.elf,self.dep);expected=json.loads((ROOT/'docs/gs-foundation/identity-registry/evidence/registry-contract.json').read_text());self.assertEqual(json.loads(json.dumps(actual)),expected)
    def test_02_constructor_exact_nine_writes(self):
        p=v.normal_constructor_writes(self.f);self.assertEqual(len(p['orderedWrites']),9);self.assertEqual(p['orderedWrites'][-2][3],('this',8));self.assertEqual(p['orderedWrites'][-1][3],('this',8))
    def test_03_constructor_preserves_twelve_bounded_unknown_bytes(self):
        self.assertEqual(v.normal_constructor_writes(self.f)['sourceUnwrittenOffsets'],[0,1,2,3,4,5,6,7,12,13,14,15])
    def test_04_reject_changed_count_initializer(self):self.bad_ctor(0x4d6d12,'mov QWORD PTR [rax+0x28],0x1')
    def test_05_reject_sentinel_null_substitute(self):self.bad_ctor(0x4d7da3,'mov QWORD PTR [rax+0x18],0x0')
    def test_06_reject_different_sentinel_address(self):self.bad_ctor(0x4d7d9b,'lea rdx,[rax+0x10]')
    def test_07_reject_unwritten_padding_zero(self):self.bad_ctor(0x4d6ce3,'mov DWORD PTR [rax+0x0],0x0')
    def test_08_reject_wrong_store_width(self):self.bad_ctor(0x4d6ce3,'mov QWORD PTR [rax+0x8],0x0')
    def test_09_reject_unknown_constructor_call(self):self.bad_ctor(0x4d6cda,'call 606ee2')
    def test_10_reject_conditional_fresh_shortcut(self):self.bad_ctor(0x4d6d26,'je 4d6d47')
    def test_11_reject_unknown_register_value(self):self.bad_ctor(0x4d7da3,'mov QWORD PTR [rax+0x18],r8')
    def test_12_reject_signed_comparator(self):self.bad_witness(0x45d3c6,'setl al')
    def test_13_reject_qword_key_comparison(self):self.bad_witness(0x45d3bc,'mov rdx,QWORD PTR [rax]')
    def test_14_reject_reversed_query_branch(self):self.bad_witness(0x4d6b69,'jne 4d6b85')
    def test_15_reject_wrong_left_child(self):self.bad_witness(0x4d6d78,'mov rax,QWORD PTR [rax+0x18]')
    def test_16_reject_wrong_right_child(self):self.bad_witness(0x4d6d66,'mov rax,QWORD PTR [rax+0x10]')
    def test_17_reject_exact_key_reinsertion_branch(self):self.bad_witness(0x4d4ced,'jne 4d4d28')
    def test_18_reject_nonzero_new_mapped_value(self):self.bad_witness(0x4d4cef,'mov DWORD PTR [rbp-0x14],0x1')
    def test_19_reject_count_before_rebalance_call(self):self.bad_witness(0x4d799c,'call 4d79b1')
    def test_20_reject_wrong_count_store(self):self.bad_witness(0x4d79b1,'mov QWORD PTR [rax+0x20],rdx')
    def test_21_reject_wrong_duplicate_hint_return(self):self.bad_witness(0x4d6aed,'mov rax,QWORD PTR [rbp-0xa8]')
    def test_22_reject_cleanup_left_before_right(self):self.bad_witness(0x4d5b97,'call 4d6d6c')
    def test_23_reject_cleanup_missing_node_release(self):self.bad_witness(0x4d5bcc,'call 4d6d50')
    def test_24_all_three_imports_are_unresolved_body_boundaries(self):
        for p,s in [(0x44c058,'_ZSt29_Rb_tree_insert_and_rebalancebPSt18_Rb_tree_node_baseS0_RS_'),(0x44bff8,'_ZSt18_Rb_tree_decrementPKSt18_Rb_tree_node_base'),(0x44bd58,'_ZSt18_Rb_tree_incrementPKSt18_Rb_tree_node_base')]:self.assertFalse(v.verify_import(self.e,p,s)['bodyProvided'])
    def test_25_reject_wrong_import_symbol(self):
        with self.assertRaises(ValueError):v.verify_import(self.e,0x44c058,'always_true')
    def test_26_no_stateful_comparator_read(self):self.bad_witness(0x45d3ac,'mov rax,QWORD PTR [rdi]')
if __name__=='__main__':unittest.main(verbosity=2)
