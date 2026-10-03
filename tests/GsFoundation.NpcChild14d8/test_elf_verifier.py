import copy,importlib.util,json,os,sys,tempfile,unittest
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];DEP=Path(os.environ.get('GS_DEPENDENCY_ROOT',ROOT));ELF=Path(os.environ['GS_ELF'])
spec=importlib.util.spec_from_file_location('npc14d8',ROOT/'tools/gs_npc_child_14d8/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
class Tests(unittest.TestCase):
 @classmethod
 def setUpClass(cls):
  cls.result=json.loads(v.build(ELF,DEP/'tools/gs_network/verify_elf.py',DEP));cls.fs={x['entry']:x['path'] for x in json.loads((ROOT/'docs/gs-foundation/npc-child-14d8/evidence/normal-paths.json').read_text())}
  cls.reader=v.load_module('npc14_test_reader',DEP/'tools/gs_network/verify_elf.py');cls.elf=cls.reader.Elf(ELF)
  cls.baseline=json.loads((DEP/'docs/gs-foundation/attribute-construction/evidence/attribute-construction-contract.json').read_text())
 def edit(self,site,op):
  fs=copy.deepcopy(self.fs)
  for path in fs.values():
   for x in path:
    if x[0]==site:x[2]=op;return fs
  raise AssertionError('site missing')
 def test_01_deterministic_report(self):self.assertEqual(v.build(ELF,DEP/'tools/gs_network/verify_elf.py',DEP),(ROOT/'docs/gs-foundation/npc-child-14d8/evidence/construction-contract.json').read_text())
 def test_02_wrong_elf(self):
  with tempfile.TemporaryDirectory() as d:
   p=Path(d)/'inert';p.write_bytes(b'wrong source')
   with self.assertRaisesRegex(ValueError,'unrecognized ELF'):v.build(p,DEP/'tools/gs_network/verify_elf.py',DEP)
 def test_03_catalog_pin(self):
  old=v.PATHS_SHA;v.PATHS_SHA='0'*64
  try:
   with self.assertRaisesRegex(AssertionError,'catalog pin'):v.build(ELF,DEP/'tools/gs_network/verify_elf.py',DEP)
  finally:v.PATHS_SHA=old
 def test_04_bytes_not_annotations(self):
  fs=copy.deepcopy(self.fs);fs[0x4a27ac][4][1]='90'
  with self.assertRaises(AssertionError):v.verify_paths(self.elf,ELF,fs)
 def test_05_operands_not_trusted(self):
  fs=self.edit(0x69bfbd,'mov    QWORD PTR [rax+0x10],0x1')
  with self.assertRaisesRegex(AssertionError,'operand annotation'):v.verify_paths(self.elf,ELF,fs)
 def test_06_tree_null_fact_required(self):
  for site in [0x4fcc8f,0x69bfbd,0x6bd851]:
   fs=self.edit(site,'mov    QWORD PTR [rax+0x10],0x1')
   with self.assertRaisesRegex(AssertionError,'branch left proved fresh path'):v.analyze_fresh(fs)
 def test_07_index_null_fact_required(self):
  fs=self.edit(0x4a27b8,'mov    QWORD PTR [rax],0x1')
  with self.assertRaisesRegex(AssertionError,'branch left proved fresh path'):v.analyze_fresh(fs)
 def test_08_exact_capacity_argument(self):
  fs=self.edit(0x6b2b2b,'mov    esi,0x3f')
  with self.assertRaisesRegex(AssertionError,'exact bounded allocation request'):v.analyze_fresh(fs)
 def test_09_capacity_zero_precondition(self):
  fs=self.edit(0x4a27c3,'mov    DWORD PTR [rax+0x8],0x40')
  with self.assertRaisesRegex(AssertionError,'branch left proved fresh path'):v.analyze_fresh(fs)
 def test_10_exact_loop_signed_bound(self):
  self.assertEqual([x['taken'] for x in self.result['success']['branches'] if x['site']==0xf6107c],[True]*64+[False])
  self.assertIn('setg   al',[x[2] for x in self.fs[0xf60fc2]])
 def test_11_backing_bytes_fully_written(self):
  p=v.analyze_fresh(self.fs);a={x['offset']:x['value'] for x in p['finalByteFacts']}
  for i in range(64):
   for half in [0,4]:
    for b in range(4):self.assertEqual(a[0x10000+i*8+half+b],(i>>(8*b))&255)
 def test_12_unknowns_preserved_for_all_byte_values(self):
  expected=self.result['success']['unknownOffsets']
  for seed in range(256):
   p=v.analyze_fresh(self.fs,seed_unknown=seed);self.assertEqual(p['unknownOffsets'],expected);a={x['offset']:x['value'] for x in p['finalByteFacts']}
   for i in expected:self.assertEqual(a[i],(seed+i)%256)
 def test_13_null_result_still_clears(self):
  a=self.result['success'];b=self.result['nativeNullReturn'];self.assertEqual(a['writes'][-13:],b['writes'][-13:]);self.assertEqual(a['calls'],b['calls']);self.assertEqual(len(b['writes']),59)
 def test_14_null_result_has_no_backing_stores(self):
  self.assertTrue(all(w['region']=='child' for w in self.result['nativeNullReturn']['writes']))
  ret=[x['lowByte'] for x in self.result['nativeNullReturn']['returns'] if x['entry']==0xf60fc2];self.assertEqual(ret,[0])
 def test_15_missing_real_leaf_is_not_noop(self):
  fs=copy.deepcopy(self.fs);del fs[0x69c010]
  with self.assertRaisesRegex(AssertionError,'unclosed reachable'):v.verify_paths(self.elf,ELF,fs)
 def test_16_native_boundary_never_executed_or_declared_equivalent(self):
  b=self.result['nativeBoundary'];self.assertFalse(b['nativeExecuted']);self.assertFalse(b['nativeGlobalEffectsEquivalent']);self.assertEqual(b['entry'],0x1354b00);self.assertEqual(len(bytes.fromhex(b['bytes'])),217)
 def test_17_no_original_method_names_fabricated(self):self.assertTrue(all(not names for names in self.result['exactEntrySymbols'].values()))
 def test_18_all_writes_in_separate_bounded_regions(self):
  for w in self.result['success']['writes']:self.assertGreaterEqual(w['offset'],0);self.assertLessEqual(w['offset']+w['width'],0x328 if w['region']=='child' else 512)
 def test_19_root_reset_and_readiness_still_absent(self):self.assertTrue(all(not x for x in self.result['boundaries'].values()))
 def test_20_source_dependencies_unmodified(self):self.assertEqual(v.verify_dependencies(DEP)['existingFilesChanged'],[])
 def test_21_all_four_tree_shapes_independently_matched(self):v.derive(self.fs,self.baseline)
 def test_22_constructor_substitution_detected(self):
  fs=self.edit(0x69bfb2,'mov    DWORD PTR [rax+0x8],0x1')
  with self.assertRaisesRegex(AssertionError,'nine source stores'):v.derive(fs,self.baseline)
 def test_23_root_fill_extent_mutation_detected(self):
  fs=self.edit(0x6b2adb,'mov    edx,0x204')
  with self.assertRaises(AssertionError):v.derive(fs,self.baseline)
 def test_24_sibling_access_rejected(self):
  fs=self.edit(0x6b2b72,'mov    DWORD PTR [rax+0x328],0x0')
  with self.assertRaises(AssertionError):v.analyze_fresh(fs)
if __name__=='__main__':unittest.main(verbosity=2)
