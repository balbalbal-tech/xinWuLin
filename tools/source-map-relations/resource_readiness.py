#!/usr/bin/env python3
"""Offline byte-witness readiness. Does not prove addressables, render closure or admission."""
import argparse,gzip,hashlib,io,json,pathlib,posixpath
UNITY='10997606fbcb870f23762487239e6a5fa9f7db72'
CHAIN='46b8ac15b46fdc883ec942fa99ed57ed8f8cbc5650a0362af127f149a948b69a'
UNITY_INDEX='efddd498ccfca7a8f798b2620a76dc8fd7f4cee34a1182b0d54b4e81d78db289'
GS_MAPS='cfe12c12aaf22273f53cfca03dc042b0bfaa38b4f0d9ad18364e5cef4e2c94da'
MANIFESTS={'catalog.json':'01a2eb7ae2b64e2449ae95d0d4a1b40f81b337c1c17c0cfcedec31d87cce47dd','native-navigation-manifest.json':'852a0dc161197681eef2165ff987ac496343569192549afde2c9c58e52829969','source-ground-manifest.json':'2f9189447368ce005876da7e233603cab2b2689b8e74542d252ba8736385f75e','source-rendering-manifest.json':'4afc3079d7f216189cb9660a59a1ff550ac1dfbacb18b4ac8aa56bd3b8b62385'}
def sha(b):return hashlib.sha256(b).hexdigest()
def unique(pairs):
 d={}
 for k,v in pairs:
  if k in d:raise ValueError('duplicate key')
  d[k]=v
 return d
def parsed(b):return json.loads(b,object_pairs_hook=unique,parse_constant=lambda _:(_ for _ in ()).throw(ValueError('nonfinite')))
def read(p,limit):
 with open(p,'rb') as f:b=f.read(limit+1)
 if len(b)>limit:raise ValueError('input budget')
 return b
def inflate(b,limit):
 with gzip.GzipFile(fileobj=io.BytesIO(b)) as f:raw=f.read(limit+1)
 if len(raw)>limit:raise ValueError('expanded budget')
 return raw
def pinned(p,pin,zipped=False):
 b=read(p,2*1024*1024)
 if sha(b)!=pin:raise ValueError('source pin: '+str(p))
 return parsed(inflate(b,16*1024*1024) if zipped else b)
def location(root,relative):
 p=pathlib.PurePosixPath(relative)
 if p.is_absolute() or '..' in p.parts or '\\' in relative or not relative:raise ValueError('noncanonical witness path')
 return pathlib.Path(root).joinpath(*p.parts)
def witness(root,path,pin,limit=64*1024*1024):
 p=location(root,path)
 if not p.is_file():return {'path':path,'expectedSha256':pin,'status':'NotProvidedInWitnessRoot','bytesVerified':False}
 b=read(p,limit)
 if sha(b)!=pin:raise ValueError('witness sha mismatch: '+path)
 return {'path':path,'expectedSha256':pin,'status':'ExactBytesVerified','bytesVerified':True,'bytes':len(b)}
