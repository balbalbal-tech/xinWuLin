import unittest,pathlib,json,sys,copy
P=pathlib.Path(__file__).resolve().parents[1];sys.path.insert(0,str(P/'tools'));import validate_source as v;import generate as g
R=json.loads((P/'config/registry.v1.json').read_text());S=json.loads((P/'config/source-support.json').read_text())
class Tests(unittest.TestCase):
 def test_all_rows(self):self.assertEqual(v.validate(R,S),{'rows':6097,'prototypes':64,'maps':31})
 def test_fields(self):
  for field in ['entityId','spawnId','mapId','sourceMapType','runtimeMapId','prototypeId','modelId','x','y','z','heading','sourceLevel','sourceRound','sourceStageIndex','sourceTrait','sourceIdleType','sourceWayPointId','sourceCharElite','sourceCharRace']:
   with self.subTest(field=field):
    r=copy.deepcopy(R);r['monsters'][0][field]=999
    with self.assertRaises((ValueError,KeyError)):v.validate(r,S)
 def test_bool_flags(self):
  for field in ['respawn','placeholder','sourceJoinCombat','sourceUndead','sourceLossless','sourceActivity','sourceClientInvisible','sourceOutCombatRevive']:
   with self.subTest(field=field):
    r=copy.deepcopy(R);r['monsters'][0][field]=not r['monsters'][0][field]
    with self.assertRaises(ValueError):v.validate(r,S)
 def test_swapped_hash_domains(self):
  for a,b in [('binarySpawnRowSha256','canonicalDecodedSpawnSha256'),('binaryPrototypeRowSha256','canonicalDecodedPrototypeSha256')]:
   r=copy.deepcopy(R);x=r['monsters'][0];x[a],x[b]=x[b],x[a]
   with self.assertRaises(ValueError):v.validate(r,S)
 def test_portal_collision(self):
  r=copy.deepcopy(R);r['monsters'][0].update(entityId=200000201,spawnId=201,prototypeId=1087,role='Portal',sourceTable='staticobject_spawn')
  with self.assertRaises((ValueError,KeyError)):v.validate(r,S)
 def test_npc(self):
  r=copy.deepcopy(R);r['monsters'][0]['role']='Npc'
  with self.assertRaises(ValueError):v.validate(r,S)
 def test_duplicate(self):
  r=copy.deepcopy(R);r['monsters'][1]=r['monsters'][0]
  with self.assertRaises(ValueError):v.validate(r,S)
 def test_removed(self):
  r=copy.deepcopy(R);r['monsters'].pop()
  with self.assertRaises(ValueError):v.validate(r,S)
 def test_zero_map_fabrication(self):
  r=copy.deepcopy(R);r['monsters'][0]['mapId']=170
  with self.assertRaises(ValueError):v.validate(r,S)
 def test_budget_underflow(self):
  r=copy.deepcopy(R);next(m for m in r['maps']if m['mapId']==36)['healthPagesAt32']=7
  with self.assertRaises(ValueError):v.validate(r,S)
 def test_nan(self):
  r=copy.deepcopy(R);r['monsters'][0]['x']=float('nan')
  with self.assertRaises(ValueError):v.validate(r,S)
 def test_json_duplicate_key(self):
  with self.assertRaises(ValueError):g.parse('{"a":1,"a":2}')
 def test_json_nonfinite(self):
  with self.assertRaises(ValueError):g.parse('{"a":NaN}')
 def test_zero_and_budget(self):
  self.assertEqual([m['mapId']for m in R['maps']if not m['monsterCount']],[2,12,22,25,29,33,38,71,107,168,170]);self.assertEqual(max(m['healthPagesAt32']for m in R['maps']),30)
 def test_conservative_candidates(self):
  self.assertEqual(sum(x['sourceJoinCombat']and not x['sourceUndead']for x in R['monsters']),6088);self.assertEqual(sum(not x['respawn']for x in R['monsters']),11)
if __name__=='__main__':unittest.main(verbosity=2)
