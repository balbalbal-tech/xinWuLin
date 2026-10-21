import importlib.util,json,pathlib,unittest
root=pathlib.Path(__file__).resolve().parents[2];spec=importlib.util.spec_from_file_location('g',root/'tools/generate_weapon_definitions.py');g=importlib.util.module_from_spec(spec);spec.loader.exec_module(g)
class Tests(unittest.TestCase):
 def setUp(self):self.data=json.loads((root/'config/player-root-weapon-definitions.json').read_text())
 def gen(self):return g.generate(json.dumps(self.data))
 def test_exact(self):self.assertEqual(self.gen(),(root/'shared/MobilePlayerRootWeaponContract.Generated.cs').read_text())
 def test_same_mechanism_append_autoregisters(self):
  row=dict(self.data['rows'][0]);row.update(name='FixtureOnly',gsSkillId=999991,clientSkillId=999992,definitionId='fixture-only-unadmitted');self.data['rows'].append(row);code=self.gen();self.assertIn('new[]{Stick,Spear,FixtureOnly}',code);self.assertIn('FixtureOnly=new(999991,999992',code)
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
  self.data['rows'][0]['sourceSha256']='unknown';self.assertRaises(ValueError,self.gen)
 def test_bad_schedule(self):
  self.data['rows'][0]['stopMs']=1;self.assertRaises(ValueError,self.gen)
if __name__=='__main__':unittest.main()
