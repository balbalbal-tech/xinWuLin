"""Bounded, strict offline evidence validation. Does not authorize runtime use."""
from pathlib import Path
import hashlib,json,math,re
DECODER_SHA='e1b5e2d60ec96977abb032cb53bd9e3e2a8aace813fdde0d7418129f97d4faf5'
WORLDDB_SHA='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7'
SCHEMAS={'Data/CharPrototype.cs':'210fa93af4b135b2e888051d851a97ad55a9332615ae8e42e5a71b14697c98e3','Data/ResourceModel.cs':'14d16c2ee129bceaf41d3cb4e833849a632dbe3046f37a8eed066a5fe6c08682','Data/DBMgr.cs':'ddd2c36e2ad4dc41995f0cbb1ee18ef1e9f2850fbb365deb9674e536b5a2d4ee','Core/GameTime.cs':'c592772461989d497c7cac5a9a3d6782814490880b94cdc9c14d66a20b8834dc'}
def fail(code):raise ValueError(code)
def require(ok,code):
 if not ok:fail(code)
def digest(value,n=64):require(type(value)is str and re.fullmatch('[0-9a-f]{'+str(n)+'}',value) is not None,'hex')
def integer(x,maximum=10000000):require(type(x)is int and 0<=x<=maximum,'integer')
def string(x):require(type(x)is str and 0<len(x)<=2048 and all(ord(c)>=32 for c in x),'string')
def obj(x,fields):require(type(x)is dict and set(x)==set(fields.split()),'schema_fields')
def array(x,maxlen=32):require(type(x)is list and len(x)<=maxlen,'array')
def unique_pairs(pairs):
 d={}
 for k,v in pairs:
  require(k not in d,'duplicate_key');d[k]=v
 return d
def read_bounded(path,limit):
 p=Path(path);require(not any(x.is_symlink() for x in [p,*p.parents]),'symlink')
 with p.open('rb') as f:b=f.read(limit+1)
 require(len(b)<=limit,'byte_budget');return b
def canonical(path):
 require(type(path)is str and len(path)<=240 and re.fullmatch(r'[A-Za-z0-9_./-]+',path) is not None,'path')
 require(not path.startswith('/') and all(p not in ('','.','..') for p in path.split('/')),'path')
 return path
