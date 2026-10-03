import copy,importlib.util,json,os,sys,tempfile,unittest
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];DEP=Path(os.environ.get('GS_DEPENDENCY_ROOT',ROOT));ELF=Path(os.environ['GS_ELF'])
spec=importlib.util.spec_from_file_location('root_verifier',ROOT/'tools/gs_npc_fresh_construction/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
class Tests(unittest.TestCase):
 @classmethod
 def setUpClass(cls):
  cls.result=v.build(ELF,DEP);cls.fs={x['entry']:x['path'] for x in json.loads((ROOT/'docs/gs-foundation/npc-fresh-construction/evidence/normal-root-paths.json').read_text())}
  sm=v.load_module('test_summaries',ROOT/'tools/gs_npc_fresh_construction/dependency_summaries.py');cls.summaries=sm.build_summaries(DEP)
  reader=v.load_module('test_reader',DEP/'tools/gs_network/verify_elf.py');cls.elf=reader.Elf(ELF)
 def edit(self,site,op):
  fs=copy.deepcopy(self.fs)
  for f in fs.values():
   for i in f:
    if i[0]==site:i[2]=op;return fs
  raise AssertionError('site absent')
 def test_01_deterministic(self):self.assertEqual(v.build(ELF,DEP),self.result)
 def test_02_wrong_elf(self):
  with tempfile.TemporaryDirectory() as d:
   f=Path(d)/'inert';f.write_bytes(b'wrong file')
   with self.assertRaisesRegex(ValueError,'unrecognized ELF'):v.build(f,DEP)
 def test_03_catalog_pin(self):
  old=v.PATHS_SHA;v.PATHS_SHA='0'*64
  try:
   with self.assertRaisesRegex(AssertionError,'catalog pin'):v.build(ELF,DEP)
  finally:v.PATHS_SHA=old
 def test_04_changed_bytes(self):
  fs=copy.deepcopy(self.fs);fs[0x5a998c][3][1]='90'
  with self.assertRaises(AssertionError):v.verify_paths(self.elf,ELF,fs,self.summaries)
 def test_05_changed_operand(self):
  fs=self.edit(0x5a9ae3,'mov    DWORD PTR [rax+0x8],0x1')
  with self.assertRaisesRegex(AssertionError,'operand annotation'):v.verify_paths(self.elf,ELF,fs,self.summaries)
 def test_06_missing_local_helper(self):
  fs=copy.deepcopy(self.fs);del fs[0x6bd96a]
  with self.assertRaisesRegex(AssertionError,'unclosed reachable'):v.verify_paths(self.elf,ELF,fs,self.summaries)
 def test_07_missing_summary(self):
  ss=copy.deepcopy(self.summaries);del ss[0x606ee2]
  with self.assertRaisesRegex(AssertionError,'unclosed reachable'):v.verify_paths(self.elf,ELF,self.fs,ss)
 def test_08_virtual_type_order(self):
  vals=[x['value'] for x in self.result['proof']['writes'] if x['offset']==0]
  self.assertEqual(vals,[('symbol:_ZTV11KCoreObject',16),('symbol:_ZTV10KCharacter',16),('symbol:_ZTV4KNpc',16)])
 def test_09_only_metadata_global_reads(self):
  self.assertTrue(all(x['metadataOnly'] and x['symbol'].startswith('_ZTV') for x in self.result['metadataReads']))
 def test_10_runtime_global_substitution_rejected(self):
  rel=copy.deepcopy(self.elf.relocations);rel[0x1e8c0e0]['symbol']='unproved_clock_or_state'
  with self.assertRaises(AssertionError):v.analyze_fresh(self.fs,self.summaries,rel)
 def test_11_nonnull_ef8_callback_not_faked(self):
  ss=copy.deepcopy(self.summaries);next(w for w in ss[0x58af20]['writes'] if w['offset']==0xa8)['value']=1
  with self.assertRaisesRegex(AssertionError,'branch left proved'):v.analyze_fresh(self.fs,ss,self.elf.relocations)
 def test_12_nonnull_root_destructor_not_faked(self):
  fs=self.edit(0x5a906f,'mov    QWORD PTR [rax+0x1a28],0x1')
  with self.assertRaisesRegex(AssertionError,'branch left proved'):v.analyze_fresh(fs,self.summaries,self.elf.relocations)
 def test_13_nonempty_deque_not_faked(self):
  ss=copy.deepcopy(self.summaries);next(w for w in ss[0x58af20]['writes'] if w['offset']==0xc0+0x48)['value']=['ef8.held12.map',32]
  with self.assertRaisesRegex(AssertionError,'branch left proved'):v.analyze_fresh(self.fs,ss,self.elf.relocations)
 def test_14_cross_region_pointer_subtraction_rejected(self):
  ss=copy.deepcopy(self.summaries);next(w for w in ss[0x58af20]['writes'] if w['offset']==0xc0+0x48)['value']=['different.map',24]
  with self.assertRaisesRegex(AssertionError,'cross-region'):v.analyze_fresh(self.fs,ss,self.elf.relocations)
 def test_15_empty_tree_clear_needs_constructor_proven_root(self):
  ss=copy.deepcopy(self.summaries)
  # Make the last constructor clear's root store nonnull, so the later reset cannot skip erase.
  matches=[w for w in ss[0x6b2a58]['writes'] if w['offset']==0x258];matches[-1]['value']=1
  with self.assertRaisesRegex(AssertionError,'branch left proved'):v.analyze_fresh(self.fs,ss,self.elf.relocations)
 def test_16_same_attribute_read_preconditions(self):
  ss=copy.deepcopy(self.summaries)
  # Null event owner is a real prerequisite; changing the actual constructor's write is blocked.
  next(w for w in ss[0x60633c]['writes'] if w['offset']==0xa80)['value']=['constant',1]
  with self.assertRaisesRegex(AssertionError,'summary prerequisite'):v.analyze_fresh(self.fs,ss,self.elf.relocations)
 def test_17_all_unknown_bytes_survive_all_256_initial_patterns(self):
  wanted=self.result['proof']['unknownOffsets']
  for seed in range(256):
   p=v.analyze_fresh(self.fs,self.summaries,self.elf.relocations,seed_unknown=seed);self.assertEqual(p['unknownOffsets'],wanted);a={x['offset']:x['value'] for x in p['finalByteFacts']}
   for i in wanted:self.assertEqual(a[i],(seed+i)%256)
 def test_18_root_reset_order(self):
  calls=[x['target'] for x in self.result['proof']['calls'] if x['entry']==0x5a998c]
  self.assertEqual(calls[:3],[0x606ee2,0x5ffada,0x5dab2a])
 def test_19_post_reset_owner_calls_are_inside_actual_constructor(self):
  calls=[x['target'] for x in self.result['proof']['calls'] if x['entry']==0x5a8f9c]
  self.assertEqual(calls[-3:],[0x5a998c,0x58b040,0x5e1756]);self.assertEqual(self.result['normalReturnAt'],0x5a9102)
 def test_20_identity_and_stamp_are_actual_writes(self):
  p=self.result['proof']['writes'];self.assertIn(dict(site=0x5a9ae3,region='npc',offset=8,width=4,value=0),p);self.assertIn(dict(site=0x5a9e1b,region='npc',offset=0x18e8,width=4,value=0),p)
 def test_21_precise_signed_finite_loops(self):
  b=self.result['proof']['branches'];self.assertEqual([x['taken'] for x in b if x['site']==0x5a9d34],[True,True,False]);self.assertEqual([x['taken'] for x in b if x['site']==0x5a9ea3],[True]*11+[False])
 def test_22_changed_loop_bound_rejected(self):
  fs=self.edit(0x5a9d2b,'cmp    DWORD PTR [rbp-0x14],0x2')
  with self.assertRaises(AssertionError):v.derive(fs,self.summaries,self.elf.relocations)
 def test_23_outside_root_write_rejected(self):
  fs=self.edit(0x5a90d7,'mov    DWORD PTR [rax+0x1a30],0x0')
  with self.assertRaises(AssertionError):v.analyze_fresh(fs,self.summaries,self.elf.relocations)
 def test_24_source_width12_is_required_for_deque_formula(self):
  fs=self.edit(0x593389,'mov    edi,0x14')
  with self.assertRaisesRegex(AssertionError,'proved element width'):v.analyze_fresh(fs,self.summaries,self.elf.relocations)
 def test_25_generated_plan_is_derived_from_bytes_not_manual_stub(self):
  render=v.load_module('test_plan_renderer',ROOT/'tools/gs_npc_fresh_construction/render_plan.py');p=v.analyze_fresh(self.fs,self.summaries,self.elf.relocations)
  self.assertEqual(render.render_plan(p),(ROOT/'server/GS/NpcFreshConstruction/Recovered_NpcInitializationPlan.g.cs').read_text())
 def test_26_final_fact_summaries_are_labeled(self):self.assertEqual(self.result['evidenceAccounting']['ef8HeaderFinalFacts'],20);self.assertTrue(self.summaries[0x58af20]['finalFactSummary'])
 def test_27_all_source_dependencies_unchanged_or_reviewed_shared_delta(self):self.assertEqual(len(v.verify_dependencies(DEP)['sharedChanges']),1)
 def test_28_normal_native_name_not_invented(self):self.assertEqual(self.result['exactEntrySymbols']['5a8f9c'],[])
 def test_29_no_runtime_pool_or_world_grant(self):self.assertTrue(all(not x for x in self.result['boundaries'].values()))
 def test_30_actual_owner_sources_are_this_not_constant_pointer_numbers(self):
  writes=self.result['proof']['writes'];self.assertEqual(next(w['value'] for w in writes if w['site']==0x58b23e),('npc',0));self.assertEqual(next(w['value'] for w in writes if w['site']==0x5e176a),('npc',0))
if __name__=='__main__':unittest.main(verbosity=2)
