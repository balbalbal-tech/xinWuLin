#!/usr/bin/env python3
"""Source meta identity and strict scene NavMeshSettings witness checking; no admission."""
import argparse,gzip,hashlib,io,json,pathlib,re
UNITY='10997606fbcb870f23762487239e6a5fa9f7db72'
READINESS='853f2b919532c101095640bd282f3b5a9942701d509010f56be354ea5671cd8f'
INDEX='efddd498ccfca7a8f798b2620a76dc8fd7f4cee34a1182b0d54b4e81d78db289'
def sha(b):return hashlib.sha256(b).hexdigest()
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def read(p,budget):
 with open(p,'rb') as f:b=f.read(budget+1)
 if len(b)>budget:raise ValueError('byte budget')
 return b
def pinned(p,pin,zipped=False):
 b=read(p,2*1024*1024)
 if sha(b)!=pin:raise ValueError('catalog pin')
 if zipped:
  with gzip.GzipFile(fileobj=io.BytesIO(b)) as f:b=f.read(8*1024*1024+1)
  if len(b)>8*1024*1024:raise ValueError('expanded budget')
 return json.loads(b)
def single(text,pattern,label):
 found=re.findall(pattern,text,re.M)
 if len(found)!=1:raise ValueError('missing or duplicate '+label)
 return found[0]
def scene_reference(raw):
 text=raw.decode('utf-8-sig');blocks=re.findall(r'^--- !u!196 &[^\r\n]+\r?\n(.*?)(?=^--- !u!|\Z)',text,re.M|re.S)
 if len(blocks)!=1 or not re.search(r'^NavMeshSettings:\s*$',blocks[0],re.M):raise ValueError('one NavMeshSettings block required')
 value=single(blocks[0],r'^\s+m_NavMeshData:\s*\{([^\r\n}]*)\}\s*$','NavMeshData')
 fields={}
 for token in value.split(','):
  pair=token.strip().split(':',1)
  if len(pair)!=2 or pair[0] in fields:raise ValueError('reference fields')
  fields[pair[0]]=pair[1].strip()
 if set(fields)!={'fileID','guid','type'}:raise ValueError('reference shape')
 return {'fileID':int(fields['fileID']),'guid':fields['guid'],'type':int(fields['type'])}
def derive(config_root,unity_root):
 root=pathlib.Path(config_root);unity_root=pathlib.Path(unity_root)
 ready=pinned(root/'source-map-resource-readiness/readiness.v1.json.gz',READINESS,True);inventory=pinned(root/'source-map-resource-readiness/unity-file-index.v1.json',INDEX)
 if ready['unityRevision']!=UNITY or inventory['sourceRevision']!=UNITY:raise ValueError('source revision')
 files={x['path']:x for x in inventory['files']}
 def verified(path,budget):
  if path not in files:raise ValueError('unindexed source file')
  parts=pathlib.PurePosixPath(path)
  if parts.is_absolute() or '..' in parts.parts or '\\' in path:raise ValueError('source path')
  p=unity_root.joinpath(*parts.parts)
  if not p.is_file():return None
  b=read(p,budget)
  if len(b)!=files[path]['bytes'] or blob(b)!=files[path]['gitBlob']:raise ValueError('source Git blob mismatch: '+path)
  return b
 rows=[]
 for old in ready['rows']:
  row={'key':old['key'],'clientMapId':old['clientMapId'],'resourceModelId':old['resourceModelId'],'clientLoadAddress':old['clientLoadAddress'],'status':'NoMaterializedNavigationSource','navigationMetaGuidVerified':False,'sceneMetaGuidVerified':False,'sceneToNavReferenceVerified':False,'physicalSceneBindingProven':False,'renderReady':False,'runtimeActivation':False}
  source=old.get('navigationSource')
  if source is not None:
   row.update(status='SourceMetaWitnessIncomplete',sourceScenePath=source['scene'],sourceNavigationPath=source['asset'],expectedNavigationGuid=source['guid'])
   meta=verified(source['asset']+'.meta',16384);scene_meta=verified(source['scene']+'.meta',16384)
   if meta is not None:
    text=meta.decode('utf8');guid=single(text,r'^guid:\s*([0-9a-f]+)\s*$','navigation guid');fileid=int(single(text,r'^\s*mainObjectFileID:\s*(\d+)\s*$','main object id'))
    if guid!=source['guid']:raise ValueError('exported navigation GUID mismatch')
    row.update(navigationMetaGuidVerified=True,navigationMetaSha256=sha(meta),navigationMetaGitBlob=blob(meta),navigationMainObjectFileId=fileid)
   if scene_meta is not None:
    guid=single(scene_meta.decode('utf8'),r'^guid:\s*([0-9a-f]+)\s*$','scene guid');row.update(sceneMetaGuidVerified=True,sourceSceneGuid=guid,sceneMetaSha256=sha(scene_meta),sceneMetaGitBlob=blob(scene_meta))
   if row['navigationMetaGuidVerified'] and row['sceneMetaGuidVerified']:row['status']='ExactSourceMetaGUIDsVerified_SceneReferencePending'
   scene=verified(source['scene'],64*1024*1024)
   if scene is not None:
    if sha(scene)!=old['expectedSourceSceneSha256']:raise ValueError('scene SHA256 mismatch')
    reference=scene_reference(scene)
    if not row['navigationMetaGuidVerified'] or reference!={'guid':source['guid'],'fileID':row['navigationMainObjectFileId'],'type':2}:raise ValueError('scene navigation reference mismatch')
    row.update(sceneToNavReferenceVerified=True,sceneReference=reference,sourceSceneSha256=sha(scene),status='ExactSceneNavMeshSettingsReferenceVerified')
  rows.append(row)
 return {'version':1,'kind':'NEW-source-map-guid-linkage-v1','unityRevision':UNITY,'readinessSha256':READINESS,'sourceIndexSha256':INDEX,'rows':rows,'summary':{'clientMaps':len(rows),'navigationMetaGuidVerified':sum(x['navigationMetaGuidVerified'] for x in rows),'sceneMetaGuidVerified':sum(x['sceneMetaGuidVerified'] for x in rows),'sceneToNavReferenceVerified':sum(x['sceneToNavReferenceVerified'] for x in rows),'renderReady':0,'newGsClientAssociations':0},'runtimeActivation':False}
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--config-root',required=True);p.add_argument('--unity-root',required=True);p.add_argument('--output',required=True);a=p.parse_args();d=derive(a.config_root,a.unity_root);b=(json.dumps(d,sort_keys=True,separators=(',',':'))+'\n').encode();z=gzip.compress(b,mtime=0);z=z[:9]+bytes([255])+z[10:]
 with open(a.output,'xb') as f:f.write(z)
 print(json.dumps(d['summary']))
if __name__=='__main__':main()
