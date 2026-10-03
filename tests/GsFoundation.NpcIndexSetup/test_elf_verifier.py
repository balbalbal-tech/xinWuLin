#!/usr/bin/env python3
import copy,importlib.util,json,os,sys,unittest
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('index_verifier',ROOT/'tools/gs_npc_index_setup/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
CONTRACT=json.loads((ROOT/'docs/gs-foundation/npc-index-setup/evidence/index-setup-contract.json').read_text())

class TestContract(unittest.TestCase):
    def setUp(self):self.functions={x['entry']:copy.deepcopy(x['instructions']) for x in CONTRACT['functions']}
    def edit(self,site,op):
        for seq in self.functions.values():
            for row in seq:
                if row[0]==site:row[2]=op;return
        self.fail('missing instruction')
    def reject(self):
        with self.assertRaises(ValueError):v.analyze(self.functions)
    def test_01_actual_elf_matches_frozen(self):
        self.assertEqual(v.build(Path(os.environ['GS_ELF']),Path(os.environ.get('GS_DEPENDENCY_ROOT',ROOT))),CONTRACT)
    def test_02_all_dependency_hashes(self):self.assertEqual(v.verify_dependencies(Path(os.environ.get('GS_DEPENDENCY_ROOT',ROOT))),56)
    def test_03_exact_10_write_order(self):self.assertEqual(v.analyze(self.functions),CONTRACT['proof'])
    def test_04_only_44_target_bytes(self):
        written={o+i for _,o,n,_ in v.EXPECTED for i in range(n)};self.assertEqual(len(written),44)
        for o,n in [(8,4),(0x15c,4),(0x18e8,4),(0x144c,0x7a)]:self.assertTrue(written.isdisjoint(range(o,o+n)))
    def test_05_reject_shifted_child(self):self.edit(0x5ae41c,'add rdx,0x120');self.reject()
    def test_06_reject_other_owner(self):self.edit(0x5ae423,'mov rsi,0');self.reject()
    def test_07_reject_other_callee(self):self.edit(0x5ae429,'call 5e9e28');self.reject()
    def test_08_reject_old_field_read(self):self.edit(0x5e9e58,'mov rdx,QWORD PTR [rax]');self.reject()
    def test_09_reject_global_read(self):self.edit(0x5e9e58,'mov rdx,QWORD PTR [rip+0x8]');self.reject()
    def test_10_reject_changed_store(self):self.edit(0x5ae435,'mov DWORD PTR [rax+0x14dc],edx');self.reject()
    def test_11_reject_index_width(self):self.edit(0x5ae404,'mov QWORD PTR [rax+0xc],rdx');self.reject()
    def test_12_reject_branch(self):self.edit(0x5ae40b,'je 5ae43c');self.reject()
    def test_13_reject_missing_return(self):self.functions[0x5e9e48].pop();self.reject()
    def test_14_reject_extra_call(self):self.edit(0x5e9ea1,'call 5e9e48');self.reject()
    def test_15_reject_nonzero_clear(self):self.edit(0x5e9e63,'mov DWORD PTR [rax+0x8],1');self.reject()
    def test_16_no_exact_names_or_unproved_returns(self):
        self.assertTrue(all(not x['exactDynamicSymbols'] for x in CONTRACT['functions']));self.assertIsNone(CONTRACT['actualFunctionNames']);self.assertEqual(CONTRACT['proof']['globalReads'],[]);self.assertEqual(CONTRACT['proof']['objectReads'],[])

if __name__=='__main__':unittest.main(verbosity=2)