def load_evidence(path,expected):
 digest(expected);b=read_bounded(path,65536);require(hashlib.sha256(b).hexdigest()==expected,'evidence_pin')
 e=json.loads(b,object_pairs_hook=unique_pairs,parse_constant=lambda x:fail('nonfinite'))
 obj(e,'assignment source sourceKind sourceHp sourceLevel prototypeChoice alternativePrototypes prototypeDifferences prototypeRowHashes modelRowHash worlddbSha256 tables manifestRow verifiedFiles transportGranted nativeEntitiesAllocated gameRun deployed readerPins decoderSha256 pins descriptor')
 string(e['assignment']);integer(e['sourceKind']);require(e['sourceHp'] is None and e['sourceLevel'] is None,'unknown_source')
 for k in ['transportGranted','nativeEntitiesAllocated','gameRun','deployed']:require(e[k] is False,'capability')
 require(e['decoderSha256']==DECODER_SHA and e['worlddbSha256']==WORLDDB_SHA,'trusted_input_pin')
 s=e['source'];obj(s,'sourceGsMapId sourceTemplateKey sourceTemplateLookupHash sourceRevisionSha1 templateTableSha256 templateRowSha256 templatePhysicalLine rawRowIncludingNewlineSha256 npcResType')
 for k in ['sourceGsMapId','sourceTemplateLookupHash','templatePhysicalLine']:integer(s[k],4294967295)
 for k in ['sourceTemplateKey','npcResType']:string(s[k])
 digest(s['sourceRevisionSha1'],40)
 for k in ['templateTableSha256','templateRowSha256','rawRowIncludingNewlineSha256']:digest(s[k])
 integer(e['prototypeChoice']);array(e['alternativePrototypes']);require(len(e['alternativePrototypes'])==len(set(e['alternativePrototypes'])),'duplicate_prototype')
 for p in e['alternativePrototypes']:integer(p)
 require(e['prototypeChoice'] not in e['alternativePrototypes'] and e['prototypeDifferences']==['charTypeId'],'prototype_set')
 h=e['prototypeRowHashes'];require(type(h)is dict and set(h)=={str(x) for x in [e['prototypeChoice'],*e['alternativePrototypes']]},'prototype_hash_set')
 for v in h.values():digest(v)
 digest(e['modelRowHash']);obj(e['tables'],'char_prototype auto_resource_model')
 for v in e['tables'].values():
  obj(v,'validation storedSha256');digest(v['storedSha256']);q=v['validation'];obj(q,'compression decodedBytes decodedSha256 declaredRows decodedRows duplicateKeys unreadBytes');require(q['compression']=='deflate','compression');digest(q['decodedSha256'])
  for k in ['decodedBytes','declaredRows','decodedRows','duplicateKeys','unreadBytes']:integer(q[k],2097152)
  require(q['duplicateKeys']==q['unreadBytes']==0 and q['decodedRows']==q['declaredRows'],'table_completion')
 obj(e['readerPins'],' '.join(SCHEMAS))
 for k,v in e['readerPins'].items():obj(v,'gitBlob sha256');digest(v['gitBlob'],40);require(v['sha256']==SCHEMAS[k],'schema_pin')
 p=e['pins'];obj(p,'sourceRepository sourceRevisionSha1 templateTablePath templateTableSha256 templateTableGitBlob clientRepository clientRevisionSha1 clientWorlddbSha256 assetRepository assetRevisionSha1 assetManifestGitBlob')
 for k in ['sourceRepository','templateTablePath','clientRepository','assetRepository']:string(p[k])
 for k in ['sourceRevisionSha1','templateTableGitBlob','clientRevisionSha1','assetRevisionSha1','assetManifestGitBlob']:digest(p[k],40)
 digest(p['templateTableSha256']);require(p['clientWorlddbSha256']==WORLDDB_SHA,'worlddb_pin');require(p['sourceRevisionSha1']==e['source']['sourceRevisionSha1'] and p['templateTableSha256']==e['source']['templateTableSha256'],'source_pin_consistency')
 d=e['descriptor'];obj(d,'descriptorId mobileMapId prototypeId modelId clientName prototypeRowSha256 modelRowSha256 resourceName modelScale scene sceneGitBlob bufferPath bufferGitBlob bufferByteLength texturePath textureGitBlob originalResources animations presentationKind')
 for k in ['descriptorId','clientName']:string(d[k])
 for k in ['mobileMapId','prototypeId','modelId','bufferByteLength']:integer(d[k],2097152)
 require(type(d['modelScale'])in (int,float) and math.isfinite(d['modelScale']) and 0<d['modelScale']<=100,'scale')
 resource=d['resourceName'];require(type(resource)is str and re.fullmatch(r'npc_[0-9]+',resource) is not None,'resource')
 require(d['animations']==['idle'] and d['presentationKind']=='FixedIdleOnly','presentation')
 require(d['prototypeId']==e['prototypeChoice'] and d['prototypeRowSha256']==h[str(e['prototypeChoice'])] and d['modelRowSha256']==e['modelRowHash'],'descriptor_rows')
 for k in ['sceneGitBlob','bufferGitBlob','textureGitBlob']:digest(d[k],40)
 require(d['scene']=='res://assets/characters/'+resource+'.gltf' and d['bufferPath']=='res://assets/characters/'+resource+'.bin','converted_paths')
 require(type(d['texturePath'])is str and re.fullmatch(r'res://assets/characters/textures/[0-9a-f]{16}\.png',d['texturePath']) is not None,'texture_path')
 array(d['originalResources'],5);require(len(d['originalResources'])==5,'original_count');refs={}
 patterns={'prefab':r'Assets/AssetUse/NPC/'+resource+r'\.prefab','material':r'Assets/Material/'+resource+r'\.mat','mesh':r'Assets/Mesh/'+resource+r'(?:_[0-9]+)?\.asset','texture':r'Assets/Texture2D/'+resource+r'\.png','animation:idle':r'Assets/Resources/[A-Za-z0-9_]+\.anim'}
 for x in d['originalResources']:
  obj(x,'role path gitBlob');require(x['role'] in patterns and x['role'] not in refs,'resource_role');canonical(x['path']);require(re.fullmatch(patterns[x['role']],x['path'])is not None,'role_path');digest(x['gitBlob'],40);refs[x['role']]=x
 require(set(refs)==set(patterns),'resource_roles')
 expected={x['path'] for x in refs.values()}|{refs[k]['path']+'.meta' for k in ['material','mesh','texture','animation:idle']}|{d[k].replace('res://','client/') for k in ['scene','bufferPath','texturePath']}
 array(e['verifiedFiles'],12);require(len(e['verifiedFiles'])==12,'file_count');files={};total=0
 for f in e['verifiedFiles']:
  obj(f,'path byteCount sha256 gitBlob');canonical(f['path']);require(f['path'] not in files,'duplicate_file');integer(f['byteCount'],2097152);require(f['byteCount']>0,'empty_file');digest(f['sha256']);digest(f['gitBlob'],40);total+=f['byteCount'];files[f['path']]=f
 require(set(files)==expected and total<=8388608,'file_set_budget')
 for x in refs.values():require(files[x['path']]['gitBlob']==x['gitBlob'],'original_blob')
 for pathkey,blobkey in [('scene','sceneGitBlob'),('bufferPath','bufferGitBlob'),('texturePath','textureGitBlob')]:require(files[d[pathkey].replace('res://','client/')]['gitBlob']==d[blobkey],'converted_blob')
 require(files[d['bufferPath'].replace('res://','client/')]['byteCount']==d['bufferByteLength'],'buffer_size')
 m=e['manifestRow'];obj(m,'id scene vertices triangles skin_count animations warnings source_files buffer_bytes coordinates kind');require(m['id']==resource and m['scene']==d['scene'] and m['buffer_bytes']==d['bufferByteLength'] and m['skin_count']==1 and m['warnings']==[] and m['kind']=='skinned_prefab','manifest');string(m['coordinates'])
 for k in ['vertices','triangles','skin_count','buffer_bytes']:integer(m[k],2097152)
 array(m['source_files'],5);require(len(m['source_files'])==5 and set(m['source_files'])=={x['path'] for x in refs.values()},'manifest_sources')
 obj(m['animations'],'idle');a=m['animations']['idle'];obj(a,'source duration tracks unmatched_paths loop');require(a['source']==refs['animation:idle']['path'] and a['unmatched_paths']==[] and a['loop'] is True,'idle');integer(a['tracks'],10000);require(a['tracks']>0 and type(a['duration'])in (int,float) and math.isfinite(a['duration']) and 0<a['duration']<=3600,'duration')
 return e
