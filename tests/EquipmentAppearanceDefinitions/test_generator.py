import copy, importlib.util, json, pathlib, tempfile, unittest
ROOT=pathlib.Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('equipment_generator',ROOT/'scripts/generate_equipment_appearance.py');g=importlib.util.module_from_spec(spec);spec.loader.exec_module(g)
class GeneratorTests(unittest.TestCase):
 def setUp(self):self.raw=(ROOT/g.DATA).read_bytes();self.data=json.loads(self.raw)
 def test_deterministic_output(self):
  g.update(ROOT,True);self.assertEqual(g.load_definitions(self.raw),g.load_definitions(self.raw));self.assertEqual(len(g.load_definitions(self.raw)['weapons']),17)
 def test_boundaries(self):
  rows=g.load_definitions(self.raw)['weapons']
  self.assertEqual({r['unityItem'] for r in rows if r['requiresFemaleBody']},{1004,1012,1014})
  self.assertEqual({r['unityItem'] for r in rows if not r['combatTestLookup']},{1004,1012,1014})
  self.assertEqual({r['unityItem'] for r in rows if r['handType']==0},{1005,1007})
 def test_names_and_flags(self):
  rows=g.load_definitions(self.raw)['weapons'];expected={1001:'戒刀',1010:'锡杖',2249:'无我道人之四象法剑',2171:'伏魔金刚之战意刀',2177:'传经法师之禅静杖',1006:'铁枪',1008:'竹木弓',1009:'水火棍',1011:'判官笔',1002:'柳叶双刀',1005:'飞鱼手',1007:'柳叶刀',1013:'黑铁爪',1015:'新手匕首',1012:'玉韵琴',1014:'短笛',1004:'白羽'}
  self.assertEqual({r['unityItem']:r['name'] for r in rows},expected)
  self.assertEqual({r['unityItem'] for r in rows if r['displayTestSuffix']},{1001,1010})
  self.assertEqual({r['unityItem'] for r in rows if r['newDisplayLabel']},{1001,1010,1006,1008,1009,1011,1002,1013,1015})
 def test_invalid_definitions(self):
  mutations=[lambda d:d.update(schemaVersion=True),lambda d:d.update(schemaVersion=2),lambda d:d.update(unexpected=1),lambda d:d['source'].update(weaponSourceSha256='bad'),lambda d:d['source'].update(baselineCommit='bad'),lambda d:d['weapons'].append(copy.deepcopy(d['weapons'][0]))]
  mutations += [lambda d,k=k,v=v:d['weapons'][0].update({k:v}) for k,v in [('handType',4),('model',0),('resource','../bad'),('resource','wea_x;'),('resource','wea_x\n'),('symbol','Blade\n'),('genre',1),('detail',15),('unityItem',True),('unityItem',0),('particular',-1),('requiresFemaleBody',1),('symbol','Definitions'),('symbol','x;'),('name','bad\nname'),('extra','ignored')]]
  mutations += [lambda d:d['weapons'][10].update(resource='wea_knife_5')]
  for mutate in mutations:
   d=copy.deepcopy(self.data);mutate(d)
   with self.assertRaises(ValueError):g.load_definitions(json.dumps(d).encode())
 def test_duplicate_json_key(self):
  raw=self.raw.replace(b'"schemaVersion": 1',b'"schemaVersion": 2, "schemaVersion": 1')
  with self.assertRaisesRegex(ValueError,'duplicate_json_key'):g.load_definitions(raw)
 def test_config_addition(self):
  with tempfile.TemporaryDirectory() as tmp:
   root=pathlib.Path(tmp);(root/g.DATA).parent.mkdir(parents=True);(root/g.OUTPUT).write_text((ROOT/g.OUTPUT).read_text());d=copy.deepcopy(self.data);r=copy.deepcopy(d['weapons'][0]);r.update(symbol='ConfigurationOnlyProbe',unityItem=900001,particular=900001,name='Synthetic presentation fixture',combatTestLookup=False);d['weapons'].append(r);(root/g.DATA).write_text(json.dumps(d))
   before=(root/g.OUTPUT).read_bytes();g.update(root,True);g.update(root);self.assertEqual(before,(root/g.OUTPUT).read_bytes());self.assertNotIn('ConfigurationOnlyProbe',(root/g.OUTPUT).read_text());self.assertEqual(len(g.load_definitions((root/g.DATA).read_bytes())['weapons']),18)

 def test_failure_does_not_write(self):
  with tempfile.TemporaryDirectory() as tmp:
   root=pathlib.Path(tmp);(root/g.DATA).parent.mkdir(parents=True);before=(ROOT/g.OUTPUT).read_bytes();(root/g.OUTPUT).write_bytes(before);(root/g.DATA).write_text('{"schemaVersion":2}')
   with self.assertRaises(ValueError):g.update(root)
   self.assertEqual(before,(root/g.OUTPUT).read_bytes())
if __name__=='__main__':unittest.main(verbosity=2)
