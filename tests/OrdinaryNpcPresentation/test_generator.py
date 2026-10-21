import importlib.util,json,pathlib,copy,unittest
root=pathlib.Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('gen',root/'tools/generate_ordinary_npc_presentation.py');g=importlib.util.module_from_spec(s);s.loader.exec_module(g)
class Tests(unittest.TestCase):
 def setUp(self):self.d=json.loads((root/'config/ordinary/npc-presentation.v1.json').read_text())
 def test_repeat(self):self.assertEqual(g.generate(self.d),g.generate(self.d))
 def test_duplicate_key(self):
  with self.assertRaises(ValueError):json.loads('{"a":1,"a":2}',object_pairs_hook=g.unique)
 def test_bad_fields(self):
  self.d['extra']=1
  with self.assertRaises(ValueError):g.generate(self.d)
 def test_invalid_values(self):
  for k,v in [('prototypeId',True),('assetValue',1),('modelId',0),('modelPath','res://assets/characters/../bad.gltf'),('showCombatStats',1),('fallbackHeading',45),('asset','../bad')]:
   d=copy.deepcopy(self.d);d['entries'][0][k]=v
   with self.assertRaises(ValueError):g.generate(d)
 def test_duplicate_identity(self):
  self.d['entries'].append(self.d['entries'][0])
  with self.assertRaises(ValueError):g.generate(self.d)
 def test_prop_identity(self):
  self.d['entries'][0]['rightProp']['resourceName']='different'
  with self.assertRaises(ValueError):g.generate(self.d)
 def test_config_consumed(self):
  old=g.generate(self.d);self.d['entries'][-1]['modelPath']='res://assets/characters/reviewed.gltf';self.assertNotEqual(old,g.generate(self.d))
if __name__=='__main__':unittest.main()
