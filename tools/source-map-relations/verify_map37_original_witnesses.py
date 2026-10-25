from pathlib import Path,PurePosixPath
import sys,json,gzip,hashlib,collections,re
import argparse
p=argparse.ArgumentParser();p.add_argument('--raw-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);args=p.parse_args();src=args.raw_root.resolve();root=src/'witnesses/unity';out=args.output.parent
sys.path.insert(0,str(Path(__file__).resolve().parent))
import closure_audit as a
sha=lambda x:hashlib.sha256(x).hexdigest()
report=src/'results/final-recovery-report.json';assert sha(report.read_bytes())=='d5060b5f538714fdcd108505130991d4eca3a63d737e553e8981f30198df6928'
frozen=json.loads(report.read_bytes())['frozenFiles']
for name in ('audit/source-witnesses.v1.json.gz','audit/material-source-witnesses.v1.json.gz','audit/source-renderer-states.json','audit/material-evidence.json'):
 data=(src/name).read_bytes();pin=frozen[name];assert len(data)==pin['bytes'] and sha(data)==pin['sha256'],name
reviews=[]
for name,n,total in [('source-witnesses.v1.json.gz',4504,71626550),('material-source-witnesses.v1.json.gz',0,0)]:
 raw=(src/'audit'/name).read_bytes();assert sha(raw)=={'source-witnesses.v1.json.gz':'5881827d36b42c055330f0fde2e9d6d182027909c119af5c06ae2da5d879127f','material-source-witnesses.v1.json.gz':'2ca4529576310b626c1bd48352d283b521d029d54f195d8416536872d826e4c6'}[name];decoded=gzip.decompress(raw);rows=json.loads(decoded);assert len(rows)==n;seen=set();dirs=collections.Counter();bytes_=0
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
assert len(sprites)==3802 and all(r['rendererEnabled']==1 and r['gameObjectLocallyActive']==1 for r,p in sprites)
material=json.loads((src/'audit/material-evidence.json').read_bytes());assert material['nonBuiltinExportMaterialGuids']==[] and material['supplementalOriginalMaterialOrShaderFiles']==0
for name in ('audit/source-hierarchy-evidence.json','audit/source-export-coverage.json','audit/source-null-sprite-renderers.v1.json'):
 data=(src/name).read_bytes();pin=frozen[name];assert len(data)==pin['bytes'] and sha(data)==pin['sha256'],name
assert sha((src/'inputs/map.json').read_bytes())=='5110578b908a4e1203ed18be5edbb3f3a5eab1defe3e1ea4597039b87600b9cd'
assert sha((src/'inputs/rendering.json.gz').read_bytes())=='33090f531fdf136ea47eb568c945b26f97460cd7cabce48d0aeed36223bc0598'
mp=json.loads((src/'inputs/map.json').read_bytes());render=json.loads(gzip.decompress((src/'inputs/rendering.json.gz').read_bytes()));hierarchy=json.loads((src/'audit/source-hierarchy-evidence.json').read_bytes());null=json.loads((src/'audit/source-null-sprite-renderers.v1.json').read_bytes());transforms={fid:v for fid,(typ,v) in docs.items() if typ in (4,224)};bygo={v['m_GameObject']['fileID']:fid for fid,v in transforms.items()};assert len(bygo)==len(transforms)
def chain(go):
 out=[];seen=set()
 while True:
  assert go not in seen and go in bygo;seen.add(go);tf=bygo[go];t=transforms[tf];typ,g=docs[go];assert typ==1 and {'component':{'fileID':tf}} in g['m_Component'];parent=t['m_Father']['fileID'];out.append({'gameObjectFileId':go,'gameObjectName':g['m_Name'],'locallyActive':g['m_IsActive'],'transformFileId':tf,'parentTransformFileId':parent})
  if not parent:return out
  assert parent in transforms;go=transforms[parent]['m_GameObject']['fileID']
sourceids={r['rendererFileId'] for r,p in sprites};nullids={r['rendererFileId'] for r,p in sprites if p=={'fileID':0}};assert len(nullids)==179;nonnull=sourceids-nullids;drawids={r['id'] for r in render['draws'] if r['kind']=='sprite'};maprows={r['id']:r for r in mp['sprites']};assert sourceids==set(maprows) and len(nonnull)==3623 and nonnull==drawids
assert all(all(a['locallyActive']==1 for a in chain(r['gameObjectFileId'])) for r,p in sprites)
assert {r['rendererFileId'] for r in null['nullSpriteRenderers']}==nullids
for fid in nullids:assert maprows[fid]['sprite'] is None and maprows[fid]['active'] is True and docs[fid][1]['m_Sprite']=={'fileID':0}
for row in hierarchy['nullSpriteRendererRows']:assert row['ancestorChain']==chain(row['gameObjectFileId']) and row['sourceHierarchyActive'] is True and row['rendererFileId'] in nullids
assert len(hierarchy['nullSpriteRendererRows'])==179
assert {r['id'] for r in mp['meshRecords']}=={r['rendererFileId'] for r in meshes} and all(r['active'] is False for r in mp['meshRecords'])
originalTextures={p for p in mp['sources'] if p.startswith('Assets/Texture2D/')};assert len(originalTextures)==973 and originalTextures=={r['source'] for r in mp['textures'].values()}
receipts=(src/'audit/converted-texture-receipts.json').read_bytes();assert sha(receipts)=='b15f2ed8af6eebca263c07f622ce8cfd0d17e92ddafc69a2cfafe20934e5388e';rs=json.loads(receipts);shared=[r for r in rs if r.get('sharedPayloadWitness')];assert len(rs)==973 and len(shared)==1 and shared[0]['independentRetrieval'] is False
for row in rs:assert a.verify_receipt((root/row['sourcePath']).read_bytes(),row)
result={'status':'PASS','frozenRawReportSha256':sha(report.read_bytes()),'indexReviews':reviews,'sourceSceneSha256':sha(scene),'sourceSceneBytes':len(scene),'meshRendererCount':len(meshes),'disabledMeshRendererCount':2,'enabledMeshRenderers':enabled,'meshRendererStates':sorted(meshes,key=lambda x:x['rendererFileId']),'spriteRendererCount':len(sprites),'exactNullSpritePointerCount':179,'supplementalMaterialShaderFiles':0,'retainedNullMapSpriteRecords':179,'nonnullExportedSpriteIds':3623,'enabledHierarchyActiveNullPointers':179,'independentConvertedPngWitnesses':972,'sharedPayloadWitnesses':1,'sourceSemanticCompletenessClaimed':False,'externalIncludesVerified':False,'runtimeTextureBindingProven':False,'hierarchyActivationInferred':False,'renderReady':False,'runtimeActivation':False,'scanScope':'Entire decoded witness indexes with canonical schema/path and explicit known URL/credential marker checks; not a universal secret detector. Original bytes inspected as inert data only.'}
args.output.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
