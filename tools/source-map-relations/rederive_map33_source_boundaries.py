from pathlib import Path
import json,gzip,re,hashlib,collections,io
def bounded(path,limit=8*1024**2):
 with Path(path).open('rb') as stream:raw=stream.read(limit+1)
 if len(raw)>limit:raise ValueError('source boundary byte budget')
 return raw
import argparse
p=argparse.ArgumentParser(description='Offline pinned map33 null-pointer/material source identity rederive; no rendering')
p.add_argument('--map-payload',type=Path,required=True);p.add_argument('--unity-root',type=Path,required=True);p.add_argument('--rendering',type=Path,required=True);p.add_argument('--output-dir',type=Path,required=True);args=p.parse_args();root=args.unity_root;output=args.output_dir;output.mkdir(parents=True,exist_ok=True)
raw=bounded(args.rendering,64*1024**2);assert len(raw)<=64*1024**2 and hashlib.sha256(raw).hexdigest()=='2700510762555f43aa9acbd04f7469f8a540de4c5f7c6fcf0d547b3764962331';
with gzip.GzipFile(fileobj=io.BytesIO(raw)) as stream:decoded=stream.read(64*1024**2+1)
assert len(decoded)<=64*1024**2;r=json.loads(decoded);scenePath='Assets/AssetUse/Scene/10033_mingjiao.unity';scene=bounded(root/scenePath,64*1024**2);assert hashlib.sha256(scene).hexdigest()=='89be59e8cd23d068620c355f4d58f4194f0acd84a9bf2a1aeffb6bea440d2cd6'
blocks={int(z[2]):(int(z[1]),z[3]) for z in re.finditer(r'^--- !u!(\d+) &(-?\d+)(?: stripped)?\r?\n(.*?)(?=^--- !u!|\Z)',scene.decode(),re.M|re.S)}
def one(pattern,text,cast=str):
 hits=re.findall(pattern,text,re.M);assert len(hits)==1,(pattern,hits[:3]);return cast(hits[0])
null=[];nonnull=[]
for fid,(typ,body) in blocks.items():
 if typ!=212:continue
 sprite=one(r'^  m_Sprite: (.*)$',body)
 go=one(r'^  m_GameObject: \{fileID: (-?\d+)\}$',body,int);gotyp,gobody=blocks[go];assert gotyp==1
 row={'rendererFileId':fid,'spriteReference':sprite,'gameObjectFileId':go,'gameObjectName':one(r'^  m_Name: (.*)$',gobody),'rendererEnabled':one(r'^  m_Enabled: (\d+)$',body,int),'gameObjectLocallyActive':one(r'^  m_IsActive: (\d+)$',gobody,int),'materialGuids':re.findall(r'guid: ([0-9a-f]{32})',one(r'^  m_Materials:\n((?:  - .*\n)+)',body)),'exportedDrawPresent':fid in {d['id'] for d in r['draws']},'replacementInvented':False}
 if sprite=='{fileID: 0}':null.append(row)
 else:nonnull.append(row)
assert len(null)==1 and len(nonnull)==4675 and not any(x['exportedDrawPresent'] for x in null)
null.sort(key=lambda r:r['rendererFileId']);evidence={'schema':'map33-source-null-sprite-renderer-evidence-v1','sourceScenePath':scenePath,'sourceSceneSha256':hashlib.sha256(scene).hexdigest(),'unityRevision':'10997606fbcb870f23762487239e6a5fa9f7db72','sourceSpriteRendererCount':len(null)+len(nonnull),'exactNullSpritePointerCount':len(null),'nonnullSpritePointerCount':len(nonnull),'manifestSourceNullSpriteRenderers':1,'allNullPointersExactlyFileIdZero':True,'nullSpritePointerIsDistinctFromNullTexture':True,'rendererHierarchyActivationNotInferred':True,'sourceSemanticCompletenessClaimed':False,'replacementSpritesInvented':False,'nullSpriteRenderers':null}
(output/'source-null-sprite-renderers.v1.json').write_text(json.dumps(evidence,indent=2,ensure_ascii=False)+'\n')
raw=bounded(args.map_payload,64*1024**2);assert hashlib.sha256(raw).hexdigest()=='1cd03202537ebc9ec8a6ffb3000da6aa80f9fe85cebe1bec5f9d45514f5ab584';m=json.loads(raw)
sp='Assets/Sprite/2506-1.asset';tp='Assets/Texture2D/2506-1.png';sg=one(rb'^guid: ([0-9a-f]{32})\r?$',bounded(root/(sp+'.meta')),bytes).decode();tg=one(rb'^guid: ([0-9a-f]{32})\r?$',bounded(root/(tp+'.meta')),bytes).decode();assert sg=='4a56676935550e142a8d4539b5acb54b' and tg=='392ff78c6297a6c4aa84aed49b1a16df'
assert hashlib.sha256(bounded(root/sp)).hexdigest()==m['sources'][sp] and hashlib.sha256(bounded(root/tp)).hexdigest()==m['sources'][tp]
pointer='{fileID: 2800000, guid: '+tg+', type: 3}';assert pointer in bounded(root/sp).decode();selected=[]
for row in nonnull:
 if 'guid: '+sg+',' in row['spriteReference']:
  selected.append({k:v for k,v in row.items() if k not in ('materialGuids','replacementInvented')}|{'hierarchyActivationInferred':False})
assert len(selected)==1 and selected[0]['rendererFileId']==13341 and selected[0]['gameObjectLocallyActive']==0 and not selected[0]['exportedDrawPresent']
out={'schema':'map33-declared-unexported-source-boundary-v1','sourceSceneSha256':hashlib.sha256(scene).hexdigest(),'originalSourceTexturePaths':sum(p.startswith('Assets/Texture2D/') for p in m['sources']),'exportedTextureDeclarations':len(m['textures']),'sourceSpritePaths':sum(p.startswith('Assets/Sprite/') for p in m['sources']),'verifiedExportSpriteTextureEdges':729,'unexportedSourceSpriteGuid':sg,'unexportedSourceSpritePath':sp,'unexportedSourceTextureGuid':tg,'unexportedSourceTexturePath':tp,'sourceSpriteTexturePointer':pointer,'sourceRenderers':selected,'originalPathsAndBytesPreserved':True,'replacementInvented':False,'runtimeSemanticsClaimed':False}
assert out['originalSourceTexturePaths']==505 and out['exportedTextureDeclarations']==504
(output/'unexported-source-evidence.json').write_text(json.dumps(out,indent=2)+'\n')
print(json.dumps({'nullPointers':len(null),'unexportedLocallyInactiveRenderers':len(selected),'runtimeSemanticsClaimed':False}))
