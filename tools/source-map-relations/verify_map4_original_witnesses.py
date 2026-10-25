from pathlib import Path,PurePosixPath
import sys,json,gzip,hashlib,collections,re
import argparse
p=argparse.ArgumentParser();p.add_argument('--raw-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);args=p.parse_args();src=args.raw_root.resolve();root=src/'witnesses/unity';out=args.output.parent
sys.path.insert(0,str(Path(__file__).resolve().parent))
import closure_audit as a
sha=lambda x:hashlib.sha256(x).hexdigest()
report=src/'results/final-recovery-report.json';assert sha(report.read_bytes())=='7f29fbecc8cc731ccbe4731fe955c4d56dcc32c85b19f215cf04dde04e0dbf97'
frozen=json.loads(report.read_bytes())['frozenFiles']
for name in ('audit/source-witnesses.v1.json.gz','audit/material-source-witnesses.v1.json.gz','audit/source-renderer-states.json','audit/material-evidence.json'):
 data=(src/name).read_bytes();pin=frozen[name];assert len(data)==pin['bytes'] and sha(data)==pin['sha256'],name
reviews=[]
for name,n,total in [('source-witnesses.v1.json.gz',4236,65907184),('material-source-witnesses.v1.json.gz',0,0)]:
 raw=(src/'audit'/name).read_bytes();assert sha(raw)=={'source-witnesses.v1.json.gz':'96c8131810cb0c49a377b9b6b941a41fc862b4eb7d966b024fd27187dd18f93f','material-source-witnesses.v1.json.gz':'2ca4529576310b626c1bd48352d283b521d029d54f195d8416536872d826e4c6'}[name];decoded=gzip.decompress(raw);rows=json.loads(decoded);assert len(rows)==n;seen=set();dirs=collections.Counter();bytes_=0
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
enabled=[r for r in meshes if r['rendererEnabled']];assert len(meshes)==402 and not enabled
assert sum(r['gameObjectLocallyActive']==0 for r in meshes)==1
assert len(sprites)==4101 and all(r['rendererEnabled']==1 and r['gameObjectLocallyActive']==1 and p.get('fileID')!=0 for r,p in sprites)
material=json.loads((src/'audit/material-evidence.json').read_bytes());assert material['nonBuiltinExportMaterialGuids']==[] and material['supplementalOriginalMaterialOrShaderFiles']==0
for name in ('audit/source-hierarchy-evidence.json','audit/source-export-coverage.json','audit/auxiliary-source-witnesses.v1.json.gz','audit/project-version-evidence.json'):
 data=(src/name).read_bytes();pin=frozen[name];assert len(data)==pin['bytes'] and sha(data)==pin['sha256'],name
assert sha((src/'inputs/map.json').read_bytes())=='f26571a2cde11fc77c0eaea717266b68abf4b716596f448a3d7d83566811da4f'
assert sha((src/'inputs/rendering.json.gz').read_bytes())=='d4adb10e50a7c396a17670c5ab01ba46097ab22808eb98f9e120d212b3e2cc0f'
mp=json.loads((src/'inputs/map.json').read_bytes());render=json.loads(gzip.decompress((src/'inputs/rendering.json.gz').read_bytes()));transforms={fid:v for fid,(typ,v) in docs.items() if typ in (4,224)};bygo={v['m_GameObject']['fileID']:fid for fid,v in transforms.items()};assert len(bygo)==len(transforms)
def hierarchy_active(go):
 active=True;seen=set()
 while True:
  assert go not in seen and go in bygo;seen.add(go);tf=bygo[go];t=transforms[tf];typ,g=docs[go];assert typ==1 and {'component':{'fileID':tf}} in g['m_Component'];active=active and g['m_IsActive']==1;parent=t['m_Father']['fileID']
  if not parent:return active
  assert parent in transforms;go=transforms[parent]['m_GameObject']['fileID']
sourceids={r['rendererFileId'] for r,p in sprites};activeids={r['rendererFileId'] for r,p in sprites if r['rendererEnabled']==1 and hierarchy_active(r['gameObjectFileId'])};drawids={r['id'] for r in render['draws'] if r['kind']=='sprite'};mapids={r['id'] for r in mp['sprites']};assert len(sourceids)==4101 and sourceids==activeids==drawids==mapids
meshid={r['rendererFileId'] for r in meshes};assert {r['id'] for r in mp['meshRecords']}==meshid and all(r['active'] is False for r in mp['meshRecords'])
originalTextures={p for p in mp['sources'] if p.startswith('Assets/Texture2D/')};exportTextures={r['source'] for r in mp['textures'].values()};assert len(originalTextures)==955 and originalTextures==exportTextures
receipts=(src/'audit/converted-texture-receipts.json').read_bytes();assert sha(receipts)=='aa2af836b52fece175628c95488ea631dd9a9fecc62aaea39a8fe8ca35cbf2f4';rs=json.loads(receipts);shared=[r for r in rs if r.get('sharedPayloadWitness')];assert len(rs)==955 and len(shared)==1 and shared[0]['independentRetrieval'] is False
for row in rs:assert a.verify_receipt((root/row['sourcePath']).read_bytes(),row)
aux=json.loads(gzip.decompress((src/'audit/auxiliary-source-witnesses.v1.json.gz').read_bytes()));assert len(aux)==1;ar=aux[0];assert ar['path']=='ProjectSettings/ProjectVersion.txt' and ar['auxiliaryOnly'] and ar['notAddedToDeclaredMapSourceIndex'];actual=(root/ar['path']).read_bytes();assert a.verify_receipt(actual,ar) and len(actual)==89;assert ar['path'] not in mp['sources'];text=actual.decode('utf-8-sig').replace('\r\n','\n');assert text==json.loads((src/'audit/project-version-evidence.json').read_bytes())['sourceText'];fields=dict(line.split(': ',1) for line in text.splitlines());assert fields['m_EditorVersionWithRevision']=='2021.3.45f2c1 (8058fe21db2f)'
result={'status':'PASS','frozenRawReportSha256':sha(report.read_bytes()),'indexReviews':reviews,'sourceSceneSha256':sha(scene),'sourceSceneBytes':len(scene),'meshRendererCount':len(meshes),'disabledMeshRendererCount':402,'enabledMeshRenderers':enabled,'meshRendererStates':sorted(meshes,key=lambda x:x['rendererFileId']),'spriteRendererCount':len(sprites),'exactNullSpritePointerCount':0,'supplementalMaterialShaderFiles':0,'sourceMapDrawSpriteIdsExactlyEqual':True,'sourceHierarchyActiveSpriteCount':4101,'originalAndConvertedTexturePaths':955,'independentConvertedPngWitnesses':954,'sharedPayloadWitnesses':1,'auxiliarySourceFilesSeparate':1,'auxiliarySourceBytes':89,'declaredExportProjectVersion':'2021.3.45f2c1 (8058fe21db2f)','retailRuntimeVersionProven':False,'originalAuthoringPipelineVersionProven':False,'externalIncludesVerified':False,'runtimeTextureBindingProven':False,'hierarchyActivationInferred':False,'renderReady':False,'runtimeActivation':False,'scanScope':'Entire decoded witness indexes with canonical schema/path and explicit known URL/credential marker checks; not a universal secret detector. Original bytes inspected as inert data only.'}
args.output.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
