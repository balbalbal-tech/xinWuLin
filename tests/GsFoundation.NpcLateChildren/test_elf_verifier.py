import copy,hashlib,importlib.util,json,os,sys,tempfile,unittest
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];DEP=Path(os.environ.get('GS_DEPENDENCY_ROOT',ROOT));ELF=Path(os.environ['GS_ELF'])
spec=importlib.util.spec_from_file_location('late',ROOT/'tools/gs_npc_late_children/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
class Tests(unittest.TestCase):
 @classmethod
 def setUpClass(cls):
  cls.result=json.loads(v.build(ELF,DEP/'tools/gs_network/verify_elf.py',DEP));cls.fs={f['entry']:f['path'] for f in json.loads((ROOT/'docs/gs-foundation/npc-late-children/evidence/1928-normal-paths.json').read_text())}
  cls.reader=v.load_module('late_test_reader',DEP/'tools/gs_network/verify_elf.py');cls.elf=cls.reader.Elf(ELF)
 def test_01_deterministic_report(self):self.assertEqual(v.build(ELF,DEP/'tools/gs_network/verify_elf.py',DEP),(ROOT/'docs/gs-foundation/npc-late-children/evidence/1928-construction-contract.json').read_text())
 def test_02_wrong_elf(self):
  with tempfile.TemporaryDirectory() as d:
   p=Path(d)/'inert';p.write_bytes(b'wrong source')
   with self.assertRaisesRegex(ValueError,'unrecognized ELF'):v.build(p,DEP/'tools/gs_network/verify_elf.py',DEP)
 def test_03_catalog_pin(self):
  old=v.PATHS_SHA;v.PATHS_SHA='0'*64
  try:
   with self.assertRaisesRegex(AssertionError,'catalog pin'):v.build(ELF,DEP/'tools/gs_network/verify_elf.py',DEP)
  finally:v.PATHS_SHA=old
 def test_04_bytes_not_only_annotations(self):
  fs=copy.deepcopy(self.fs);fs[0xcc893e][4][1]='90'
  with self.assertRaises(AssertionError):v.verify_paths(self.elf,ELF,fs)
 def test_05_annotations_not_trusted(self):
  fs=copy.deepcopy(self.fs);next(x for x in fs[0xcca79a] if x[0]==0xcca7b1)[2]='mov    QWORD PTR [rax+0x10],0x1'
  with self.assertRaisesRegex(AssertionError,'operand annotation'):v.verify_paths(self.elf,ELF,fs)
 def test_06_null_fact_is_required(self):
  fs=copy.deepcopy(self.fs);next(x for x in fs[0xcca79a] if x[0]==0xcca7b1)[2]='mov    QWORD PTR [rax+0x10],0x1'
  with self.assertRaisesRegex(AssertionError,'branch left proved fresh path'):v.analyze_fresh(fs)
 def test_07_actual_constructor_loop_count(self):
  fs=copy.deepcopy(self.fs);next(x for x in fs[0xcc1df8] if x[0]==0xcc1e16)[2]='mov    r12d,0x1'
  with self.assertRaisesRegex(AssertionError,'unknown field read'):v.analyze_fresh(fs)
 def test_08_no_fourth_clear(self):
  fs=copy.deepcopy(self.fs)
  for x in fs[0xcc1df8]:
   if x[0]==0xcc1eb3:x[2]='cmp    DWORD PTR [rbp-0x24],0x3'
  with self.assertRaisesRegex(AssertionError,'unknown field read'):v.analyze_fresh(fs)
 def test_09_known_loop_outcomes(self):
  for site in [0xcc1e37,0xcc1ebc]:self.assertEqual([x['taken'] for x in self.result['proof']['branches'] if x['site']==site],[True,True,True,False])
 def test_10_exact_root_null_provenance(self):
  x=self.result['proof']['reads'];self.assertEqual([r['offset'] for r in x],[0x20,0x50,0x80]);self.assertTrue(all(r['lastStores']==[0xcca7b1] and r['value']==0 for r in x))
 def test_11_all_52_unwritten_bytes_preserved(self):
  expected=self.result['proof']['unknownOffsets']
  for seed in range(256):
   p=v.analyze_fresh(self.fs,seed_unknown=seed);self.assertEqual(p['unknownOffsets'],expected);final={x['offset']:x['value'] for x in p['finalByteFacts']}
   for i in expected:self.assertEqual(final[i],(seed+i)%256)
 def test_12_first16_never_written(self):self.assertTrue(all(w['offset']>=16 for w in self.result['proof']['writes']));self.assertEqual(self.result['proof']['unknownOffsets'][:16],list(range(16)))
 def test_13_missing_callee(self):
  fs=copy.deepcopy(self.fs);del fs[0xccb376]
  with self.assertRaisesRegex(AssertionError,'unclosed reachable'):v.verify_paths(self.elf,ELF,fs)
 def test_14_no_fabricated_original_names(self):self.assertTrue(all(not v for v in self.result['exactEntrySymbols'].values()))
 def test_15_no_native_alloc_or_destructor_reached(self):self.assertTrue(all(c['target'] in self.fs for c in self.result['proof']['calls']))
 def test_16_inventory_remains_incomplete(self):
  d=v.verify_inventory(self.elf);self.assertFalse(d['child14d8']['transitiveClosureComplete']);self.assertFalse(d['child14d8']['managedImplementationPresent']);self.assertEqual(d['child14d8']['indexInitialization']['bytesIfAllocationBranchTaken'],512)
 def test_17_root_transition_is_not_executed(self):
  d=v.verify_inventory(self.elf)['rootTransition'];self.assertEqual(d['order'][2]['storeOffset'],0x1a28);self.assertEqual([x['entry'] for x in d['resetFirstCalls']],[0x606ee2,0x5ffada]);self.assertFalse(d['rootStoreApplied']);self.assertFalse(d['resetApplied'])
 def test_18_dependencies_unchanged(self):self.assertEqual(v.verify_dependencies(DEP)['existingFilesChanged'],[])
 def test_19_bounded_scope(self):self.assertFalse(self.result['nativeSizeofClaimed']);self.assertTrue(all(not x for x in self.result['boundaries'].values()))
 def test_20_inventory_pin(self):
  old=v.INVENTORY_SHA;v.INVENTORY_SHA='0'*64
  try:
   with self.assertRaisesRegex(AssertionError,'late inventory pin'):v.verify_inventory(self.elf)
  finally:v.INVENTORY_SHA=old
if __name__=='__main__':unittest.main(verbosity=2)
