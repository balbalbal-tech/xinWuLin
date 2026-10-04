#!/usr/bin/env python3
"""Static decoding/write proof plus exact delivery delta. Never executes GS code."""
import copy,hashlib,importlib.util,json,os,re,struct,sys,tempfile,unittest
from pathlib import Path,PurePosixPath
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/template-twelve-integers/evidence'
def module(path,name):
 spec=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m
prep=module(ROOT/'tools/gs_template_twelve_integers/prepare_dependencies.py','prepare')
BEFORE=(E/'query.before.cs.txt').read_text();AFTER=(ROOT/prep.CHANGED).read_text()
def body(text,signature):
 start=text.index(signature);start=text.index('{',start);depth=1;i=start+1
 while depth:
  depth+=(text[i]=='{')-(text[i]=='}');i+=1
 return text[start:i]
def manifest(root,text):
 rows={}
 for line in text.splitlines():
  match=re.fullmatch(r'([0-9a-f]{64})  ([^\r\n]+)',line)
  if match is None:raise ValueError('Malformed manifest')
  sha,name=match.groups();path=PurePosixPath(name)
  if path.is_absolute() or str(path)!=name or any(x in ('','.','..')for x in name.split('/')) or '\\'in name:raise ValueError('Noncanonical path')
  if name in rows:raise ValueError('Duplicate path')
  rows[name]=sha
 if [x for x in rows if x.startswith('server/')]!=[prep.CHANGED]:raise ValueError('Exactly approved production file')
 for name,sha in rows.items():
  if hashlib.sha256((root/name).read_bytes()).hexdigest()!=sha:raise ValueError('Payload hash mismatch')
 return rows
def delivery():
 path=ROOT/'docs/gs-foundation/template-twelve-integers/FILES.sha256'
 return(path if path.is_file()else ROOT/'FILES.sha256').read_text()
