import base64,hashlib,json,math,pathlib,struct,sys,tempfile,unittest
ROOT=pathlib.Path(__file__).resolve().parents[2]
sys.path.insert(0,str(ROOT/'tools/map518-source-recovery'))
import export_gltf
from PIL import Image
class EngineResourceTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.root=pathlib.Path(__file__).parent/'resources';cls.g=json.loads((cls.root/'tianlao518.gltf').read_text());cls.c=json.loads((ROOT/'docs/map518-render-components-20261108/render.source.json').read_text());cls.manifest=json.loads((cls.root/'manifest.json').read_text());cls.buffer=base64.b64decode(cls.g['buffers'][0]['uri'].split(',',1)[1])
    def values(self,index):
        a=self.g['accessors'][index];v=self.g['bufferViews'][a['bufferView']];width={'VEC3':3,'VEC2':2,'SCALAR':1}[a['type']];fmt={5126:'f',5123:'H'}[a['componentType']]
        raw=struct.unpack_from('<'+fmt*(a['count']*width),self.buffer,v['byteOffset']);return [raw[i:i+width] for i in range(0,len(raw),width)]
    def test_resource_counts_and_non_open_status(self):
        self.assertEqual(len(self.g['nodes']),1731);self.assertEqual(len(self.g['meshes']),73);self.assertEqual(len(self.g['images']),73)
        self.assertEqual(len({n['mesh'] for n in self.g['nodes']}),49)
        self.assertEqual(self.g['extras']['status'],'STATIC_ENGINE_IMPORT_RESOURCE_NOT_INSTALLED_NOT_OPEN');self.assertNotIn('animations',self.g);self.assertNotIn('spawn',self.g)
    def test_source_vertices_uv_and_indices(self):
        for mesh in self.g['meshes']:
            s=self.c['sprites'][mesh['extras']['sourceSprite']];p=mesh['primitives'][0]
            for a,b in zip(self.values(p['attributes']['POSITION']),s['vertices']):
                for i in range(3):self.assertAlmostEqual(a[i],b[i]*(-1 if i==2 else 1),places=6)
            for a,b in zip(self.values(p['attributes']['TEXCOORD_0']),s['uv']):self.assertAlmostEqual(a[0],b[0],places=6);self.assertAlmostEqual(a[1],1-b[1],places=6)
            self.assertEqual([v[0] for v in self.values(p['indices'])],s['indices'])
    def test_every_world_vertex_matches_source_reflection(self):
        source={r['id']:r for r in self.c['renderers']}
        for node in self.g['nodes']:
            r=source[node['extras']['sourceRenderer']];w=r['worldMatrix'];m=node['matrix'];mesh=self.g['meshes'][node['mesh']];p=mesh['primitives'][0]
            sv=self.c['sprites'][r['sprite']]['vertices']
            for a,b in zip(self.values(p['attributes']['POSITION']),sv):
                actual=[sum(m[col*4+row]*a[col] for col in range(3))+m[12+row] for row in range(3)]
                expected=[(sum(w[row][col]*b[col] for col in range(3))+w[row][3])*(-1 if row==2 else 1) for row in range(3)]
                for x,y in zip(actual,expected):self.assertAlmostEqual(x,y,places=5)
            self.assertEqual(node['extras']['sortingLayerID'],r['sortingLayerID']);self.assertEqual(node['extras']['sortingOrder'],r['sortingOrder'])
    def test_texture_pixels_and_hashes(self):
        self.assertEqual(len({x['path'] for x in self.manifest['textures']}),71)
        for r in self.manifest['textures']:
            path=self.root/r['path'];self.assertEqual(path.stat().st_size,r['bytes']);self.assertEqual(hashlib.sha256(path.read_bytes()).hexdigest(),r['sha256'])
            with Image.open(path) as im:self.assertEqual(im.size,(r['width'],r['height']));self.assertEqual(hashlib.sha256(im.convert('RGBA').tobytes()).hexdigest(),r['rgbaSha256'])
    def test_sampler_material_and_no_external_network(self):
        self.assertEqual(self.g['samplers'],[dict(magFilter=9729,minFilter=9729,wrapS=33071,wrapT=33071)])
        for m in self.g['materials']:self.assertTrue(m['doubleSided']);self.assertEqual(m['alphaMode'],'BLEND');self.assertIn('KHR_materials_unlit',m['extensions'])
        self.assertTrue(all(i['uri'].startswith('textures/') and '..' not in i['uri'] for i in self.g['images']))
    def test_deterministic_reexport(self):
        with tempfile.TemporaryDirectory() as d:
            receipt=export_gltf.export(ROOT/'tools/map518-source-recovery/input',pathlib.Path(d))
            self.assertEqual(receipt,self.manifest)
            self.assertEqual((pathlib.Path(d)/'tianlao518.gltf').read_bytes(),(self.root/'tianlao518.gltf').read_bytes())
    def test_matrix_reflection_not_only_translation(self):
        m=[[0,-2,0,3],[1,0,0,4],[0,0,5,6],[0,0,0,1]]
        self.assertEqual(export_gltf.godot_matrix(m),[0,1,0,0,-2,0,0,0,0,0,5,0,3,4,-6,1])
if __name__=='__main__':unittest.main(verbosity=2)
