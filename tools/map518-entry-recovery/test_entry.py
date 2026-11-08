import copy,json,unittest
from recover_entry import recover,validate_entry,ROOT
class EntryTests(unittest.TestCase):
 @classmethod
 def setUpClass(cls):
  cls.r=recover();cls.nav=json.loads((ROOT/'tests/Map518NavigationResource/resources/navigation.manifest.json').read_text())
 def test_original759_not_same_number518(self):
  self.assertEqual(self.r['teleportPoint']['Id'],759);self.assertEqual(self.r['coordinateValidation']['sourceNavigationPolygonIds'],[49]);self.assertEqual(self.r['excludedSameNumberTeleport']['map_id'],108);self.assertFalse(self.r['mapOpened'])
 def test_pop_is_other_map(self):self.assertEqual(self.r['mapInfo']['pop_map_id'],2)
 def test_complete_tables_validated(self):
  self.assertEqual({r['name']:r['decodedRows'] for r in self.r['tableValidation']},{'map_info':189,'scene_info':189,'teleport_point':652})
  self.assertTrue(all(r['unreadBytes']==0 and r['duplicateKeys']==0 for r in self.r['tableValidation']))
 def test_wrong_identity_and_outside_fail(self):
  for updates in [dict(Id=518),dict(map_id=108),dict(map_type=2),dict(x=999),dict(x=1,z=1),dict(x=float('nan'))]:
   with self.subTest(updates=updates),self.assertRaises(ValueError):
    t=copy.deepcopy(self.r['teleportPoint']);t.update(updates);validate_entry(t,self.r['mapInfo'],self.r['sceneInfo'],self.nav)
if __name__=='__main__':unittest.main()
