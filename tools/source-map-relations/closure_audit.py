#!/usr/bin/env python3
"""Offline static map render dependency audit. Reads data only; no importer/Unity execution."""
from __future__ import annotations
from chunked_evidence import read_logical
import argparse,collections,gzip,hashlib,io,json,pathlib,re,struct
import yaml
UNITY='10997606fbcb870f23762487239e6a5fa9f7db72'
CONVERSION_BLOB='6636adc21aa232ca0891e8c92fa47c63b04812ff'
BUILTINS={'0000000deadbeef15deadf00d0000000','0000000000000000e000000000000000','0000000000000000f000000000000000','00000000000000000000000000000000'}
class StrictSafeLoader(yaml.CSafeLoader):
 def construct_mapping(self,node,deep=False):
  self.flatten_mapping(node);result={}
  for key_node,value_node in node.value:
   key=self.construct_object(key_node,deep=deep)
   if key in result:raise ValueError('duplicate YAML mapping key: '+str(key))
   result[key]=self.construct_object(value_node,deep=deep)
  return result
DOC=re.compile(r'^--- !u!(\d+) &(-?\d+)(?: stripped)?\r?\n',re.M)
GUID=re.compile(r'guid: ([0-9a-f]{32})')
def require(condition,label='source evidence mismatch'):
 if not condition:raise AssertionError(label)
def graph_equal(actual,expected,label):
 require(actual==expected,label)
def verify_receipt(raw,receipt):
 return len(raw)==receipt['bytes'] and sha(raw)==receipt['sha256'] and blob(raw)==receipt['gitBlob']
def sha(b):return hashlib.sha256(b).hexdigest()
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def read(p,limit=8*1024**2):
 with pathlib.Path(p).open('rb') as f:b=f.read(limit+1)
 if len(b)>limit:raise ValueError('byte budget: '+str(p))
 return b
def relative(root,path):
 p=pathlib.PurePosixPath(path)
 if p.is_absolute() or '..' in p.parts or '\\' in path:raise ValueError('noncanonical path')
 return pathlib.Path(root).joinpath(*p.parts)
def docs(raw):
 text=raw.decode('utf-8-sig');text=re.sub(r'(?m)^(\s*(?:m_IndexBuffer|_typelessdata):) ([0-9a-fA-F]+)$',r'\1 "\2"',text);parts=DOC.split(text);result={}
 for i in range(1,len(parts),3):
  fid=int(parts[i+1]);typ=int(parts[i]);body=parts[i+2]
  if fid in result:raise ValueError('duplicate Unity fileID')
  # Standard safe data loader only. Aliases/custom application tags are not accepted.
  if any(isinstance(t,(yaml.tokens.AliasToken,yaml.tokens.AnchorToken,yaml.tokens.TagToken)) for t in yaml.scan(body,Loader=yaml.CSafeLoader)):raise ValueError('unsupported YAML alias/anchor/tag')
  value=yaml.load(body,Loader=StrictSafeLoader)
  if not isinstance(value,dict) or len(value)!=1:raise ValueError('one typed Unity data object expected')
  result[fid]=(typ,next(iter(value.values())))
 return result
def zipped_json(p,limit=64*1024**2):
 raw=read(p,4*1024**2)
 with gzip.GzipFile(fileobj=io.BytesIO(raw)) as f:data=f.read(limit+1)
 if len(data)>limit:raise ValueError('expanded budget')
 return raw,data,json.loads(data)
