from pathlib import Path,PurePosixPath
import sys,json,gzip,hashlib,collections,re
import argparse
p=argparse.ArgumentParser();p.add_argument('--raw-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);args=p.parse_args();src=args.raw_root.resolve();root=src/'witnesses/unity';out=args.output.parent
sys.path.insert(0,str(Path(__file__).resolve().parent))
import closure_audit as a
sha=lambda x:hashlib.sha256(x).hexdigest()
assert sha(Path(a.__file__).read_bytes())=='f7ea9ed41092c48c707fcdd7d455ffde291b9da6b3f246a21df13b10a65654de'
report=src/'results/final-recovery-report.json';assert sha(report.read_bytes())=='6db83da8d3686e16498386ae76d76db32805b67fb5f5acf2162542f09ee41f4a'
frozen=json.loads(report.read_bytes())['frozenFiles']
for name in ('audit/source-witnesses.v1.json.gz','audit/material-source-witnesses.v1.json.gz','audit/source-renderer-states.json','audit/material-evidence.json'):
 data=(src/name).read_bytes();pin=frozen[name];assert len(data)==pin['bytes'] and sha(data)==pin['sha256'],name
reviews=[]
for name,n,total in [('source-witnesses.v1.json.gz',6838,118413405),('material-source-witnesses.v1.json.gz',0,0)]:
 raw=(src/'audit'/name).read_bytes();assert sha(raw)=={'source-witnesses.v1.json.gz':'c73bc96e0bad7c9bbe71770b20a7d78c12177d439887218cbb8ec6536eff6eaa','material-source-witnesses.v1.json.gz':'2ca4529576310b626c1bd48352d283b521d029d54f195d8416536872d826e4c6'}[name];decoded=gzip.decompress(raw);rows=json.loads(decoded);assert len(rows)==n;seen=set();dirs=collections.Counter();bytes_=0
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
enabled=[r for r in meshes if r['rendererEnabled']];assert len(meshes)==395 and not enabled
assert sum(r['gameObjectLocallyActive']==0 for r in meshes)==1
assert len(sprites)==7588 and all(r['rendererEnabled']==1 for r,p in sprites)
material=json.loads((src/'audit/material-evidence.json').read_bytes());assert material['nonBuiltinExportMaterialGuids']==[] and material['supplementalOriginalMaterialOrShaderFiles']==0
for name in ('audit/source-hierarchy-evidence.json','audit/source-export-coverage.json','audit/source-null-sprite-renderers.v1.json'):
 data=(src/name).read_bytes();pin=frozen[name];assert len(data)==pin['bytes'] and sha(data)==pin['sha256'],name
# Default audit budgets only: map64MiB, compressed render4MiB, decoded64MiB.
data=(src/'inputs/verified-payloads.json').read_bytes();pin=frozen['inputs/verified-payloads.json'];assert len(data)==pin['bytes'] and sha(data)==pin['sha256']
payloadpins=json.loads(data);assert len(payloadpins)==2
payloads=[]
for name,cap,n in [('map.json',64*1024**2,50338541),('rendering.json.gz',4*1024**2,3665889)]:
 rows=[r for r in payloadpins if r['path']=='client/assets/maps/10012_bianjing/'+name];assert len(rows)==1
 row=rows[0];assert row['revision']=='c68294fadf3699c5e9892bf28839a628f893071d' and row['verified'] is True and row['bytes']==n
 raw=a.read(src/'inputs'/name,cap);assert a.verify_receipt(raw,row);payloads.append(raw)
# Both exact payload identities are checked before JSON parsing.
import io
with gzip.GzipFile(fileobj=io.BytesIO(payloads[1])) as f: decoded=f.read(64*1024**2+1)
assert len(decoded)<=64*1024**2
mp=json.loads(payloads[0]);render=json.loads(decoded);hierarchy=json.loads((src/'audit/source-hierarchy-evidence.json').read_bytes());null=json.loads((src/'audit/source-null-sprite-renderers.v1.json').read_bytes());transforms={fid:v for fid,(typ,v) in docs.items() if typ in (4,224)};bygo={v['m_GameObject']['fileID']:fid for fid,v in transforms.items()};assert len(bygo)==len(transforms)
def chain(go):
 out=[];seen=set()
 while True:
  assert go not in seen and go in bygo;seen.add(go);tf=bygo[go];t=transforms[tf];typ,g=docs[go];assert typ==1 and {'component':{'fileID':tf}} in g['m_Component'];parent=t['m_Father']['fileID'];out.append({'gameObjectFileId':go,'gameObjectName':str(g['m_Name']),'locallyActive':g['m_IsActive'],'transformFileId':tf,'parentTransformFileId':parent})
  if not parent:return out
  assert parent in transforms;go=transforms[parent]['m_GameObject']['fileID']
sourceids={r['rendererFileId'] for r,p in sprites};nullids={r['rendererFileId'] for r,p in sprites if p=={'fileID':0}};assert not nullids
maprows={r['id']:r for r in mp['sprites']};drawids={r['id'] for r in render['draws'] if r['kind']=='sprite'}
activeids={r['rendererFileId'] for r,p in sprites if r['rendererEnabled']==1 and all(x['locallyActive']==1 for x in chain(r['gameObjectFileId']))}
inactiveids=sourceids-activeids;assert inactiveids=={18420}
assert sourceids==set(maprows) and len(mp['sprites'])==7588 and len(activeids)==7587 and activeids==drawids and len([r for r in render['draws'] if r['kind']=='sprite'])==7587
assert {r['rendererFileId'] for r in null['nullSpriteRenderers']}==nullids
assert hierarchy['sourceHierarchyActiveEnabledSpriteCount']==7587 and hierarchy['unexportedNonNullSpriteCount']==1
for row in hierarchy['unexportedSpriteRows']:
 assert row['rendererFileId'] in inactiveids and row['ancestorChain']==chain(row['gameObjectFileId']) and row['firstInactiveAncestor']==row['ancestorChain'][0] and row['ancestorChain'][0]['locallyActive']==0
assert len(hierarchy['unexportedSpriteRows'])==1
for fid in inactiveids:assert maprows[fid]['active'] is False and docs[fid][1]['m_Enabled']==1 and docs[docs[fid][1]['m_GameObject']['fileID']][1]['m_IsActive']==0
coverageRaw=(src/'audit/inactive-original-only-asset-coverage.json').read_bytes();assert sha(coverageRaw)=='a9558bd5495479b4e938044171b8d519b38ac8c2f3685e535ba9e42b395df59b'
coverage=json.loads(coverageRaw);assert coverage['inactiveInstanceCount']==1 and {r['rendererFileId'] for r in coverage['rows']}==inactiveids
sourceRows={r['path']:r for r in json.loads(gzip.decompress((src/'audit/source-witnesses.v1.json.gz').read_bytes()))}
activeReuseCounts={18420:0}
for row in coverage['rows']:
 fid=row['rendererFileId'];guid=row['spriteGuid'];tg=row['textureGuid'];sp=docs[fid][1]['m_Sprite']
 assert sp=={'fileID':row['spriteFileId'],'guid':guid,'type':2} and maprows[fid]==row['retainedInactiveMapRecord']
 for key in ('spriteReceipt','spriteMetaReceipt','textureReceipt','textureMetaReceipt'):
  receipt=row[key];assert sourceRows[receipt['path']]==receipt and a.verify_receipt((root/receipt['path']).read_bytes(),receipt)
 assert a.yaml.safe_load((root/row['spriteMetaReceipt']['path']).read_text())['guid']==guid
 assert a.yaml.safe_load((root/row['textureMetaReceipt']['path']).read_text())['guid']==tg
 sd=a.docs((root/row['spriteReceipt']['path']).read_bytes());assert sd[row['spriteFileId']][0]==213
 texture=sd[row['spriteFileId']][1]['m_RD']['texture'];assert texture=={'fileID':row['textureFileId'],'guid':tg,'type':3}
 assert tg not in mp['textures'] and guid not in render['meshes']
 assert row['sourceHierarchyRow']['ancestorChain']==chain(row['gameObjectFileId']) and row['originalOnlyInactiveAssetRetained'] is True and row['noConvertedAssetPathInvented'] is True
 reused=sorted(r['id'] for r in render['draws'] if r['kind']=='sprite' and r['mesh']==guid)
 assert reused==row['otherActiveExportedInstanceIdsUsingSameSpriteGuid'] and len(reused)==activeReuseCounts[fid]
 assert all(other in activeids and docs[other][1]['m_Sprite']['guid']==guid for other in reused)
assert coverage['extraOriginalTexturePathsOutsideConvertedDeclarations']==['Assets/Texture2D/1229-12_0.png']
assert {r['id'] for r in mp['meshRecords']}=={r['rendererFileId'] for r in meshes} and all(r['active'] is False for r in mp['meshRecords'])
originalTextures={p for p in mp['sources'] if p.startswith('Assets/Texture2D/')};assert len(originalTextures)==1406 and len(mp['textures'])==1405 and originalTextures-{r['source'] for r in mp['textures'].values()}=={'Assets/Texture2D/1229-12_0.png'} and {r['source'] for r in mp['textures'].values()}<=originalTextures
receipts=(src/'audit/converted-texture-receipts.json').read_bytes();assert sha(receipts)=='2c85ee071f4c801ecf2bc60680b6ca11ce4a04e411b6fb082afad3b01e2c8f88';rs=json.loads(receipts);shared=[r for r in rs if r.get('sharedPayloadWitness')];assert len(rs)==1405 and len(shared)==0
assert len([r for r in rs if not r.get('sharedPayloadWitness')])==1405 and sum(r['bytes'] for r in rs)==42271487
for row in rs:
 original=(root/row['sourcePath']).read_bytes();converted=(src/'witnesses'/row['path']).read_bytes()
 assert a.verify_receipt(original,row) and a.verify_receipt(converted,row) and converted==original
 assert row['revision']=='c68294fadf3699c5e9892bf28839a628f893071d' and row['verified'] is True
result={'status':'PASS','frozenRawReportSha256':sha(report.read_bytes()),'indexReviews':reviews,'sourceSceneSha256':sha(scene),'sourceSceneBytes':len(scene),'meshRendererCount':len(meshes),'disabledMeshRendererCount':395,'enabledMeshRenderers':enabled,'meshRendererStates':sorted(meshes,key=lambda x:x['rendererFileId']),'spriteRendererCount':len(sprites),'exactNullSpritePointerCount':0,'supplementalMaterialShaderFiles':0,'retainedNullMapSpriteRecords':0,'nonnullExportedSpriteIds':7587,'retainedInactiveSpriteRecords':1,'activeExportedReuseCountsByInactiveRenderer':activeReuseCounts,'inactiveInstanceAssetCoverageSha256':sha(coverageRaw),'enabledHierarchyActiveNullPointers':0,'independentConvertedPngWitnesses':1405,'sharedPayloadWitnesses':0,'originalTexturePaths':1406,'originalOnlyInactiveTexturePaths':['Assets/Texture2D/1229-12_0.png'],'sourceSemanticCompletenessClaimed':False,'externalIncludesVerified':False,'runtimeTextureBindingProven':False,'hierarchyActivationInferred':False,'renderReady':False,'runtimeActivation':False,'defaultPayloadReadCaps':{'mapJsonBytes':50338541,'mapCapBytes':64*1024**2,'renderGzipBytes':3665889,'renderGzipCapBytes':4*1024**2,'decodedCapBytes':64*1024**2,'allPayloadSizeSha256GitBlobVerifiedBeforeParsing':True,'adapterUsed':False},'scanScope':'Entire decoded witness indexes with canonical schema/path and explicit known URL/credential marker checks; not a universal secret detector. Original bytes inspected as inert data only.'}
args.output.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
