"""Convert pinned native navigation to an isolated Godot resource, not admission."""
import hashlib,importlib.util,json,pathlib,sys
import UnityPy
import recover
ROOT=pathlib.Path(__file__).resolve().parents[2]
def export(folder,out):
 reference=recover.recover(folder)
 env=UnityPy.load(*(recover.verify(folder/name,*pin) for name,pin in recover.PINS.items()))
 nav=next(o for o in env.objects if o.type.name=='NavMeshData')
 spec=importlib.util.spec_from_file_location('native_nav',ROOT/'tools/convert_native_navigation.py')
 native=importlib.util.module_from_spec(spec);spec.loader.exec_module(native)
 tiles=[native.read_tile(bytes(t['m_MeshData'])) for t in nav.read_typetree()['m_NavMeshTiles']]
 vertices=[];polygons=[]
 for tile in tiles:
  offset=len(vertices)
  vertices.extend([[x,y,-z] for x,y,z in tile['vertices']])
  # Reflection reverses handedness. Reverse polygon order to retain source normal.
  polygons.extend([[offset+i for i in reversed(p['vertices'])] for p in tile['polygons']])
 recover.require(len(polygons)==len(reference['polygons']),'polygon_count')
 for i,p in enumerate(vertices):
  recover.require(p[0]==reference['vertices'][2*i] and -p[2]==reference['vertices'][2*i+1],'source_xz')
 text='[gd_resource type="NavigationMesh" format=3]\n\n[resource]\nvertices = PackedVector3Array('+', '.join(repr(v) for p in vertices for v in p)+')\npolygons = Array[PackedInt32Array](['+', '.join('PackedInt32Array('+', '.join(map(str,p))+')' for p in polygons)+'])\n'
 for key in ('radius','height','climb','slope'):
  text+='agent_'+('max_climb' if key=='climb' else 'max_slope' if key=='slope' else key)+' = '+repr(reference['agent'][key])+'\n'
 out.mkdir(parents=True,exist_ok=True);(out/'tianlao518.navigation.tres').write_text(text)
 receipt=dict(status='ISOLATED_NAVIGATION_RESOURCE_NOT_INSTALLED_NOT_OPEN',source=reference['source'],transform='Unity(x,y,z) -> Godot(x,y,-z); reversed polygon order',tiles=len(tiles),vertices=vertices,polygons=polygons,sourcePolygonMetadata=[dict(flags=p['flags'],area=p['area'],tile=p['tile']) for p in reference['polygons']],sourcePortals=reference['portals'],agent=reference['agent'],resourceSha256=hashlib.sha256(text.encode()).hexdigest(),entryPoint=None)
 (out/'navigation.manifest.json').write_text(json.dumps(receipt,sort_keys=True,indent=2)+'\n')
 return receipt
if __name__=='__main__':
 import argparse
 p=argparse.ArgumentParser();p.add_argument('--out',type=pathlib.Path,required=True);a=p.parse_args()
 r=export(pathlib.Path(__file__).parent/'input',a.out);print(json.dumps(dict(tiles=r['tiles'],vertices=len(r['vertices']),polygons=len(r['polygons']),status=r['status'])))
