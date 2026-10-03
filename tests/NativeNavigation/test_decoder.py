#!/usr/bin/env python3
"""Dependency-free source decoder tests, including bounded corrupt input rejection."""
import collections, gzip, math, hashlib, importlib.util, json, pathlib, struct, sys, tempfile, unittest
ROOT=pathlib.Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('native',ROOT/'tools/convert_native_navigation.py');native=importlib.util.module_from_spec(spec);spec.loader.exec_module(native)
SOURCE=pathlib.Path(sys.argv[1]).resolve() if len(sys.argv)>1 and not sys.argv[1].startswith('-') else ROOT.parent/'source/jianxia2'
if len(sys.argv)>1 and not sys.argv[1].startswith('-'):sys.argv.pop(1)
class DecoderTests(unittest.TestCase):
 def test_all_29_real_sources(self):
  manifest=json.loads((ROOT/'client/assets/maps/native-navigation-manifest.json').read_text())
  self.assertEqual(29,len(manifest['maps']));self.assertEqual(73287,manifest['totalPolygons']);self.assertEqual(12504,manifest['totalTiles'])
  for row in manifest['maps']:
   path=ROOT/'client/assets/maps'/row['map']/'navigation.json.gz';payload=json.loads(gzip.decompress(path.read_bytes()))['navigation'];original=SOURCE/payload['source']['asset']
   self.assertEqual(row['sha256'],hashlib.sha256(path.read_bytes()).hexdigest());decoded=native.export_navigation(native.read_asset(original))
   self.assertEqual(row['polygons'],len(decoded['polygons']));self.assertEqual(payload['vertices'],decoded['vertices']);self.assertEqual(payload['indices'],decoded['indices']);self.assertEqual(payload['portals'],decoded['portals'])
   # Every portal midpoint belongs to both native convex polygons.
   v=decoded['vertices'];polys=decoded['polygons']
   def inside(i,x,z):
    ids=polys[i]['vertices'];cross=[]
    for a,b in zip(ids,ids[1:]+ids[:1]):cross.append(((v[b*2]-v[a*2])*(z-v[a*2+1])-(v[b*2+1]-v[a*2+1])*(x-v[a*2]))/max(1e-9,math.hypot(v[b*2]-v[a*2],v[b*2+1]-v[a*2+1])))
    return not(min(cross)<-0.0001 and max(cross)>0.0001)
   for a,b,x,z,u,w in decoded['portals']:
    self.assertTrue(inside(a,(x+u)/2,(z+w)/2),f'{row["map"]} portal origin');self.assertTrue(inside(b,(x+u)/2,(z+w)/2),f'{row["map"]} portal destination')
 def test_bad_asset_fail_closed(self):
  original=next((SOURCE/'Assets/NavMeshData').glob('*.asset')).read_bytes()
  with tempfile.TemporaryDirectory() as temp:
   path=pathlib.Path(temp)/'bad.asset'
   for corrupt in [original[:48],original[:-1],b'not a navmesh',original[:8]+struct.pack('>I',23)+original[12:]]:
    path.write_bytes(corrupt)
    with self.assertRaises(native.DecodeError):native.read_asset(path)
 def test_bad_tile_fail_closed(self):
  original=next((SOURCE/'Assets/NavMeshData').glob('*.asset')).read_bytes();i=original.index(b'VAND');size=struct.unpack_from('<i',original,i-4)[0];tile=original[i:i+size]
  for corrupt in [tile[:-1],b'FAIL'+tile[4:],tile[:4]+struct.pack('<i',17)+tile[8:],tile[:24]+struct.pack('<i',-1)+tile[28:]]:
   with self.assertRaises(native.DecodeError):native.read_tile(corrupt)
if __name__=='__main__':unittest.main()