def derive(config_root,client_root,unity_root):
 config_root=pathlib.Path(config_root);client_root=pathlib.Path(client_root)
 chain=pinned(config_root/'source-map-resource-chain/catalog.v1.json.gz',CHAIN,True)
 inventory=pinned(config_root/'source-map-resource-readiness/unity-file-index.v1.json',UNITY_INDEX)
 if inventory['sourceRevision']!=UNITY:raise ValueError('source inventory revision')
 source_files={x['path']:x for x in inventory['files']}
 if len(source_files)!=len(inventory['files']):raise ValueError('duplicate inventory path')
 gs=pinned(config_root/'source-map-authoring/maps.v1.json.gz',GS_MAPS,True)
 manifests={n:pinned(client_root/'assets/maps'/n,p) for n,p in MANIFESTS.items()}
 if any(x['sourceCommit']!=UNITY for x in manifests.values()):raise ValueError('source commit mismatch')
 def keyed(rows,key):
  d={}
  for row in rows:
   if row[key] in d:raise ValueError('duplicate manifest identity')
   d[row[key]]=row
  return d
 catalog=keyed(manifests['catalog.json']['maps'],'name');nav=keyed(manifests['native-navigation-manifest.json']['maps'],'map');ground=keyed(manifests['source-ground-manifest.json']['maps'],'map');render=keyed(manifests['source-rendering-manifest.json']['maps'],'map')
 profiles={x['clientBinding']['clientMapId']:x['clientBinding']['configuration'] for x in gs['maps'] if x['clientBinding'] is not None}
 rows=[]
 for source in chain['maps']:
  key=source['clientLoadAddress'];entry=catalog.get(key)
  row={'key':source['key'],'clientMapId':source['mapId'],'resourceModelId':source['resourceModelId'],'clientLoadAddress':key,'identityStatus':'NoDeclaredConversionKeyInPinnedManifest' if entry is None else 'DeclaredLoadKeyMatchOnly_NotPhysicalBinding','manifestStatus':None if entry is None else entry['status'],'witnesses':{},'physicalSceneBindingProven':False,'textureMaterialClosureVerified':False,'renderReady':False,'nativeProjection':None,'runtimeActivation':False}
  if entry is not None and entry['status']=='converted':
   if key not in nav or key not in ground or key not in render:raise ValueError('conversion manifest incomplete')
   if not entry['path'].startswith('res://'):raise ValueError('catalog locator')
   w=row['witnesses'];w['godotMap']=witness(client_root,entry['path'][6:],entry['sha256'])
   # Navigation locations are the explicit current converted-layout convention, not source identity inference.
   path='assets/maps/'+key+'/navigation.json.gz';w['navigation']=witness(client_root,path,nav[key]['sha256'],2*1024*1024)
   for label,table in [('ground',ground),('rendering',render)]:
    w[label]=witness(client_root,'assets/maps/'+key+'/'+label+'.json.gz',table[key]['sha256'])
   if ground[key]['sourceSceneSha256']!=render[key]['sourceSceneSha256']:raise ValueError('source scene manifest disagreement')
   row['expectedSourceSceneSha256']=ground[key]['sourceSceneSha256']
   if w['navigation']['bytesVerified']:
    raw=inflate(read(location(client_root,path),2*1024*1024),32*1024*1024)
    if sha(raw)!=nav[key]['decodedSha256']:raise ValueError('navigation decoded pin')
    n=parsed(raw)['navigation'];original=n['source']
    if original['commit']!=UNITY:raise ValueError('navigation source revision')
    row['navigationSource']=original
    row['sourceRepositoryEntries']={label:source_files.get(original[field]) for label,field in [('scene','scene'),('navigation','asset')]}
    if any(x is None for x in row['sourceRepositoryEntries'].values()):raise ValueError('source file absent from pinned original trees')
    w['originalNavigation']=witness(unity_root,original['asset'],original['sha256'],8*1024*1024)
    w['originalScene']=witness(unity_root,original['scene'],ground[key]['sourceSceneSha256'])
    profile=profiles.get(source['mapId'])
    if profile is not None:
     if (profile['client']['mapId']!=source['mapId'] or profile['client']['scene']!=original['scene'] or profile['client']['sceneSha256']!=ground[key]['sourceSceneSha256'] or profile['navigation']['exportSha256']!=nav[key]['sha256'] or profile['navigation']['nativeAsset']!=original['asset'] or profile['navigation']['nativeSha256']!=original['sha256'] or profile['navigation']['nativeGuid']!=original['guid']):raise ValueError('reviewed profile witness disagreement')
     row['identityStatus']='ExistingReviewedNEWProfileSourceWitnessesMatched_NotOriginalForeignKey'
   # Even verified map/geometry payloads are not renderer-ready without their dependency closure.
  rows.append(row)
 def count(label):return sum(x['witnesses'].get(label,{}).get('bytesVerified',False) for x in rows)
 return {'version':1,'kind':'NEW-source-map-resource-readiness-v1','unityRevision':UNITY,'resourceChainSha256':CHAIN,'sourceRepositoryIndexSha256':UNITY_INDEX,'manifestPins':MANIFESTS,'rows':rows,'summary':{'clientMaps':len(rows),'conversionKeyMatches':sum(x['manifestStatus'] is not None for x in rows),'convertedManifestMatches':sum(x['manifestStatus']=='converted' for x in rows),'navigationByteWitnesses':count('navigation'),'originalNavigationByteWitnesses':count('originalNavigation'),'godotMapByteWitnesses':count('godotMap'),'renderingByteWitnesses':count('rendering'),'groundByteWitnesses':count('ground'),'originalSceneByteWitnesses':count('originalScene'),'existingReviewedProfileMatches':sum(x['identityStatus'].startswith('ExistingReviewed') for x in rows),'renderReady':0,'newGsClientAssociations':0},'runtimeActivation':False}
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--config-root',required=True);p.add_argument('--client-root',required=True);p.add_argument('--unity-root',required=True);p.add_argument('--output',required=True);a=p.parse_args();d=derive(a.config_root,a.client_root,a.unity_root)
 b=(json.dumps(d,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False)+'\n').encode();z=gzip.compress(b,mtime=0);z=z[:9]+bytes([255])+z[10:]
 with open(a.output,'xb') as f:f.write(z)
 print(json.dumps(d['summary']))
if __name__=='__main__':main()
