import copy, importlib.util, json, pathlib, tempfile, types, unittest
p=pathlib.Path(__file__).with_name('prepare_gs100_input.py');spec=importlib.util.spec_from_file_location('recipe',p);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
class InputChecks(unittest.TestCase):
 def test_binarywriter_strings(self):
  self.assertEqual(m.string('a'),b'\x01a');self.assertEqual(m.string('x'*128),b'\x80\x01'+b'x'*128)
 def test_duplicate_nonfinite(self):
  for v in [b'{"a":1,"a":2}',b'{"a":NaN}']:
   with self.assertRaises(ValueError):m.obj(v)
 def test_escape_and_symlink(self):
  with tempfile.TemporaryDirectory() as d:
   root=pathlib.Path(d)
   for v in ['../a','\\maps\\..\\a','C:/a']:
    with self.assertRaises(ValueError):m.source_path(root,v)
   (root/'link').symlink_to(root,target_is_directory=True)
   with self.assertRaises(ValueError):m.source_path(root,'link/a')
 def test_existing_output_fails_before_reads(self):
  with tempfile.TemporaryDirectory() as d:
   with self.assertRaises(ValueError):m.generate(types.SimpleNamespace(output=pathlib.Path(d)))
 def test_plan_pins_not_generated(self):
  s=p.read_text();self.assertIn("'expectedPlanSha256' not in inputs",s);self.assertNotIn("expectedPlanSha256=",s)
class VisualPolicyChecks(unittest.TestCase):
 def fixture(self):
  source=dict(sourceGsMapId=100,sourceTemplateKey='synthetic',sourceTemplateLookupHash=123,sourceRevisionSha1=m.REVISION,templateTableSha256='1'*64,templateRowSha256='2'*64,templatePhysicalLine=1,rawRowIncludingNewlineSha256='3'*64,npcResType='synthetic')
  evidence=b'{}';catalog=m.encode(dict(evidenceSha256=m.sha(evidence),mappings=[dict(source=source)]))
  policy=dict(version=1,profile=m.POLICY_PROFILE,authority='NEW-temporary-placeholder-not-historical-foreign-key',reason='synthetic structural unit fixture, not original game data',catalogSha256=m.sha(catalog),evidenceSha256=m.sha(evidence),allowedSources=[source])
  return catalog,evidence,policy
 def reject(self,mutate,expected):
  c,e,p=self.fixture();mutate(p);b=m.encode(p)
  with self.assertRaisesRegex(ValueError,expected):m.select_visual_sources(c,e,b,m.sha(b))
 def test_exact_selection(self):
  c,e,p=self.fixture();b=m.encode(p);pin,receipt=m.select_visual_sources(c,e,b,m.sha(b));self.assertEqual(pin,m.sha(e));self.assertEqual(receipt['allowedSourceCount'],1)
 def test_policy_pin_and_pair(self):
  c,e,p=self.fixture();b=m.encode(p)
  for policy,pin in [(b,'0'*64),(None,'0'*64),(b,None)]:
   with self.assertRaises(ValueError):m.select_visual_sources(c,e,policy,pin)
 def test_wrong_catalog_or_evidence(self):
  self.reject(lambda p:p.update(catalogSha256='0'*64),'visual_policy_catalog_pin')
  self.reject(lambda p:p.update(evidenceSha256='0'*64),'visual_policy_evidence_pin')
 def test_duplicate_source(self):self.reject(lambda p:p['allowedSources'].append(copy.deepcopy(p['allowedSources'][0])),'visual_policy_duplicate_source')
 def test_cross_map(self):self.reject(lambda p:p['allowedSources'][0].update(sourceGsMapId=105),'visual_policy_source_map')
 def test_missing_and_extra_members(self):
  self.reject(lambda p:p.update(allowedSources=[]),'visual_policy_source_budget')
  def extra(p):
   v=copy.deepcopy(p['allowedSources'][0]);v.update(sourceTemplateLookupHash=124,sourceTemplateKey='synthetic-other');p['allowedSources'].append(v)
  self.reject(extra,'visual_policy_source_membership')
 def test_missing_from_two_actual_mappings(self):
  c,e,p=self.fixture();catalog=m.obj(c);v=copy.deepcopy(catalog['mappings'][0]);v['source'].update(sourceTemplateLookupHash=124,sourceTemplateKey='synthetic-other');catalog['mappings'].append(v);c=m.encode(catalog);p['catalogSha256']=m.sha(c);b=m.encode(p)
  with self.assertRaisesRegex(ValueError,'visual_policy_source_membership'):m.select_visual_sources(c,e,b,m.sha(b))
 def test_replaced_member(self):self.reject(lambda p:p['allowedSources'][0].update(templateRowSha256='4'*64),'visual_policy_source_membership')
 def test_unknown_fields_and_strict_types(self):
  self.reject(lambda p:p.update(unknown=True),'visual_policy_fields')
  self.reject(lambda p:p.update(version=True),'visual_policy_profile')
  self.reject(lambda p:p['allowedSources'][0].update(sourceTemplateLookupHash=True),'visual_policy_source_integer')
 def test_policy_budget(self):
  c,e,p=self.fixture();b=b' '*65537
  with self.assertRaisesRegex(ValueError,'visual_policy_budget'):m.select_visual_sources(c,e,b,m.sha(b))
if __name__=='__main__':unittest.main()
