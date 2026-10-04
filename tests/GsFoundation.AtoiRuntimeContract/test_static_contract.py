#!/usr/bin/env python3
import copy,importlib.util,json,os,struct,sys,unittest
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
def load(path,name):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
v=load(ROOT/'tools/gs_atoi_runtime_contract/verify_elf.py','verify')
i=load(ROOT/'tools/gs_atoi_runtime_contract/check_known_inputs.py','inputs')
class Tests(unittest.TestCase):
 @classmethod
 def setUpClass(cls):
  cls.elf=Path(os.environ['GS_ELF']);cls.root=Path(os.environ['GS_DEPENDENCY_ROOT']);cls.e=v.reader(cls.elf,cls.root);cls.ops=v.decode(cls.elf,cls.e)
 def test_frozen_proof(self):
  expected=json.loads((v.E/'runtime-contract.json').read_text());expected.pop('directLocaleCallsites');self.assertEqual(v.build(self.elf,self.root),expected)
 def test_undefined_imports(self):self.assertTrue(all(x['sectionIndex']==0 for x in v.metadata(self.e)['imports']))
 def test_version_not_runtime_identity(self):self.assertFalse(v.metadata(self.e)['actualRuntimeBuildIdentified'])
 def test_store_width(self):self.assertEqual(v.prove(self.e,self.ops)['tab']['outputBytes'],4)
 def test_no_overflow_policy(self):self.assertFalse(v.prove(self.e,self.ops)['tab']['calleeOverflowResultEstablished'])
 def test_locale_unknown(self):self.assertTrue(v.prove(self.e,self.ops)['actualLocaleAtNpcLoadUnknown'])
 def mutate(self,pc,op):
  ops=dict(self.ops);ops[pc]=op
  with self.assertRaises(ValueError):v.prove(self.e,ops)
 def test_qword_store_rejected(self):self.mutate(0xf5b03b,'mov QWORD PTR [rdx],rax')
 def test_return_status_mutation(self):self.mutate(0xf5b048,'mov eax,0x1')
 def test_atoi_target_mutation(self):self.mutate(0xf5b032,'call 44bcb8')
 def test_startup_category_mutation(self):self.mutate(0x4b002b,'mov edi,0x0')
 def test_vm_category_mutation(self):self.mutate(0xf98c54,'mov eax,0x6')
 def test_third_category_mutation(self):self.mutate(0xfbb92f,'mov edi,0x6')
 def test_third_result_branch_mutation(self):self.mutate(0xfbb940,'jne fbba0b')
 def test_relocation_symbol_mutation(self):
  e=copy.copy(self.e);e.relocations=copy.deepcopy(e.relocations);e.relocations[0x1e8e7f0]['symbol']='strtol'
  with self.assertRaises(ValueError):v.metadata(e)
 def test_empty_literal_mutation(self):
  e=copy.copy(self.e);old=e.read;e.read=lambda a,n:b'C'if a==0x135d779 and n==1 else old(a,n)
  with self.assertRaises(ValueError):v.prove(e,self.ops)
 def test_registration_pointer_mutation(self):
  e=copy.copy(self.e);old=e.read;e.read=lambda a,n:old(a,8)+struct.pack('<Q',0xf98c7a)if a==0x1c1e110 and n==16 else old(a,n)
  with self.assertRaises(ValueError):v.prove(e,self.ops)
 def test_known_filename_patterns(self):
  for name in ['libc.so.6','libc-2.12.so','ld-linux-x86-64.so.2','glibc-2.12.rpm','a.deb']:self.assertTrue(i.candidate(name))
  for name in ['settings/npcs.txt','SO2GameSvrD.decoder-verified.elf','libcustom.txt']:self.assertFalse(i.candidate(name))
 def test_query_scope_boundaries(self):
  self.assertEqual(len(i.DIRECTORIES),4);self.assertEqual(len(i.ARCHIVES),5);self.assertFalse(any('auth'in Path(x).parts or'browser-state'in Path(x).parts for x in i.DIRECTORIES+i.ARCHIVES))
 def test_recorded_no_candidate(self):
  x=json.loads((v.E/'known-input-query.json').read_text());self.assertEqual(sum(len(q['candidateNames'])for q in x['queryScope']),0);self.assertFalse(x['allHostFilesSearched'])
if __name__=='__main__':unittest.main(verbosity=2)
