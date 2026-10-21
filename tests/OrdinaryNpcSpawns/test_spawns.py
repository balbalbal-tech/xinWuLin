import importlib.util,pathlib,json,sys,unittest,copy,re,struct
root=pathlib.Path(__file__).resolve().parents[2];sys.path.insert(0,str(root/'tools'))
import generate_ordinary_npc_spawns as g
class Tests(unittest.TestCase):
 def setUp(self):self.d=json.loads((root/'config/ordinary/npc-spawns.v1.json').read_text())
 def test_count(self):self.assertEqual(len(self.d['entries']),33)
 def test_bad_domains(self):
  for k,v in [('spawnId',True),('x',float('nan')),('z',float('inf')),('y',1),('heading',45),('name','a\nb'),('leftWeapon',-1),('mapId',999)]:
   d=copy.deepcopy(self.d);d['entries'][0][k]=v
   with self.assertRaises(ValueError):g.generate(d)
 def test_duplicates(self):
  self.d['entries'].append(self.d['entries'][0])
  with self.assertRaises(ValueError):g.generate(self.d)
 def test_config_consumed(self):
  old=g.generate(self.d);self.d['entries'][4]['x']+=1;self.assertNotEqual(old,g.generate(self.d))
if __name__=='__main__':unittest.main()
