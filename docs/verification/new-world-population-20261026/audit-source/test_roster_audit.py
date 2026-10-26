import pathlib,sys,json,copy,unittest
H=pathlib.Path(__file__).resolve().parent.parent;sys.path.insert(0,str(H));from roster_audit import *
P=json.loads((H/'qa/plan.json').read_text())
def state(mid,epoch=1):return dict(clientMapId=mid,runtimeMapId=1000000+mid,mapEpoch=epoch,revision=epoch,x=P['maps'][str(mid)]['entryX'],z=P['maps'][str(mid)]['entryZ'])
def frames(mid,epoch=1):
 m=P['maps'][str(mid)];es=[dict(entity=e|{('is'+r):e['role']==r for r in ['Npc','Monster','Portal']},generation=1,alive=True) for e in m['sourceEntities']];ps=[dict(portal=copy.deepcopy(p),available=True,code='') for p in m['expectedPortalOptions']];n=max(1,math.ceil(max(len(es),len(ps))/24))
 return [dict(mapEpoch=epoch,page=i,pages=n,entities=es[i*24:(i+1)*24],portals=ps[i*24:(i+1)*24],playableMapIds=P['mapIds'] if i==0 else [],populationSha256=P['populationDecodedSha256'] if i==0 else '') for i in range(n)]
class Tests(unittest.TestCase):
 def setupmap(self,mid=25):
  a=RosterAudit(P,[mid]);a.feed('s2c',63001,dict(accepted=True,catalogSha256=P['configSha256'],position=state(mid)));return a
 def test_all31_exact_paginated_source_rosters_and_acknowledgements(self):
  totals=0
  for mid in P['mapIds']:
   a=self.setupmap(mid)
   for p in frames(mid):a.feed('s2c',63006,p);a.feed('c2s',63007,dict(mapEpoch=1,page=p['page']))
   self.assertTrue(a.snapshot()['allPlannedMapsComplete']);self.assertEqual(a.completed[0]['identityDigest'],P['maps'][str(mid)]['expectedIdentityDigest']);totals+=a.completed[0]['sourceEntityTotal']
  self.assertEqual(totals,6923)
 def test_six_routes_serial_epoch_scope(self):
  for b in P['batches']:
   a=RosterAudit(P,b['route'])
   for epoch,mid in enumerate(b['route'],1):
    a.feed('s2c',63003,dict(position=state(mid,epoch)))
    for p in frames(mid,epoch):a.feed('s2c',63006,p);a.feed('c2s',63007,dict(mapEpoch=epoch,page=p['page']))
   self.assertTrue(a.snapshot()['allPlannedMapsComplete'])
 def test_zero_source_new_maps_have_only_portal_guide_options(self):
  for mid in [168,170]:self.assertEqual(P['maps'][str(mid)]['sourceEntities'],[]);self.assertEqual(len(P['maps'][str(mid)]['expectedPortalOptions']),30)
 def reject_mutation(self,fn):
  a=self.setupmap();ps=frames(25);fn(ps)
  with self.assertRaises(AuditError):
   for p in ps:a.feed('s2c',63006,p);a.feed('c2s',63007,dict(mapEpoch=1,page=p['page']))
 def test_duplicate_entity(self):self.reject_mutation(lambda ps:ps[0]['entities'].__setitem__(1,copy.deepcopy(ps[0]['entities'][0])))
 def test_wrong_prototype(self):self.reject_mutation(lambda ps:ps[0]['entities'][0]['entity'].__setitem__('prototypeId',999999))
 def test_wrong_source_record(self):self.reject_mutation(lambda ps:ps[0]['entities'][0]['entity'].__setitem__('sourceRecordSha256','0'*64))
 def test_wrong_position(self):self.reject_mutation(lambda ps:ps[0]['entities'][0]['entity'].__setitem__('x',99999))
 def test_wrong_generation(self):self.reject_mutation(lambda ps:ps[0]['entities'][0].__setitem__('generation',2))
 def test_unknown_extra_entity(self):self.reject_mutation(lambda ps:ps[0]['entities'][0]['entity'].__setitem__('entityId',12345))
 def test_missing_last_page(self):
  a=self.setupmap();ps=frames(25)
  for p in ps[:-1]:a.feed('s2c',63006,p);a.feed('c2s',63007,dict(mapEpoch=1,page=p['page']))
  self.assertFalse(a.snapshot()['allPlannedMapsComplete'])
 def test_page_without_previous_ack(self):
  a=self.setupmap();ps=frames(25);a.feed('s2c',63006,ps[0])
  with self.assertRaises(AuditError):a.feed('s2c',63006,ps[1])
 def test_ack_wrong_epoch(self):
  a=self.setupmap();a.feed('s2c',63006,frames(25)[0])
  with self.assertRaises(AuditError):a.feed('c2s',63007,dict(mapEpoch=2,page=0))
 def test_page_identity_header(self):self.reject_mutation(lambda ps:ps[0].__setitem__('populationSha256','0'*64))
 def test_playable_wrong_scope(self):self.reject_mutation(lambda ps:ps[0].__setitem__('playableMapIds',P['mapIds']+[169]))
 def test_wrong_portal_spawn(self):self.reject_mutation(lambda ps:ps[0]['portals'][0]['portal'].__setitem__('spawnId',123))
 def test_duplicate_json(self):
  with self.assertRaises(AuditError):unique_json('{"x":1,"x":2}')
 def test_nonfinite_json(self):
  with self.assertRaises(AuditError):unique_json('{"x":NaN}')
 def test_unknown_model_fallback_and_ground_misses_explicit(self):
  rows=[r for m in P['maps'].values() for r in m['renderEntities']];self.assertEqual(sum(not r['groundHit'] for r in rows),12);self.assertEqual(sum(r['expectedIsFallback'] for r in rows),6682);self.assertEqual({r['expectedModelPath'] for r in rows if r['role']!='Portal'},{'res://assets/characters/monster_10019.gltf'})
if __name__=='__main__':unittest.main(verbosity=2)
