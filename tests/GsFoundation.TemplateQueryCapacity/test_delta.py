#!/usr/bin/env python3
import importlib.util,json,os,shutil,sys,tempfile,unittest
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('delta',ROOT/'tools/gs_template_query_capacity/verify_delta.py');v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
class DeltaTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):cls.dep=Path(os.environ['GS_DEPENDENCY_ROOT'])
    def test_01_exact_approved_overlay(self):self.assertEqual(v.verify(self.dep)['changedSources'],3)
    def test_02_default_domain_preserved(self):self.assertEqual(v.verify(self.dep)['oldMaximumKeys'],4096)
    def test_03_new_domain_explicit(self):self.assertEqual(v.verify(self.dep)['newExplicitMaximumKeys'],8192)
    def test_04_no_native_budget_claim(self):self.assertFalse(v.verify(self.dep)['originalLimitsClaimed'])
    def test_05_body_preservation(self):self.assertTrue(v.verify(self.dep)['mutationAndRbAlgorithmBodiesUnchanged'])
    def test_06_exact_value_budget(self):self.assertEqual(v.verify(self.dep)['newValueLogicalMaximum'],2982252)
    def test_07_index_budget_separate(self):self.assertEqual(v.verify(self.dep)['newIndexLogicalMaximum'],327680)
    def test_08_current_and_before_roots_both_validate(self):
        for d in ['historical','current']:self.assertEqual(len(v.p.collect(ROOT/'runtime/gs-foundation/template-query-capacity'/d)),104)
    def test_09_reject_fourth_file(self):
        with tempfile.TemporaryDirectory(dir=ROOT/'runtime/gs-foundation/template-query-capacity')as temp:
            temp=Path(temp)
            for path,before,after in v.p.collect(self.dep):
                f=temp/path;f.parent.mkdir(parents=True,exist_ok=True);f.write_bytes(after)
            f=temp/'server/GS/NpcTemplateQuery/Recovered_TemplatePairCopy.cs';f.write_bytes(f.read_bytes()+b'\n')
            with self.assertRaisesRegex(ValueError,'Fourth-file'):v.verify(temp)
    def test_10_reject_unapproved_changed_source_bytes(self):
        with tempfile.TemporaryDirectory(dir=ROOT/'runtime/gs-foundation/template-query-capacity')as temp:
            temp=Path(temp)
            for path,before,after in v.p.collect(self.dep):
                f=temp/path;f.parent.mkdir(parents=True,exist_ok=True);f.write_bytes(after)
            f=temp/'server/GS/IdentityRegistry/Recovered_IdentityRegistry.cs';f.write_bytes(f.read_bytes()+b'\n')
            with self.assertRaisesRegex(ValueError,'Unapproved'):v.verify(temp)
if __name__=='__main__':unittest.main(verbosity=2)
