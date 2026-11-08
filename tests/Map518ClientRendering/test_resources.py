import base64,gzip,hashlib,json,pathlib,struct,unittest
ROOT=pathlib.Path(__file__).resolve().parents[2];HERE=pathlib.Path(__file__).resolve().parent
class Resources(unittest.TestCase):
 def test_geometry_and_coordinate_equivalence(self):
  r=json.loads(gzip.decompress((HERE/'resources/rendering.json.gz').read_bytes()));s=json.loads((ROOT/'docs/map518-render-components-20261108/render.source.json').read_text());g=json.loads((ROOT/'tests/Map518EngineResources/resources/tianlao518.gltf').read_text())
  self.assertEqual(len(r['draws']),1731);self.assertEqual(len(r['meshes']),73)
  def unpack(value,fmt):
   b=base64.b64decode(value,validate=True);self.assertEqual(len(b)%4,0);return struct.unpack('<'+fmt*(len(b)//4),b)
  def f32(x):return struct.unpack('<f',struct.pack('<f',x))[0]
  for k,m in r['meshes'].items():
   v=unpack(m['vertices'],'f');u=unpack(m['uv'],'f');ix=unpack(m['indices'],'i');source=s['sprites'][k]
   self.assertEqual(list(v),[f32(x) for row in source['vertices'] for x in row]);self.assertEqual(list(u),[f32(x) for a,b in source['uv'] for x in [a,1-b]]);self.assertEqual(list(ix),source['indices']);self.assertTrue(all(0<=x<len(v)//3 for x in ix))
  byid={int(x['extras']['sourceRenderer'].rsplit(':',1)[1]):x for x in g['nodes']}
  sourcebyid={int(x['id'].rsplit(':',1)[1]):x for x in s['renderers']}
  for d in r['draws']:
   src=sourcebyid[d['id']];self.assertEqual(d['sourceOrder'],src['sortingOrder']);self.assertEqual(d['sortPoint'],src['spriteSortPoint'])
   # Existing MapLoader C*M*C row-major basis/translation agrees with
   # independently exported and previously engine-verified glTF matrix.
   m=d['matrix']+[0,0,0,1];sign=[1,1,-1,1];actual=[m[row*4+col]*sign[row]*sign[col] for col in range(4) for row in range(4)]
   self.assertEqual(actual,byid[d['id']]['matrix']);self.assertEqual(d['worldZ'],src['worldMatrix'][2][3])
  self.assertEqual(r['animations'],{});self.assertEqual(r['omittedActiveAnimators'],55)
 def test_textures_materials_and_camera(self):
  m=json.loads((HERE/'resources/map.json').read_text());r=json.loads(gzip.decompress((HERE/'resources/rendering.json.gz').read_bytes()));manifest=json.loads((HERE/'resources/manifest.json').read_text())
  self.assertEqual(m['id'],10518);self.assertEqual(m['camera']['size'],2*manifest['sourceCamera']['orthographic size']);self.assertGreater(m['camera']['size'],0)
  self.assertEqual(len(m['textures']),73);self.assertEqual(len({t['path'] for t in m['textures'].values()}),71)
  for v in m['textures'].values():
   p=ROOT/v['path'].removeprefix('res://');self.assertTrue(p.is_file());header=p.read_bytes()[:24];self.assertEqual(header[:8],b'\x89PNG\r\n\x1a\n');self.assertEqual(struct.unpack('>II',header[16:24]),(v['width'],v['height']))
  for mat in r['materials'].values():
   self.assertEqual(mat['blend'],'alpha');self.assertFalse(mat['zwrite']);self.assertEqual(mat['queue'],3000);self.assertEqual(mat['tint'],[1]*4)
  # Serialized m_SortingLayer is not the source project's ordering index.
  for d in r['draws']:
   if d['sourceLayerID']==1017873673:self.assertEqual(d['layer'],8)
  text=(ROOT/'shared/New_MapBundleIdentityContract.cs').read_text();slice=text[text.index('    public static void Validate('):]
  self.assertTrue((HERE/'Identity.source.cs').read_text().endswith(slice))
if __name__=='__main__':unittest.main()
