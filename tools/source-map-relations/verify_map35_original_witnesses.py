from pathlib import Path,PurePosixPath
import sys,json,gzip,hashlib,collections,re
import argparse
p=argparse.ArgumentParser();p.add_argument('--raw-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);args=p.parse_args();src=args.raw_root.resolve();root=src/'witnesses/unity';out=args.output.parent
sys.path.insert(0,str(Path(__file__).resolve().parent))
import closure_audit as a
sha=lambda x:hashlib.sha256(x).hexdigest()
assert sha(Path(a.__file__).read_bytes())=='f7ea9ed41092c48c707fcdd7d455ffde291b9da6b3f246a21df13b10a65654de'
report=src/'results/final-recovery-report.json';assert sha(report.read_bytes())=='ac3b639afe6d099f0980f65f3cd677a1017ba6bfb8333620fd7adb5e38d15dea'
frozen=json.loads(report.read_bytes())['frozenFiles']
for name in ('audit/source-witnesses.v1.json.gz','audit/material-source-witnesses.v1.json.gz','audit/source-renderer-states.json','audit/material-evidence.json'):
 data=(src/name).read_bytes();pin=frozen[name];assert len(data)==pin['bytes'] and sha(data)==pin['sha256'],name
reviews=[]
for name,n,total in [('source-witnesses.v1.json.gz',4842,108640040),('material-source-witnesses.v1.json.gz',0,0)]:
 raw=(src/'audit'/name).read_bytes();assert sha(raw)=={'source-witnesses.v1.json.gz':'ed0e721efb5be08d285902c760f94a78190ffe54248f1b7eef7d5535f69bedf0','material-source-witnesses.v1.json.gz':'2ca4529576310b626c1bd48352d283b521d029d54f195d8416536872d826e4c6'}[name];decoded=gzip.decompress(raw);rows=json.loads(decoded);assert len(rows)==n;seen=set();dirs=collections.Counter();bytes_=0
 markers=re.findall(rb'https?://|github_pat_|ghp_|Bearer\s|(?:password|access_token|signed_url)\s*["\x27]?\s*:',decoded,re.I);assert not markers
 for r in rows:
  assert set(r)=={'path','bytes','sha256','gitBlob','verified'} and r['verified'] is True
  path=PurePosixPath(r['path']);assert not path.is_absolute() and '..' not in path.parts and '\\' not in r['path'] and str(path)==r['path'] and path.parts[0] in ('Assets','ProjectSettings') and r['path'] not in seen
  seen.add(r['path']);actual=(root/r['path']).read_bytes();assert a.verify_receipt(actual,r),r['path'];bytes_+=len(actual);dirs['/'.join(path.parts[:2])]+=1
 assert total is None or bytes_==total
 reviews.append({'index':name,'indexSha256':sha(raw),'decodedSha256':sha(decoded),'decodedBytes':len(decoded),'recordCount':n,'allRecordFields':['path','bytes','sha256','gitBlob','verified'],'actualReferencedBytesRehashed':bytes_,'allSizeSha256GitBlobMatched':True,'directoryCounts':dict(sorted(dirs.items())),'knownUrlCredentialMarkersFound':0})
states=json.loads((src/'audit/source-renderer-states.json').read_bytes());scene=(root/states['sourceScenePath']).read_bytes();assert len(scene)<=64*1024**2 and sha(scene)==states['sourceSceneSha256'];docs=a.docs(scene)
meshes=[];sprites=[]
for fid,(typ,v) in docs.items():
 if typ not in (23,212):continue
 go=v['m_GameObject']['fileID'];assert docs[go][0]==1
 row={'rendererFileId':fid,'gameObjectFileId':go,'rendererEnabled':v['m_Enabled'],'gameObjectLocallyActive':docs[go][1]['m_IsActive']}
 if typ==23:meshes.append(row)
 else:sprites.append((row,v['m_Sprite']))
assert sorted(meshes,key=lambda x:x['rendererFileId'])==sorted(states['meshRendererStates'],key=lambda x:x['rendererFileId'])
enabled=[r for r in meshes if r['rendererEnabled']];assert len(meshes)==2 and not enabled
assert sum(r['gameObjectLocallyActive']==0 for r in meshes)==1
assert len(sprites)==6326 and all(r['rendererEnabled']==1 and r['gameObjectLocallyActive']==1 for r,p in sprites)
material=json.loads((src/'audit/material-evidence.json').read_bytes());assert material['nonBuiltinExportMaterialGuids']==[] and material['supplementalOriginalMaterialOrShaderFiles']==0
for name in ('audit/source-hierarchy-evidence.json','audit/source-export-coverage.json','audit/source-null-sprite-renderers.v1.json'):
 data=(src/name).read_bytes();pin=frozen[name];assert len(data)==pin['bytes'] and sha(data)==pin['sha256'],name
def pinned_large_input(rel,n,pin,git,cap):
 path=src/rel
 assert path.stat().st_size==n and n<=cap
 with path.open('rb') as f: raw=f.read(cap+1)
 assert len(raw)==n and sha(raw)==pin and hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==git
 return raw
mapraw=pinned_large_input('inputs/map.json',69552168,'7615bc3d67859a7412a648c4c4014e901e661f70fe8f0392ff3c139eb9fa074c','4a89987fdbfe3d5a2c254f8b3bc51fc4d55993f8',80*1024**2)
renderraw=pinned_large_input('inputs/rendering.json.gz',4732697,'76afa8304962c41b90c9de947d3fe3131b36b20642451d20abae9573e1b45e99','9fcb35d4584081459aae2254c65f374781b404bd',8*1024**2)
# Only these exact compressed inputs receive the approved caps; decoded cap stays64MiB.
import io
with gzip.GzipFile(fileobj=io.BytesIO(renderraw)) as f: decoded=f.read(64*1024**2+1)
assert len(decoded)<=64*1024**2
mp=json.loads(mapraw);render=json.loads(decoded);hierarchy=json.loads((src/'audit/source-hierarchy-evidence.json').read_bytes());null=json.loads((src/'audit/source-null-sprite-renderers.v1.json').read_bytes());transforms={fid:v for fid,(typ,v) in docs.items() if typ in (4,224)};bygo={v['m_GameObject']['fileID']:fid for fid,v in transforms.items()};assert len(bygo)==len(transforms)
def chain(go):
 out=[];seen=set()
 while True:
  assert go not in seen and go in bygo;seen.add(go);tf=bygo[go];t=transforms[tf];typ,g=docs[go];assert typ==1 and {'component':{'fileID':tf}} in g['m_Component'];parent=t['m_Father']['fileID'];out.append({'gameObjectFileId':go,'gameObjectName':g['m_Name'],'locallyActive':g['m_IsActive'],'transformFileId':tf,'parentTransformFileId':parent})
  if not parent:return out
  assert parent in transforms;go=transforms[parent]['m_GameObject']['fileID']
sourceids={r['rendererFileId'] for r,p in sprites};nullids={r['rendererFileId'] for r,p in sprites if p=={'fileID':0}};assert len(nullids)==0;nonnull=sourceids-nullids;drawids={r['id'] for r in render['draws'] if r['kind']=='sprite'};maprows={r['id']:r for r in mp['sprites']};assert sourceids==set(maprows) and len(nonnull)==6326 and nonnull==drawids
assert len(mp['sprites'])==6326 and len([r for r in render['draws'] if r['kind']=='sprite'])==6326
assert all(all(a['locallyActive']==1 for a in chain(r['gameObjectFileId'])) for r,p in sprites)
assert {r['rendererFileId'] for r in null['nullSpriteRenderers']}==nullids
for fid in nullids:assert maprows[fid]['sprite'] is None and maprows[fid]['active'] is True and docs[fid][1]['m_Sprite']=={'fileID':0}
assert hierarchy['sourceHierarchyActiveEnabledSpriteCount']==6326 and hierarchy['unexportedNonNullSpriteCount']==0
assert {r['id'] for r in mp['meshRecords']}=={r['rendererFileId'] for r in meshes} and all(r['active'] is False for r in mp['meshRecords'])
originalTextures={p for p in mp['sources'] if p.startswith('Assets/Texture2D/')};assert len(originalTextures)==1065 and originalTextures=={r['source'] for r in mp['textures'].values()}
receipts=(src/'audit/converted-texture-receipts.json').read_bytes();assert sha(receipts)=='8b4d668d40f3188d2aca6184efb7115f4dda404ddd29753f89d4cd47f13af775';rs=json.loads(receipts);shared=[r for r in rs if r.get('sharedPayloadWitness')];assert len(rs)==1065 and len(shared)==1 and shared[0]['independentRetrieval'] is False
assert len([r for r in rs if not r.get('sharedPayloadWitness')])==1064
for row in rs:
 original=(root/row['sourcePath']).read_bytes();converted=(src/'witnesses'/row['path']).read_bytes()
 assert a.verify_receipt(original,row) and a.verify_receipt(converted,row) and converted==original
 assert row['revision']=='c68294fadf3699c5e9892bf28839a628f893071d' and row['verified'] is True
result={'status':'PASS','frozenRawReportSha256':sha(report.read_bytes()),'indexReviews':reviews,'sourceSceneSha256':sha(scene),'sourceSceneBytes':len(scene),'meshRendererCount':len(meshes),'disabledMeshRendererCount':2,'enabledMeshRenderers':enabled,'meshRendererStates':sorted(meshes,key=lambda x:x['rendererFileId']),'spriteRendererCount':len(sprites),'exactNullSpritePointerCount':0,'supplementalMaterialShaderFiles':0,'retainedNullMapSpriteRecords':0,'nonnullExportedSpriteIds':6326,'enabledHierarchyActiveNullPointers':0,'independentConvertedPngWitnesses':1064,'sharedPayloadWitnesses':1,'sourceSemanticCompletenessClaimed':False,'externalIncludesVerified':False,'runtimeTextureBindingProven':False,'hierarchyActivationInferred':False,'renderReady':False,'runtimeActivation':False,'exactPayloadReadCaps':{'mapJsonBytes':69552168,'mapCapBytes':80*1024**2,'renderGzipBytes':4732697,'renderGzipCapBytes':8*1024**2,'decodedCapBytes':64*1024**2,'allPayloadSizeSha256GitBlobVerifiedBeforeParsing':True},'scanScope':'Entire decoded witness indexes with canonical schema/path and explicit known URL/credential marker checks; not a universal secret detector. Original bytes inspected as inert data only.'}
args.output.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
