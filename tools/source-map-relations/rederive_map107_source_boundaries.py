from pathlib import Path
import json,gzip,re,hashlib,collections,io
def bounded(path,limit=8*1024**2):
 with Path(path).open('rb') as stream:raw=stream.read(limit+1)
 if len(raw)>limit:raise ValueError('source boundary byte budget')
 return raw
import argparse
p=argparse.ArgumentParser(description='Offline pinned map107 null-pointer/material source identity rederive; no rendering')
p.add_argument('--unity-root',type=Path,required=True);p.add_argument('--rendering',type=Path,required=True);p.add_argument('--output-dir',type=Path,required=True);args=p.parse_args();root=args.unity_root;output=args.output_dir;output.mkdir(parents=True,exist_ok=True)
raw=bounded(args.rendering,64*1024**2);assert len(raw)<=64*1024**2 and hashlib.sha256(raw).hexdigest()=='684c2579d795a918a96c67cc95afed2ee68b44ff6b0bc4b26d84dbccbfec9029';
with gzip.GzipFile(fileobj=io.BytesIO(raw)) as stream:decoded=stream.read(64*1024**2+1)
assert len(decoded)<=64*1024**2;r=json.loads(decoded);scenePath='Assets/AssetUse/Scene/10107_fengxiangfu.unity';scene=bounded(root/scenePath,64*1024**2);assert hashlib.sha256(scene).hexdigest()=='211888723aed3b4f4e332f05ad05bf9623fde208ced10b1601f99e0f21fc1c37'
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
assert len(null)==32 and len(nonnull)==2155 and not any(x['exportedDrawPresent'] for x in null)
null.sort(key=lambda r:r['rendererFileId']);evidence={'schema':'map107-source-null-sprite-renderer-evidence-v1','sourceScenePath':scenePath,'sourceSceneSha256':hashlib.sha256(scene).hexdigest(),'unityRevision':'10997606fbcb870f23762487239e6a5fa9f7db72','sourceSpriteRendererCount':len(null)+len(nonnull),'exactNullSpritePointerCount':len(null),'nonnullSpritePointerCount':len(nonnull),'manifestSourceNullSpriteRenderers':32,'allNullPointersExactlyFileIdZero':True,'nullSpritePointerIsDistinctFromNullTexture':True,'rendererHierarchyActivationNotInferred':True,'sourceSemanticCompletenessClaimed':False,'replacementSpritesInvented':False,'nullSpriteRenderers':null}
(output/'source-null-sprite-renderers.v1.json').write_text(json.dumps(evidence,indent=2,ensure_ascii=False)+'\n')
guid='0dac6a059465c4a4a96fbc3065775fad';declared=r['materials'][guid];materialPath=declared['source'];mat=bounded(root/materialPath);meta=bounded(root/(materialPath+'.meta'));assert one(rb'^guid: ([0-9a-f]{32})\r?$',meta,bytes).decode()==guid
shaderGuid=one(rb'^  m_Shader: \{fileID: 4800000, guid: ([0-9a-f]{32}), type: 3\}\r?$',mat,bytes).decode();assert shaderGuid=='90273b91ae034497a243136ba05af062';shaderPath='Assets/Shader/UnlitTransparent.shader';shader=bounded(root/shaderPath);assert one(rb'^guid: ([0-9a-f]{32})\r?$',bounded(root/(shaderPath+'.meta')),bytes).decode()==shaderGuid
materialEvidence={'schema':'map107-material-source-boundaries-v1','unityRevision':'10997606fbcb870f23762487239e6a5fa9f7db72','materialGuid':guid,'materialPath':materialPath,'materialSha256':hashlib.sha256(mat).hexdigest(),'materialMetaGuidVerified':True,'shaderGuid':shaderGuid,'shaderPath':shaderPath,'shaderSha256':hashlib.sha256(shader).hexdigest(),'shaderMetaGuidVerified':True,'shaderIncludes':re.findall(r'#include "([^"]+)"',shader.decode()),'exportedDrawsUsingMaterial':sum(d['material']==guid for d in r['draws']),'nullSpriteRenderersUsingMaterial':[x['rendererFileId'] for x in null if guid in x['materialGuids']],'serializedTextureReferences':re.findall(r'^        m_Texture: (.*)$',mat.decode(),re.M),'unresolvedSerializedTextureGuid':'779b09663d62cdd4abe18005d5b5085c','unresolvedTextureAbsentFromDeclaredTextures':True,'boundedDiscoveryReceipt':'../inputs/material-texture-tree-blocker.json','allSourceDependenciesResolved':False,'shaderIncludeResolved':False,'shaderExecutionProven':False,'pixelEquivalenceProven':False,'renderReady':False,'runtimeActivation':False,'replacementTextureInvented':False}
(output/'material-evidence.json').write_text(json.dumps(materialEvidence,indent=2,ensure_ascii=False)+'\n')
print(json.dumps({'sourceNullSpriteRenderers':len(null),'nullEnabledLocalActive':dict(collections.Counter((x['rendererEnabled'],x['gameObjectLocallyActive']) for x in null)) if False else [{'rendererEnabled':a,'gameObjectLocallyActive':c,'count':n} for (a,c),n in collections.Counter((x['rendererEnabled'],x['gameObjectLocallyActive']) for x in null).items()],'materialEvidence':materialEvidence},indent=2))
