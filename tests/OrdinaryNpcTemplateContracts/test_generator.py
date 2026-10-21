import sys,pathlib,json,copy,tempfile,unittest,hashlib
root=pathlib.Path(__file__).resolve().parents[2];sys.path.insert(0,str(root/'tools'));import generate_ordinary_npc_template_contracts as g
resources=pathlib.Path(sys.argv.pop())
class Tests(unittest.TestCase):
 def setUp(self):self.d=json.loads((root/'config/ordinary/npc-template-contracts.v1.json').read_text())
 def test_baseline(self):self.assertIn('new Template(',g.generate(self.d,resources))
 def test_duplicate_json(self):
  with self.assertRaises(ValueError):json.loads('{"a":1,"a":2}',object_pairs_hook=g.unique)
 def test_bad_registry(self):
  for k,v in [('mapId',True),('spawnId',0),('fileName','../unsafe.json'),('sha256','0'*64),('mapDefault',1),('prototypeId',999),('symbol','Other')]:
   d=copy.deepcopy(self.d);d['entries'][0][k]=v
   with self.assertRaises(ValueError):g.generate(d,resources)
 def test_duplicate_identity(self):
  self.d['entries'][1]=self.d['entries'][0]
  with self.assertRaises(ValueError):g.generate(self.d,resources)
 def test_missing_default(self):
  self.d['entries'][0]['mapDefault']=False
  with self.assertRaises(ValueError):g.generate(self.d,resources)
 def test_template_mutations(self):
  e=self.d['entries'][0];t=json.loads((resources/e['fileName']).read_text())
  for k,v in [('x',float('nan')),('y',1),('templateWalkSpeed',-1),('sourceTemplateLevel',True),('unknown',1),('name','a\nb'),('spawnId',1)]:
   bad=copy.deepcopy(t);bad[k]=v
   with self.assertRaises(ValueError):g.validate_template(bad,e)
 def test_config_variant(self):
  old=g.generate(self.d,resources)
  with tempfile.TemporaryDirectory() as tmp:
   p=pathlib.Path(tmp)
   for e in self.d['entries']:(p/e['fileName']).write_bytes((resources/e['fileName']).read_bytes())
   e=next(x for x in self.d['entries'] if x['prototypeId']==1183);f=p/e['fileName'];t=json.loads(f.read_text());t['sourceTemplateLevel']=10;f.write_text(json.dumps(t));e['sha256']=hashlib.sha256(f.read_bytes()).hexdigest()
   self.assertNotEqual(old,g.generate(self.d,p))
if __name__=='__main__':unittest.main()
