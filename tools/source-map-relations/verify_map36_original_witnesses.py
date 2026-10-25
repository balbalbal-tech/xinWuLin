from pathlib import Path,PurePosixPath
import sys,json,gzip,hashlib,collections,re
import argparse
p=argparse.ArgumentParser();p.add_argument('--raw-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);args=p.parse_args();src=args.raw_root.resolve();root=src/'witnesses/unity';out=args.output.parent
sys.path.insert(0,str(Path(__file__).resolve().parent))
import closure_audit as a
sha=lambda x:hashlib.sha256(x).hexdigest()
report=src/'results/final-recovery-report.json';assert sha(report.read_bytes())=='4d61c6a842347701ca1665395c7c84e55bf419387cb03617649ec7a0cb3a986e'
frozen=json.loads(report.read_bytes())['frozenFiles']
for name in ('audit/source-witnesses.v1.json.gz','audit/material-source-witnesses.v1.json.gz','audit/source-renderer-states.json','audit/material-evidence.json'):
 data=(src/name).read_bytes();pin=frozen[name];assert len(data)==pin['bytes'] and sha(data)==pin['sha256'],name
reviews=[]
for name,n,total in [('source-witnesses.v1.json.gz',4460,84709041),('material-source-witnesses.v1.json.gz',0,0)]:
 raw=(src/'audit'/name).read_bytes();assert sha(raw)=={'source-witnesses.v1.json.gz':'3c00559af0ba9d1bf9890c86485e54bd523a76f2b51c18e9bb08682e4783de28','material-source-witnesses.v1.json.gz':'2ca4529576310b626c1bd48352d283b521d029d54f195d8416536872d826e4c6'}[name];decoded=gzip.decompress(raw);rows=json.loads(decoded);assert len(rows)==n;seen=set();dirs=collections.Counter();bytes_=0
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
enabled=[r for r in meshes if r['rendererEnabled']];assert len(meshes)==338 and not enabled
assert sum(r['rendererEnabled']==0 for r in meshes)==338
assert len(sprites)==3138 and all(r['rendererEnabled']==1 and p.get('fileID')!=0 for r,p in sprites)
material=json.loads((src/'audit/material-evidence.json').read_bytes());assert material['nonBuiltinExportMaterialGuids']==[] and material['supplementalOriginalMaterialOrShaderFiles']==0
# The companion bytes are fixed by the frozen report, then checked against actual source chains and map records.
for name in ('audit/source-hierarchy-evidence.json','audit/omitted-source-asset-coverage.json'):
 data=(src/name).read_bytes();pin=frozen[name];assert len(data)==pin['bytes'] and sha(data)==pin['sha256'],name
assert sha((src/'inputs/map.json').read_bytes())=='bf63f8d333312cfe002cd9355a81d0ad8359387346a2aaf04df301e35dedfb89'
assert sha((src/'inputs/rendering.json.gz').read_bytes())=='952588bd691f845f69f4126a6e64b3d42638fa4c6d057024c54fec1825521252'
hierarchy=json.loads((src/'audit/source-hierarchy-evidence.json').read_bytes());coverage=json.loads((src/'audit/omitted-source-asset-coverage.json').read_bytes());mp=json.loads((src/'inputs/map.json').read_bytes());render=json.loads(gzip.decompress((src/'inputs/rendering.json.gz').read_bytes()))
transforms={fid:v for fid,(typ,v) in docs.items() if typ in (4,224)};bygo={v['m_GameObject']['fileID']:fid for fid,v in transforms.items()};assert len(bygo)==len(transforms)
def chain(go):
 out=[];seen=set()
 while True:
  assert go not in seen and go in bygo;seen.add(go);tf=bygo[go];t=transforms[tf];typ,g=docs[go];assert typ==1 and {'component':{'fileID':tf}} in g['m_Component'];parent=t['m_Father']['fileID'];out.append({'gameObjectFileId':go,'gameObjectName':g['m_Name'],'locallyActive':g['m_IsActive'],'transformFileId':tf,'parentTransformFileId':parent})
  if not parent:return out
  assert parent in transforms;go=transforms[parent]['m_GameObject']['fileID']
drawids={r['id'] for r in render['draws'] if r['kind']=='sprite'};sourceids={r['rendererFileId'] for r,p in sprites};omitted=sourceids-drawids;assert len(drawids)==3137 and len(omitted)==1 and {r['rendererFileId'] for r in hierarchy['unexportedSpriteRows']}==omitted
activeids={r['rendererFileId'] for r,p in sprites if r['rendererEnabled']==1 and all(v['locallyActive']==1 for v in chain(r['gameObjectFileId']))};assert activeids==drawids
for row in hierarchy['unexportedSpriteRows']+hierarchy['enabledMeshRendererRows']:
 actual=chain(row['gameObjectFileId']);assert actual==row['ancestorChain'];assert row['firstInactiveAncestor']==next(v for v in actual if v['locallyActive']==0);assert row['sourceHierarchyActive'] is False
 if row['rendererFileId'] in omitted:assert row['rendererFileId']==10105 and row['gameObjectFileId']==1082 and row['firstInactiveAncestor']['gameObjectFileId']==1082 and row['rendererEnabled']==1 and row['gameObjectLocallyActive']==0
spritesById={r['id']:r for r in mp['sprites']}
for row in coverage['unexportedSpriteRows']:
 rec=spritesById[row['rendererFileId']];assert rec['active'] is False and rec['sprite']==row['spriteGuid'] and rec['gameObject']==row['gameObjectFileId'];typ,obj=docs[row['rendererFileId']];assert typ==212 and obj['m_Sprite']['guid']==row['spriteGuid']
index={r['path']:r for r in json.loads(gzip.decompress((src/'audit/source-witnesses.v1.json.gz').read_bytes()))};edges=coverage['directOriginalInactiveSpriteTextureEdgesVerified'];assert len(edges)==1
for edge in edges:
 sp=edge['spritePath'];tp=edge['texturePath'];rawsprite=(root/sp).read_bytes();png=(root/tp).read_bytes();assert a.verify_receipt(rawsprite,edge['spriteByteReceipt']) and a.verify_receipt(png,edge['textureByteReceipt']);assert edge['spriteByteReceipt']==index[sp] and edge['textureByteReceipt']==index[tp]
 typ,obj=a.docs(rawsprite)[edge['spriteFileId']];assert typ==213 and obj['m_RD']['texture']['guid']==edge['textureGuid'];assert re.search(r'^guid: ([0-9a-f]{32})$',(root/(sp+'.meta')).read_text(),re.M).group(1)==edge['spriteGuid'];assert re.search(r'^guid: ([0-9a-f]{32})$',(root/(tp+'.meta')).read_text(),re.M).group(1)==edge['textureGuid'];assert edge['textureGuid'] not in mp['textures'] and edge['spriteGuid'] not in mp['spriteFrames'];assert png.startswith(b'\x89PNG\r\n\x1a\n')
assert sum(p.startswith('Assets/Texture2D/') and not p.endswith('.meta') for p in index)==940
assert coverage['enabledMeshRendererRows']==[];meshrecords={r['id']:r for r in mp['meshRecords']};assert len(meshrecords)==338 and all(r['active'] is False for r in meshrecords.values())
receipts=(src/'audit/converted-texture-receipts.json').read_bytes();assert sha(receipts)=='b47d9cf9043559625ae82458b407d5140e19a5e058c0a15487a7c6eb387e956b';rs=json.loads(receipts);shared=[r for r in rs if r.get('sharedPayloadWitness')];assert len(rs)==939 and len(shared)==3 and all(r['independentRetrieval'] is False for r in shared)
for row in rs:assert a.verify_receipt((root/row['sourcePath']).read_bytes(),row)
result={'status':'PASS','frozenRawReportSha256':sha(report.read_bytes()),'indexReviews':reviews,'sourceSceneSha256':sha(scene),'sourceSceneBytes':len(scene),'meshRendererCount':len(meshes),'disabledMeshRendererCount':338,'enabledMeshRenderers':enabled,'meshRendererStates':sorted(meshes,key=lambda x:x['rendererFileId']),'spriteRendererCount':len(sprites),'exactNullSpritePointerCount':0,'supplementalMaterialShaderFiles':0,'verifiedInactiveAncestorSpriteCount':1,'retainedInactiveMapSpriteRecords':1,'verifiedOriginalInactiveSpriteTextureEdges':1,'originalTexturePaths':940,'independentConvertedPngWitnesses':936,'sharedPayloadWitnesses':3,'onlySerializedInitialStateProven':True,'externalIncludesVerified':False,'runtimeTextureBindingProven':False,'futureRuntimeActivationProven':False,'renderReady':False,'runtimeActivation':False,'scanScope':'Entire decoded witness indexes with canonical schema/path and explicit known URL/credential marker checks; not a universal secret detector. Original bytes inspected as inert data only.'}
args.output.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
