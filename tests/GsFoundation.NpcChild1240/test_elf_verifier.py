import copy, hashlib, importlib.util, json, os, sys, tempfile, unittest
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];DEP=Path(os.environ.get('GS_DEPENDENCY_ROOT',ROOT));ELF=Path(os.environ['GS_ELF'])
spec=importlib.util.spec_from_file_location('child1240',ROOT/'tools/gs_npc_child_1240/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
class Tests(unittest.TestCase):
 @classmethod
 def setUpClass(cls):
  cls.report=json.loads(v.build(ELF,DEP/'tools/gs_network/verify_elf.py',DEP))
  cls.functions={f['entry']:f['path'] for f in json.loads((ROOT/'docs/gs-foundation/npc-child-1240/evidence/normal-paths.json').read_text())['functions']}
  cls.reader=v.load_module('child1240_test_reader',DEP/'tools/gs_network/verify_elf.py');cls.elf=cls.reader.Elf(ELF)
 def test_01_deterministic_contract(self):self.assertEqual(v.build(ELF,DEP/'tools/gs_network/verify_elf.py',DEP),(ROOT/'docs/gs-foundation/npc-child-1240/evidence/child-construction-contract.json').read_text())
 def test_02_wrong_elf(self):
  with tempfile.TemporaryDirectory() as d:
   p=Path(d)/'inert';p.write_bytes(b'not an elf')
   with self.assertRaisesRegex(ValueError,'unrecognized ELF'):v.build(p,DEP/'tools/gs_network/verify_elf.py',DEP)
 def test_03_catalog_pin(self):
  old=v.PATHS_SHA;v.PATHS_SHA='0'*64
  try:
   with self.assertRaisesRegex(AssertionError,'normal path pin'):v.build(ELF,DEP/'tools/gs_network/verify_elf.py',DEP)
  finally:v.PATHS_SHA=old
 def test_04_byte_mutation(self):
  fs=copy.deepcopy(self.functions);fs[0x5e2022][4][1]='90'
  with self.assertRaises(AssertionError):v.verify_paths(self.elf,ELF,fs)
 def test_05_operand_annotation_not_trusted(self):
  fs=copy.deepcopy(self.functions);next(x for x in fs[0x5e2022] if x[0]==0x5e2032)[2]='mov    DWORD PTR [rax+0x4],0x0'
  with self.assertRaisesRegex(AssertionError,'operand annotation'):v.verify_paths(self.elf,ELF,fs)
 def test_06_missing_callee_rejected(self):
  fs=copy.deepcopy(self.functions);del fs[0x5e9c82]
  with self.assertRaisesRegex(AssertionError,'unclosed'):v.verify_paths(self.elf,ELF,fs)
 def test_07_root_knownness_is_required(self):
  fs=copy.deepcopy(self.functions);next(x for x in fs[0x5e9a5e] if x[0]==0x5e9a75)[2]='mov    QWORD PTR [rax+0x10],0x1'
  with self.assertRaisesRegex(AssertionError,'branch left proved fresh path'):v.analyze_fresh(fs)
 def test_08_both_root_reads_from_prior_constructor(self):
  r=self.report['proof']['reads'];self.assertEqual([x['offset'] for x in r],[0x70,0x40]);self.assertTrue(all(x['value']==0 and x['lastStores']==[0x5e9a75] for x in r))
 def test_09_every_unknown_observation_preserved(self):
  expected=self.report['proof']['unknownOffsets']
  for seed in range(256):
   r=v.analyze_fresh(self.functions,seed_unknown=seed);self.assertEqual(r['unknownOffsets'],expected)
   final={x['offset']:x['value'] for x in r['finalByteFacts']}
   for i in expected:self.assertEqual(final[i],(seed+i)%256)
 def test_10_local_write_bounds(self):self.assertTrue(all(0<=x['offset'] and x['offset']+x['width']<=0xba for x in self.report['proof']['writes']))
 def test_11_unknown_count_is_bounded_not_sizeof(self):self.assertEqual(len(self.report['proof']['unknownOffsets']),31);self.assertFalse(self.report['nativeSizeofClaimed'])
 def test_12_no_exact_method_symbols_invented(self):self.assertTrue(all(not x for x in self.report['exactEntrySymbols'].values()))
 def test_13_no_allocator_or_unwind_normal_calls(self):
  calls=self.report['proof']['calls'];self.assertFalse(any(x['target'] in [0x1355000,0x13543c0,0x44b828,0x5e91ec] for x in calls));self.assertEqual(sum(x['target']==0x44b268 for x in calls),4)
 def test_14_exact_scalar_store_then_clear_order(self):
  w=self.report['proof']['writes'];self.assertEqual(w[29]['site'],0x5e20ca);self.assertEqual(w[30]['site'],0x5e8c6e);self.assertEqual(w[34]['site'],0x5e8c6e)
 def test_15_shared_factories_additive_only(self):
  changes=json.loads((ROOT/'docs/gs-foundation/npc-child-1240/evidence/shared-factory-changes.json').read_text())
  for x in changes:
   new=(ROOT/x['path']).read_text();self.assertEqual(hashlib.sha256(new.encode()).hexdigest(),x['newSha256'])
   lines=new.splitlines(keepends=True)
   if 'CharacterConstruction' in x['path']:lines=[l for l in lines if 'Independently matched fresh write' not in l and 'Recovered_ConstructAt5e8802()' not in l]
   else:lines=[l for l in lines if 'Actual standalone 0x4f501a closure' not in l and 'Recovered_ConstructAt4f501a()' not in l]
   self.assertEqual(hashlib.sha256(''.join(lines).encode()).hexdigest(),x['oldSha256'])
 def test_16_dependency_manifest_verified(self):self.assertGreater(len(v.verify_dependencies(DEP)['publishedDependencies']),20)
 def test_17_unmodified_regression_test_hashes(self):
  for x in v.verify_dependencies(DEP)['publishedDependencies']:
   if x['path'].startswith('tests/'):self.assertEqual(hashlib.sha256((DEP/x['path']).read_bytes()).hexdigest(),x['sha256'])
 def test_18_no_completion_facade(self):self.assertTrue(all(not x for x in self.report['boundaries'].values()))
if __name__=='__main__':unittest.main(verbosity=2)
