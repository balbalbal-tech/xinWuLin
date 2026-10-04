#!/usr/bin/env python3
import copy,hashlib,importlib.util,json,os,tempfile,unittest,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
def mod(path,name):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
v=mod(ROOT/'tools/gs_template_initial_integers/verify_elf.py','verify');prep=mod(ROOT/'tools/gs_template_initial_integers/prepare_dependencies.py','prepare')
class Tests(unittest.TestCase):
 @classmethod
 def setUpClass(cls):
  cls.root=Path(os.environ['GS_DEPENDENCY_ROOT']);cls.elf=Path(os.environ['GS_ELF']);cls.e,cls.f=v.load(cls.elf,cls.root)
 def mutation(self,pc,op):
  f=copy.deepcopy(self.f)
  for key,rows in f.items():
   for i,(a,h,o)in enumerate(rows):
    if a==pc:rows[i]=(a,h,op)
  with self.assertRaises(ValueError):v.prove(f)
 def test_whole_contract(self):self.assertEqual(json.loads((v.E/'field-contract.json').read_text()),json.loads(json.dumps(v.build(self.elf,self.root))))
 def test_only_first_call_implemented(self):
  p=v.prove(self.f);self.assertEqual([x['column']for x in p['implementedIntegerCalls']],[2]);self.assertEqual((p['knownBytesAtPrefix'],p['unmodeledBytes'],p['continuation']),(69,295,0x5f7122));self.assertFalse(p['twelveCallInventoryImplemented'])
 def test_twelve_source_calls(self):self.assertEqual(len(v.prove(self.f)['integerCalls']),12)
 def test_columns(self):self.assertEqual([x['column']for x in v.prove(self.f)['integerCalls']],[2,3,4,5,6,7,8,9,10,13,14,15])
 def test_byte_width_mutation(self):self.mutation(0x5f711c,'mov DWORD PTR [rbp-0x57c],eax')
 def test_word_width_mutation(self):self.mutation(0x5f7355,'mov BYTE PTR [rbp-0x560],al')
 def test_direct_pointer_mutation(self):self.mutation(0x5f71c4,'add rdx,0x44')
 def test_default_mutation(self):self.mutation(0x5f7107,'mov ecx,0x1')
 def test_column_mutation(self):self.mutation(0x5f718e,'mov edx,0x5')
 def test_slot_mutation(self):self.mutation(0x5f70f3,'add rdx,0x38')
 def test_status_output_mutation(self):self.mutation(0x5f7116,'mov eax,0x1')
 def test_wrapper_mutation(self):self.mutation(0x4bab52,'mov rax,QWORD PTR [rax+0x8]')
 def test_next_parser_mutation(self):self.mutation(0x5f7431,'call 4b306a')
 def test_later_insertion_not_prefix(self):self.assertGreater(0x5f7d16,v.prove(self.f)['continuation'])
 def test_no_unclosed_callee_preservation_claim(self):self.assertFalse(v.prove(self.f)['laterUnclosedCalleePreservationProven'])
 def test_current_exact_delta(self):self.assertEqual(len(prep.collect(self.root)),25)
 def test_unapproved_fourth_source_rejected(self):
  rows=prep.collect(self.root)
  with tempfile.TemporaryDirectory()as temp:
   root=Path(temp)
   for p,b,a in rows:
    out=root/p;out.parent.mkdir(parents=True,exist_ok=True);out.write_bytes(a)
   p=root/'server/GS/Configuration/KTabFile.cs';p.write_bytes(p.read_bytes()+b'\n')
   with self.assertRaises(ValueError):prep.collect(root)
 def test_historical_before_pinned(self):
  d=json.loads((v.E/'shared-delta.json').read_text())['changes'];self.assertEqual(len(d),1);x=d[0];self.assertEqual(hashlib.sha256((ROOT/x['beforeCopy']).read_bytes()).hexdigest(),x['beforeSha256'])
 def test_numeric_getter_unchanged(self):
  row=next(x for x in json.loads((v.E/'baseline-files.json').read_text())['files']if x['path']=='server/GS/Configuration/KTabFile.cs')
  self.assertEqual(row['sha256'],'10d452271091e10eb580d31321f4a938656bb056b132ba6d028a3d6999a26d4d')
if __name__=='__main__':unittest.main(verbosity=2)
