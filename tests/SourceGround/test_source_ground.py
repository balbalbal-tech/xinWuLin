"""Cross-check all generated ground shapes against independent existing scene records."""
import base64,collections,gzip,hashlib,json,pathlib,unittest
import numpy as np
ROOT=pathlib.Path(__file__).resolve().parents[2]
class SourceGroundTests(unittest.TestCase):
 def test_all_source_colliders(self):
  manifest=json.loads((ROOT/'client/assets/maps/source-ground-manifest.json').read_text());self.assertEqual(len(manifest['maps']),29);counts=collections.Counter()
  for row in manifest['maps']:
   p=ROOT/'client/assets/maps'/row['map'];blob=(p/'ground.json.gz').read_bytes();raw=gzip.decompress(blob);d=json.loads(raw);old=json.loads((p/'map.json').read_text());render=json.loads(gzip.decompress((p/'rendering.json.gz').read_bytes()))
   self.assertEqual(hashlib.sha256(blob).hexdigest(),row['sha256']);self.assertEqual(hashlib.sha256(raw).hexdigest(),row['decodedSha256']);self.assertEqual(d['sourceSceneSha256'],render['sourceSceneSha256']);self.assertEqual(d['mask'],(1<<0)|(1<<21)|(1<<28));self.assertTrue(d['queriesHitTriggers']);self.assertFalse(d['queriesHitBackfaces']);self.assertEqual(blob[4:8],b'\0'*4)
   expected={c['id']:c for c in old['colliders'] if c['active']};self.assertEqual({s['id'] for s in d['shapes']},set(expected))
   for s in d['shapes']:
    c=expected[s['id']];counts[s['kind']]+=1;self.assertEqual(s['trigger'],c['trigger']);self.assertIn(s['layer'],(0,21,28));self.assertTrue(np.isfinite(s['matrix']).all())
    if s['kind']=='box':
     self.assertTrue(np.allclose(s['matrix'],c['matrix'],atol=5.1e-7,rtol=0));self.assertTrue(np.allclose(s['center'],c['center'],atol=5.1e-7,rtol=0));self.assertTrue(np.allclose(s['size'],c['size'],atol=5.1e-7,rtol=0))
    else:
     self.assertTrue(np.allclose(s['vertices'],c['vertices'],atol=5.1e-7,rtol=0));self.assertEqual(s['indices'],c['indices'])
     if s['kind']=='convex':
      v=np.asarray(s['vertices']).reshape(-1,3);planes=np.asarray(s['planes']);self.assertLessEqual((v@planes[:,:3].T+planes[:,3]).max(),1.01e-6)
   road=next(s for s in d['shapes'] if s['name']=='road');ys=np.asarray(road['vertices']).reshape(-1,3)[:,1];height=1 if row['map']=='10134_wulingmeng' else 0;self.assertTrue(np.allclose(ys,height,atol=1e-12))
   if height==1:
    tiles=[x for x in render['draws'] if x['kind']=='tilemap'];self.assertTrue(tiles)
    for draw in tiles:
     v=np.frombuffer(base64.b64decode(render['meshes'][draw['mesh']]['vertices']),'<f4').reshape(-1,3);self.assertTrue(np.all(v[:,1]==1))
  self.assertEqual(counts,{'box':20394,'mesh':29,'convex':18})
if __name__=='__main__':unittest.main()
