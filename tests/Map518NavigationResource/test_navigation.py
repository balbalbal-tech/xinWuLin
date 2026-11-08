import hashlib,json,pathlib,unittest,sys,struct
import UnityPy
HERE=pathlib.Path(__file__).resolve().parent
ROOT=HERE.parents[1]
class NavigationResourceTests(unittest.TestCase):
 def test_exact_native_height_and_reflection(self):
  sys.path.insert(0,str(ROOT/'tools/map518-source-recovery'))
  import recover
  folder=ROOT/'tools/map518-source-recovery/input'
  env=UnityPy.load(*(recover.verify(folder/n,*pin) for n,pin in recover.PINS.items()))
  nav=next(o for o in env.objects if o.type.name=='NavMeshData').read_typetree()
  expected=[]
  for tile in nav['m_NavMeshTiles']:
   data=bytes(tile['m_MeshData']);nv=struct.unpack_from('<i',data,24)[0]
   for i in range(nv):
    x,y,z=struct.unpack_from('<3f',data,72+i*12);expected.append([x,y,-z])
  receipt=json.loads((HERE/'resources/navigation.manifest.json').read_text())
  self.assertEqual(receipt['vertices'],expected)
 def test_source_projection_polygon_reflection_and_resource_digest(self):
  r=json.loads((HERE/'resources/navigation.manifest.json').read_text())
  source=json.loads((ROOT/'docs/map518-native-source-recovery-20261108/navigation.source.json').read_text())
  self.assertEqual(r['tiles'],50);self.assertEqual(len(r['polygons']),301)
  self.assertEqual(r['source'],source['source']);self.assertIsNone(r['entryPoint'])
  self.assertEqual(r['agent'],source['agent'])
  self.assertEqual(r['sourcePortals'],source['portals'])
  self.assertEqual(r['sourcePolygonMetadata'],[dict(flags=p['flags'],area=p['area'],tile=p['tile']) for p in source['polygons']])
  for i,(x,y,z) in enumerate(r['vertices']):
   self.assertEqual([x,-z],source['vertices'][2*i:2*i+2])
  for a,b in zip(r['polygons'],source['polygons']):self.assertEqual(a,list(reversed(b['vertices'])))
  self.assertEqual(hashlib.sha256((HERE/'resources/tianlao518.navigation.tres').read_bytes()).hexdigest(),r['resourceSha256'])
if __name__=='__main__':unittest.main()
