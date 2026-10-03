#!/usr/bin/env python3
import copy,importlib.util,json,os,sys,unittest
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('template_verify',ROOT/'tools/gs_npc_template_query/verify_elf.py');v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
class StaticContract(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.elf=Path(os.environ['GS_ELF']);cls.dep=Path(os.environ.get('GS_DEPENDENCY_ROOT',str(ROOT)));cls.e,cls.f=v.load(cls.elf,cls.dep)
    def bad(self,pc,op):
        f=copy.deepcopy(self.f)
        for rows in f.values():
            for row in rows:
                if row[0]==pc:row[2]=op
        with self.assertRaises(ValueError):v.prove(f)
    def test_01_whole_contract(self):self.assertEqual(v.build(self.elf,self.dep),json.loads((v.EVIDENCE/'query-contract.json').read_text()))
    def test_02_original_unsigned_comparison(self):self.bad(0x45d3c6,'setl al')
    def test_03_full_dword_key(self):self.bad(0x45d3bc,'movzx edx,WORD PTR [rax]')
    def test_04_lower_bound_left_rule(self):self.bad(0x5d93d5,'jne 5d93f1')
    def test_05_actual_left_link(self):self.bad(0x5d93e6,'call 4d7cf8')
    def test_06_actual_right_link(self):self.bad(0x5d93f8,'call 4d7ce6')
    def test_07_exact_not_lower_bound_match(self):self.bad(0x5d88c2,'call 5d7e7c')
    def test_08_existence_inequality(self):self.bad(0x5d7e99,'sete al')
    def test_09_payload_after_key(self):self.bad(0x5f81cf,'add rax,0x0')
    def test_10_payload_node_offset(self):self.bad(0x5fe55b,'add rax,0x24')
    def test_11_manager_fallback_offset(self):self.bad(0x5f81d9,'add rax,0x30')
    def test_12_fallback_memset_extent(self):self.bad(0x5f6f42,'mov edx,0x170')
    def test_13_fallback_zero_value(self):self.bad(0x5f6f47,'mov esi,0xff')
    def test_14_header_row_excluded(self):self.bad(0x5f6fba,'mov DWORD PTR [rbp-0x20],0x1')
    def test_15_original_name_capacity(self):self.bad(0x5f7002,'mov r9d,0x40')
    def test_16_original_name_bound(self):self.bad(0x5f7040,'cmp eax,0x40')
    def test_17_row_not_key(self):self.bad(0x5f70db,'mov DWORD PTR [rbp-0x324],eax')
    def test_18_no_slash_hash_mode(self):self.bad(0x5f70bb,'mov edx,0x1')
    def test_19_value_copy_length(self):self.bad(0x5fe268,'mov r8d,0x170')
    def test_20_pair_key_first(self):self.bad(0x5fe257,'mov WORD PTR [rax],dx')
    def test_21_second_copy_payload_offset(self):self.bad(0x5fe309,'lea rbx,[rdx+0x8]')
    def test_22_duplicate_inserted_false(self):self.bad(0x5fe87f,'mov BYTE PTR [rbp-0x29],0x1')
    def test_23_duplicate_no_value_overwrite(self):self.bad(0x5fe89d,'mov DWORD PTR [rax],edx')
    def test_24_loader_caller_no_overwrite(self):self.bad(0x5f7d34,'mov DWORD PTR [rax],edx')
    def test_25_rebalance_not_omitted(self):self.bad(0x5fed84,'call 44b268')
    def test_26_count_after_rebalance(self):self.bad(0x5fed99,'mov QWORD PTR [rax+0x20],rdx')
    def test_27_copy_width_symbolic_cases(self):
        for c in v.prove(self.f)['copyExtentCases']:self.assertEqual(c['prefix']+c['qwords']*8+c['tail'],364)
    def test_28_unknowns_are_bounded_import_knowledge(self):
        p=v.build(self.elf,self.dep);self.assertFalse(p['originalLoaderCompleted']);self.assertFalse(p['originalStartupCompleted']);self.assertEqual(p['proof']['fragmentKnownOffsets'],[0,68]);self.assertEqual(p['proof']['fragmentUnknownOffsets'],[68,364])
    def test_29_correct_separate_numeric_getter(self):self.bad(0xf5b025,'cmp DWORD PTR [rbp-0x14],0x0')
if __name__=='__main__':unittest.main(verbosity=2)