def receipts(workspace,layout=None):
 if layout and layout.get('sourceReceiptIndex'):
  raw=read_logical(layout['sourceReceiptIndex'],8*1024**2);pin=layout.get('sourceReceiptSha256')
  require(bool(re.fullmatch('[0-9a-f]{64}',pin or '')) and sha(raw)==pin,'source receipt index SHA256')
  decoded=raw
  if raw[:2]==b'\x1f\x8b':
   with gzip.GzipFile(fileobj=io.BytesIO(raw)) as f:decoded=f.read(8*1024**2+1)
   if len(decoded)>8*1024**2:raise ValueError('source receipt expanded budget')
  data=json.loads(decoded);data=data['files'] if isinstance(data,dict) else data;rows={}
  if not isinstance(data,list):raise ValueError('source receipt list required')
  for row in data:
   if row['path'] in rows:raise ValueError('duplicate frozen source receipt path')
   relative(pathlib.Path('.'),row['path'])
   if row.get('verified') is not True or not re.fullmatch('[0-9a-f]{40}',row['gitBlob']) or not re.fullmatch('[0-9a-f]{64}',row['sha256']) or type(row['bytes']) is not int or not 0<=row['bytes']<=64*1024**2:raise ValueError('frozen source receipt shape')
   rows[row['path']]=row
  return rows
 base=workspace/'map-full-render-closure-20261025';rows={};conflicts=[]
 prior_path=pathlib.Path(layout['priorWitnessIndex']) if layout else workspace/'map-render-dependencies-20261025/inputs/witness-index.json'
 receipt_dir=pathlib.Path(layout['receiptsDir']) if layout else base/'batches'
 prior=json.loads(read(prior_path,256*1024))
 for x in prior['files']:
  if x['repository']=='jianxia2':rows[x['path']]=x
 for p in sorted(receipt_dir.glob('*.receipt.json')):
  for x in json.loads(read(p,2*1024**2)):
   if not x.get('verified'):continue
   previous=rows.get(x['path'])
   if previous and any(previous[k]!=x[k] for k in ['sha256','gitBlob','bytes']):conflicts.append(x['path'])
   rows[x['path']]=x
 if conflicts:raise ValueError('conflicting source byte receipts')
 return rows

def converted_receipt_index(layout):
 converted_receipts={};converted_receipt_pin=None
 if layout and layout.get('convertedReceiptIndex'):
  receipt_raw=read_logical(layout['convertedReceiptIndex'],8*1024**2);converted_receipt_pin=layout.get('convertedReceiptSha256')
  require(bool(re.fullmatch('[0-9a-f]{64}',converted_receipt_pin or '')) and sha(receipt_raw)==converted_receipt_pin,'converted receipt index SHA256')
  for row in json.loads(receipt_raw):
   if row['guid'] in converted_receipts:raise ValueError('duplicate converted PNG receipt')
   converted_receipts[row['guid']]=row
 return converted_receipts,converted_receipt_pin

def verify_converted_receipt(receipt,guid,path,declared,raw):
 expected_path='client/'+declared['path'][6:]
 require(receipt.get('guid')==guid and receipt.get('decodedBytesVerified') is True and receipt['repository']=='balbalbal-tech/xinWuLin' and receipt['revision']=='c68294fadf3699c5e9892bf28839a628f893071d' and receipt['path']==expected_path and receipt['sourcePath']==path,'converted receipt exact path/revision')
 require(receipt['sha256']==sha(raw) and receipt['expectedSha256']==declared['sha256'] and receipt['gitBlob']==blob(raw) and receipt['bytes']==len(raw) and receipt['expectedBytes']==len(raw),'converted receipt original byte identity')

def shared_payload_receipt(receipt):
 if 'sharedPayloadWitness' not in receipt:return False
 require(receipt['sharedPayloadWitness'] is True and receipt.get('independentRetrieval') is False and receipt.get('payloadWitnessMode')=='SharedVerifiedGitBlobTransport','shared payload provenance mode')
 proof=receipt.get('transportProvenance',{})
 require(proof.get('gitBlob')==receipt['gitBlob'] and proof.get('sha256')==receipt['sha256'] and proof.get('bytes')==receipt['bytes'],'shared payload transport identity')
 require(proof.get('originalExportCommit')==receipt['revision'] and proof.get('originalExportPath')==receipt['path'] and proof.get('independentDownloads')==1,'shared payload original export association')
 require(proof.get('sourceRepositoryModified') is False and bool(re.fullmatch('[0-9a-f]{40}',proof.get('transportCommit',''))),'shared payload transport provenance')
 return True

def verify_null_cell_reference(body,tile,cell):
 xyz=cell['cell'];require(len(xyz)==3 and all(type(v) is int for v in xyz),'null cell coordinate shape')
 pattern=r'^  - first: \{x: '+str(xyz[0])+r', y: '+str(xyz[1])+r', z: '+str(xyz[2])+r'\}\n(.*?)(?=^  - first:|^  [A-Za-z_]|\Z)'
 matches=re.findall(pattern,body,re.M|re.S);require(len(matches)==1,'null cell unique source position')
 def index(field):
  matches2=re.findall(r'^      '+field+r': (\d+)$',matches[0],re.M);require(len(matches2)==1,'null cell source index');return int(matches2[0])
 si=index('m_TileSpriteIndex');ai=index('m_TileIndex')
 require(si<len(tile['spriteGuids']) and ai<len(tile['assetGuids']),'null cell index bounds')
 graph_equal(tile['spriteGuids'][si],cell['sprite'],'null cell sprite GUID');graph_equal(tile['assetGuids'][ai],cell['asset'],'null cell asset GUID')
 return {'sourceSpriteIndex':si,'sourceTileAssetIndex':ai,'sceneCellReferenceVerified':True}
