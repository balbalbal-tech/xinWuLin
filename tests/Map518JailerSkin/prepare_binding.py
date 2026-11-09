"""Pin source joins for a position-only isolated original scene preview."""
import hashlib,json
from pathlib import Path
root=Path(__file__).resolve().parents[2]
raw=(root/'docs/map518-jailer-source-boundary-20261108/source-report.json').read_bytes()
assert hashlib.sha256(raw).hexdigest()=='e81db4f251f21673771a8d2c1d3aa30c7e3091de7409002abbe91bfe973045e8'
j=json.loads(raw);s=j['spawn'];p=j['prototype']
assert j['clientMapId']==s['map_id']==518 and s['spawnId']==46875 and s['entry']==p['charTypeId']==4379
assert (p['modelId'],p['weaponLModelId'],p['weaponRModelId'],p['modelScale'])==(4138,0,3063,1.0)
assert not p['charFlags']['isJoinCombat'] and not p['charFlags']['isTransfer']
proof=json.loads((Path(__file__).parent/'resources/source-proof.json').read_text())
assert [m['source']['modelId'] for m in proof['models']]==[4138,3063]
scene=root/'tests/Map518EngineResources/resources/tianlao518.gltf';manifest=json.loads((scene.parent/'manifest.json').read_text())
assert hashlib.sha256(scene.read_bytes()).hexdigest()==manifest['gltfSha256']
for r in manifest['textures']:
 b=(scene.parent/r['path']).read_bytes();assert len(b)==r['bytes'] and hashlib.sha256(b).hexdigest()==r['sha256']
binding={'status':'ISOLATED_SOURCE_POSITION_BINDING_NOT_REGISTERED','sourceReportSha256':hashlib.sha256(raw).hexdigest(),'sceneGltfSha256':manifest['gltfSha256'],'sourceWorlddbSha256':j['worlddbSha256'],'mapId':518,'spawnId':46875,'prototypeId':4379,'bodyModelId':4138,'rightWeaponModelId':3063,'leftWeaponModelId':0,'modelScale':p['modelScale'],'sourcePosition':[s['x'],s['y'],s['z']],'enginePosition':[s['x'],s['y'],-s['z']],'sourceO':s['o'],'headingApplied':False,'headingReason':'Live client consumes a server direction Vector3; source spawn o-to-vector producer not established.','combatEnabled':False,'interactionEnabled':False,'travelGranted':False,'mapOpened':False,'visualAccepted':False}
(Path(__file__).parent/'resources/scene-binding.json').write_text(json.dumps(binding,indent=2)+'\n')
print('Source spawn/prototype/model/scene/texture joins verified; heading deliberately unapplied.')
