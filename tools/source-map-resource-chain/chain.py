#!/usr/bin/env python3
"""Original database identity authoring/query only; never grants map admission."""
import argparse,gzip,hashlib,importlib.util,json,pathlib,posixpath,re,sys
UNITY='10997606fbcb870f23762487239e6a5fa9f7db72'
WORLD='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7'
DECODER='55d4d00c5d26bab549cc598d2a311576e3bec233'
CATALOG='46b8ac15b46fdc883ec942fa99ed57ed8f8cbc5650a0362af127f149a948b69a'
PINS={'Data/ResourceModel.cs':'81ee5372f734c91b4829211c9b202eba88f9c822','Data/MapInfo.cs':'be88d3d8633bfab0253d4fe7ac286fc9d658f87b','Data/SceneInfo.cs':'a8591d03094545f289b90efbd6becc2e7f41addd','Data/DBMgr.cs':'e8de88bc0e9432e03b8c425c5f8c4f4f3fe02847','Core/GameTime.cs':'bcd505767b225961ea42928eace2cdd0a2ded9cf'}
def sha(b):return hashlib.sha256(b).hexdigest()
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def read(path,limit):
 with open(path,'rb') as f:b=f.read(limit+1)
 if len(b)>limit:raise ValueError('input budget')
 return b
def canonical(data):return json.dumps(data,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False).encode()
def packed(data):
 b=gzip.compress(canonical(data),mtime=0);return b[:9]+bytes([255])+b[10:]
def derive(decoder,source,world):
 import tempfile
 db=read(world,4*1024*1024)
 if len(db)!=3607550 or sha(db)!=WORLD:raise ValueError('worlddb pin')
 code=read(decoder,128*1024)
 if blob(code)!=DECODER:raise ValueError('decoder pin')
 with tempfile.TemporaryDirectory(prefix='map-resource-schema-') as td:
  root=pathlib.Path(td)
  for p,pin in PINS.items():
   rel='Assets/Scripts/Assembly-CSharp/'+p;b=read(pathlib.Path(source)/rel,128*1024)
   if blob(b)!=pin:raise ValueError('schema pin: '+p)
   target=root/rel;target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(b)
  target=root/'decoder.py';target.write_bytes(code)
  spec=importlib.util.spec_from_file_location('pinned_resource_decoder',target);m=importlib.util.module_from_spec(spec);sys.modules[spec.name]=m;spec.loader.exec_module(m)
  schemas=m.Schemas(root);tables={};evidence=[]
  for block in m.indexed_blocks(db):
   name=block['name']
   if name not in ['map_info','scene_info','auto_resource_model']:continue
   rows,receipt=m.decode_table(block['data'],schemas.tables[name],schemas,name)
   tables[name]=rows;evidence.append({'table':name,'offset':block['offset'],'storedBytes':len(block['data']),'storedSha256':sha(block['data']),**receipt})
 if {k:len(v) for k,v in tables.items()}!={'map_info':189,'scene_info':189,'auto_resource_model':1679}:raise ValueError('table membership/count')
 resources={x['Id']:x for x in tables['auto_resource_model']};scenes={x['sceneId']:x for x in tables['scene_info']};maps=[]
 for row in sorted(tables['map_info'],key=lambda x:x['Id']):
  resource=resources[row['sceneId']];scene=scenes[row['sceneId']];path=resource['strFile']
  if not isinstance(path,str) or '\\' in path:raise ValueError('unsupported resource path semantics')
  address=posixpath.splitext(posixpath.basename(path))[0];hint=posixpath.basename(scene['strSceneFile'])
  maps.append({'key':UNITY+':'+str(row['Id']),'mapId':row['Id'],'sceneId':row['sceneId'],'resourceModelId':resource['Id'],'sourceResourceFile':path,'clientLoadAddress':address,'sceneInfoFile':scene['strSceneFile'],'sceneInfoBasenameMatches':hint==address,'originalMap':row,'originalScene':scene,'gsMapKey':None,'nativeProjection':None,'physicalAssetVerified':False,'navigationVerified':False,'runtimeActivation':False})
 return {'version':1,'kind':'NEW-original-client-map-resource-chain-v1','unityRepository':'balbalbal-tech/jianxia2','unityRevision':UNITY,'worlddbSha256':WORLD,'schemaGitBlobs':PINS,'tableEvidence':evidence,'resources':sorted(resources.values(),key=lambda x:x['Id']),'maps':maps,'newGsClientAssociations':0,'physicalAssetVerified':False,'runtimeActivation':False}
def unique(pairs):
 d={}
 for k,v in pairs:
  if k in d:raise ValueError('duplicate field')
  d[k]=v
 return d
def consume(path):
 data=read(path,2*1024*1024)
 if sha(data)!=CATALOG:raise ValueError('catalog pin')
 import io
 with gzip.GzipFile(fileobj=io.BytesIO(data)) as f:raw=f.read(8*1024*1024+1)
 if len(raw)>8*1024*1024:raise ValueError('expanded budget')
 result=json.loads(raw,object_pairs_hook=unique,parse_constant=lambda x:(_ for _ in ()).throw(ValueError('nonfinite')))
 if result['kind']!='NEW-original-client-map-resource-chain-v1' or result['runtimeActivation'] is not False:raise ValueError('scope')
 return result
def query(path,namespace,key):
 d=consume(path)
 if not re.fullmatch(UNITY+r':(?:0|[1-9][0-9]*)',key):raise ValueError('full canonical source key required')
 number=int(key.split(':')[1])
 if namespace=='client-map':
  row=next((x for x in d['maps'] if x['mapId']==number),None)
  if row is None:raise ValueError('unknown map')
  resource=next(x for x in d['resources'] if x['Id']==row['resourceModelId'])
  return {'map':row,'originalResourceModel':resource,'runtimeActivation':False}
 row=next((x for x in d['resources'] if x['Id']==number),None)
 if row is None:raise ValueError('unknown resource')
 return {'key':key,'originalResourceModel':row,'clientMapIds':[x['mapId'] for x in d['maps'] if x['resourceModelId']==number],'runtimeActivation':False}
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('command',choices=['export','verify','query']);p.add_argument('--decoder');p.add_argument('--source-root');p.add_argument('--worlddb');p.add_argument('--catalog',required=True);p.add_argument('--namespace',choices=['client-map','resource'],default='client-map');p.add_argument('--key');a=p.parse_args()
 if a.command=='query':print(json.dumps(query(a.catalog,a.namespace,a.key or ''),ensure_ascii=False,indent=2));return
 if not all([a.decoder,a.source_root,a.worlddb]):p.error('source locators required')
 result=derive(a.decoder,a.source_root,a.worlddb);data=packed(result)
 if a.command=='export':
  with open(a.catalog,'xb') as f:f.write(data)
  print(sha(data));return
 if consume(a.catalog)!=result or read(a.catalog,2*1024*1024)!=data:raise ValueError('source derivation differs')
 print(json.dumps({'status':'PASS','resources':1679,'maps':189,'sourceReDerived':True,'newGsClientAssociations':0,'runtimeActivation':False}))
if __name__=='__main__':main()
