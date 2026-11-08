"""Verify original teleport759 -> client map518; never alter runtime admission."""
import base64,hashlib,json,math,pathlib,sys
ROOT=pathlib.Path(__file__).resolve().parents[2]
sys.path.insert(0,str(ROOT/'tools'))
import decode_unity_worlddb as decoder
HERE=pathlib.Path(__file__).resolve().parent

def validate_entry(entry,map_row,scene,nav):
 if entry['Id']!=759 or entry['map_id']!=518 or map_row['Id']!=518 or map_row['sceneId']!=518 or scene['sceneId']!=518:raise ValueError('source_identity_mismatch')
 if entry['map_type']!=map_row['type'] or map_row['type']!=1:raise ValueError('map_type_mismatch')
 if scene['strSceneFile']!='worlds/maincity/10518_tianlao':raise ValueError('scene_resource_mismatch')
 for axis in 'xyz':
  value=entry[axis]
  if not math.isfinite(value) or not scene['world_min_'+axis]<=value<=scene['world_max_'+axis]:raise ValueError('outside_original_scene_bounds')
 x,z=entry['x'],-entry['z'];found=[];v=nav['vertices']
 for i,ids in enumerate(nav['polygons']):
  p=[v[j] for j in ids];cross=[]
  for a,b in zip(p,p[1:]+p[:1]):cross.append((b[0]-a[0])*(z-a[2])-(b[2]-a[2])*(x-a[0]))
  # Exact convex containment, no projection to invent a replacement coordinate.
  if all(c>=0 for c in cross) or all(c<=0 for c in cross):found.append(i)
 if not found:raise ValueError('outside_original_navigation')
 heights={v[j][1] for i in found for j in nav['polygons'][i]}
 if len(heights)!=1:raise ValueError('nonflat_entry_polygon_requires_explicit_projection')
 return dict(sourceNavigationPolygonIds=found,sourcePosition=[entry['x'],entry['y'],entry['z']],godotSourcePosition=[entry['x'],entry['y'],-entry['z']],navigationSurfaceHeight=next(iter(heights)),verticalSurfaceDelta=next(iter(heights))-entry['y'])

def recover():
 witness=json.loads((HERE/'source-witness.json').read_text());tables={};receipts=[]
 for row in witness['schemas']:
  b=(HERE/'schema'/row['path']).read_bytes()
  if len(b)!=row['bytes'] or hashlib.sha256(b).hexdigest()!=row['sha256']:raise ValueError('schema_pin')
 schemas=decoder.Schemas(HERE/'schema')
 for row in witness['tables']:
  b=base64.b64decode(row['base64'],validate=True)
  if len(b)!=row['storedBytes'] or hashlib.sha256(b).hexdigest()!=row['sha256']:raise ValueError('table_pin')
  rows,receipt=decoder.decode_table(b,schemas.tables[row['name']],schemas,row['name']);tables[row['name']]=rows
  receipts.append(dict(name=row['name'],**receipt))
 nav=json.loads((ROOT/'tests/Map518NavigationResource/resources/navigation.manifest.json').read_text())
 entries=[r for r in tables['teleport_point'] if r['map_id']==518]
 if len(entries)!=1:raise ValueError('ambiguous_or_missing_source_entry')
 entry=entries[0];map_row=next(r for r in tables['map_info'] if r['Id']==518);scene=next(r for r in tables['scene_info'] if r['sceneId']==518)
 result=validate_entry(entry,map_row,scene,nav)
 return dict(status='VERIFIED_ORIGINAL_TELEPORT_CANDIDATE_NOT_INSTALLED_NOT_OPEN',clientMapId=518,teleportPoint=entry,mapInfo=map_row,sceneInfo=scene,coordinateValidation=result,sourceNavigationRawSha256=nav['source']['sha256'],sourceWorlddbSha256=witness['sourceSha256'],sourceRevision=witness['sourceRevision'],schemaRevision=witness['schemaRevision'],tableValidation=receipts,
  excludedSameNumberTeleport=next(r for r in tables['teleport_point'] if r['Id']==518),popFieldsMeaning='MapInfo518 pop_map_id=2 is an outgoing map2 destination, not an entry to518.',mapOpened=False,travelEligibilityVerified=False)
if __name__=='__main__':
 import argparse
 p=argparse.ArgumentParser();p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args();r=recover();a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(r,ensure_ascii=False,indent=2)+'\n');print(json.dumps(dict(status=r['status'],teleportId=r['teleportPoint']['Id'],validation=r['coordinateValidation']),ensure_ascii=False))
