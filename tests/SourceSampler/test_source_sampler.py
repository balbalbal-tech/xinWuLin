"""Original sampler metadata and production wrap-key contract; no engine or source writes."""
import collections,hashlib,json,pathlib,re,unittest
import numpy as np
ROOT=pathlib.Path(__file__).resolve().parents[2];SOURCE=ROOT.parent/'source/jianxia2'
class SourceSamplerTests(unittest.TestCase):
 def test_original_npc_sampler_and_png(self):
  for name,source_name in [('npc_10045','npc_10040'),('npc_10069','npc_10069'),('npc_10084','npc_10084_0')]:
   path=ROOT/'client/assets/characters'/f'{name}.gltf';data=json.loads(path.read_text());self.assertEqual(data['samplers'][0]['wrapS'],10497);self.assertEqual(data['samplers'][0]['wrapT'],10497)
   texture=path.parent/data['images'][0]['uri'];original=SOURCE/'Assets/Texture2D'/f'{source_name}.png'
   if original.exists():
    self.assertEqual(hashlib.sha256(texture.read_bytes()).hexdigest(),hashlib.sha256(original.read_bytes()).hexdigest());meta=original.with_name(original.name+'.meta').read_text()
    self.assertEqual(tuple(int(re.search(r'\bwrap'+a+r': (\d+)',meta)[1]) for a in 'UVW'),(0,0,0))
   raw=path.with_suffix('.bin').read_bytes();all_uv=[]
   for mesh in data['meshes']:
    for primitive in mesh['primitives']:
     a=data['accessors'][primitive['attributes']['TEXCOORD_0']];v=data['bufferViews'][a['bufferView']];self.assertEqual(a['componentType'],5126);self.assertEqual(a['type'],'VEC2');uv=np.ndarray((a['count'],2),dtype='<f4',buffer=raw,offset=v.get('byteOffset',0)+a.get('byteOffset',0),strides=(v.get('byteStride',8),4));all_uv.append(uv)
   uv=np.concatenate(all_uv);self.assertGreater(float(uv[:,1].max()),1.5,'original UV really requires repeat')
 def test_character_source_texture_census(self):
  if not SOURCE.exists():self.skipTest('Immutable Unity checkout is needed for source metadata census')
  manifest=json.loads((ROOT/'client/assets/characters/manifest.json').read_text());textures={f for m in manifest['models'] for f in m.get('source_files',[]) if f.endswith('.png')};counts=collections.Counter()
  for f in textures:
   text=(SOURCE/(f+'.meta')).read_text();counts[tuple(int(re.search(r'\bwrap'+a+r': (\d+)',text)[1]) for a in 'UVW')]+=1
  self.assertEqual(len(textures),1576);self.assertEqual(counts,{(0,0,0):1576})
 def test_wrap_variants_preserve_other_source_shader_rules(self):
  code=(ROOT/'client/World/SourceMaterials.cs').read_text();self.assertIn('bool textureRepeat=false',code);self.assertIn('string key=mode+":"+zwrite+":"+textureRepeat',code);self.assertIn('textureRepeat?"repeat_enable":"repeat_disable"',code);self.assertIn('if (color.a < alpha_cut) discard',code);self.assertIn('COLOR * source_tint',code);self.assertNotIn('instance uniform vec4',code)
if __name__=='__main__':unittest.main()
