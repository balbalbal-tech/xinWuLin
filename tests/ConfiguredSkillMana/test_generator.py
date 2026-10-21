import importlib.util,json,pathlib,unittest
root=pathlib.Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('g',root/'tools/generate_skill_mana.py');g=importlib.util.module_from_spec(spec);spec.loader.exec_module(g)
class GeneratorTests(unittest.TestCase):
 def setUp(self):self.raw=(root/'config/ordinary-skill-mana.generated.json').read_bytes();self.data=json.loads(self.raw)
 def test_checked_in_is_exact(self):self.assertEqual(g.generate(self.raw),(root/'server/GS/WalkStep/ConfiguredSkillManaDebit.Generated.cs').read_text())
 def test_projection_changes_generated_capability(self):
  self.data['rows'][0]['manaCost']=11;self.assertIn(', 1, 11, ',g.generate(json.dumps(self.data).encode()))
 def test_duplicate_rejected(self):
  self.data['rows'].append(self.data['rows'][0]);self.assertRaises(ValueError,g.generate,json.dumps(self.data).encode())
 def test_bad_cost_rejected(self):
  for cost in (-1,0,True,1.1,1000001):
   self.data['rows'][0]['manaCost']=cost;self.assertRaises(ValueError,g.generate,json.dumps(self.data).encode())
 def test_unknown_fields_rejected(self):
  self.data['rows'][0]['arbitraryHandler']='run';self.assertRaises(ValueError,g.generate,json.dumps(self.data).encode())
 def test_id_int32_bounds_rejected(self):
  for field in ('sourceSkillId','displaySkillId'):
   data=json.loads(self.raw);data['rows'][0][field]=2147483648;self.assertRaises(ValueError,g.generate,json.dumps(data).encode())
 def test_boolean_schema_rejected(self):
  self.data['schemaVersion']=True;self.assertRaises(ValueError,g.generate,json.dumps(self.data).encode())
 def test_published_baseline_projection_count(self):
  self.assertEqual(len(self.data['rows']),18);self.assertEqual(sum(not r['requiresRootCombat'] for r in self.data['rows']),2)
if __name__=='__main__':unittest.main()
