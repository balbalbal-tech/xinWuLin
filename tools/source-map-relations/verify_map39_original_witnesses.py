from pathlib import Path,PurePosixPath
import sys,json,gzip,hashlib,collections,re
import argparse
p=argparse.ArgumentParser();p.add_argument('--raw-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);args=p.parse_args();src=args.raw_root.resolve();root=src/'witnesses/unity';out=args.output.parent
sys.path.insert(0,str(Path(__file__).resolve().parent))
import closure_audit as a
sha=lambda x:hashlib.sha256(x).hexdigest()
assert sha(Path(a.__file__).read_bytes())=='f7ea9ed41092c48c707fcdd7d455ffde291b9da6b3f246a21df13b10a65654de'
report=src/'results/final-recovery-report.json';assert sha(report.read_bytes())=='bc64b38284f1d19d1486922aa44ade2cf459f2344fe108227eb016dedb7b07e1'
frozen=json.loads(report.read_bytes())['frozenFiles']
for name in ('audit/source-witnesses.v1.json.gz','audit/material-source-witnesses.v1.json.gz','audit/source-renderer-states.json','audit/material-evidence.json'):
 data=(src/name).read_bytes();pin=frozen[name];assert len(data)==pin['bytes'] and sha(data)==pin['sha256'],name
reviews=[]
for name,n,total in [('source-witnesses.v1.json.gz',4834,52203534),('material-source-witnesses.v1.json.gz',0,0)]:
 raw=(src/'audit'/name).read_bytes();assert sha(raw)=={'source-witnesses.v1.json.gz':'bae0ec72b46e244e39ec539eecfc6a713193aa0cea99fb6bb6ebc4500555674d','material-source-witnesses.v1.json.gz':'2ca4529576310b626c1bd48352d283b521d029d54f195d8416536872d826e4c6'}[name];decoded=gzip.decompress(raw);rows=json.loads(decoded);assert len(rows)==n;seen=set();dirs=collections.Counter();bytes_=0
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
enabled=[r for r in meshes if r['rendererEnabled']];assert len(meshes)==20 and not enabled
assert sum(r['gameObjectLocallyActive']==0 for r in meshes)==1
assert len(sprites)==2167 and all(r['rendererEnabled']==1 and r['gameObjectLocallyActive']==1 for r,p in sprites)
material=json.loads((src/'audit/material-evidence.json').read_bytes());assert material['nonBuiltinExportMaterialGuids']==[] and material['supplementalOriginalMaterialOrShaderFiles']==0
for name in ('audit/source-hierarchy-evidence.json','audit/source-export-coverage.json','audit/source-null-sprite-renderers.v1.json'):
 data=(src/name).read_bytes();pin=frozen[name];assert len(data)==pin['bytes'] and sha(data)==pin['sha256'],name
# Default audit budgets only: map64MiB, compressed render4MiB, decoded64MiB.
data=(src/'inputs/verified-payloads.json').read_bytes();pin=frozen['inputs/verified-payloads.json'];assert len(data)==pin['bytes'] and sha(data)==pin['sha256']
payloadpins=json.loads(data);assert len(payloadpins)==2
payloads=[]
for name,cap,n in [('map.json',64*1024**2,14926051),('rendering.json.gz',4*1024**2,1325762)]:
 rows=[r for r in payloadpins if r['path']=='client/assets/maps/10039_bianjingfunan/'+name];assert len(rows)==1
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
  assert go not in seen and go in bygo;seen.add(go);tf=bygo[go];t=transforms[tf];typ,g=docs[go];assert typ==1 and {'component':{'fileID':tf}} in g['m_Component'];parent=t['m_Father']['fileID'];out.append({'gameObjectFileId':go,'gameObjectName':g['m_Name'],'locallyActive':g['m_IsActive'],'transformFileId':tf,'parentTransformFileId':parent})
  if not parent:return out
  assert parent in transforms;go=transforms[parent]['m_GameObject']['fileID']
sourceids={r['rendererFileId'] for r,p in sprites};nullids={r['rendererFileId'] for r,p in sprites if p=={'fileID':0}};assert len(nullids)==0;nonnull=sourceids-nullids;drawids={r['id'] for r in render['draws'] if r['kind']=='sprite'};maprows={r['id']:r for r in mp['sprites']};assert sourceids==set(maprows) and len(nonnull)==2167 and nonnull==drawids
assert len(mp['sprites'])==2167 and len([r for r in render['draws'] if r['kind']=='sprite'])==2167
assert all(all(a['locallyActive']==1 for a in chain(r['gameObjectFileId'])) for r,p in sprites)
assert {r['rendererFileId'] for r in null['nullSpriteRenderers']}==nullids
for fid in nullids:assert maprows[fid]['sprite'] is None and maprows[fid]['active'] is True and docs[fid][1]['m_Sprite']=={'fileID':0}
assert hierarchy['sourceHierarchyActiveEnabledSpriteCount']==2167 and hierarchy['unexportedNonNullSpriteCount']==0
assert {r['id'] for r in mp['meshRecords']}=={r['rendererFileId'] for r in meshes} and all(r['active'] is False for r in mp['meshRecords'])
originalTextures={p for p in mp['sources'] if p.startswith('Assets/Texture2D/')};assert len(originalTextures)==1007 and originalTextures=={r['source'] for r in mp['textures'].values()}
receipts=(src/'audit/converted-texture-receipts.json').read_bytes();assert sha(receipts)=='53669fb0ec78ad588f3dba681773ba51ee8f17e24b1e55e4dfe2309468aa30cc';rs=json.loads(receipts);shared=[r for r in rs if r.get('sharedPayloadWitness')];assert len(rs)==1007 and len(shared)==0
assert len([r for r in rs if not r.get('sharedPayloadWitness')])==1007 and sum(r['bytes'] for r in rs)==24181128
for row in rs:
 original=(root/row['sourcePath']).read_bytes();converted=(src/'witnesses'/row['path']).read_bytes()
 assert a.verify_receipt(original,row) and a.verify_receipt(converted,row) and converted==original
 assert row['revision']=='c68294fadf3699c5e9892bf28839a628f893071d' and row['verified'] is True
result={'status':'PASS','frozenRawReportSha256':sha(report.read_bytes()),'indexReviews':reviews,'sourceSceneSha256':sha(scene),'sourceSceneBytes':len(scene),'meshRendererCount':len(meshes),'disabledMeshRendererCount':20,'enabledMeshRenderers':enabled,'meshRendererStates':sorted(meshes,key=lambda x:x['rendererFileId']),'spriteRendererCount':len(sprites),'exactNullSpritePointerCount':0,'supplementalMaterialShaderFiles':0,'retainedNullMapSpriteRecords':0,'nonnullExportedSpriteIds':2167,'enabledHierarchyActiveNullPointers':0,'independentConvertedPngWitnesses':1007,'sharedPayloadWitnesses':0,'sourceSemanticCompletenessClaimed':False,'externalIncludesVerified':False,'runtimeTextureBindingProven':False,'hierarchyActivationInferred':False,'renderReady':False,'runtimeActivation':False,'defaultPayloadReadCaps':{'mapJsonBytes':14926051,'mapCapBytes':64*1024**2,'renderGzipBytes':1325762,'renderGzipCapBytes':4*1024**2,'decodedCapBytes':64*1024**2,'allPayloadSizeSha256GitBlobVerifiedBeforeParsing':True,'adapterUsed':False},'scanScope':'Entire decoded witness indexes with canonical schema/path and explicit known URL/credential marker checks; not a universal secret detector. Original bytes inspected as inert data only.'}
args.output.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
