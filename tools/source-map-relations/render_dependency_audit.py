#!/usr/bin/env python3
"""Offline source renderer dependency witnesses; never import/execute a Unity asset."""
import argparse,base64,collections,gzip,hashlib,io,json,pathlib,re
UNITY='10997606fbcb870f23762487239e6a5fa9f7db72'
BUILTINS={'0000000deadbeef15deadf00d0000000','0000000000000000e000000000000000','0000000000000000f000000000000000','00000000000000000000000000000000'}
def sha(b):return hashlib.sha256(b).hexdigest()
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def read(p,limit):
 with open(p,'rb') as f:b=f.read(limit+1)
 if len(b)>limit:raise ValueError('byte budget')
 return b
def source_path(root,name):
 p=pathlib.PurePosixPath(name)
 if p.is_absolute() or '..' in p.parts or '\\' in name:raise ValueError('relative source path')
 return pathlib.Path(root).joinpath(*p.parts)
def expand(raw):
 with gzip.GzipFile(fileobj=io.BytesIO(raw)) as f:b=f.read(64*1024**2+1)
 if len(b)>64*1024**2:raise ValueError('expanded budget')
 return b
def derive(unity_root,client_root,index_path,conversion_path,render_manifest_path,scene_index_path):
 indexraw=read(index_path,256*1024)
 if sha(indexraw)!='aa83ccf2d22e1bb91292aa6c90dc84dfe7bc3f888d638d6a0dd2b1b408ddae0f':raise ValueError('witness index pin')
 index=json.loads(indexraw);convraw=read(conversion_path,8*1024**2)
 if blob(convraw)!='6636adc21aa232ca0891e8c92fa47c63b04812ff':raise ValueError('conversion manifest identity')
 conv=json.loads(convraw);manifestraw=read(render_manifest_path,256*1024)
 if sha(manifestraw)!='4afc3079d7f216189cb9660a59a1ff550ac1dfbacb18b4ac8aa56bd3b8b62385':raise ValueError('render manifest identity')
 manifest=json.loads(manifestraw);sceneidxraw=read(scene_index_path,2*1024**2)
 if sha(sceneidxraw)!='efddd498ccfca7a8f798b2620a76dc8fd7f4cee34a1182b0d54b4e81d78db289':raise ValueError('scene index pin')
 sceneidx=json.loads(sceneidxraw);sceneidx={x['path']:x for x in sceneidx['files']}
 if index['unityRevision']!=UNITY or conv['sourceCommit']!=UNITY or manifest['sourceCommit']!=UNITY:raise ValueError('source revision')
 witnesses={};metas={}
 for row in index['files']:
  key=(row['repository'],row['path'])
  if key in witnesses:raise ValueError('duplicate witness')
  p=source_path(unity_root if row['repository']=='jianxia2' else client_root,row['path']);b=read(p,2*1024**2)
  if len(b)!=row['bytes'] or sha(b)!=row['sha256'] or blob(b)!=row['gitBlob']:raise ValueError('witness identity '+row['path'])
  witnesses[key]=(row,b)
  if row['repository']=='jianxia2' and row['path'].endswith('.meta'):
   matches=re.findall(rb'^guid: ([0-9a-f]{32})\s*$',b,re.M)
   if len(matches)!=1:raise ValueError('meta GUID cardinality')
   guid=matches[0].decode()
   if guid in metas:raise ValueError('ambiguous GUID')
   metas[guid]=row['path'][:-5]
 rows=[]
 for mid,name in [(25,'10025_quanzhou'),(8,'10008_quanzhoufuxi')]:
  path='Assets/AssetUse/Scene/'+name+'.unity';s=read(source_path(unity_root,path),64*1024**2);entry=sceneidx[path]
  if len(s)!=entry['bytes'] or blob(s)!=entry['gitBlob']:raise ValueError('scene Git identity')
  expected=next(x for x in manifest['maps'] if x['map']==name);raw=read(source_path(client_root,'client/assets/maps/'+name+'/rendering.json.gz'),4*1024**2);decoded=expand(raw)
  if len(raw)!=expected['bytes'] or sha(raw)!=expected['sha256'] or len(decoded)!=expected['decodedBytes'] or sha(decoded)!=expected['decodedSha256'] or sha(s)!=expected['sourceSceneSha256']:raise ValueError('render byte identity')
  render=json.loads(decoded)
  if render['sourceCommit']!=UNITY or render['sourceSceneSha256']!=sha(s):raise ValueError('render source scope')
  docs={};counts=collections.Counter();enabled=0
  for m in re.finditer(r'^--- !u!(\d+) &(-?\d+)(?: stripped)?\r?\n(.*?)(?=^--- !u!|\Z)',s.decode('utf8'),re.M|re.S):
   typ,fid=int(m[1]),int(m[2]);body=m[3]
   if fid in docs:raise ValueError('duplicate scene fileID')
   docs[fid]=(typ,body);counts[typ]+=1
   if typ==23 and re.search(r'^  m_Enabled: 1$',body,re.M):enabled+=1
  direct=set();drawcounts=collections.Counter()
  for draw in render['draws']:
   typ,body=docs[draw['id']];drawcounts[draw['kind']]+=1
   if draw['material'] not in render['materials']:raise ValueError('missing exported material')
   if draw['mesh'] not in render['meshes']:raise ValueError('missing exported mesh')
   if draw['kind']=='sprite':
    refs=re.findall(r'^  m_Sprite: \{fileID: \d+, guid: ([0-9a-f]{32}), type: \d+\}',body,re.M)
    if typ!=212 or refs!=[draw['mesh']]:raise ValueError('scene sprite reference mismatch')
    materials=re.search(r'^  m_Materials:\n((?:  - .*\n)+)',body,re.M)
    if materials is None or re.findall(r'guid: ([0-9a-f]{32})',materials[1])!=[draw['material']]:raise ValueError('scene sprite material reference mismatch')
    direct.add(refs[0])
   elif draw['kind']=='tilemap':
    if typ!=1839735485:raise ValueError('scene tilemap fileID mismatch')
   elif draw['kind']=='mesh':
    if typ!=23:raise ValueError('scene mesh renderer fileID mismatch')
   else:raise ValueError('unknown renderer kind')
  textures={x['texture'] for x in render['meshes'].values()};declarations={};samples=[]
  for guid in sorted(textures):
   if guid not in conv['textures']:raise ValueError('texture GUID absent from importer index')
   declarations[guid]=conv['textures'][guid]
  for guid in sorted(direct):
   if guid not in metas:continue
   sprite=metas[guid];asset=witnesses.get(('jianxia2',sprite))
   if asset is None:continue
   refs=set(re.findall(rb'texture: \{fileID: \d+, guid: ([0-9a-f]{32}), type: \d+\}',asset[1]));tex=render['meshes'][guid]['texture']
   if refs!={tex.encode()}:raise ValueError('source sprite texture mismatch')
   declared=declarations[tex];original=witnesses.get(('jianxia2',declared['source']));converted=witnesses.get(('xinWuLin','client/'+declared['path'][6:]))
   if metas.get(tex)!=declared['source'] or original is None or converted is None:continue
   if original[1]!=converted[1] or sha(original[1])!=declared['sha256'] or len(original[1])!=declared['bytes']:raise ValueError('texture identity mismatch')
   samples.append({'spriteGuid':guid,'spritePath':sprite,'spriteGitBlob':asset[0]['gitBlob'],'spriteSha256':asset[0]['sha256'],'textureGuid':tex,'textureSourcePath':declared['source'],'textureSha256':declared['sha256'],'textureGitBlob':original[0]['gitBlob'],'convertedPath':converted[0]['path'],'originalAndGodotPngBytesIdentical':True,'sceneReferenceVerified':True})
  rows.append({'clientMapId':mid,'sourceScenePath':path,'sourceSceneSha256':sha(s),'sourceSceneGitBlob':entry['gitBlob'],'renderingSha256':sha(raw),'sourceMeshRendererComponents':counts[23],'enabledSourceMeshRenderers':enabled,'sourceSpriteRendererComponents':counts[212],'drawCounts':dict(drawcounts),'allEmittedSpriteDrawSourceReferencesVerified':True,'allEmittedTilemapSourceFileIdsVerified':True,'uniqueDirectDrawSprites':len(direct),'uniqueExportedTextureGuids':len(textures),'textureDeclarations':declarations,'verifiedDirectSpriteTextureChains':samples,'exportedMaterialGuids':sorted(render['materials']),'exportedMaterialsAllUnityBuiltins':all(g in BUILTINS for g in render['materials']),'closureStatus':'PartialExactByteWitnesses_ExportDeclarationsNotFullRawClosure','unverifiedDirectSpriteMetaCount':len(direct)-sum(g in metas for g in direct),'exportTextureGuidsWithoutVerifiedDirectSceneChain':len(textures)-len({x['textureGuid'] for x in samples}),'textureMaterialClosureVerified':False,'physicalSceneBindingProven':False,'renderReady':False,'runtimeActivation':False})
 return {'version':1,'kind':'NEW-source-render-dependency-witnesses-v1','unityRevision':UNITY,'conversionManifestGitBlob':blob(convraw),'witnessIndexSha256':sha(read(index_path,256*1024)),'rows':rows,'summary':{'auditedMaps':2,'verifiedDirectSpriteTextureChains':sum(len(x['verifiedDirectSpriteTextureChains']) for x in rows),'fullRawDependencyClosures':0,'renderReady':0,'newGsAssociations':0},'runtimeActivation':False}
def main():
 p=argparse.ArgumentParser(description=__doc__)
 for name in ['unity-root','client-root','witness-index','conversion-manifest','render-manifest','scene-index','output']:p.add_argument('--'+name,required=True)
 a=p.parse_args();d=derive(a.unity_root,a.client_root,a.witness_index,a.conversion_manifest,a.render_manifest,a.scene_index);raw=(json.dumps(d,sort_keys=True,separators=(',',':'))+'\n').encode();z=gzip.compress(raw,mtime=0);z=z[:9]+b'\xff'+z[10:]
 with open(a.output,'xb') as f:f.write(z)
 print(json.dumps(d['summary']))
if __name__=='__main__':main()
