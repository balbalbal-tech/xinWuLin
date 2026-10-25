from pathlib import Path,PurePosixPath
import sys,json,gzip,hashlib,collections,re
import argparse
p=argparse.ArgumentParser();p.add_argument('--raw-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);args=p.parse_args();src=args.raw_root.resolve();root=src/'witnesses/unity';out=args.output.parent
sys.path.insert(0,str(Path(__file__).resolve().parent))
import closure_audit as a
sha=lambda x:hashlib.sha256(x).hexdigest()
report=src/'results/final-recovery-report.json';assert sha(report.read_bytes())=='96bb21f942311fc32bc5160f7d8749d5815d041dc6c873d806a92e343f2b6b62'
frozen=json.loads(report.read_bytes())['frozenFiles']
for name in ('audit/source-witnesses.v1.json.gz','audit/material-source-witnesses.v1.json.gz','audit/source-renderer-states.json','audit/material-evidence.json'):
 data=(src/name).read_bytes();pin=frozen[name];assert len(data)==pin['bytes'] and sha(data)==pin['sha256'],name
reviews=[]
for name,n,total in [('source-witnesses.v1.json.gz',4172,55988297),('material-source-witnesses.v1.json.gz',4,2269)]:
 raw=(src/'audit'/name).read_bytes();assert sha(raw)=={'source-witnesses.v1.json.gz':'560cbe226dfafb650ad1ade7dd0936d98ab9ab52f7b2de485dd6e2589f057a90','material-source-witnesses.v1.json.gz':'0b654420a5646fa3ad3a59ab1c720c36cd0d38671342cf179fee7eaaa3a43377'}[name];decoded=gzip.decompress(raw);rows=json.loads(decoded);assert len(rows)==n;seen=set();dirs=collections.Counter();bytes_=0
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
enabled=[r for r in meshes if r['rendererEnabled']];assert len(meshes)==237 and not enabled
assert sum(r['gameObjectLocallyActive']==0 for r in meshes)==1
assert len(sprites)==3449 and all(r['rendererEnabled']==1 and r['gameObjectLocallyActive']==1 and p.get('fileID')!=0 for r,p in sprites)
material=json.loads((src/'audit/material-evidence.json').read_bytes());assert material['materialGuid']=='c779960b27f7a7e42acf55e37cf86fe8'
p=root/material['materialPath'];data=p.read_bytes();assert sha(data)==material['materialSha256'];assert re.search(r'^guid: ([0-9a-f]{32})$',Path(str(p)+'.meta').read_text(),re.M).group(1)==material['materialGuid'];docs_=a.docs(data);typ,m=next(iter(docs_.values()));assert typ==21 and m['m_Shader']['guid']==material['shaderGuid']
textures={k:v['m_Texture'] for row in m['m_SavedProperties']['m_TexEnvs'] for k,v in row.items()};assert textures['_AlphaTex']=={'fileID':0};assert textures['_MainTex']['guid']=='11ac7136f35c7454db0d726ddd4a38c8'
p=root/material['shaderPath'];assert sha(p.read_bytes())==material['shaderSha256'];assert re.search(r'^guid: ([0-9a-f]{32})$',Path(str(p)+'.meta').read_text(),re.M).group(1)==material['shaderGuid'];assert re.findall(r'#include\s+"([^"]+)"',p.read_text())==['UnityCG.cginc']
receipt=(src/'audit/converted-texture-receipts.json').read_bytes();assert sha(receipt)=='2a55f408b6d2c194d2e0ae864b9a3fab778724e817d202b0913c9113f2e790f6';rs=json.loads(receipt);assert len(rs)==926;shared=[r for r in rs if r.get('sharedPayloadWitness')];assert len(shared)==1 and shared[0]['independentRetrieval'] is False and shared[0]['transportProvenance']['independentDownloads']==1
for row in rs:assert a.verify_receipt((root/row['sourcePath']).read_bytes(),row)
result={'status':'PASS','frozenRawReportSha256':sha(report.read_bytes()),'indexReviews':reviews,'sourceSceneSha256':sha(scene),'sourceSceneBytes':len(scene),'meshRendererCount':len(meshes),'disabledMeshRendererCount':237,'enabledMeshRenderers':enabled,'meshRendererStates':sorted(meshes,key=lambda x:x['rendererFileId']),'spriteRendererCount':len(sprites),'exactNullSpritePointerCount':0,'supplementalMaterialShaderFiles':4,'independentConvertedPngWitnesses':925,'sharedPayloadWitnesses':1,'nonnullMaterialTextureGuid':'11ac7136f35c7454db0d726ddd4a38c8','originalMaterialTexturePathKnown':False,'declaredRenderingSourceDependenciesByteClosed':False,'externalIncludesVerified':False,'runtimeTextureBindingProven':False,'hierarchyActivationInferred':False,'renderReady':False,'runtimeActivation':False,'scanScope':'Entire decoded witness indexes with canonical schema/path and explicit known URL/credential marker checks; not a universal secret detector. Original bytes inspected as inert data only.'}
args.output.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