def exact_null_texture(sprite):
 return all(isinstance(sprite.get(k,{}).get('texture'),dict) and sprite[k]['texture'].get('fileID')==0 and not sprite[k]['texture'].get('guid') for k in ('m_RD','m_AtlasRD'))

ASSOCIATION_PIN='969b78f2fa4cdb1756958764f15223b0841372c3e7d401b2d645c4a2b76785bc'
def explicit_map_associations(layout,map_ids):
 if not layout or not layout.get('sceneAssociationIndex'):
  require(all(mid in (25,8) for mid in map_ids),'new map requires pinned explicit scene association index')
  return {25:'Assets/AssetUse/Scene/10025_quanzhou.unity',8:'Assets/AssetUse/Scene/10008_quanzhoufuxi.unity'}
 raw=read(layout['sceneAssociationIndex'],8*1024**2)
 require(layout.get('sceneAssociationSha256')==ASSOCIATION_PIN and sha(raw)==ASSOCIATION_PIN,'scene association index SHA256')
 with gzip.GzipFile(fileobj=io.BytesIO(raw)) as f:decoded=f.read(8*1024**2+1)
 require(len(decoded)<=8*1024**2,'scene association expanded budget')
 data=json.loads(decoded);require(data['unityRevision']==UNITY,'association source revision');result={}
 for row in data['rows']:
  if not row.get('sceneToNavReferenceVerified'):continue
  mid=row['clientMapId'];require(type(mid) is int and mid not in result,'duplicate/invalid scene association ID')
  path=row['sourceScenePath'];relative('.',path);result[mid]=path
 for mid in map_ids:
  require(mid in result,'map absent from exact scene associations')
  config=layout['maps'].get(str(mid));require(config is not None,'map absent from explicit layout')
  require(result[mid]=='Assets/AssetUse/Scene/'+config['name']+'.unity','layout name differs from explicit scene association')
 return result

