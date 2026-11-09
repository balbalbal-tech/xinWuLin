import json,math,pathlib,unittest
import export_render as render
class RenderComponentTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data=render.export(pathlib.Path(__file__).parent/'input')
    def test_actual_source_counts(self):
        self.assertEqual(self.data['statistics'],dict(transforms=1751,spriteRenderers=1731,activeSpriteRenderers=1731,sprites=73,textures=73,texturePixels=4279808,materials=2,animators=55,activeAnimators=55))
    def test_real_dependency_closure(self):
        d=self.data
        for r in d['renderers']:
            self.assertIn(r['transform'],d['transforms']);self.assertIn(r['sprite'],d['sprites'])
            for material in r['materials']:self.assertIn(material,d['materials'])
        for s in d['sprites'].values():self.assertIn(s['texture'],d['textures'])
        self.assertEqual({m['shaderName'] for m in d['materials'].values()},{'Standard','Sprites/Default'})
    def test_geometry_and_source_derived_uv(self):
        for s in self.data['sprites'].values():
            self.assertEqual(len(s['indices'])%3,0);self.assertEqual(len(s['vertices']),len(s['uv']))
            self.assertTrue(all(0<=i<len(s['vertices']) for i in s['indices']))
            self.assertTrue(all(v==0 for uv in s['sourceUv'] for v in uv))
            tex=self.data['textures'][s['texture']];u=s['uvTransform']
            for point,uv in zip(s['vertices'],s['uv']):
                self.assertAlmostEqual(uv[0]*tex['width'],point[0]*u['x']+u['y'])
                self.assertAlmostEqual(uv[1]*tex['height'],point[1]*u['z']+u['w'])
                self.assertTrue(all(-1e-5<=v<=1+1e-5 for v in uv))
    def test_decoded_texture_receipts(self):
        for t in self.data['textures'].values():
            self.assertEqual(t['format'],47);self.assertEqual(len(t['decodedRgbaSha256']),64);self.assertEqual(len(t['rawObjectSha256']),64)
    def test_transform_and_sorting_not_flattened(self):
        d=self.data;self.assertEqual({r['sortingLayer'] for r in d['renderers']},{-5,-3,2})
        for key,t in d['transforms'].items():
            if t['parent']:self.assertIn(t['parent'],d['transforms'])
        for r in d['renderers']:
            self.assertEqual(len(r['worldMatrix']),4);self.assertTrue(all(math.isfinite(v) for row in r['worldMatrix'] for v in row))
    def test_matrix_math_translation_rotation_scale(self):
        t=dict(m_LocalPosition=dict(x=10,y=20,z=30),m_LocalScale=dict(x=2,y=3,z=4),m_LocalRotation=dict(x=0,y=0,z=0,w=1))
        m=render.matrix(t);self.assertEqual(m,[[2,0,0,10],[0,3,0,20],[0,0,4,30],[0,0,0,1]])
        t['m_LocalPosition']=dict(x=1,y=2,z=3);self.assertEqual([row[3] for row in render.multiply(m,render.matrix(t))],[12,26,42,1])
        t['m_LocalRotation']=dict(x=0,y=0,z=math.sqrt(.5),w=math.sqrt(.5));rot=render.matrix(t);self.assertAlmostEqual(rot[0][1],-3);self.assertAlmostEqual(rot[1][0],2)
    def test_corrupt_geometry_fails_closed(self):
        c=dict(m_VertexCount=1,m_Channels=[dict(stream=0,offset=0,format=0,dimension=3)],m_DataSize=[0]*3)
        with self.assertRaisesRegex(ValueError,'vertex_buffer_bounds'):render.channel(c,0)
        c['m_Channels'][0]['format']=1
        with self.assertRaisesRegex(ValueError,'float_channel_schema'):render.channel(c,0)
    def test_no_runtime_or_animation_claim(self):
        d=self.data;self.assertEqual(d['status'],'SOURCE_RENDER_COMPONENTS_NOT_INSTALLED_NOT_OPEN');self.assertTrue(any('not evaluated' in x for x in d['limitations']))
        self.assertFalse(any(x['enabled'] and x['activeInHierarchy'] for x in d['meshRenderers']));self.assertNotIn('spawn',d)
    def test_deterministic_committed_export(self):
        path=render.recover.ROOT/'docs/map518-render-components-20261108/render.source.json'
        self.assertEqual(self.data,json.loads(path.read_text()));self.assertEqual(self.data,render.export(pathlib.Path(__file__).parent/'input'))
if __name__=='__main__':unittest.main(verbosity=2)
