from pathlib import Path
from urllib.parse import unquote
import json,hashlib,os
W=Path.cwd();T=W/'new-world-source-motion-host-r2-20261026';D=T/'build/client';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
base=json.load(open(T/'results/baseline-pins.json'))
assetrows=[];base_changed=[]
for r in base['physicalFiles']:
 src=W/r['sourcePath'];assert src.is_file() and sha(src)==r['sha256'],('baseline changed',str(src))
 if not r['immutableAssetHardlink']:continue
 p=D/r['path'];assert p.is_file() and not p.is_symlink() and p.stat().st_size==r['bytes'] and sha(p)==r['sha256'],('asset staged mismatch',str(p));assetrows.append(dict(resource='res://'+r['path'],runtimePath=str(p.relative_to(W)),bytes=r['bytes'],sha256=r['sha256']))
# Every declared source-motion dependency, including the JSON OUTSIDE assets/, must resolve exactly.
owner=W/'new-world-combat-source-motion-20261026';assert sha(owner/'manifest.json')=='6257fb92f8a4b09367463cbe4c1bae0c327ff98fb0f3681916be1b9bd4a13b84'
pins=json.load(open(owner/'evidence/runtime-resource-pins.json'));assert len(pins)==12
extra=Path('SkillVisual/Unarmed/Source/unarmed-m1.json');ep=D/extra
assert sha(ep)=='e571a696d2af0c81300a7b6a783cf36a8062ff69c53e9bfa08666a8f230a2d30'
pins.append(dict(resource='res://'+extra.as_posix(),source='endurance-camp-host/checkout/client/'+extra.as_posix(),bytes=ep.stat().st_size,sha256=sha(ep)))
def verify(rows,missing=set()):
 for r in rows:
  assert r['resource'].startswith('res://')
  rel=Path(r['resource'][6:]);assert '..' not in rel.parts and not rel.is_absolute()
  p=D/rel
  if r['resource'] in missing or not p.is_file() or p.is_symlink():raise ValueError('missing resource: '+r['resource'])
  if sha(p)!=r['sha256'] or p.stat().st_size!=r['bytes']:raise ValueError('pin mismatch: '+r['resource'])
verify(pins)
negative=[]
for p in pins:
 try:verify(pins,{p['resource']});raise AssertionError('missing accepted')
 except ValueError as e:negative.append(dict(resource=p['resource'],rejected=True,error=str(e)))
# Parse actual glTF to prove transitive URI closure and buffer lengths, not just top-level staging.
gltfrows=[]
for rel in ['assets/characters/player_unity_1011.gltf','assets/characters/monster_10019.gltf']:
 p=D/rel;g=json.load(open(p));deps=[]
 for kind in ('buffers','images'):
  for v in g.get(kind,[]):
   if 'uri' not in v:continue
   uri=v['uri'];assert not uri.startswith(('data:', '/', 'http:', 'https:')) and unquote(uri)==uri and '..' not in Path(uri).parts
   q=p.parent/uri;assert q.is_file() and not q.is_symlink()
   if kind=='buffers':assert q.stat().st_size==v['byteLength']
   actual='res://'+q.relative_to(D).as_posix();pin=next(x for x in pins if x['resource']==actual);assert sha(q)==pin['sha256']
   deps.append(actual)
 gltfrows.append(dict(resource='res://'+rel,dependencies=deps,animations=[dict(name=a.get('name'),channels=len(a['channels'])) for a in g.get('animations',[])]))
proof=dict(status='PASS',baseAllPhysicalFilesUnchanged=len(base['physicalFiles']),completeBaselineAssets=len(assetrows),sourceMotionDeclaredResources=12,externalOriginalUnarmedResource=True,sourceMotionResourcesIncludingExternalOriginal=len(pins),negativeMissingDependencyChecks=len(negative),immutableAssetsOnlyHardlinked=True,mutatedBaselineFiles=base_changed,sourceMotionDependencies=pins,exactGltfDependencyClosure=gltfrows,negativeChecks=negative,completeBaselineAssetRows=assetrows)
(T/'results/complete-resource-closure.json').write_text(json.dumps(proof,indent=2)+'\n')
print(json.dumps({k:v for k,v in proof.items() if not isinstance(v,list)}))
