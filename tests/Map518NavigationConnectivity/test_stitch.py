import hashlib,json,pathlib,tempfile,unittest
from stitch_portals import export
HERE=pathlib.Path(__file__).parent
class StitchTests(unittest.TestCase):
 def test_source_graph_exact_and_export_deterministic(self):
  with tempfile.TemporaryDirectory() as d:
   out=pathlib.Path(d);r=export(out)
   self.assertEqual(r['pairedEdges'],332);self.assertEqual(r['polygonCount'],301)
   self.assertFalse(r['mapOpened']);self.assertIsNone(r['entryPoint'])
   self.assertLess(r['maxPolygonAreaDelta'],.0001)
   self.assertTrue(all(0<c['distance']<=1e-5 for c in r['endpointChanges']))
   self.assertEqual((out/'tianlao518.navigation.tres').read_bytes(),(HERE/'resources/tianlao518.navigation.tres').read_bytes())
   self.assertEqual(hashlib.sha256((out/'tianlao518.navigation.tres').read_bytes()).hexdigest(),r['resourceSha256'])
if __name__=='__main__':unittest.main()
