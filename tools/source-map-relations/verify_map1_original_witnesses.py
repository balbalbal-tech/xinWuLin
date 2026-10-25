from pathlib import Path,PurePosixPath
import sys,json,gzip,hashlib,collections,re
import argparse
p=argparse.ArgumentParser();p.add_argument('--raw-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);args=p.parse_args();src=args.raw_root.resolve();root=src/'witnesses/unity';out=args.output.parent
sys.path.insert(0,str(Path(__file__).resolve().parent))
import closure_audit as a
sha=lambda x:hashlib.sha256(x).hexdigest()
report=src/'results/final-recovery-report.json';assert sha(report.read_bytes())=='76c8cfae1968872a33b49913af759bdcc7876a9f1cb3f01b0f5a4ba8ff07b225'
frozen=json.loads(report.read_bytes())['frozenFiles']
for name in ('audit/source-witnesses.v1.json.gz','audit/material-source-witnesses.v1.json.gz','audit/source-renderer-states.json','audit/material-evidence.json'):
 data=(src/name).read_bytes();pin=frozen[name];assert len(data)==pin['bytes'] and sha(data)==pin['sha256'],name
reviews=[]
for name,n,total in [('source-witnesses.v1.json.gz',3202,82265347),('material-source-witnesses.v1.json.gz',120,76362)]:
 raw=(src/'audit'/name).read_bytes();decoded=gzip.decompress(raw);rows=json.loads(decoded);assert len(rows)==n;seen=set();dirs=collections.Counter();bytes_=0
 markers=re.findall(rb'https?://|github_pat_|ghp_|Bearer\s|(?:password|access_token|signed_url)\s*["\x27]?\s*:',decoded,re.I);assert not markers
 for r in rows:
  assert set(r)=={'path','bytes','sha256','gitBlob','verified'} and r['verified'] is True
  path=PurePosixPath(r['path']);assert not path.is_absolute() and '..' not in path.parts and '\\' not in r['path'] and str(path)==r['path'] and path.parts[0] in ('Assets','ProjectSettings') and r['path'] not in seen
  seen.add(r['path']);actual=(root/r['path']).read_bytes();assert a.verify_receipt(actual,r),r['path'];bytes_+=len(actual);dirs['/'.join(path.parts[:2])]+=1
 assert bytes_==total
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
enabled=[r for r in meshes if r['rendererEnabled']];assert len(meshes)==134 and len(enabled)==1 and enabled[0]=={'rendererFileId':9897,'gameObjectFileId':115,'rendererEnabled':1,'gameObjectLocallyActive':0}
assert len(sprites)==4738 and all(r['rendererEnabled']==1 and r['gameObjectLocallyActive']==1 and p.get('fileID')!=0 for r,p in sprites)
material=json.loads((src/'audit/material-evidence.json').read_bytes());assert len(material['materials'])==59;counts=collections.Counter();nulltex=0
for row in material['materials']:
 p=root/row['materialPath'];raw=p.read_bytes();assert sha(raw)==row['sha256'];meta=(root/(row['materialPath']+'.meta')).read_text();assert re.search(r'^guid: ([0-9a-f]{32})$',meta,re.M).group(1)==row['materialGuid'];ds=a.docs(raw);assert len(ds)==1;typ,m=next(iter(ds.values()));assert typ==21 and m['m_Shader']['guid']==row['shaderGuid'];counts[row['shaderGuid']]+=1
 for prop in m['m_SavedProperties']['m_TexEnvs']:
  for val in prop.values():assert val['m_Texture']=={'fileID':0};nulltex+=1
sp=root/material['originalShaderPath'];assert sha(sp.read_bytes())==material['originalShaderSha256'];assert re.search(r'^guid: ([0-9a-f]{32})$',Path(str(sp)+'.meta').read_text(),re.M).group(1)==material['originalShaderGuid'];includes=re.findall(r'#include\s+"([^"]+)"',sp.read_text());assert includes==['UnityCG.cginc']
assert dict(counts)=={'90273b91ae034497a243136ba05af062':55,'0000000000000000f000000000000000':4}
result={'status':'PASS','frozenRawReportSha256':sha(report.read_bytes()),'indexReviews':reviews,'sourceSceneSha256':sha(scene),'sourceSceneBytes':len(scene),'meshRendererCount':len(meshes),'disabledMeshRendererCount':133,'enabledMeshRenderers':enabled,'spriteRendererCount':len(sprites),'exactNullSpritePointerCount':0,'materialOriginalFilesVerified':59,'shaderGuidCounts':dict(counts),'serializedNullTexturePointersVerified':nulltex,'originalShaderIncludes':includes,'externalIncludesVerified':False,'runtimeTextureBindingProven':False,'hierarchyActivationInferred':False,'renderReady':False,'runtimeActivation':False,'declaredRenderingSourceDependenciesByteClosed':False,'scanScope':'Entire decoded witness indexes with canonical schema/path and explicit known URL/credential marker checks; not a universal secret detector. Original bytes inspected as inert data only.'}
args.output.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
