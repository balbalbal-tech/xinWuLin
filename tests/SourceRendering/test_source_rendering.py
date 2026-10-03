#!/usr/bin/env python3
"""Source sidecar geometry/material contracts; no Godot import or texture mutation."""
import base64, gzip, json, pathlib, struct, unittest
import numpy as np
ROOT=pathlib.Path(__file__).resolve().parents[2]
class SourceRenderingTests(unittest.TestCase):
 def test_payload_geometry_and_order(self):
  for path in sorted((ROOT/'client/assets/maps').glob('*/rendering.json.gz')):
   data=json.loads(gzip.decompress(path.read_bytes()));legacy=json.loads(path.with_name('map.json').read_text())
   expected_sprites=[item for item in legacy['sprites'] if item['active'] and item['sprite']]
   self.assertEqual(data['statistics']['spriteRenderers'],len(expected_sprites))
   self.assertEqual(legacy['statistics']['visibleSpriteRenderers']-len(expected_sprites),sum(item['active'] and not item['sprite'] for item in legacy['sprites']))
   self.assertEqual(data['statistics']['tileCells'],legacy['statistics']['visibleTileCells'])
   self.assertEqual(sum(x.get('tileCount',0) for x in data['draws']),data['statistics']['tileCells'])
   for key,mesh in data['meshes'].items():
    v=np.frombuffer(base64.b64decode(mesh['vertices']),dtype='<f4').reshape(-1,3);uv=np.frombuffer(base64.b64decode(mesh['uv']),dtype='<f4').reshape(-1,2);ix=np.frombuffer(base64.b64decode(mesh['indices']),dtype='<i4')
    self.assertTrue(np.isfinite(v).all());self.assertTrue(np.isfinite(uv).all());self.assertEqual(len(v),len(uv));self.assertEqual(len(ix)%3,0);self.assertTrue(ix.min()>=0 and ix.max()<len(v))
    self.assertTrue((ROOT/'client/assets/maps/textures'/f'{mesh["texture"]}.png').exists())
   source_sprites={item['id']:item for item in legacy['sprites']}
   for draw in data['draws']:
    self.assertIn(draw['mesh'],data['meshes']);self.assertIn(draw['material'],data['materials']);self.assertEqual(len(draw['matrix']),12)
    if draw['kind']=='sprite':
     self.assertEqual(draw['order'],-int(np.float32(np.float32(draw['worldZ'])*np.float32(10))))
     self.assertEqual(draw['sortPoint'],source_sprites[draw['id']]['sortPoint'])
     self.assertTrue(np.allclose(draw['matrix'],source_sprites[draw['id']]['matrix'],rtol=1e-6,atol=1e-5),'source transform including Y retained')
    else:self.assertEqual(draw['order'],draw['sourceOrder'])
   if path.parent.name=='10001_wulingmeng':self.assertTrue(any(abs(x['matrix'][7])>.1 for x in data['draws']),'known elevated source world Y retained')
   self.assertTrue(all(m['shader']!='unknown' for m in data['materials'].values()))
 def test_renderer_tint_does_not_allocate_global_instance_buffer(self):
  material=(ROOT/'client/World/SourceMaterials.cs').read_text();loader=(ROOT/'client/World/MapLoader.cs').read_text()
  self.assertNotIn('instance uniform vec4',material);self.assertIn('uniform vec4 source_tint',material);self.assertIn('SetShaderParameter("source_tint",rendererTint??Colors.White)',material)
  self.assertNotIn('SetInstanceShaderParameter',loader);self.assertIn('Dictionary<(string Texture,string Material,Color Tint),ShaderMaterial>',loader);self.assertIn('MakeMesh(f.GetProperty("sprite").GetString()!,materialId,rendererTint)',loader)
  for path in sorted((ROOT/'client/assets/maps').glob('*/rendering.json.gz')):
   d=json.loads(gzip.decompress(path.read_bytes()));keys=set();meshkeys=set()
   for draw in d['draws']:
    tint=tuple(draw['color']);self.assertTrue(np.isfinite(tint).all());mid=draw['material'];mesh=d['meshes'][draw['mesh']];keys.add((mesh['texture'],mid,tint));meshkeys.add((draw['mesh'],mid,tint))
    if 'animation' in draw:
     for frame in d['animations'][draw['animation']]['frames']:
      mesh=d['meshes'][frame['sprite']];keys.add((mesh['texture'],mid,tint));meshkeys.add((frame['sprite'],mid,tint))
   self.assertGreater(len(keys),0);self.assertLessEqual(len(keys),len(meshkeys))
   if path.parent.name=='10001_wulingmeng':self.assertEqual(len(d['draws']),6062)
   if path.parent.name=='10025_quanzhou':self.assertEqual(len(d['draws']),6965)
 def test_csharp_never_encodes_sort_in_geometry(self):
  code=(ROOT/'client/World/SourceRenderOrder.cs').read_text();self.assertIn('SortingOffset',code);self.assertNotIn('.Position=',code);self.assertNotIn('RenderPriority=',code)
  actor=(ROOT/'client/World/ActorView.cs').read_text();self.assertIn('RegisterSourceModel(_model)',actor);self.assertIn('RegisterSourceModel(_weaponAttachment)',actor);self.assertIn('RegisterSourceModel(_mountModel)',actor);self.assertIn('3000, -GlobalPosition.Z, this',actor)
if __name__=='__main__':unittest.main()
