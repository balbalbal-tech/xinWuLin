import importlib.util,json,pathlib,unittest
root=pathlib.Path(__file__).resolve().parents[2];spec=importlib.util.spec_from_file_location('g',root/'tools/generate_weapon_definitions.py');g=importlib.util.module_from_spec(spec);spec.loader.exec_module(g)
class Tests(unittest.TestCase):
 def setUp(self):self.data=json.loads((root/'config/player-root-weapon-definitions.json').read_text());self.source=json.loads((root/'config/player-root-weapon-source.generated.json').read_text())
 def gen(self):return g.generate(json.dumps(self.data),json.dumps(self.source))
 def test_exact(self):self.assertEqual(self.gen(),(root/'shared/MobilePlayerRootWeaponContract.Generated.cs').read_text())
 def test_same_mechanism_append_autoregisters(self):
  row=dict(self.data['rows'][0]);row.update(name='FixtureOnly',gsSkillId=999991,clientSkillId=999992,definitionId='fixture-only-unadmitted');self.data['rows'].append(row);sr=dict(self.source['rows'][0]);sr['gsSkillId']=999991;self.source['rows'].append(sr);code=self.gen();self.assertIn('new[]{Stick,Spear,FixtureOnly}',code);self.assertIn('FixtureOnly=new(999991,999992',code)
 def test_duplicates(self):
  self.data['rows'].append(dict(self.data['rows'][0]));self.assertRaises(ValueError,self.gen)
 def test_no_handler(self):
  self.data['rows'][0]['handler']='arbitrary';self.assertRaises(ValueError,self.gen)
 def test_unknown_mechanism(self):
  self.data['mechanism']='new-effect';self.assertRaises(ValueError,self.gen)
 def test_bounds(self):
  for v in (True,-1,2147483648):
   self.data['rows'][0]['gsSkillId']=v;self.assertRaises(ValueError,self.gen)
 def test_bad_source(self):
  self.source['rows'][0]['sourceSha256']='unknown';self.assertRaises(ValueError,self.gen)
 def test_bad_schedule(self):
  self.data['rows'][0]['stopMs']=1;self.assertRaises(ValueError,self.gen)
 def test_authored_cost_forbidden(self):
  self.data['rows'][0]['cost']=3;self.assertRaises(ValueError,self.gen)
 def test_missing_source_rejected(self):
  self.source['rows'].pop();self.assertRaises(ValueError,self.gen)
 def test_duplicate_source_rejected(self):
  self.source['rows'].append(dict(self.source['rows'][0]));self.assertRaises(ValueError,self.gen)
 def test_source_cost_consumed(self):
  self.source['rows'][0]['cost']=4;self.assertIn('"mp",4,',self.gen())
if __name__=='__main__':unittest.main()
