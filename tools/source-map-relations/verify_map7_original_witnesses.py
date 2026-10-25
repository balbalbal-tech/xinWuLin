from pathlib import Path,PurePosixPath
import sys,json,gzip,hashlib,collections,re
import argparse
p=argparse.ArgumentParser();p.add_argument('--raw-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);args=p.parse_args();src=args.raw_root.resolve();root=src/'witnesses/unity';out=args.output.parent
sys.path.insert(0,str(Path(__file__).resolve().parent))
import closure_audit as a
sha=lambda x:hashlib.sha256(x).hexdigest()
report=src/'results/final-recovery-report.json';assert sha(report.read_bytes())=='a35a7f972044f304a16027a5c30c684b408360beafee64815328003ed0e0e4d2'
frozen=json.loads(report.read_bytes())['frozenFiles']
for name in ('audit/source-witnesses.v1.json.gz','audit/material-source-witnesses.v1.json.gz','audit/source-renderer-states.json','audit/material-evidence.json'):
 data=(src/name).read_bytes();pin=frozen[name];assert len(data)==pin['bytes'] and sha(data)==pin['sha256'],name
reviews=[]
for name,n,total in [('source-witnesses.v1.json.gz',4052,72957612),('material-source-witnesses.v1.json.gz',0,0)]:
 raw=(src/'audit'/name).read_bytes();assert sha(raw)=={'source-witnesses.v1.json.gz':'eb1db7e4c2c99645f174e327a6ff97c60d1aa76f733d52c6716c86ffe64bc565','material-source-witnesses.v1.json.gz':'2ca4529576310b626c1bd48352d283b521d029d54f195d8416536872d826e4c6'}[name];decoded=gzip.decompress(raw);rows=json.loads(decoded);assert len(rows)==n;seen=set();dirs=collections.Counter();bytes_=0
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
enabled=[r for r in meshes if r['rendererEnabled']];assert len(meshes)==172 and len(enabled)==1 and enabled[0]['gameObjectLocallyActive']==0
assert sum(r['rendererEnabled']==0 for r in meshes)==171
assert len(sprites)==3547 and all(r['rendererEnabled']==1 and r['gameObjectLocallyActive']==1 and p.get('fileID')!=0 for r,p in sprites)
material=json.loads((src/'audit/material-evidence.json').read_bytes());assert material['nonBuiltinExportMaterialGuids']==[] and material['supplementalOriginalMaterialOrShaderFiles']==0
# The companion bytes are fixed by the frozen report, then checked against actual source chains and map records.
for name in ('audit/source-hierarchy-evidence.json','audit/omitted-source-asset-coverage.json'):
 data=(src/name).read_bytes();pin=frozen[name];assert len(data)==pin['bytes'] and sha(data)==pin['sha256'],name
assert sha((src/'inputs/map.json').read_bytes())=='dff9e9badc1e284c920df43811245ab1d340f106f9bfec8dbeedc8ff2b63a960'
assert sha((src/'inputs/rendering.json.gz').read_bytes())=='e2e605b59a6b54b2c328c1ae29452976a9238856b097245408b8c855e67be079'
hierarchy=json.loads((src/'audit/source-hierarchy-evidence.json').read_bytes());coverage=json.loads((src/'audit/omitted-source-asset-coverage.json').read_bytes());mp=json.loads((src/'inputs/map.json').read_bytes());render=json.loads(gzip.decompress((src/'inputs/rendering.json.gz').read_bytes()))
transforms={fid:v for fid,(typ,v) in docs.items() if typ in (4,224)};bygo={v['m_GameObject']['fileID']:fid for fid,v in transforms.items()};assert len(bygo)==len(transforms)
def chain(go):
 out=[];seen=set()
 while True:
  assert go not in seen and go in bygo;seen.add(go);tf=bygo[go];t=transforms[tf];typ,g=docs[go];assert typ==1 and {'component':{'fileID':tf}} in g['m_Component'];parent=t['m_Father']['fileID'];out.append({'gameObjectFileId':go,'gameObjectName':g['m_Name'],'locallyActive':g['m_IsActive'],'transformFileId':tf,'parentTransformFileId':parent})
  if not parent:return out
  assert parent in transforms;go=transforms[parent]['m_GameObject']['fileID']
drawids={r['id'] for r in render['draws'] if r['kind']=='sprite'};sourceids={r['rendererFileId'] for r,p in sprites};omitted=sourceids-drawids;assert len(drawids)==3460 and len(omitted)==87 and {r['rendererFileId'] for r in hierarchy['unexportedSpriteRows']}==omitted
activeids={r['rendererFileId'] for r,p in sprites if r['rendererEnabled']==1 and all(v['locallyActive']==1 for v in chain(r['gameObjectFileId']))};assert activeids==drawids
for row in hierarchy['unexportedSpriteRows']+hierarchy['enabledMeshRendererRows']:
 actual=chain(row['gameObjectFileId']);assert actual==row['ancestorChain'];assert row['firstInactiveAncestor']==next(v for v in actual if v['locallyActive']==0);assert row['sourceHierarchyActive'] is False
 if row['rendererFileId'] in omitted:assert row['firstInactiveAncestor']['gameObjectName']=='yun' and row['rendererEnabled']==1 and row['gameObjectLocallyActive']==1
spritesById={r['id']:r for r in mp['sprites']}
for row in coverage['unexportedSpriteRows']:
 rec=spritesById[row['rendererFileId']];assert rec['active'] is False and rec['sprite']==row['spriteGuid'] and rec['gameObject']==row['gameObjectFileId'];typ,obj=docs[row['rendererFileId']];assert typ==212 and obj['m_Sprite']['guid']==row['spriteGuid']
index={r['path']:r for r in json.loads(gzip.decompress((src/'audit/source-witnesses.v1.json.gz').read_bytes()))};edges=coverage['directOriginalInactiveSpriteTextureEdgesVerified'];assert len(edges)==8
for edge in edges:
 sp=edge['spritePath'];tp=edge['texturePath'];rawsprite=(root/sp).read_bytes();png=(root/tp).read_bytes();assert a.verify_receipt(rawsprite,edge['spriteByteReceipt']) and a.verify_receipt(png,edge['textureByteReceipt']);assert edge['spriteByteReceipt']==index[sp] and edge['textureByteReceipt']==index[tp]
 typ,obj=a.docs(rawsprite)[edge['spriteFileId']];assert typ==213 and obj['m_RD']['texture']['guid']==edge['textureGuid'];assert re.search(r'^guid: ([0-9a-f]{32})$',(root/(sp+'.meta')).read_text(),re.M).group(1)==edge['spriteGuid'];assert re.search(r'^guid: ([0-9a-f]{32})$',(root/(tp+'.meta')).read_text(),re.M).group(1)==edge['textureGuid'];assert edge['textureGuid'] not in mp['textures'] and edge['spriteGuid'] not in mp['spriteFrames'];assert png.startswith(b'\x89PNG\r\n\x1a\n')
assert sum(p.startswith('Assets/Texture2D/') and not p.endswith('.meta') for p in index)==889
meshrow=coverage['enabledMeshRendererRows'][0];meshrecords={r['id']:r for r in mp['meshRecords']};assert meshrecords[meshrow['rendererFileId']]['active'] is False
receipts=(src/'audit/converted-texture-receipts.json').read_bytes();assert sha(receipts)=='54adb4be50152b8829cf40472b362832658e2cbbc1d2658ad83800ba7b9210fa';rs=json.loads(receipts);shared=[r for r in rs if r.get('sharedPayloadWitness')];assert len(rs)==881 and len(shared)==1 and shared[0]['independentRetrieval'] is False
for row in rs:assert a.verify_receipt((root/row['sourcePath']).read_bytes(),row)
result={'status':'PASS','frozenRawReportSha256':sha(report.read_bytes()),'indexReviews':reviews,'sourceSceneSha256':sha(scene),'sourceSceneBytes':len(scene),'meshRendererCount':len(meshes),'disabledMeshRendererCount':171,'enabledMeshRenderers':enabled,'meshRendererStates':sorted(meshes,key=lambda x:x['rendererFileId']),'spriteRendererCount':len(sprites),'exactNullSpritePointerCount':0,'supplementalMaterialShaderFiles':0,'verifiedInactiveAncestorSpriteCount':87,'retainedInactiveMapSpriteRecords':87,'verifiedOriginalInactiveSpriteTextureEdges':8,'originalTexturePaths':889,'independentConvertedPngWitnesses':880,'sharedPayloadWitnesses':1,'onlySerializedInitialStateProven':True,'externalIncludesVerified':False,'runtimeTextureBindingProven':False,'futureRuntimeActivationProven':False,'renderReady':False,'runtimeActivation':False,'scanScope':'Entire decoded witness indexes with canonical schema/path and explicit known URL/credential marker checks; not a universal secret detector. Original bytes inspected as inert data only.'}
args.output.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
