#!/usr/bin/env python3
import copy,importlib.util,json,os,sys,unittest
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('identity_verifier',ROOT/'tools/gs_npc_identity_store/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
C=json.loads((ROOT/'docs/gs-foundation/npc-identity-store/evidence/identity-contract.json').read_text())

class TestIdentity(unittest.TestCase):
    def setUp(self):self.rows=copy.deepcopy(next(s['instructions'] for s in C['spans'] if s['start']==0x4d4878))
    def edit(self,pc,op):
        for row in self.rows:
            if row[0]==pc:row[2]=op;return
        self.fail('no source PC')
    def reject(self):
        with self.assertRaises(ValueError):v.analyze_store(self.rows)
    def test_01_real_elf_scan_and_fde(self):self.assertEqual(v.build(Path(os.environ['GS_ELF']),Path(os.environ.get('GS_DEPENDENCY_ROOT',ROOT))),C)
    def test_02_all_dependencies(self):self.assertEqual(v.verify_dependencies(Path(os.environ.get('GS_DEPENDENCY_ROOT',ROOT))),69)
    def test_03_complete_store_proof(self):self.assertEqual(v.analyze_store(self.rows),C['storeProof'])
    def test_04_seed_is_source_10000_without_completed_init(self):
        s=C['seed'];self.assertEqual((s['site'],s['globalOffset'],s['value']),(0x4b0945,0x12ef0c,10000));self.assertEqual(s['enclosingFde'],[0x4affe1,0x4b0efb]);self.assertFalse(s['productionInitializerImplemented']);self.assertFalse(s['defaultCounterCreated'])
    def test_05_exact_explicit_counter_writers(self):self.assertEqual(C['directReferenceScan']['explicitCounterWriterSites'],[0x4b0945,0x4b3b7d,0x4b3bb3])
    def test_06_counter_distinct_from_pool_and_allows_zero(self):self.assertTrue(C['counter']['distinctFromColdPoolOffset14']);self.assertTrue(C['counter']['zeroCanBeReturned']);self.assertFalse(C['counter']['globalStateHostImplemented'])
    def test_07_source_call_order_then_map_write(self):self.assertEqual(C['caller']['orderedCalls'],[[0x4caaa6,0x5ae3ee],[0x4caab2,0x4cbb32],[0x4caac2,0x4d4878],[0x4caace,0x4b9eca],[0x4caaeb,0x4d4c58]]);self.assertEqual(C['caller']['mappedIndexWriteSite'],0x4caaf3)
    def test_08_mapping_search_and_insert_stay_unimplemented(self):
        r=C['registry'];self.assertEqual(r['searchNextCall'],[0x4d58ca,0x4d65dc]);self.assertEqual(r['insertionNextCall'],[0x4d5967,0x4d6656]);self.assertFalse(r['implemented']);self.assertFalse(r['sourceUniquenessClaim'])
    def test_09_reject_shifted_identity(self):self.edit(0x4d488a,'mov DWORD PTR [rax+0xc],edx');self.reject()
    def test_10_reject_64bit_overwrite(self):self.edit(0x4d488a,'mov QWORD PTR [rax+0x8],edx');self.reject()
    def test_11_reject_old_identity_read(self):self.edit(0x4d4887,'mov edx,DWORD PTR [rax+0x8]');self.reject()
    def test_12_reject_global_read(self):self.edit(0x4d4887,'mov edx,DWORD PTR [rip+0x8]');self.reject()
    def test_13_reject_unknown_callee(self):self.edit(0x4d4887,'call 4b3b5e');self.reject()
    def test_14_reject_constant_default(self):self.edit(0x4d4887,'mov edx,0');self.reject()
    def test_15_reject_missing_return(self):self.rows.pop();self.reject()
    def test_16_reject_branch_gate(self):self.edit(0x4d4887,'jne 4d488e');self.reject()
    def test_17_no_source_name_or_alias_completeness_claim(self):self.assertEqual(C['exactMethodSymbols'],[]);self.assertIn('NOT exhaustive alias',C['directReferenceScan']['coverage'])
    def test_18_no_execution_or_worlddb(self):self.assertFalse(C['nativeExecution']);self.assertFalse(C['worlddbUsed']);self.assertEqual(C['storeProof']['globals'],[])

if __name__=='__main__':unittest.main(verbosity=2)
