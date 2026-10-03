import copy,hashlib,importlib.util,json,os,sys,tempfile,unittest
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];DEP=Path(os.environ.get('GS_DEPENDENCY_ROOT',ROOT));ELF=Path(os.environ['GS_ELF'])
spec=importlib.util.spec_from_file_location('child1388',ROOT/'tools/gs_npc_child_1388/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
class Tests(unittest.TestCase):
 @classmethod
 def setUpClass(cls):
  cls.report=json.loads(v.build(ELF,DEP/'tools/gs_network/verify_elf.py'))
  cls.f={f['entry']:f['path'] for f in json.loads((ROOT/'docs/gs-foundation/npc-child-1388/evidence/functions.json').read_text())}
  cls.reader=v.load('child1388_reader_test',DEP/'tools/gs_network/verify_elf.py');cls.elf=cls.reader.Elf(ELF)
 def test_01_determinism(self):self.assertEqual(v.build(ELF,DEP/'tools/gs_network/verify_elf.py'),(ROOT/'docs/gs-foundation/npc-child-1388/evidence/constructor-contract.json').read_text())
 def test_02_wrong_source(self):
  with tempfile.TemporaryDirectory() as d:
   p=Path(d)/'inert';p.write_bytes(b'not an elf')
   with self.assertRaisesRegex(ValueError,'unrecognized ELF'):v.build(p,DEP/'tools/gs_network/verify_elf.py')
 def test_03_catalog_fingerprint(self):
  old=v.PATH_SHA;v.PATH_SHA='0'*64
  try:
   with self.assertRaisesRegex(AssertionError,'catalog pin'):v.build(ELF,DEP/'tools/gs_network/verify_elf.py')
  finally:v.PATH_SHA=old
 def test_04_byte_tampering(self):
  f=copy.deepcopy(self.f);f[0x5d758e][4][1]='90'
  with self.assertRaises(AssertionError):v.verify_paths(self.elf,ELF,f)
 def test_05_operand_annotation_rejected(self):
  f=copy.deepcopy(self.f);next(x for x in f[0x5d758e] if x[0]==0x5d759a)[2]='mov    DWORD PTR [rax+0x1],0x0'
  with self.assertRaisesRegex(AssertionError,'decoded operand'):v.verify_paths(self.elf,ELF,f)
 def test_06_missing_body_rejected(self):
  f=copy.deepcopy(self.f);del f[0x5dab2a]
  with self.assertRaisesRegex(AssertionError,'unclosed direct'):v.verify_paths(self.elf,ELF,f)
 def test_07_symbolic_store_width_not_assumed(self):
  f=copy.deepcopy(self.f);next(x for x in f[0x5d758e] if x[0]==0x5d759a)[2]='mov    DWORD PTR [rax+0x1],0x0'
  with self.assertRaisesRegex(AssertionError,'proved byte-zero'):v.derive(f,0x5d7bbe)
 def test_08_nonlocal_read_rejected(self):
  f=copy.deepcopy(self.f);f[0x5d758e][3][2]='mov    rax,QWORD PTR [rdi]'
  with self.assertRaisesRegex(AssertionError,'unproved object/global read'):v.derive(f,0x5d7bbe)
 def test_09_known_offsets_exact(self):
  a,b=self.report['constructors'];self.assertEqual([w['offset'] for w in a['writes']],[0xb9,0xbc]);self.assertEqual([w['offset'] for w in b['writes']],[0x78,0x79])
  self.assertEqual(len(a['unknownOffsets']),187);self.assertEqual(b['unknownOffsets'],list(range(120)))
 def test_10_all_unwritten_observations_preserved(self):
  for c in self.report['constructors']:
   for seed in range(256):
    prior=[(seed+i)%256 for i in range(c['representedExtent'])];after=prior.copy()
    for w in c['writes']:after[w['offset']:w['offset']+w['width']]=[w['value']]*w['width']
    for i in c['unknownOffsets']:self.assertEqual(after[i],prior[i])
 def test_11_source_write_sets_cannot_overlap_earlier_siblings(self):
  for c in self.report['constructors']:
   for w in c['writes']:self.assertTrue(0<=w['offset'] and w['offset']+w['width']<=c['representedExtent'])
  self.assertLess(0x1388+0xbd,0x144c);self.assertLess(0x144c+0x7a,0x14d8)
 def test_12_original_names_not_invented(self):self.assertTrue(all(not names for names in self.report['exactEntrySymbols'].values()))
 def test_13_source_snapshot_explicitly_historical(self):
  r=self.report['queueRepresentation'];self.assertIn('historical',r['sourceConstructorSnapshot']);self.assertIn('NEW CLR zeros',r['initialManagedInactiveSlots']);self.assertTrue(r['existingRawFifoReused'])
 def test_14_published_dependencies_unchanged(self):
  m=json.loads((ROOT/'docs/gs-foundation/npc-child-1388/evidence/source-manifest.json').read_text());self.assertEqual(m['existingFilesChanged'],[])
  for x in m['dependencies']:self.assertEqual(hashlib.sha256((DEP/x['path']).read_bytes()).hexdigest(),x['sha256'])
 def test_15_boundaries_remain_false(self):self.assertTrue(all(not x for x in self.report['boundaries'].values()));self.assertFalse(self.report['preservation']['nativeSizeofClaimed'])
if __name__=='__main__':unittest.main(verbosity=2)