def audit(workspace,map_ids=(25,8),layout=None):
 scene_associations=explicit_map_associations(layout,map_ids)
 workspace=pathlib.Path(workspace);base=workspace/'map-full-render-closure-20261025';root=pathlib.Path(layout['unityRoot']) if layout else base/'witnesses/unity';proof=receipts(workspace,layout) if layout else receipts(workspace)
 convraw=read(pathlib.Path(layout['conversionManifest']) if layout else workspace/'map-render-dependencies-20261025/inputs/conversion-manifest.json');require(blob(convraw)==CONVERSION_BLOB,'conversion manifest Git blob');conv=json.loads(convraw);require(conv['sourceCommit']==UNITY,'conversion source revision')
 definitions={25:('10025_quanzhou',workspace/'map-resource-readiness-20261025/inputs/client/assets/maps/10025_quanzhou/map.json',workspace/'map-resource-readiness-20261025/inputs/client/assets/maps/10025_quanzhou/rendering.json.gz'),8:('10008_quanzhoufuxi',base/'inputs/map8.json',workspace/'map-render-dependencies-20261025/inputs/map8-rendering.json.gz')}
 if layout:definitions={int(k):(v['name'],pathlib.Path(v['mapPayload']),pathlib.Path(v['renderPayload'])) for k,v in layout['maps'].items()}
 render_manifest_raw=read(pathlib.Path(layout['renderManifest']) if layout else workspace/'map-resource-readiness-20261025/inputs/client/assets/maps/source-rendering-manifest.json',256*1024)
 require(sha(render_manifest_raw)=='4afc3079d7f216189cb9660a59a1ff550ac1dfbacb18b4ac8aa56bd3b8b62385','render manifest SHA256')
 render_manifest=json.loads(render_manifest_raw);allrows=[];converted_receipts={};converted_receipt_pin=None
 converted_receipts,converted_receipt_pin=converted_receipt_index(layout)
 for mid in map_ids:
  name,mp,rp=definitions[mid];mapraw=read(mp,64*1024**2);me=next(x for x in conv['maps'] if x['name']==name);require(sha(mapraw)==me['sha256'],'map payload SHA256');m=json.loads(mapraw);require(m['sourceCommit']==UNITY,'map source revision')
  rraw,decoded,r=zipped_json(rp);rexp=next(x for x in render_manifest['maps'] if x['map']==name);require(sha(rraw)==rexp['sha256'] and sha(decoded)==rexp['decodedSha256'] and r['sourceCommit']==UNITY,'render payload/source identities')
  expected=m['sources'];verified={};pending=[];invalid=[];metas={};index={};duplicate=[]
  for path,pin in sorted(expected.items()):
   p=relative(root,path)
   if not p.is_file():pending.append({'path':path,'kind':'sourcePayload'});continue
   raw=read(p,64*1024**2 if path.endswith('.unity') else 8*1024**2)
   if sha(raw)!=pin:invalid.append({'path':path,'reason':'manifestSHA256Mismatch'});continue
   receipt=proof.get(path)
   # Source scene hashes are independently pinned in render and conversion manifests.
   if receipt and not verify_receipt(raw,receipt):invalid.append({'path':path,'reason':'receiptGitMismatch'});continue
   verified[path]={'path':path,'sha256':pin,'gitBlob':blob(raw),'bytes':len(raw),'gitReceiptVerified':receipt is not None}
   if not path.startswith('Assets/'):continue
   metapath=path+'.meta';pmeta=relative(root,metapath)
   if not pmeta.is_file():pending.append({'path':metapath,'kind':'sourceMeta'});continue
   meta=read(pmeta,64*1024);receipt=proof.get(metapath)
   if receipt is None:pending.append({'path':metapath,'kind':'metaReceipt'});continue
   if not verify_receipt(meta,receipt):invalid.append({'path':metapath,'reason':'metaGitMismatch'});continue
   gs=re.findall(rb'^guid: ([0-9a-f]{32})\s*$',meta,re.M)
   if len(gs)!=1:invalid.append({'path':metapath,'reason':'metaGUIDCardinality'});continue
   guid=gs[0].decode();metas[path]={'guid':guid,'path':metapath,'gitBlob':receipt['gitBlob'],'sha256':receipt['sha256'],'bytes':len(meta)}
   if guid in index and index[guid]!=path:duplicate.append({'guid':guid,'paths':[index[guid],path]})
   index[guid]=path
  parsed={};edges=[];unknown=[];mismatches=[]
  def asset(guid,context):
   if not guid or guid in BUILTINS:return None
   path=index.get(guid)
   if path is None:unknown.append({'guid':guid,'context':context,'reason':'NoVerifiedMetaInDeclaredSourceSet'});return None
   if path not in verified:unknown.append({'guid':guid,'context':context,'path':path,'reason':'PayloadUnverified'});return None
   if path not in parsed:parsed[path]=docs(read(relative(root,path)))
   return path,parsed[path]
  sprite_guids={k for k in r['meshes'] if re.fullmatch('[0-9a-f]{32}',k)}
  sprite_guids.update(g for t in m.get('tilemaps',[]) for g in t['spriteGuids'] if g)
  sprite_textures={};nullsprites=[];sprite_object_ids={};source_sprite_objects={}
  for g in sorted(sprite_guids):
   a=asset(g,'renderSprite');
   if a is None:continue
   path,ds=a;values=[d for t,d in ds.values() if t==213]
   if len(values)!=1:mismatches.append({'guid':g,'reason':'ExpectedSingleSpriteObject'});continue
   sprite_object_ids[g]=next(fid for fid,(typ,d) in ds.items() if typ==213)
   s=values[0];source_sprite_objects[g]=s;rd=s.get('m_RD',{})
   if not rd.get('texture',{}).get('guid') and s.get('m_AtlasRD',{}).get('texture',{}).get('guid'):rd=s['m_AtlasRD']
   tex=rd.get('texture',{}).get('guid')
   if not tex:nullsprites.append(g);continue
   sprite_textures[g]=tex;edges.append({'kind':'spriteTexture','fromGuid':g,'toGuid':tex,'sourcePath':path})
   if g in r['meshes'] and r['meshes'][g]['texture']!=tex:mismatches.append({'guid':g,'reason':'ExportSpriteTextureMismatch','actual':tex,'declared':r['meshes'][g]['texture']})
   if tex not in m['textures']:mismatches.append({'guid':g,'reason':'SpriteTextureAbsentFromMapDeclarations','texture':tex})
   for extra in [rd.get('alphaTexture',{})]+[v.get('texture',{}) for v in rd.get('secondaryTextures',[])]:
    if isinstance(extra,dict) and extra.get('guid'):unknown.append({'guid':extra['guid'],'context':g,'reason':'NonPrimarySpriteTextureNotAudited'})
  anim_verified=0
  for controller,declared in sorted(r['animations'].items()):
   a=asset(controller,'animationController');
   if a is None:continue
   path,ds=a
   try:
    bases=[d for t,d in ds.values() if t==91];require(len(bases)==1)
    machine=ds[bases[0]['m_AnimatorLayers'][0]['m_StateMachine']['fileID']][1];state=ds[machine['m_DefaultState']['fileID']][1];clip=state['m_Motion'].get('guid');graph_equal(clip,declared['clip'],'default-state clip edge')
   except (KeyError,AssertionError,IndexError):mismatches.append({'guid':controller,'reason':'DefaultStateClipMismatch'});continue
   edges.append({'kind':'controllerDefaultClip','fromGuid':controller,'toGuid':clip,'sourcePath':path});a=asset(clip,'animationClip')
   if a is None:continue
   clip_path,cds=a
   try:
    clips=[d for t,d in cds.values() if t==74];require(len(clips)==1)
    curves=[x for x in clips[0].get('m_PPtrCurves',[]) if x.get('attribute')=='m_Sprite' and not x.get('path')];require(len(curves)==1)
    frames=[{'time':float(f['time']),'sprite':f['value']['guid']} for f in curves[0]['curve'] if f['value'].get('guid')];graph_equal(frames,declared['frames'],'clip sprite frame edges')
   except (KeyError,AssertionError,IndexError):mismatches.append({'guid':clip,'reason':'RootSpriteAnimationFramesMismatch'});continue
   anim_verified+=1
   for f in frames:edges.append({'kind':'animationFrameSprite','fromGuid':clip,'toGuid':f['sprite'],'time':f['time'],'sourcePath':clip_path})
  texture_verified=[];texture_pending=[];texture_mismatch=[];converted_verified=[];shared_converted=[]
  for guid,declared in sorted(m['textures'].items()):
   path=declared['source'];rdecl=conv['textures'].get(guid)
   if rdecl is None or any(rdecl[k]!=declared[k] for k in ['path','sha256','source','width','height']):texture_mismatch.append({'guid':guid,'reason':'TextureDeclarationDisagreement'});continue
   if index.get(guid)!=path or path not in verified:texture_pending.append({'guid':guid,'path':path});continue
   raw=read(relative(root,path),8*1024**2)
   if sha(raw)!=declared['sha256'] or raw[:8]!=b'\x89PNG\r\n\x1a\n' or struct.unpack('>II',raw[16:24])!=(declared['width'],declared['height']):texture_mismatch.append({'guid':guid,'reason':'PNGIdentityOrDimensionsMismatch'});continue
   converted_path=relative(pathlib.Path(layout['convertedPngRoot']) if layout else workspace/'map-render-dependencies-20261025/witnesses/client','client/'+declared['path'][6:])
   if converted_path.is_file():
    converted=read(converted_path,8*1024**2)
    if converted!=raw:raise ValueError('Independent converted PNG differs from original: '+guid)
    converted_verified.append(guid)
   receipt=converted_receipts.get(guid)
   if receipt is not None:
    verify_converted_receipt(receipt,guid,path,declared,raw)
    if shared_payload_receipt(receipt):
     shared_converted.append(guid)
     if guid in converted_verified:converted_verified.remove(guid)
    elif guid not in converted_verified:converted_verified.append(guid)
   texture_verified.append({'guid':guid,'path':path,'sha256':declared['sha256'],'gitBlob':blob(raw),'bytes':len(raw)})
  # Scene dependency arrays are read lexically, never executed. Require exact map sidecar array order.
  scene_path=scene_associations[mid];scene=read(relative(root,scene_path),64*1024**2);require(sha(scene)==r['sourceSceneSha256'],'scene source SHA256');scene_blocks={int(mm[2]):(int(mm[1]),mm[3]) for mm in re.finditer(r'^--- !u!(\d+) &(-?\d+)(?: stripped)?\r?\n(.*?)(?=^--- !u!|\Z)',scene.decode('utf8'),re.M|re.S)}
  tile_verified=0;tileassets=set()
  for tile in m.get('tilemaps',[]):
   typ,body=scene_blocks[tile['id']]
   try:
    require(typ==1839735485)
    for field,outkey in [('m_TileSpriteArray','spriteGuids'),('m_TileAssetArray','assetGuids')]:
     section=re.search(r'^  '+field+r':\s*\n(.*?)(?=^  [A-Za-z_]|\Z)',body,re.M|re.S)
     if section is None:actual=[]
     else:actual=[(GUID.search(x)[1] if GUID.search(x) else None) for x in re.findall(r'^    m_Data: (.*)$',section[1],re.M)]
     graph_equal(actual,tile[outkey],(field,len(actual),len(tile[outkey])))
    tile_verified+=1;tileassets.update(g for g in tile['assetGuids'] if g)
   except (AssertionError,KeyError):mismatches.append({'fileID':tile['id'],'reason':'SceneTileArrayMismatch'})
  null_cell_evidence=[]
  for tile in m.get('tilemaps',[]):
   for cell in tile.get('unresolvedCells',[]):
    evidence={'tilemapFileId':tile['id'],'cell':cell['cell'],'spriteGuid':cell['sprite'],'assetGuid':cell['asset'],'declaredReason':cell.get('reason'),'sourceSpritePath':index.get(cell['sprite']),'sourceSpriteNullTextureVerified':False,'replacementInvented':False}
    try:
     evidence.update(verify_null_cell_reference(scene_blocks[tile['id']][1],tile,cell))
     sprite=source_sprite_objects.get(cell['sprite'])
     if sprite is not None:
      require(exact_null_texture(sprite),'declared null cell source/atlas texture pointers')
      evidence['sourceSpriteNullTextureVerified']=True
    except (AssertionError,KeyError,IndexError):mismatches.append({'fileID':tile['id'],'reason':'OriginalNullCellEvidenceMismatch','cell':cell['cell']})
    null_cell_evidence.append(evidence)
  for g in sorted(tileassets):asset(g,'serializedTileAsset')
  direct_checked=0;material_checked=0;mesh_components=0;enabled_mesh_components=0;disabled_mesh_materials=set();mesh_filter_guids=set()
  for typ,body in scene_blocks.values():
   if typ==23:
    mesh_components+=1;enabled=bool(re.search(r'^  m_Enabled: 1$',body,re.M));enabled_mesh_components+=enabled
    if not enabled:
     section=re.search(r'^  m_Materials:\n((?:  - .*\n)+)',body,re.M)
     disabled_mesh_materials.update(set(GUID.findall(section[1] if section else ''))-BUILTINS)
   elif typ==33:
    mesh_filter_guids.update(set(re.findall(r'^  m_Mesh: \{fileID: \d+, guid: ([0-9a-f]{32}), type: \d+\}',body,re.M))-BUILTINS)
  for draw in r['draws']:
   if draw['kind']!='sprite':continue
   typ,body=scene_blocks[draw['id']];found=re.findall(r'^  m_Sprite: \{fileID: \d+, guid: ([0-9a-f]{32}), type: \d+\}',body,re.M)
   refids=re.findall(r'^  m_Sprite: \{fileID: (\d+), guid: [0-9a-f]{32}, type: \d+\}',body,re.M)
   if draw['mesh'] in sprite_object_ids and refids!=[str(sprite_object_ids[draw['mesh']])]:mismatches.append({'fileID':draw['id'],'reason':'SceneSpriteObjectFileIdMismatch'})
   if typ!=212 or found!=[draw['mesh']]:mismatches.append({'fileID':draw['id'],'reason':'SceneSpriteDrawReferenceMismatch'})
   else:
    direct_checked+=1;section=re.search(r'^  m_Materials:\n((?:  - .*\n)+)',body,re.M);refs=GUID.findall(section[1]) if section else []
    if refs!=[draw['material']]:mismatches.append({'fileID':draw['id'],'reason':'SceneSpriteMaterialMismatch'})
    else:material_checked+=1
  mesh_object_checks=[]
  for g in sorted(mesh_filter_guids):
   a=asset(g,'sceneMeshFilter')
   if a is None:continue
   mesh_path,ds=a
   ids=[fid for fid,(typ,d) in ds.items() if typ==43]
   scene_refs=[]
   for typ,body in scene_blocks.values():
    if typ==33:scene_refs.extend(int(v) for v in re.findall(r'^  m_Mesh: \{fileID: (\d+), guid: '+g+r', type: \d+\}',body,re.M))
   if not ids or any(fid not in ids for fid in scene_refs):mismatches.append({'guid':g,'reason':'SceneMeshObjectFileIdMismatch'})
   else:mesh_object_checks.append({'guid':g,'path':mesh_path,'sceneReferences':len(scene_refs),'sourceObjectFileIds':ids})
  render_texture_set={x['texture'] for x in r['meshes'].values()}
  if render_texture_set-set(m['textures']):mismatches.append({'reason':'RenderTexturesAbsentFromMapDeclarations','guids':sorted(render_texture_set-set(m['textures']))})
  active_materials=sorted(r['materials']);unsupported_materials=[g for g in active_materials if g not in BUILTINS]
  # All raw graph GUID references not in the source-set index are retained; they are never auto-admitted.
  externals=collections.defaultdict(set)
  for path in verified:
   if pathlib.PurePosixPath(path).suffix not in ('.asset','.controller','.anim'):continue
   for g in set(GUID.findall(read(relative(root,path)).decode('utf8','strict')))-BUILTINS:
    if g not in index:externals[g].add(path)
  raw_closed=not(pending or invalid or duplicate or mismatches or texture_pending or texture_mismatch or unknown or unsupported_materials or externals) and len(r['animations'])==anim_verified
  allrows.append({'clientMapId':mid,'name':name,'mapPayloadSha256':sha(mapraw),'renderingSha256':sha(rraw),'sourceSceneSha256':sha(scene),'declaredSourceIndexSha256':sha(json.dumps(expected,sort_keys=True,separators=(',',':')).encode()),'sourceIndexAuthority':'Contained in exact SHA-pinned converted map payload','declaredSourceCountsByDirectory':dict(collections.Counter(str(pathlib.PurePosixPath(p).parent) for p in expected)),'parsedUnityObjectClassCounts':dict(collections.Counter(str(typ) for ds in parsed.values() for typ,d in ds.values())),'verifiedSceneMeshObjectReferences':mesh_object_checks,'declaredSourcePayloads':len(expected),'verifiedSourcePayloads':len(verified),'verifiedSourceMetaFiles':len(metas),'missing':pending,'invalid':invalid,'duplicateSourceGuids':duplicate,'renderSpriteGuidCount':len(sprite_guids),'verifiedSpriteTextureEdges':len(sprite_textures),'sourceNullTextureSprites':nullsprites,'declaredAnimations':len(r['animations']),'verifiedDefaultStateAnimations':anim_verified,'verifiedSceneSpriteDrawReferences':direct_checked,'verifiedSceneSpriteMaterialReferences':material_checked,'sourceMeshRendererComponents':mesh_components,'enabledSourceMeshRenderers':enabled_mesh_components,'disabledMeshRendererNonBuiltinMaterialGuids':sorted(disabled_mesh_materials),'nonBuiltinMeshFilterGuidResolution':[{'guid':g,'verifiedSourcePath':index.get(g)} for g in sorted(mesh_filter_guids)],'declaredTilemaps':len(m.get('tilemaps',[])),'verifiedSceneTileArrays':tile_verified,'serializedTileAssetGuidCount':len(tileassets),'declaredTextures':len(m['textures']),'verifiedOriginalTextureBytes':len(texture_verified),'texturePending':texture_pending,'textureMismatches':texture_mismatch,'unknownEdges':unknown,'mismatches':mismatches,'unsupportedExportMaterials':unsupported_materials,'externalGuidsOutsideDeclaredIndex':[{'guid':g,'referrers':sorted(v)} for g,v in sorted(externals.items())],'integrityStatus':'FAIL' if (invalid or duplicate or mismatches or texture_mismatch) else 'PASS','sourceGuidUniquenessScope':'Declared source paths of this map only','sourceGuidIndex':dict(sorted(index.items())),'verifiedSourceIdentities':[dict(verified[p],meta=metas.get(p)) for p in sorted(verified)],'verifiedTextureIdentities':texture_verified,'edges':edges,'declaredRenderingSourceDependenciesByteClosed':raw_closed,'closureScope':'Pinned exported render dependency set, not complete Unity scene/runtime behavior','independentConvertedPngWitnessCount':len(converted_verified),'independentConvertedPngWitnessGuids':converted_verified,'allConvertedPngPayloadsIndependentlyVerified':len(converted_verified)==len(m['textures']),'convertedReceiptIndexSha256':converted_receipt_pin,'convertedProofMode':'PinnedConnectorDecodedByteReceiptsPlusActualOriginalHashComparison' if converted_receipt_pin else 'MaterializedConvertedPayloadSamplesOnly','physicalSceneBindingProven':False,'renderReady':False,'runtimeActivation':False,'excluded':['Original Addressables load-key registry','Unity scripts and shader execution','Geometry/pixel/rendering equivalence','Non-default animation states and non-sprite curves','Unexported lighting/audio/gameplay dependencies','Disabled mesh renderer external material dependencies',*(['Independent reread of every converted Godot PNG'] if len(converted_verified)!=len(m['textures']) else [])]})
  if shared_converted:
   allrows[-1]['verifiedConvertedPngWitnessCount']=len(converted_verified)+len(shared_converted)
   allrows[-1]['sharedPayloadWitnessCount']=len(shared_converted)
   allrows[-1]['sharedPayloadWitnessGuids']=shared_converted
   allrows[-1]['allConvertedPngPayloadsVerified']=len(converted_verified)+len(shared_converted)==len(m['textures'])
   allrows[-1]['convertedProofMode']='IndependentDecodedByteReceiptsPlusExplicitSharedGitBlobPayload'
  if null_cell_evidence:
   allrows[-1]['sourceNullTextureCellEvidence']=null_cell_evidence
   allrows[-1]['sourceSemanticLimitations']={'activeSourceNullTextureCells':len(null_cell_evidence),'allNullSourceCellsActuallyVerified':all(x['sourceSpriteNullTextureVerified'] and x.get('sceneCellReferenceVerified') for x in null_cell_evidence),'tilemapSourceSemanticallyComplete':False,'byteClosureDoesNotRepairOriginalNullTextures':True}
 return {'version':1,'kind':'NEW-full-static-render-source-dependency-audit-v1','unityRevision':UNITY,'conversionManifestGitBlob':CONVERSION_BLOB,'sourceReceiptIndexSha256':layout.get('sourceReceiptSha256') if layout else None,'sourceReceiptMode':'PinnedSourceByteIndex' if layout and layout.get('sourceReceiptIndex') else 'LegacyPerBatchByteReceipts','rows':allrows,'summary':{'auditedMaps':len(allrows),'sourceDependencyClosedMaps':sum(x['declaredRenderingSourceDependenciesByteClosed'] for x in allrows),'renderReady':0,'runtimeActivation':False},'integrityStatus':'FAIL' if any(x['integrityStatus']=='FAIL' for x in allrows) else 'PASS','gameplayTestsRun':False}
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--workspace',type=pathlib.Path,default=pathlib.Path.cwd());p.add_argument('--input-layout',type=pathlib.Path);p.add_argument('--maps',type=int,nargs='+',default=[25,8]);p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args();layout=None
 if a.input_layout:
  layout=json.loads(read(a.input_layout,64*1024));base=a.input_layout.resolve().parent
  for k in ['unityRoot','receiptsDir','priorWitnessIndex','conversionManifest','renderManifest','convertedPngRoot','sourceReceiptIndex','sceneAssociationIndex']:
   if layout.get(k):layout[k]=str((base/layout[k]).resolve())
  if layout.get('convertedReceiptIndex'):layout['convertedReceiptIndex']=str((base/layout['convertedReceiptIndex']).resolve())
  for v in layout['maps'].values():
   for k in ['mapPayload','renderPayload']:v[k]=str((base/v[k]).resolve())
 r=audit(a.workspace,a.maps,layout);a.output.write_text(json.dumps(r,indent=2,ensure_ascii=False)+'\n');print(json.dumps({'summary':r['summary'],'maps':[{k:x[k] for k in ['clientMapId','verifiedSourcePayloads','verifiedSourceMetaFiles','declaredTextures','verifiedOriginalTextureBytes','declaredAnimations','verifiedDefaultStateAnimations','verifiedSceneTileArrays','verifiedSpriteTextureEdges','declaredRenderingSourceDependenciesByteClosed']}|{'missing':len(x['missing']),'unknownEdges':len(x['unknownEdges']),'mismatches':x['mismatches'][:4]} for x in r['rows']]}))
 if r['integrityStatus']=='FAIL':raise SystemExit(2)
if __name__=='__main__':main()