class Tests(unittest.TestCase):
 @classmethod
 def setUpClass(cls):
  cls.root=Path(os.environ['GS_DEPENDENCY_ROOT']);cls.rows=prep.collect(cls.root)
  cls.v=module(cls.root/'tools/gs_template_initial_integers/verify_elf.py','historical_source_verifier')
  cls.e,cls.f=cls.v.load(Path(os.environ['GS_ELF']),cls.root);cls.proof=cls.v.prove(cls.f)
 def mutation(self,pc,instruction):
  changed=copy.deepcopy(self.f)
  for rows in changed.values():
   for i,(address,raw,op)in enumerate(rows):
    if address==pc:rows[i]=(address,raw,instruction)
  with self.assertRaises(ValueError):self.v.prove(changed)
 def test_exact_four_function_bytes(self):self.assertEqual(len(self.f),4)
 def test_actual_tab_vtable(self):self.assertEqual(struct.unpack('<Q',self.e.read(0x1c26a00,8))[0],0xf5afd8)
 def test_all_twelve_columns(self):self.assertEqual([x['column']for x in self.proof['integerCalls']],[2,3,4,5,6,7,8,9,10,13,14,15])
 def test_source_widths_offsets(self):
  self.assertEqual([(x['templateOffset'],x['width'])for x in self.proof['integerCalls']],[(0x44,1),(0x4c,1),(0x4d,1),(0x48,4),(0x4e,1),(0x4f,1),(0x50,1),(0x51,1),(0x54,4),(0x60,2),(0x62,2),(0x64,2)])
 def test_defaults_ignored_status(self):self.assertTrue(all(x['defaultValue']==0 and x['sourceStatusIgnored']for x in self.proof['integerCalls']))
 def test_known_prefix_and_pending(self):
  k=set(range(68))
  for r in self.proof['integerCalls']:k.update(range(r['templateOffset'],r['templateOffset']+r['width']))
  self.assertEqual((len(k),364-len(k)),(89,275));self.assertEqual(self.v.ROWS[-1][4],0x5f73e0)
  self.assertFalse(self.proof['laterUnclosedCalleePreservationProven']);self.assertFalse(self.proof['laterStringBoundaryAfterTwelveCalls']['closed'])
 def test_frozen_source_contract_matches_decoding(self):
  x=json.loads((E/'source-contract.json').read_text());self.assertEqual(x['integerCalls'],self.proof['integerCalls']);self.assertEqual(x['nextPending'],self.proof['laterStringBoundaryAfterTwelveCalls']);self.assertEqual((x['knownBytes'],x['unknownBytes'],x['continuation']),(89,275,0x5f73e0));self.assertFalse(x['OriginalLoaderCompleted']);self.assertFalse(x['originalCodeExecuted'])
 def test_byte_width_mutation(self):self.mutation(0x5f711c,'mov DWORD PTR [rbp-0x57c],eax')
 def test_word_width_mutation(self):self.mutation(0x5f7355,'mov BYTE PTR [rbp-0x560],al')
 def test_dword_pointer_mutation(self):self.mutation(0x5f71c4,'add rdx,0x44')
 def test_default_mutation(self):self.mutation(0x5f7107,'mov ecx,0x1')
 def test_column_mutation(self):self.mutation(0x5f718e,'mov edx,0x5')
 def test_vtable_slot_mutation(self):self.mutation(0x5f70f3,'add rdx,0x38')
 def test_output_not_status_mutation(self):self.mutation(0x5f7116,'mov eax,0x1')
 def test_table_wrapper_mutation(self):self.mutation(0x4bab52,'mov rax,QWORD PTR [rax+0x8]')
 def test_next_parser_mutation(self):self.mutation(0x5f7431,'call 4b306a')
 def test_before_exact_pin(self):self.assertEqual(hashlib.sha256(BEFORE.encode()).hexdigest(),'56d3ffc059fcc07d0b3923c8bf23d99123a5a71522d1ad3caeb97b194d16d4b9')
 def test_single_delta(self):self.assertEqual(len(json.loads((E/'shared-delta.json').read_text())['changes']),1)
 def test_existing_private_import_body_unchanged(self):self.assertEqual(body(AFTER,'private static New_TemplateQueryBuildResult ImportNameRowFragment('),body(BEFORE,'private static New_TemplateQueryBuildResult ImportNameRowFragment('))
 def test_three_old_public_factories_unchanged(self):
  for name in ['New_ImportNameRowFragment','New_ImportNameRowFragment8192','New_ImportFirstIntegerFragment8192']:
   pattern=r'public static New_TemplateQueryBuildResult '+name+r'\(.*?;'
   self.assertEqual(re.search(pattern,AFTER,re.S).group(),re.search(pattern,BEFORE,re.S).group())
 def test_old_dispose_body_unchanged(self):self.assertEqual(body(AFTER,'public void Dispose()'),body(BEFORE,'public void Dispose()'))
 def test_bound_observation_shape(self):
  self.assertIn('public readonly record struct New_TemplateIntegerObservation(',AFTER);self.assertIn('12 * 7 * 4',AFTER);self.assertIn('stackalloc New_TemplateIntegerObservation[12]',AFTER)
 def test_no_required_metadata_allocation_after_insert(self):
  method=body(AFTER,'public static New_TemplateIntegerBuildResult New_ImportTwelveIntegerFragmentWithAsciiEqualsTail8192(')
  self.assertLess(method.index('parsed.ToArray()'),method.index('owner.index.Recovered_GetOrInsertAt4d4c58'))
  tail=method[method.index('owner.index.Recovered_StoreMappedValueAt4caaf3'):]
  self.assertNotIn('new Value',tail);self.assertNotIn('ToArray',tail);self.assertIn('public readonly record struct New_TemplateIntegerBuildResult',AFTER)
 def test_current_all_dependencies_pinned(self):self.assertEqual(len(self.rows),40)
 def extra(self,name):
  with tempfile.TemporaryDirectory()as tmp:
   root=Path(tmp)
   for p,b,a in self.rows:q=root/p;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(a)
   q=root/name;q.write_bytes(q.read_bytes()+b'\n')
   with self.assertRaises(ValueError):prep.collect(root)
 def test_getter_second_delta_refused(self):self.extra('server/GS/Configuration/KTabFile.cs')
 def test_ini_second_delta_refused(self):self.extra('server/GS/Configuration/KIniFile.cs')
 def test_registry_second_delta_refused(self):self.extra('server/GS/IdentityRegistry/Recovered_IdentityRegistry.cs')
 def test_old_assertions_change_refused(self):self.extra('tests/GsFoundation.TemplateInitialIntegers/Program.cs')
 def test_manifest_selected_payload_not_checkout(self):self.assertEqual([x for x in manifest(ROOT,delivery())if x.startswith('server/')],[prep.CHANGED])
 def test_extra_manifest_production_refused(self):
  with self.assertRaisesRegex(ValueError,'Exactly approved'):manifest(ROOT,delivery()+'0'*64+'  server/Unapproved.cs\n')
 def test_tampered_manifest_refused(self):
  with self.assertRaisesRegex(ValueError,'hash'):manifest(ROOT,delivery().replace(hashlib.sha256(AFTER.encode()).hexdigest(),'0'*64))
 def test_historical_evidence_not_rewritten(self):
  for name in ['template-initial-integers','tab-ascii-equals-tail','template-query-capacity','npc-template-query']:
   self.assertEqual((E/f'historical-{name}-FILES.sha256').read_bytes(),(self.root/f'docs/gs-foundation/{name}/FILES.sha256').read_bytes())
if __name__=='__main__':unittest.main(verbosity=2)
